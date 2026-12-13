import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Una agenda con tus propias clases: un <b>Contacto</b> con datos obligatorios y una <b>Agenda</b> que los guarda, los busca, los ordena y no deja entrar datos inválidos.',
  ejemplo: `> buscar an
  Ana Torres · 987 654 321
  Juan Pérez · 912 345 678 · juan@correo.pe
> ordenar
  Ana Torres · Ángel Ruiz · Juan Pérez · Lucía Ríos`,
  archivos: [{ nombre: 'Contacto.cs' }, { nombre: 'Agenda.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'El contacto',
      consigna: 'El <code>Contacto</code> ya tiene <code>Nombre</code> y <code>Telefono</code> obligatorios (<code>required</code>) y <code>Correo</code> opcional. Sobrescribe <code>ToString()</code> para que muestre <code>Ana Torres · 987 654 321</code>, y si tiene correo, <code>Ana Torres · 987 654 321 · ana@correo.pe</code>.',
      pistas: [
        '<code>public override string ToString() =&gt; ...</code> dentro de la clase. Lo usa <code>Console.WriteLine(contacto)</code> y la interpolación.',
        'Con el ternario: <code>Correo is null ? $"{Nombre} · {Telefono}" : $"{Nombre} · {Telefono} · {Correo}"</code>.',
      ],
    },
    {
      titulo: 'Agregar',
      consigna: 'Completa <code>Agenda.Agregar(contacto)</code>: lo guarda y devuelve <code>true</code>. Si ya hay un contacto con el mismo nombre (sin importar mayúsculas), no lo agrega y devuelve <code>false</code>. <code>Cantidad</code> dice cuántos hay.',
      pistas: [
        'La lista privada <code>_contactos</code> ya está declarada. Antes de agregar, revisa si alguno tiene el mismo nombre.',
        '<code>string.Equals(a, b, StringComparison.OrdinalIgnoreCase)</code> compara sin importar mayúsculas. Con LINQ: <code>_contactos.Any(c =&gt; ...)</code>.',
      ],
    },
    {
      titulo: 'Buscar',
      consigna: 'Completa <code>Agenda.Buscar(texto)</code>: los contactos cuyo <b>nombre</b> contiene el texto (sin importar mayúsculas) o cuyo <b>teléfono</b> lo contiene. <code>Buscar("an")</code> encuentra a Ana y a Juan; <code>Buscar("912")</code>, al dueño de ese número.',
      pistas: [
        '<code>Contains</code> tiene una versión que ignora mayúsculas: <code>nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)</code>.',
        'Devuelve una lista nueva: <code>_contactos.Where(c =&gt; ...).ToList()</code>. Si no hay nada, una lista vacía (nunca <code>null</code>).',
      ],
    },
    {
      titulo: 'Ordenar',
      consigna: 'Completa <code>Agenda.Ordenados()</code>: los contactos por nombre, en orden alfabético <b>del español</b>: «Ángel» va después de «Ana» y antes de «Beto», no al final.',
      pistas: [
        '<code>OrderBy(c =&gt; c.Nombre)</code> compara con la cultura actual, que ya sabe que la Á va con la A.',
        'Cuidado con <code>StringComparer.Ordinal</code>: compara códigos de caracteres y la «Á» (193) queda después de la «Z» (90).',
      ],
    },
    {
      titulo: 'Validar los datos',
      consigna: '<code>Agregar</code> lanza <code>ArgumentException</code> si el nombre está en blanco, si el teléfono tiene menos de 9 dígitos (sin contar espacios) o si hay un correo sin <code>@</code>. Los datos válidos se siguen agregando como antes.',
      pistas: [
        '<code>string.IsNullOrWhiteSpace(nombre)</code> detecta un nombre vacío o de puros espacios.',
        'Cuenta los dígitos con <code>telefono.Count(char.IsDigit)</code>. Y lanza con <code>throw new ArgumentException("El teléfono necesita 9 dígitos");</code>',
      ],
    },
  ],
} satisfies GuiaProyecto;
