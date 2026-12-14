// Los proyectos descargables (src/proyectos/<slug>/ con descarga.ts): una solución de .NET que el
// alumno baja como .zip y resuelve en su computadora con `dotnet test`.
//
//   inicio/**     la solución tal como se descarga (src/, tests/ con xUnit, README.md…)
//   solucion/**   los archivos que cambian en la solución terminada (se ponen encima de inicio/)
//   verificado.json  la huella de inicio/ y solucion/ la última vez que se verificaron con el SDK
//
//   node herramientas/descargables.mjs --verificar [filtro]
//       Necesita el SDK de .NET. Copia inicio/ a una carpeta temporal y corre `dotnet test`: tiene que
//       compilar y fallar alguna prueba. Pone solucion/ encima y vuelve a correrlo: tiene que pasar todo.
//       Si las dos cosas salen bien, arma public/descargas/<slug>.zip y <slug>-solucion.zip y guarda la huella.
//   node herramientas/descargables.mjs
//       Sin el SDK (lo corre el build): revisa que nada haya cambiado desde la última verificación y
//       que los .zip existan.
import { createHash } from 'node:crypto';
import { spawnSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, relative, sep } from 'node:path';
import { crc32, deflateRawSync } from 'node:zlib';

const raiz = new URL('..', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1');
const proyectosDir = join(raiz, 'src', 'proyectos');
const descargasDir = join(raiz, 'public', 'descargas');
const verificar = process.argv.includes('--verificar');
const filtro = process.argv.slice(2).find((a) => !a.startsWith('--')) ?? '';

// Todos los archivos de una carpeta, con su ruta relativa (con /) y su texto con saltos de línea LF:
// git puede convertirlos a CRLF al descargar el repositorio, y eso no debe cambiar la huella.
function archivos(dir) {
  if (!existsSync(dir)) return [];
  const lista = [];
  const recorrer = (d) => {
    for (const nombre of readdirSync(d).sort()) {
      const ruta = join(d, nombre);
      if (statSync(ruta).isDirectory()) { if (nombre !== 'bin' && nombre !== 'obj') recorrer(ruta); }
      else lista.push({ ruta: relative(dir, ruta).split(sep).join('/'), texto: readFileSync(ruta, 'utf8').replace(/\r\n/g, '\n') });
    }
  };
  recorrer(dir);
  return lista;
}

const huella = (inicio, solucion) => {
  const h = createHash('sha256');
  for (const [parte, lista] of [['inicio', inicio], ['solucion', solucion]])
    for (const a of lista) h.update(`${parte}/${a.ruta}\n${a.texto}\n`);
  return h.digest('hex').slice(0, 16);
};

// Un .zip mínimo (deflate), con fecha fija para que el mismo contenido dé siempre el mismo archivo.
function zip(entradas) {
  const partes = [], central = [];
  let desplazamiento = 0;
  const fecha = ((2026 - 1980) << 9) | (1 << 5) | 1; // 2026-01-01
  for (const { ruta, texto } of entradas) {
    const nombre = Buffer.from(ruta, 'utf8');
    const datos = Buffer.from(texto, 'utf8');
    const comprimido = deflateRawSync(datos, { level: 9 });
    const crc = crc32(datos);
    const local = Buffer.alloc(30);
    local.writeUInt32LE(0x04034b50, 0); local.writeUInt16LE(20, 4); local.writeUInt16LE(0x0800, 6); local.writeUInt16LE(8, 8);
    local.writeUInt16LE(0, 10); local.writeUInt16LE(fecha, 12); local.writeUInt32LE(crc, 14);
    local.writeUInt32LE(comprimido.length, 18); local.writeUInt32LE(datos.length, 22); local.writeUInt16LE(nombre.length, 26);
    const cab = Buffer.alloc(46);
    cab.writeUInt32LE(0x02014b50, 0); cab.writeUInt16LE(20, 4); cab.writeUInt16LE(20, 6); cab.writeUInt16LE(0x0800, 8); cab.writeUInt16LE(8, 10);
    cab.writeUInt16LE(0, 12); cab.writeUInt16LE(fecha, 14); cab.writeUInt32LE(crc, 16); cab.writeUInt32LE(comprimido.length, 20);
    cab.writeUInt32LE(datos.length, 24); cab.writeUInt16LE(nombre.length, 28); cab.writeUInt32LE(desplazamiento, 42);
    partes.push(local, nombre, comprimido);
    central.push(cab, nombre);
    desplazamiento += 30 + nombre.length + comprimido.length;
  }
  const dir = Buffer.concat(central);
  const fin = Buffer.alloc(22);
  fin.writeUInt32LE(0x06054b50, 0); fin.writeUInt16LE(entradas.length, 8); fin.writeUInt16LE(entradas.length, 10);
  fin.writeUInt32LE(dir.length, 12); fin.writeUInt32LE(desplazamiento, 16);
  return Buffer.concat([...partes, dir, fin]);
}

// Corre `dotnet test` y lee el resumen («Failed: 2, Passed: 5, Skipped: 0, Total: 7»).
function dotnetTest(dir) {
  const r = spawnSync('dotnet', ['test', '--nologo'], { cwd: dir, encoding: 'utf8', timeout: 600_000, env: { ...process.env, DOTNET_CLI_UI_LANGUAGE: 'en' } });
  const texto = `${r.stdout ?? ''}${r.stderr ?? ''}`;
  const cuenta = (que) => [...texto.matchAll(new RegExp(`${que}:\\s+(\\d+)`, 'g'))].reduce((s, m) => s + Number(m[1]), 0);
  const errores = [...new Set(texto.split('\n').filter((l) => /error (CS|MSB|NU)\d+.*\[[^\]]+\.(csproj|slnx?)\]\s*$/.test(l)).map((l) => l.trim()))];
  return { compilo: errores.length === 0 && /Total:\s+\d+/.test(texto), fallan: cuenta('Failed'), pasan: cuenta('Passed'), total: cuenta('Total'), errores, texto };
}

