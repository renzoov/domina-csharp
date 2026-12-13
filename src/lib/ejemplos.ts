// Los ejemplos de las lecciones: src/ejemplos/<carpeta>/<nombre>.cs, con su salida verificada al lado
// (.salida) y, si lee de la consola, su entrada (.entrada). Los verifica herramientas/ejemplos.mjs.

const archivos = import.meta.glob<string>('/src/ejemplos/**/*.{cs,salida,entrada,inicio}', { query: '?raw', import: 'default', eager: true });

const leer = (ruta: string) => archivos[ruta]?.replace(/\r\n/g, '\n');

export interface Ejemplo { id: string; codigo: string; salida: string; entrada?: string; compila: boolean; inicio?: string }

/** Un ejemplo por su id (ruta sin extensión dentro de src/ejemplos). Falla al compilar si no existe. */
export function ejemplo(id: string): Ejemplo {
  const base = `/src/ejemplos/${id}`;
  const codigo = leer(`${base}.cs`);
  if (codigo === undefined) throw new Error(`No existe el ejemplo src/ejemplos/${id}.cs`);
  const salida = leer(`${base}.salida`);
  if (salida === undefined) throw new Error(`El ejemplo ${id} no tiene .salida: ejecuta «npm run ejemplos»`);
  const limpia = salida.replace(/\s+$/, '');
  return {
    id,
    codigo: codigo.replace(/\s+$/, ''),
    salida: limpia,
    entrada: leer(`${base}.entrada`),
    // Las salidas de los ejemplos que no compilan son los errores: «(línea,col): error CS####: …»
    compila: !/^\(\d+,\d+\): error CS\d+/.test(limpia),
    inicio: leer(`${base}.inicio`)?.replace(/\s+$/, ''),
  };
}
