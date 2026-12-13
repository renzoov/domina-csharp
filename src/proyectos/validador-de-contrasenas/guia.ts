import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Un validador de contraseñas con reglas que se combinan. No basta con decir «no sirve»: tiene que <b>explicar por qué</b>, y cuando alguien insiste con una mala, <b>lanzar una excepción</b> propia con los motivos.',
  ejemplo: `hola123 → No sirve: tiene menos de 8 caracteres, no tiene mayúsculas.
Segura2026 → Contraseña válida.
Exigir("abc") → ClaveInvalidaException: 3 motivos`,
  archivos: [{ nombre: 'Reglas.cs' }, { nombre: 'Validador.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'Largo mínimo',
      consigna: 'Completa <code>Reglas.LargoMinimo(clave)</code>: devuelve <code>null</code> si la contraseña tiene 8 caracteres o más, y si no, el motivo: <code>"Tiene menos de 8 caracteres"</code>.',
      pistas: [
        'La firma devuelve <code>string?</code>: el <code>?</code> dice que puede devolver <code>null</code>, que aquí significa «esta regla se cumple».',
        'Con el operador ternario queda en una línea: <code>clave.Length &gt;= 8 ? null : "Tiene menos de 8 caracteres"</code>.',
      ],
    },
    {
      titulo: 'Mayúsculas y números',
      consigna: 'Completa <code>Reglas.TieneMayuscula</code> (motivo: <code>"No tiene mayúsculas"</code>) y <code>Reglas.TieneNumero</code> (motivo: <code>"No tiene números"</code>), con la misma idea: <code>null</code> si se cumple.',
      pistas: [
        '<code>char.IsUpper(c)</code> y <code>char.IsDigit(c)</code> te dicen qué es cada carácter. Recorre la clave con un <code>foreach</code>.',
        'O con LINQ: <code>clave.Any(char.IsUpper)</code>. Y «Ñ» también cuenta como mayúscula: <code>char.IsUpper</code> ya lo sabe.',
      ],
    },
    {
      titulo: 'Combinar las reglas',
      consigna: 'Completa <code>Validador.Validar(clave)</code>: aplica las tres reglas <b>en orden</b> (largo, mayúsculas, números) y devuelve la lista de motivos de las que no se cumplen. Una contraseña buena devuelve una lista vacía.',
      pistas: [
        'Guarda las reglas en una lista de funciones: <code>List&lt;Func&lt;string, string?&gt;&gt; reglas = [Reglas.LargoMinimo, Reglas.TieneMayuscula, Reglas.TieneNumero];</code>',
        'Recorre las reglas, llama a cada una con la clave y agrega a la lista los resultados que no son <code>null</code>.',
      ],
    },
    {
      titulo: 'Explicar por qué',
      consigna: 'Completa <code>Validador.Explicar(clave)</code>: <code>"Contraseña válida."</code> si no hay motivos, y si los hay, <code>"No sirve: "</code> seguido de los motivos en minúscula, separados por coma, y un punto al final.',
      pistas: [
        'Para «hola123»: <code>No sirve: tiene menos de 8 caracteres, no tiene mayúsculas.</code>',
        '<code>string.Join(", ", motivos.Select(m =&gt; m.ToLower()))</code> arma la parte del medio.',
      ],
    },
    {
      titulo: 'Errores con excepciones',
      consigna: 'Completa <code>Validador.Exigir(clave)</code>: si la clave es <code>null</code> lanza <code>ArgumentNullException</code>; si no es válida, lanza una <code>ClaveInvalidaException</code> con una propiedad <code>Motivos</code> (la lista) y el mensaje de <code>Explicar</code>. Termina la clase <code>ClaveInvalidaException</code> de <code>Validador.cs</code>.',
      pistas: [
        'Con un constructor primario: <code>public class ClaveInvalidaException(List&lt;string&gt; motivos, string mensaje) : Exception(mensaje)</code> y adentro <code>public List&lt;string&gt; Motivos { get; } = motivos;</code>',
        '<code>ArgumentNullException.ThrowIfNull(clave);</code> resuelve el primer caso en una línea.',
      ],
    },
  ],
} satisfies GuiaProyecto;
