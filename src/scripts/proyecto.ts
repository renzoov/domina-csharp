// Comportamiento del espacio de trabajo de un proyecto (src/components/proyectos/EspacioProyecto.astro).
//
// - El código de cada archivo y el paso al que llegó el alumno se guardan en localStorage.
// - «Comprobar» compila sus archivos con las pruebas ocultas de los pasos 1..actual y las corre en el
//   motor. Si pasan todas, se desbloquea el paso siguiente; al pasar el último, el proyecto queda
//   marcado como terminado en el progreso (proyecto:<slug>).
// - «Ejecutar» corre su Program.cs con lo que haya escrito en la caja de la consola.
import { barraEstado, crearEditorArchivos, obtenerMotor, pintarResultado, type EditorArchivos } from './editor';
import { TiempoAgotado, type ResultadoPruebas } from './csharp';
import { marcarEjercicio } from './progreso';

interface Datos {
  slug: string;
  archivos: { nombre: string; codigo: string; soloLectura: boolean }[];
  pruebas: string[];
  pasos: string[];
  entrada: string;
}
interface Guardado { paso: number; archivos: Record<string, string>; entrada?: string }

const escapar = (s: string) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;');

export function montarProyecto(raiz: HTMLElement) {
  const datos = JSON.parse(raiz.querySelector('[data-datos]')!.textContent!) as Datos;
  const clave = `domina-csharp:proyecto:${datos.slug}`;
  const total = datos.pasos.length;
  const q = <T extends HTMLElement = HTMLElement>(s: string) => raiz.querySelector<T>(s)!;
  const qq = <T extends HTMLElement = HTMLElement>(s: string) => [...raiz.querySelectorAll<T>(s)];

  // ---------- Estado guardado ----------
  const leer = (): Guardado => {
    try {
      const g = JSON.parse(localStorage.getItem(clave) ?? '') as Guardado;
      if (typeof g.paso === 'number' && g.archivos) return g;
    } catch { /* nada guardado todavía */ }
    return { paso: 0, archivos: {} };
  };
  const estado = leer();
  estado.paso = Math.min(Math.max(estado.paso, 0), total);
  const guardar = () => {
    try { localStorage.setItem(clave, JSON.stringify(estado)); } catch { /* sin espacio o modo privado */ }
  };

  // ---------- Editor ----------
  obtenerMotor();
  const caja = q('[data-editor]');
  const editor: EditorArchivos = crearEditorArchivos(
    caja,
    // Los archivos de apoyo (solo lectura) siempre vienen del sitio: si se actualizan, el alumno ve la versión nueva.
    datos.archivos.map((a) => ({ ...a, codigo: a.soloLectura ? a.codigo : estado.archivos[a.nombre] ?? a.codigo })),
    () => void ejecutar(),
  );
  caja.after(barraEstado());
  let reloj = 0;
  editor.alCambiar(() => {
    clearTimeout(reloj);
    reloj = window.setTimeout(() => {
      for (const a of editor.archivos()) estado.archivos[a.nombre] = a.codigo;
      guardar();
    }, 400);
  });

  const tabs = qq<HTMLButtonElement>('[data-tab]');
  tabs.forEach((t) => t.addEventListener('click', () => {
    editor.abrir(t.dataset.tab!);
    tabs.forEach((x) => x.setAttribute('aria-selected', String(x === t)));
    editor.vista.focus();
  }));

  // ---------- Consola ----------
  const entrada = q<HTMLTextAreaElement>('[data-entrada]');
  entrada.value = estado.entrada ?? datos.entrada;
  entrada.addEventListener('input', () => { estado.entrada = entrada.value; guardar(); });
  const salida = q('[data-salida]');
  const botonEjecutar = q<HTMLButtonElement>('[data-ejecutar]');
  async function ejecutar() {
    botonEjecutar.disabled = true;
    salida.textContent = 'Compilando y ejecutando…';
    try {
      pintarResultado(salida, await obtenerMotor().ejecutarArchivos(editor.archivos(), entrada.value));
    } catch (e) {
      salida.innerHTML = e instanceof TiempoAgotado
        ? `<span class="excepcion">Se detuvo: tardó más de ${e.ms / 1000} s. ¿Un bucle que nunca termina, o le falta una línea a la caja de la consola?</span>`
        : `<span class="excepcion">El motor falló: ${escapar(String(e))}</span>`;
    }
    botonEjecutar.disabled = false;
  }
  botonEjecutar.addEventListener('click', () => void ejecutar());

  // ---------- Pasos y guía ----------
  let viendo = Math.min(estado.paso, total - 1);
  const botonesPaso = qq<HTMLButtonElement>('[data-ir]');
  const consignas = qq('[data-consigna]');
  const num = q('[data-num]');
  const comprobar = q<HTMLButtonElement>('[data-comprobar]');
  const lista = q('[data-pruebas]');
  const resumen = q('[data-resumen]');
  const medidor = raiz.querySelector<HTMLElement>('[data-medidor]');
  const chips = raiz.querySelector<HTMLElement>('.chips');
  const final = q('[data-final]');
  // Diseño «misión»: otras palabras y una barra de experiencia del proyecto entero.
  const mision = raiz.classList.contains('mision');
  const xp = raiz.querySelector<HTMLElement>('[data-xp]');
  const xpTexto = raiz.querySelector<HTMLElement>('[data-xp-texto]');
  let parcial = 0; // misiones cumplidas más la fracción de objetivos de la actual
  const pintarXp = (avance: number) => {
    parcial = Math.max(estado.paso, avance);
    if (xp) xp.style.width = `${(parcial / total) * 100}%`;
    if (xpTexto) xpTexto.textContent = `Proyecto: ${estado.paso} de ${total} misiones cumplidas`;
  };
  // Diseño «escena»: las piezas del dibujo marcadas con data-paso="N" se encienden al superar el paso N.
  const piezas = [...raiz.querySelectorAll<SVGElement | HTMLElement>('[data-escena] [data-paso]')];
  const marcarEscena = (fallo: boolean) => piezas.forEach((e) => {
    const i = Number(e.dataset.paso) - 1;
    e.classList.toggle('hecho', i < estado.paso);
    e.classList.toggle('actual', i === estado.paso);
    e.classList.toggle('mal', fallo && i === estado.paso);
  });

  function pintarPasos() {
    botonesPaso.forEach((b) => {
      const i = Number(b.dataset.ir);
      b.disabled = i > estado.paso;
      b.classList.toggle('hecho', i < estado.paso);
      b.classList.toggle('actual', i === estado.paso);
      if (i === viendo) b.setAttribute('aria-current', 'step'); else b.removeAttribute('aria-current');
      const marca = b.querySelector('i');
      if (marca) marca.textContent = i < estado.paso ? '✓' : String(i + 1);
    });
    consignas.forEach((c) => { c.hidden = Number(c.dataset.consigna) !== viendo; });
    num.textContent = String(viendo + 1);
    comprobar.textContent = estado.paso >= total ? 'Comprobar todo otra vez' : `Comprobar ${mision ? 'misión' : 'paso'} ${estado.paso + 1}`;
    pintarXp(parcial);
    chips?.style.setProperty('--avance', `${(Math.min(estado.paso, total - 1) / Math.max(total - 1, 1)) * 100}%`);
    final.hidden = estado.paso < total;
    marcarEscena(false);
  }
  botonesPaso.forEach((b) => b.addEventListener('click', () => { viendo = Number(b.dataset.ir); pintarPasos(); }));

  // Pistas: de a una por paso
  consignas.forEach((c) => {
    const items = [...c.querySelectorAll<HTMLElement>('.pistas li')];
    const boton = c.querySelector<HTMLButtonElement>('[data-pista]')!;
    if (!items.length) { boton.hidden = true; return; }
    let vistas = 0;
    boton.addEventListener('click', () => {
      items[vistas++].hidden = false;
      if (vistas >= items.length) boton.hidden = true;
      else boton.querySelector('span')!.textContent = `(${vistas + 1} de ${items.length})`;
    });
  });

  // ---------- Comprobar ----------
  const pasoDe = (nombre: string) => Number(nombre.replace('Paso', '')) - 1;
  function pintarPruebas(r: ResultadoPruebas, paso: number) {
    lista.innerHTML = '';
    const li = (clase: string, html: string) => {
      const e = document.createElement('li');
      e.className = clase;
      e.innerHTML = html;
      lista.append(e);
    };
    if (!r.compilo) {
      const propios = r.diagnosticos.filter((d) => !d.archivo?.startsWith('(pruebas)'));
      if (propios.length)
        for (const d of propios.slice(0, 6))
          li('mal', `<i>✗</i><span>No compila: ${escapar(d.archivo ?? '')} línea ${d.linea}<small>${escapar(d.id)}: ${escapar(d.mensaje)}</small></span>`);
      else
        // Su código compila, pero las pruebas no: cambió el nombre o la firma de algo que las pruebas usan.
        li('mal', `<i>✗</i><span>Las pruebas no pueden usar tu código<small>${escapar(r.diagnosticos[0]?.mensaje ?? '')}\n¿Cambiaste el nombre o los parámetros de algo que venía en el código de inicio?</small></span>`);
      resumen.textContent = 'No compila';
      resumen.classList.remove('ok');
      if (medidor) medidor.style.width = '0';
      return;
    }
    // Primero lo que se rompió de pasos anteriores, después las del paso actual.
    const anteriores = r.pruebas.filter((p) => pasoDe(p.paso) < paso && !p.ok);
    const delPaso = r.pruebas.filter((p) => pasoDe(p.paso) === paso);
    for (const p of anteriores)
      li('mal aviso', `<i>✗</i><span><span class="de-antes">Paso ${pasoDe(p.paso) + 1}</span>${escapar(p.nombre)}<small>${escapar(p.mensaje ?? '')}</small></span>`);
    for (const p of delPaso)
      li(p.ok ? 'ok' : 'mal', `<i>${p.ok ? '✓' : '✗'}</i><span>${escapar(p.nombre)}${p.ok ? '' : `<small>${escapar(p.mensaje ?? '')}</small>`}</span>`);
    if (r.excepcion) li('mal', `<i>✗</i><span>Las pruebas no terminaron<small>${escapar(r.excepcion.split('\n')[0])}</small></span>`);
    const bien = delPaso.filter((p) => p.ok).length;
    resumen.textContent = `${bien} de ${delPaso.length} pruebas pasan`;
    resumen.classList.toggle('ok', bien === delPaso.length && !anteriores.length);
    if (medidor) medidor.style.width = `${delPaso.length ? (bien / delPaso.length) * 100 : 0}%`;
    if (!anteriores.length) pintarXp(paso + (delPaso.length ? bien / delPaso.length : 0));
  }

  function pruebasVacias() {
    lista.innerHTML = `<li class="vacio"><i></i><span>Escribe el código del paso y pulsa «${comprobar.textContent}».</span></li>`;
    resumen.textContent = '';
    if (medidor) medidor.style.width = '0';
  }

  comprobar.addEventListener('click', async () => {
    const paso = Math.min(estado.paso, total - 1);
    comprobar.disabled = true;
    const texto = comprobar.textContent;
    comprobar.textContent = 'Comprobando…';
    resumen.textContent = '';
    try {
      const archivos = [
        ...editor.archivos(),
        ...datos.pruebas.slice(0, paso + 1).map((codigo, i) => ({ nombre: `(pruebas)/Paso${i + 1}.cs`, codigo })),
      ];
      const r = await obtenerMotor().probar(archivos);
      pintarPruebas(r, paso);
      const todo = r.compilo && !r.excepcion && r.pruebas.length > 0 && r.pruebas.every((p) => p.ok);
      if (todo && estado.paso < total) {
        estado.paso++;
        guardar();
        if (estado.paso >= total) marcarEjercicio(`proyecto:${datos.slug}`);
        else viendo = estado.paso;
        resumen.textContent = estado.paso >= total ? '¡Proyecto terminado!'
          : mision ? `¡Misión ${paso + 1} cumplida! Sigue con la ${paso + 2}.` : `¡Paso ${paso + 1} superado! Sigue con el ${paso + 2}.`;
        if (mision) raiz.querySelector('.guia')?.classList.add('festejo');
        resumen.classList.add('ok');
        raiz.querySelector(estado.paso >= total ? '[data-final]' : `[data-ir="${paso}"]`)?.classList.add('festejo');
        setTimeout(() => raiz.querySelectorAll('.festejo').forEach((e) => e.classList.remove('festejo')), 1200);
      }
    } catch (e) {
      lista.innerHTML = `<li class="mal"><i>✗</i><span>${e instanceof TiempoAgotado
        ? 'Las pruebas tardaron demasiado y se detuvieron.<small>¿Un bucle que nunca termina? Revisa que tu programa termine cuando ya no hay más que leer.</small>'
        : `El motor falló<small>${escapar(String(e))}</small>`}</span></li>`;
    }
    comprobar.disabled = false;
    pintarPasos();
    marcarEscena(!resumen.classList.contains('ok'));
    if (comprobar.textContent === 'Comprobando…') comprobar.textContent = texto;
  });

  // ---------- Empezar de nuevo ----------
  q('[data-reiniciar]').addEventListener('click', () => {
    if (!confirm('¿Volver al código de inicio? Se borra lo que escribiste en todos los archivos (los pasos superados se mantienen).')) return;
    for (const a of datos.archivos) editor.poner(a.nombre, a.codigo);
    estado.archivos = {};
    guardar();
  });

  pintarPasos();
  pruebasVacias();
}
