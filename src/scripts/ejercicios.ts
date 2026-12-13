// Corrige los ejercicios en el navegador y guarda los resueltos en el progreso.
import { marcarEjercicio, resueltos } from './progreso';

export const ejercicioResuelto = (id: string) => resueltos().has(id);

export function iniciarEjercicios() {
  document.querySelectorAll<HTMLElement>('[data-ejercicio]:not([data-listo])').forEach((ej) => {
    ej.dataset.listo = '';
    const id = ej.dataset.ejercicio!;
    if (ejercicioResuelto(id)) ej.classList.add('resuelto');
    pistas(ej);
    if (ej.dataset.tipo === 'opciones') opciones(ej, id);
    else if (ej.dataset.tipo === 'ordena') ordena(ej, id);
    else if (ej.dataset.tipo === 'escribe') escribe(ej, id);
    else if (ej.dataset.tipo === 'predice') predice(ej, id);
    else if (ej.dataset.tipo === 'laboratorio') laboratorio(ej, id);
  });
}

function resolver(ej: HTMLElement, id: string) {
  ej.classList.add('resuelto');
  marcarEjercicio(id);
}

function mostrar(ej: HTMLElement, bien: boolean, texto: string, conExplicacion = bien) {
  const r = ej.querySelector<HTMLElement>('[data-resultado]')!;
  const v = ej.querySelector<HTMLElement>('[data-veredicto]')!;
  r.hidden = false;
  v.textContent = texto;
  v.className = `ej-veredicto ${bien ? 'bien' : 'mal'}`;
  const ex = ej.querySelector<HTMLElement>('[data-explicacion]');
  if (ex) ex.hidden = !conExplicacion;
}

/** Pistas: se piden de a una */
function pistas(ej: HTMLElement) {
  const boton = ej.querySelector<HTMLButtonElement>('[data-pedir-pista]');
  if (!boton) return;
  const lista = [...ej.querySelectorAll<HTMLElement>('[data-pista]')];
  boton.addEventListener('click', () => {
    const sig = lista.find((p) => p.hidden);
    if (sig) sig.hidden = false;
    if (!lista.some((p) => p.hidden)) boton.hidden = true;
    else boton.textContent = 'Otra pista';
  });
}

function opciones(ej: HTMLElement, id: string) {
  const correcta = Number(ej.dataset.correcta);
  const botones = [...ej.querySelectorAll<HTMLButtonElement>('[data-opcion]')];
  botones.forEach((b) => b.addEventListener('click', () => {
    const bien = Number(b.dataset.opcion) === correcta;
    b.classList.add(bien ? 'acierto' : 'fallo');
    if (bien) {
      botones.forEach((x) => { x.disabled = true; });
      resolver(ej, id);
      mostrar(ej, true, '¡Correcto!');
    } else {
      b.disabled = true;
      mostrar(ej, false, 'No es esa. Prueba con otra; si dudas, pide una pista.');
    }
  }));
}

/** Ordena: arrastrar (mouse o dedo) o mover con los botones ↑ ↓ (teclado) */
function ordena(ej: HTMLElement, id: string) {
  const lista = ej.querySelector<HTMLOListElement>('[data-lista]')!;
  const items = () => [...lista.querySelectorAll<HTMLLIElement>('li')];
  lista.addEventListener('click', (e) => {
    const b = (e.target as HTMLElement).closest<HTMLButtonElement>('[data-mover]');
    if (!b) return;
    const li = b.closest('li')!;
    if (b.dataset.mover === 'arriba' && li.previousElementSibling) li.previousElementSibling.before(li);
    else if (b.dataset.mover === 'abajo' && li.nextElementSibling) li.nextElementSibling.after(li);
    b.focus();
  });
  // Arrastre con pointer events (sirve igual para mouse y para el dedo)
  let arrastrado: HTMLLIElement | null = null;
  lista.addEventListener('pointerdown', (e) => {
    const asa = (e.target as HTMLElement).closest('[data-asa]');
    if (!asa || ej.classList.contains('resuelto')) return;
    arrastrado = asa.closest('li');
    arrastrado?.classList.add('arrastrando');
    lista.setPointerCapture(e.pointerId);
    e.preventDefault();
  });
  lista.addEventListener('pointermove', (e) => {
    if (!arrastrado) return;
    const debajo = items().find((li) => li !== arrastrado && e.clientY < li.getBoundingClientRect().top + li.offsetHeight / 2);
    if (debajo) debajo.before(arrastrado); else lista.append(arrastrado);
  });
  const soltar = () => { arrastrado?.classList.remove('arrastrando'); arrastrado = null; };
  lista.addEventListener('pointerup', soltar);
  lista.addEventListener('pointercancel', soltar);

  ej.querySelector('[data-comprobar]')!.addEventListener('click', () => {
    const orden = items().map((li) => Number(li.dataset.pos));
    const bien = orden.every((p, i) => p === i);
    items().forEach((li, i) => li.classList.toggle('mal-puesto', Number(li.dataset.pos) !== i));
    if (bien) {
      resolver(ej, id);
      lista.querySelectorAll<HTMLButtonElement>('button').forEach((b) => { b.disabled = true; });
      mostrar(ej, true, '¡Correcto! Ese es el orden.');
    } else {
      const ok = orden.filter((p, i) => p === i).length;
      mostrar(ej, false, `Todavía no: ${ok} de ${orden.length} están en su lugar (los marcados en rojo no).`);
    }
  });
}

