// Compila el motor de C# (Roslyn + runtime de .NET en WebAssembly) y lo copia
// a public/compilador/ para que Astro lo sirva como archivos estáticos.
//
//   node herramientas/compilador.mjs
//
// Resultado:
//   public/compilador/_framework/   runtime de .NET, Roslyn y el motor (dotnet.js)
//   public/compilador/refs.<huella>.paquete
//                                   ensamblados de referencia contra los que compila el código
//                                   del alumno, uno detrás de otro y comprimidos con gzip (de 2,5 MB
//                                   a 0,8 MB: los hosts no comprimen solos un binario cualquiera)
//   public/compilador/refs.json     el nombre del paquete y el tamaño de cada ensamblado
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { gzipSync } from 'node:zlib';
import { join } from 'node:path';

const raiz = new URL('..', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1');
const proyecto = join(raiz, 'motor', 'Compilador');
const publicado = join(proyecto, 'bin', 'Release', 'net11.0', 'publish', 'wwwroot');
const destino = join(raiz, 'public', 'compilador');

// Lo que el alumno puede usar sin instalar nada. Agregar aquí si una lección lo necesita.
const REFERENCIAS = [
  'System.Runtime',
  'System.Console',
  'System.Collections',
  'System.Collections.Concurrent',
  'System.Linq',
  'System.Linq.Expressions',
  'System.Linq.Queryable',
  'System.Linq.Parallel',
  'Microsoft.CSharp',
  'System.Reflection.Primitives',
  'System.Reflection.Emit',
  'System.Reflection.Metadata',
  'System.Runtime.Loader',
  'System.Memory',
  'System.Runtime.Numerics',
  'System.Text.RegularExpressions',
  'System.Threading',
  'System.Threading.Tasks.Parallel',
  'System.Threading.Channels',
  'System.Threading.Thread',
  'System.Net.Http',
  'System.Net.Primitives',
  'System.ObjectModel',
  'System.Collections.Immutable',
  'System.Text.Json',
  'System.Text.Encoding.Extensions',
  'System.Runtime.Intrinsics',
  'System.Runtime.InteropServices',
];
// Los mismos «usings implícitos» que trae una aplicación de consola (están en motor/Compilador/Compilador.cs
// y en motor/Ejecutor/Program.cs): System, System.Collections.Generic, System.IO, System.Linq,
// System.Net.Http, System.Threading y System.Threading.Tasks.

// El motor se publica recortado: lo que el alumno puede usar tiene que estar entre los
// TrimmerRootAssembly del .csproj, o desaparecería del motor sin que nada falle al compilar.
const csproj = readFileSync(join(proyecto, 'Compilador.csproj'), 'utf8');
const sinRaiz = REFERENCIAS.filter((r) => !csproj.includes(`<TrimmerRootAssembly Include="${r}" />`));
if (sinRaiz.length) throw new Error(`Faltan en los TrimmerRootAssembly de Compilador.csproj: ${sinRaiz.join(', ')} (y los ensamblados a los que reenvían tipos)`);

rmSync(join(proyecto, 'bin', 'Release', 'net11.0', 'publish'), { recursive: true, force: true });
console.log('› dotnet publish');
execFileSync('dotnet', ['publish', proyecto, '-c', 'Release', '-nologo', '-v', 'quiet'], { stdio: 'inherit' });

// Ref pack de .NET 11 instalado con el SDK.
const dotnetRaiz = process.env.DOTNET_ROOT ?? (process.platform === 'win32' ? 'C:/Program Files/dotnet' : '/usr/share/dotnet');
const packs = join(dotnetRaiz, 'packs', 'Microsoft.NETCore.App.Ref');
const version = readdirSync(packs).filter((v) => v.startsWith('11.')).sort().at(-1);
if (!version) throw new Error(`No encontré el ref pack de .NET 11 en ${packs}`);
const refs = join(packs, version, 'ref', 'net11.0');

rmSync(destino, { recursive: true, force: true });
mkdirSync(destino, { recursive: true });
cpSync(join(publicado, '_framework'), join(destino, '_framework'), { recursive: true });
const imagenes = REFERENCIAS.map((nombre) => {
  const archivo = join(refs, `${nombre}.dll`);
  if (!existsSync(archivo)) throw new Error(`Falta ${archivo}`);
  return readFileSync(archivo);
});
// Un solo archivo: una descarga en vez de 28. La huella en el nombre deja guardarlo en caché para siempre.
// Extensión .paquete y no .gz: así ningún servidor lo manda con Content-Encoding (el worker lo descomprime).
const paquete = gzipSync(Buffer.concat(imagenes), { level: 9 });
const archivoPaquete = `refs.${createHash('sha256').update(paquete).digest('hex').slice(0, 10)}.paquete`;
writeFileSync(join(destino, archivoPaquete), paquete);
writeFileSync(join(destino, 'refs.json'), JSON.stringify({
  paquete: archivoPaquete,
  refs: REFERENCIAS.map((nombre, i) => ({ nombre, bytes: imagenes[i].length })),
}));
const mb = (b) => (b / 1048576).toFixed(2);
console.log(`  refs: ${REFERENCIAS.length} ensamblados, ${mb(Buffer.concat(imagenes).length)} MB → ${mb(paquete.length)} MB con gzip`);
console.log(`✓ Motor copiado a public/compilador (ref pack ${version})`);
