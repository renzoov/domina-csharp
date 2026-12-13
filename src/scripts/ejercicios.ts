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
    else if (ej.dataset.tipo === 'clr') seElClr(ej, id);
    else if (ej.dataset.tipo === 'autoevaluacion') autoevaluacion(ej, id);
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

/** Sé el CLR: un paso por línea; al acertar, los paneles muestran cómo queda la memoria */
function seElClr(ej: HTMLElement, id: string) {
  interface Paso { linea: number; pregunta?: string; opciones: string[]; correcta: number; explicacion: string; estado: Record<string, string[]> }
  const { inicio, pasos } = JSON.parse(ej.querySelector('[data-pasos]')!.textContent!) as { inicio: Record<string, string[]>; pasos: Paso[] };
  const lineas = [...ej.querySelectorAll<HTMLElement>('[data-codigo] .line')];
  const paneles = new Map([...ej.querySelectorAll<HTMLOListElement>('[data-panel]')].map((p) => [p.dataset.panel!, p]));
  const avance = ej.querySelector<HTMLElement>('[data-avance]')!;
  const pregunta = ej.querySelector<HTMLElement>('[data-pregunta-paso]')!;
  const opciones = ej.querySelector<HTMLElement>('[data-opciones-paso]')!;
  const feedback = ej.querySelector<HTMLElement>('[data-feedback]')!;
  const siguiente = ej.querySelector<HTMLButtonElement>('[data-siguiente-paso]')!;
  const reiniciar = ej.querySelector<HTMLButtonElement>('[data-reiniciar]')!;
  let k = 0;
  let estado: Record<string, string[]> = {};

  // Los paneles no nombrados en un paso quedan como estaban
  const pintarPaneles = (nuevo: Record<string, string[]>, anterior: Record<string, string[]>) => {
    for (const [nombre, ol] of paneles) {
      const antes = new Set((anterior[nombre] ?? []).map((t) => t.replace(/^[~+]/, '')));
      ol.innerHTML = '';
      for (const t of nuevo[nombre] ?? []) {
        const li = document.createElement('li');
        const texto = t.replace(/^[~+]/, '');
        li.innerHTML = texto;
        if (t.startsWith('~')) li.classList.add('muerto');
        else if (t.startsWith('+') || !antes.has(texto)) li.classList.add('nuevo');
        ol.append(li);
      }
    }
  };
  const marcarLinea = (n: number | null, hasta: number) => lineas.forEach((l, i) => {
    l.classList.toggle('actual', i + 1 === n);
    l.classList.toggle('pasada', n !== null && i + 1 !== n && pasos.slice(0, hasta).some((p) => p.linea === i + 1));
  });

  function mostrarPaso() {
    const p = pasos[k];
    avance.textContent = `Paso ${k + 1} de ${pasos.length} · línea ${p.linea}`;
    pregunta.innerHTML = p.pregunta ?? '¿Qué hace el CLR en esta línea?';
    feedback.innerHTML = '';
    siguiente.hidden = true;
    marcarLinea(p.linea, k);
    opciones.innerHTML = '';
    p.opciones.forEach((o, i) => {
      const b = document.createElement('button');
      b.type = 'button';
      b.className = 'ej-opcion';
      b.innerHTML = o;
      b.addEventListener('click', () => elegir(i, b));
      opciones.append(b);
    });
  }

  function elegir(i: number, b: HTMLButtonElement) {
    const p = pasos[k];
    if (i !== p.correcta) {
      b.classList.add('fallo');
      b.disabled = true;
      feedback.innerHTML = '<span class="no">El CLR no hace eso aquí.</span> Prueba con otra opción.';
      return;
    }
    b.classList.add('acierto');
    opciones.querySelectorAll('button').forEach((x) => { x.disabled = true; });
    const nuevo = { ...estado, ...p.estado };
    pintarPaneles(nuevo, estado);
    estado = nuevo;
    feedback.innerHTML = `<span class="ok">¡Eso!</span> ${p.explicacion}`;
    if (k < pasos.length - 1) { siguiente.hidden = false; siguiente.focus(); }
    else {
      marcarLinea(null, k);
      avance.textContent = `${pasos.length} de ${pasos.length} pasos`;
      reiniciar.hidden = false;
      if (!ej.classList.contains('resuelto')) resolver(ej, id);
      mostrar(ej, true, '¡Fuiste el CLR de principio a fin!');
    }
  }

  function empezar() {
    k = 0;
    estado = { ...inicio };
    pintarPaneles(estado, estado);
    reiniciar.hidden = true;
    mostrarPaso();
  }

  siguiente.addEventListener('click', () => { k++; mostrarPaso(); });
  reiniciar.addEventListener('click', empezar);
  empezar();
  // Ya resuelto antes: se puede repetir, pero se ofrece desde el principio
  if (ej.classList.contains('resuelto')) reiniciar.hidden = false;
}