/** Escribe: se compara con las respuestas válidas, sin espacios de más (y sin mayúsculas, salvo con data-exacto) */
function escribe(ej: HTMLElement, id: string) {
  const validas = JSON.parse(ej.dataset.respuestas!) as string[];
  const exacto = ej.dataset.exacto !== undefined;
  const limpiar = (t: string) => { const x = t.trim().replace(/\s+/g, ' '); return exacto ? x : x.toLowerCase(); };
  const campo = ej.querySelector<HTMLInputElement>('[data-campo]')!;
  if (ej.classList.contains('resuelto')) { campo.value = validas[0]; campo.disabled = true; }
  ej.querySelector('[data-form]')!.addEventListener('submit', (e) => {
    e.preventDefault();
    if (ej.classList.contains('resuelto')) return;
    const r = limpiar(campo.value);
    if (!r) { mostrar(ej, false, 'Escribe algo antes de comprobar.', false); return; }
    if (validas.some((v) => limpiar(v) === r)) {
      campo.disabled = true; resolver(ej, id); mostrar(ej, true, '¡Correcto!');
    } else mostrar(ej, false, 'Todavía no. Revisa lo que escribiste; si dudas, pide una pista.', false);
  });
}

/** Predice la salida: se compara línea por línea, sin espacios al final de cada una */
function predice(ej: HTMLElement, id: string) {
  const esperada = ej.dataset.salida!;
  const lineas = (t: string) => t.replace(/\r\n/g, '\n').split('\n').map((l) => l.replace(/\s+$/, '')).join('\n').replace(/\n+$/, '');
  const campo = ej.querySelector<HTMLTextAreaElement>('[data-campo]')!;
  const dif = ej.querySelector<HTMLElement>('[data-diferencia]')!;
  if (ej.classList.contains('resuelto')) { campo.value = esperada; campo.disabled = true; }
  ej.querySelector('[data-form]')!.addEventListener('submit', (e) => {
    e.preventDefault();
    if (ej.classList.contains('resuelto')) return;
    const r = lineas(campo.value);
    if (!r) { mostrar(ej, false, 'Escribe lo que crees que aparece en la consola.', false); return; }
    if (r === lineas(esperada)) {
      campo.disabled = true; dif.hidden = true; resolver(ej, id); mostrar(ej, true, '¡Exacto! Eso escribe.');
      return;
    }
    const mias = r.split('\n');
    const buenas = lineas(esperada).split('\n');
    const k = buenas.findIndex((l, i) => l !== mias[i]);
    dif.hidden = false;
    dif.innerHTML = k < 0
      ? `Escribiste ${mias.length} líneas; la salida tiene ${buenas.length}.`
      : `La línea ${k + 1} no coincide: escribiste <span class="falta">${(mias[k] ?? '(nada)').replace(/</g, '&lt;')}</span>`;
    mostrar(ej, false, `Todavía no: ${k < 0 ? 'sobran líneas' : `acertaste ${k} de ${buenas.length} líneas`}.`, false);
  });
}

/** Laboratorio: escribir código en el editor; se resuelve cuando su salida es la pedida */
function laboratorio(ej: HTMLElement, id: string) {
  const boton = ej.querySelector<HTMLButtonElement>('[data-abrir-lab]')!;
  boton.addEventListener('click', async () => {
    boton.disabled = true;
    boton.textContent = 'Abriendo el editor…';
    const { abrirLaboratorio } = await import('./laboratorio');
    abrirLaboratorio(ej, () => { resolver(ej, id); mostrar(ej, true, '¡Lo lograste! Tu programa escribe exactamente lo pedido.'); });
  });
}
