// Laboratorio: un editor con código de partida; el ejercicio se resuelve cuando el programa compila y
// escribe exactamente la salida pedida (la de la solución verificada en src/ejemplos).
import { barraEstado, correr, crearEditor, obtenerMotor } from './editor';

const normalizar = (t: string) => t.replace(/\r\n/g, '\n').split('\n').map((l) => l.replace(/\s+$/, '')).join('\n').replace(/\n+$/, '');

export function abrirLaboratorio(ej: HTMLElement, alResolver: () => void) {
  const datos = JSON.parse(ej.querySelector('[data-lab]')!.textContent!) as { inicio: string; salida: string; entrada: string };
  const caja = ej.querySelector<HTMLElement>('[data-lab-editor]')!;
  const boton = ej.querySelector<HTMLButtonElement>('[data-abrir-lab]')!;
  obtenerMotor();

  const marco = document.createElement('div');
  marco.className = 'ejemplo lab';
  const cajaEditor = document.createElement('div');
  cajaEditor.className = 'editor';
  const estado = barraEstado();
  const pie = document.createElement('div');
  pie.className = 'pie';
  pie.innerHTML = `<div class="salida-caja"><span class="salida-et">Salida</span><pre class="salida" data-salida>(todavía no lo ejecutas)</pre></div>`;
  const ejecutarBtn = document.createElement('button');
  ejecutarBtn.type = 'button';
  ejecutarBtn.className = 'ejecutar';
  ejecutarBtn.textContent = 'Ejecutar ▶';
  ejecutarBtn.title = 'Ctrl+Enter';
  pie.append(ejecutarBtn);
  marco.append(cajaEditor, estado, pie);
  caja.append(marco);
  const pre = pie.querySelector<HTMLElement>('[data-salida]')!;

  const ejecutar = async () => {
    ejecutarBtn.disabled = true;
    const r = await correr(editor.codigo(), datos.entrada, pre, estado);
    ejecutarBtn.disabled = false;
    if (!r || !r.compilo) return;
    if (!r.excepcion && normalizar(r.salida) === normalizar(datos.salida)) alResolver();
    else if (!ej.classList.contains('resuelto')) {
      const v = ej.querySelector<HTMLElement>('[data-veredicto]')!;
      ej.querySelector<HTMLElement>('[data-resultado]')!.hidden = false;
      v.className = 'ej-veredicto mal';
      v.textContent = r.excepcion ? 'Terminó con una excepción: revisa la salida.' : 'Compila, pero la salida todavía no es la pedida.';
    }
  };
  ej.querySelector<HTMLElement>('[data-lab-vista]')?.remove();
  const editor = crearEditor(cajaEditor, datos.inicio, () => void ejecutar(), true);
  ejecutarBtn.addEventListener('click', () => void ejecutar());
  boton.hidden = true;
  editor.vista.focus();
}
