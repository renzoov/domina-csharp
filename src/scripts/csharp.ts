// Cliente del worker de C#: lo crea, le manda código y aplica el tiempo máximo.
import type { ArchivoFuente, MensajeAlWorker, MensajeDelWorker, Resultado, ResultadoCompletar, ResultadoPruebas, ResultadoRayos } from './csharp-worker';
import { detenerPrecarga } from './precarga';

export type { Resultado, Diagnostico, ResultadoRayos, NodoSintaxis, ResultadoCompletar, Sugerencia, ArchivoFuente, ResultadoPruebas, ResultadoPrueba } from './csharp-worker';

// Omit que respeta cada variante de la unión.
type SinId<T> = T extends unknown ? Omit<T, 'id'> : never;

export interface Eventos {
  onProgreso?(cargados: number, total: number): void;
  onListo?(msArranque: number, bytes: number, bytesSinComprimir: number): void;
}

export class MotorCSharp {
  private worker!: Worker;
  private siguienteId = 1;
  private pendientes = new Map<number, (r: any) => void>();
  private rechazos = new Map<number, (e: Error) => void>();
  private listo!: Promise<number>;

  constructor(private eventos: Eventos = {}, private msMaximo = 8000) {
    detenerPrecarga(); // desde aquí descarga el runtime
    this.crear();
  }

  private crear() {
    this.worker = new Worker(new URL('./csharp-worker.ts', import.meta.url), { type: 'module' });
    this.listo = new Promise((resolver, rechazar) => {
      this.worker.addEventListener('message', (ev: MessageEvent<MensajeDelWorker>) => {
        const m = ev.data;
        if (m.tipo === 'progreso') this.eventos.onProgreso?.(m.cargados, m.total);
        else if (m.tipo === 'listo') {
          this.eventos.onListo?.(m.msArranque, m.bytes, m.bytesSinComprimir);
          resolver(m.msArranque);
        } else if (m.tipo === 'resultado') {
          this.pendientes.get(m.id)?.(m.resultado);
          this.limpiar(m.id);
        } else if (m.tipo === 'error') {
          const e = new Error(m.mensaje);
          rechazar(e);
          for (const r of this.rechazos.values()) r(e);
          this.pendientes.clear();
          this.rechazos.clear();
        }
      });
    });
  }

  private limpiar(id: number) {
    this.pendientes.delete(id);
    this.rechazos.delete(id);
  }

  /** Espera a que el runtime esté cargado. */
  esperarListo() {
    return this.listo;
  }

  /** Compila y ejecuta. Si tarda más que msMaximo, reinicia el worker y rechaza. */
  ejecutar(codigo: string, entrada = ''): Promise<Resultado> {
    return this.pedir({ tipo: 'ejecutar', codigo, entrada });
  }

  /** Solo compila y devuelve los diagnósticos (para subrayar mientras se escribe). */
  diagnosticar(codigo: string): Promise<Resultado> {
    return this.pedir({ tipo: 'diagnosticar', codigo });
  }

  /** Compila y devuelve el árbol de sintaxis y el IL (para Rayos C#). */
  rayos(codigo: string): Promise<ResultadoRayos> {
    return this.pedir<ResultadoRayos>({ tipo: 'rayos', codigo });
  }

  /** Sugerencias para la palabra que empieza en `posicion` (autocompletado del editor). */
  completar(codigo: string, posicion: number, inicial: string): Promise<ResultadoCompletar> {
    return this.pedir<ResultadoCompletar>({ tipo: 'completar', codigo, posicion, inicial });
  }

  // ---------- Proyectos de varios archivos ----------

  ejecutarArchivos(archivos: ArchivoFuente[], entrada = ''): Promise<Resultado> {
    // La primera compilación de un proyecto, con el motor recién cargado, puede tardar varios segundos.
    return this.pedir({ tipo: 'ejecutarArchivos', archivos, entrada }, 15000);
  }

  diagnosticarArchivos(archivos: ArchivoFuente[]): Promise<Resultado> {
    return this.pedir({ tipo: 'diagnosticarArchivos', archivos });
  }

  completarArchivos(archivos: ArchivoFuente[], archivo: string, posicion: number, inicial: string): Promise<ResultadoCompletar> {
    return this.pedir<ResultadoCompletar>({ tipo: 'completarArchivos', archivos, archivo, posicion, inicial });
  }

  /** Compila los archivos con las pruebas ocultas de los pasos y las corre. */
  probar(archivos: ArchivoFuente[]): Promise<ResultadoPruebas> {
    return this.pedir<ResultadoPruebas>({ tipo: 'probar', archivos }, 25000);
  }

  private async pedir<R = Resultado>(m: SinId<MensajeAlWorker>, msMaximo = this.msMaximo): Promise<R> {
    await this.listo;
    const id = this.siguienteId++;
    return new Promise<R>((resolver, rechazar) => {
      const reloj = setTimeout(() => {
        this.limpiar(id);
        this.worker.terminate();
        this.crear();
        rechazar(new TiempoAgotado(msMaximo));
      }, msMaximo);
      this.pendientes.set(id, (r) => {
        clearTimeout(reloj);
        resolver(r);
      });
      this.rechazos.set(id, (e) => {
        clearTimeout(reloj);
        rechazar(e);
      });
      this.worker.postMessage({ ...m, id });
    });
  }
}

export class TiempoAgotado extends Error {
  constructor(public ms: number) {
    super(`El programa tardó más de ${ms / 1000} s y se detuvo.`);
  }
}