let problemas = 0;
const mal = (slug, msj) => { problemas++; console.log(`  ✗ ${slug}: ${msj}`); };
const slugs = readdirSync(proyectosDir).filter((d) => existsSync(join(proyectosDir, d, 'descarga.ts')) && d.includes(filtro));

for (const slug of slugs) {
  const dir = join(proyectosDir, slug);
  const inicio = archivos(join(dir, 'inicio'));
  const solucion = archivos(join(dir, 'solucion'));
  const actual = huella(inicio, solucion);
  const marca = join(dir, 'verificado.json');
  const zipInicio = join(descargasDir, `${slug}.zip`);
  const zipSolucion = join(descargasDir, `${slug}-solucion.zip`);
  console.log(`${slug}: ${inicio.length} archivos, ${solucion.length} en la solución`);

  if (!verificar) {
    const guardada = existsSync(marca) ? JSON.parse(readFileSync(marca, 'utf8')) : null;
    if (guardada?.huella !== actual) mal(slug, 'cambió desde la última verificación: corre «npm run descargables» (necesita el SDK de .NET)');
    else if (!existsSync(zipInicio) || !existsSync(zipSolucion)) mal(slug, 'faltan los .zip: corre «npm run descargables»');
    else console.log(`  verificado: ${guardada.pruebas} pruebas (inicio: ${guardada.fallanAlInicio} fallan)`);
    continue;
  }

  for (const s of solucion)
    if (!inicio.some((a) => a.ruta === s.ruta)) mal(slug, `solucion/${s.ruta} no existe en inicio/ (la solución solo cambia archivos que ya están)`);

  const temp = join(tmpdir(), 'domina-csharp-descargables', slug);
  rmSync(temp, { recursive: true, force: true });
  mkdirSync(temp, { recursive: true });
  cpSync(join(dir, 'inicio'), temp, { recursive: true });

  const ri = dotnetTest(temp);
  if (!ri.compilo) { mal(slug, `el inicio no compila:\n    ${ri.errores.slice(0, 8).join('\n    ') || ri.texto.slice(-1500)}`); continue; }
  if (ri.fallan === 0) mal(slug, `el inicio ya pasa las ${ri.total} pruebas`);
  else console.log(`  inicio: compila, ${ri.fallan} de ${ri.total} pruebas fallan (bien: falta hacerlo)`);

  for (const s of solucion) writeFileSync(join(temp, ...s.ruta.split('/')), s.texto);
  const rs = dotnetTest(temp);
  if (!rs.compilo) { mal(slug, `la solución no compila:\n    ${rs.errores.slice(0, 8).join('\n    ')}`); continue; }
  if (rs.fallan > 0 || rs.total === 0) { mal(slug, `la solución no pasa todo: ${rs.fallan} de ${rs.total} fallan\n${rs.texto.split('\n').filter((l) => /Failed |Assert|Expected|Actual/.test(l)).slice(0, 20).join('\n')}`); continue; }
  if (rs.total !== ri.total) mal(slug, `el inicio tiene ${ri.total} pruebas y la solución ${rs.total}`);
  console.log(`  solución: ${rs.pasan} de ${rs.total} pruebas`);
  rmSync(temp, { recursive: true, force: true });

  // Los .zip: una carpeta <slug>/ con todo adentro.
  const conSolucion = inicio.map((a) => solucion.find((s) => s.ruta === a.ruta) ?? a);
  mkdirSync(descargasDir, { recursive: true });
  writeFileSync(zipInicio, zip(inicio.map((a) => ({ ruta: `${slug}/${a.ruta}`, texto: a.texto }))));
  writeFileSync(zipSolucion, zip(conSolucion.map((a) => ({ ruta: `${slug}-solucion/${a.ruta}`, texto: a.texto }))));
  const kb = (f) => Math.max(1, Math.round(statSync(f).size / 1024));
  writeFileSync(marca, `${JSON.stringify({ huella: actual, pruebas: rs.total, fallanAlInicio: ri.fallan, kb: kb(zipInicio), kbSolucion: kb(zipSolucion) }, null, 2)}\n`);
  console.log(`  .zip: ${(statSync(zipInicio).size / 1024).toFixed(1)} KB y ${(statSync(zipSolucion).size / 1024).toFixed(1)} KB`);
}

console.log(problemas ? `\n${problemas} problema(s).` : slugs.length ? '\nTodo en orden.' : '\nNo hay descargables.');
process.exit(problemas ? 1 : 0);
