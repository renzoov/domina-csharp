// Página de un proyecto descargable (src/components/proyectos/Descargable.astro): el alumno marca a
// mano las tareas que ya pasan con `dotnet test`. Todo lo que muestra el avance se engancha a
// data-de-tarea="i" (recibe .ok cuando la tarea i está marcada); las piezas del dibujo, a data-paso="N".
import { marcarEjercicio, resueltos } from './progreso';

export function montarDescarga(raiz: HTMLElement) {
  const slug = raiz.dataset.slug!;
  const total = Number(raiz.dataset.total);
  const clave = `domina-csharp:descarga:${slug}`;
  const id = `proyecto:${slug}`;

  let hechas = new Set<number>();
  try { hechas = new Set((JSON.parse(localStorage.getItem(clave) ?? '[]') as number[]).filter((i) => i < total)); } catch { /* sin almacenamiento */ }
  const guardar = () => { try { localStorage.setItem(clave, JSON.stringify([...hechas])); } catch { /* sin almacenamiento */ } };

  const checks = [...raiz.querySelectorAll<HTMLInputElement>('[data-marcar]')];
  const terminado = raiz.querySelector<HTMLElement>('[data-terminado]')!;
  const boton = raiz.querySelector<HTMLButtonElement>('[data-termine]')!;

  function pintar() {
    checks.forEach((c) => { c.checked = hechas.has(Number(c.dataset.marcar)); });
    raiz.querySelectorAll<HTMLElement>('[data-de-tarea]').forEach((e) => e.classList.toggle('ok', hechas.has(Number(e.dataset.deTarea))));
    raiz.querySelectorAll('[data-hechas]').forEach((e) => { e.textContent = String(hechas.size); });
    raiz.querySelector<HTMLElement>('[data-barra]')?.style.setProperty('width', `${(hechas.size / total) * 100}%`);

    // La terminal: las pruebas de las tareas marcadas pasan a «Correcto».
    const lineas = raiz.querySelectorAll('.linea');
    const correctas = raiz.querySelectorAll('.linea.ok').length;
    raiz.querySelectorAll('[data-correctas]').forEach((e) => { e.textContent = String(correctas); });
    raiz.querySelectorAll('[data-con-error]').forEach((e) => { e.textContent = String(lineas.length - correctas); });

    // El dibujo: hecho, la tarea siguiente encendida.
    const siguiente = [...Array(total).keys()].find((i) => !hechas.has(i)) ?? -1;
    raiz.querySelectorAll<HTMLElement | SVGElement>('[data-escena] [data-paso]').forEach((e) => {
      const i = Number(e.dataset.paso) - 1;
      e.classList.toggle('hecho', hechas.has(i));
      e.classList.toggle('actual', i === siguiente);
    });

    const listo = resueltos().has(id);
    terminado.hidden = !listo;
    boton.hidden = listo;
  }

  checks.forEach((c) => c.addEventListener('change', () => {
    const i = Number(c.dataset.marcar);
    if (c.checked) hechas.add(i); else hechas.delete(i);
    guardar();
    pintar();
  }));

  boton.addEventListener('click', () => {
    if (hechas.size < total && !confirm(`Marcaste ${hechas.size} de ${total} tareas. ¿Lo das por terminado igual?`)) return;
    for (let i = 0; i < total; i++) hechas.add(i);
    guardar();
    marcarEjercicio(id);
    pintar();
  });

  pintar();
}