/** Autoevaluación: una oportunidad por pregunta; al final, el puntaje y qué repasar */
function autoevaluacion(ej: HTMLElement, id: string) {
  const preguntas = [...ej.querySelectorAll<HTMLElement>('[data-pregunta]')];
  const puntos = [...ej.querySelectorAll<HTMLElement>('[data-punto]')];
  const siguiente = ej.querySelector<HTMLButtonElement>('[data-siguiente-pregunta]')!;
  const final = ej.querySelector<HTMLElement>('[data-final]')!;
  let k = 0;
  let aciertos: boolean[] = [];

  function ver(i: number) {
    preguntas.forEach((p, j) => { p.hidden = j !== i; });
    puntos.forEach((p, j) => p.classList.toggle('actual', j === i));
    siguiente.hidden = true;
  }

  preguntas.forEach((p, i) => {
    const correcta = Number(p.dataset.correcta);
    const botones = [...p.querySelectorAll<HTMLButtonElement>('[data-opcion]')];
    botones.forEach((b) => b.addEventListener('click', () => {
      const bien = Number(b.dataset.opcion) === correcta;
      aciertos[i] = bien;
      botones.forEach((x) => { x.disabled = true; });
      b.classList.add(bien ? 'acierto' : 'fallo');
      if (!bien) botones[correcta].classList.add('acierto');
      const r = p.querySelector<HTMLElement>('[data-respuesta]')!;
      const v = r.querySelector<HTMLElement>('[data-veredicto]')!;
      v.textContent = bien ? '¡Correcto!' : 'No era esa: la correcta está marcada en verde.';
      v.className = `ej-veredicto ${bien ? 'bien' : 'mal'}`;
      r.hidden = false;
      const rep = r.querySelector<HTMLElement>('[data-repasar]');
      if (rep) rep.hidden = bien;
      puntos[i].classList.add(bien ? 'bien' : 'mal');
      if (i < preguntas.length - 1) { siguiente.hidden = false; siguiente.focus(); }
      else terminar();
    }));
  });

  function terminar() {
    const n = aciertos.filter(Boolean).length;
    const total = preguntas.length;
    const t = final.querySelector<HTMLElement>('[data-total]')!;
    t.textContent = n === total ? `¡${n} de ${total}! Estás listo para el reto.`
      : `Acertaste ${n} de ${total}.${n >= total / 2 ? ' Vas bien.' : ''}`;
    t.className = `ej-veredicto ${n === total ? 'bien' : n >= total / 2 ? '' : 'mal'}`;
    let hay = false;
    final.querySelectorAll<HTMLElement>('[data-repaso]').forEach((li) => {
      li.hidden = aciertos[Number(li.dataset.repaso)];
      if (!li.hidden) hay = true;
    });
    final.querySelector<HTMLElement>('[data-a-repasar]')!.hidden = !hay;
    final.hidden = false;
    puntos.forEach((p) => p.classList.remove('actual'));
    if (!ej.classList.contains('resuelto')) resolver(ej, id);
  }

  siguiente.addEventListener('click', () => { k++; ver(k); });
  ej.querySelector('[data-repetir]')!.addEventListener('click', () => {
    k = 0;
    aciertos = [];
    final.hidden = true;
    puntos.forEach((p) => p.classList.remove('bien', 'mal'));
    preguntas.forEach((p) => {
      p.querySelectorAll<HTMLButtonElement>('[data-opcion]').forEach((b) => { b.disabled = false; b.classList.remove('acierto', 'fallo'); });
      p.querySelector<HTMLElement>('[data-respuesta]')!.hidden = true;
    });
    ver(0);
    preguntas[0].querySelector<HTMLButtonElement>('[data-opcion]')?.focus();
  });
  ver(0);
}
