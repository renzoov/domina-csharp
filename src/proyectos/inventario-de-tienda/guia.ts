import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'El inventario de una tienda: productos, existencias y movimientos. Lo difícil no son las cuentas, sino lo que C# hace por debajo: cuándo dos objetos son «el mismo», qué se <b>copia</b> al asignar y dónde puede aparecer un <b>null</b>.',
  ejemplo: `Café · 11.25 · 7 en stock
Té verde · 8.49 · 0 en stock
No existe el producto PAN-09
Valor del inventario: 78.75
Movimientos: Entrada 10 CAF-01, Salida 3 CAF-01`,
  archivos: [{ nombre: 'Producto.cs' }, { nombre: 'Inventario.cs' }, { nombre: 'Movimiento.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'Un producto es un dato',
      consigna: 'Dos <code>Producto</code> con el mismo código, nombre y precio deberían ser <b>iguales</b>, pero con una <code>class</code> no lo son: <code>==</code> compara si son el mismo objeto. Convierte <code>Producto</code> en un <code>record</code> posicional.',
      pistas: [
        'Un record posicional se declara en una línea: <code>public record Producto(string Codigo, string Nombre, decimal Precio);</code>. Crea las propiedades, el constructor, la igualdad y el <code>ToString()</code>.',
        'Un record compara por valor: <code>Equals</code>, <code>==</code> y <code>GetHashCode</code> miran los datos. Por eso un <code>HashSet</code> tampoco guarda dos iguales.',
      ],
    },
    {
      titulo: 'Rebajar sin romper nada',
      consigna: 'Completa <code>Inventario.Rebajar(codigo, porcentaje)</code>: guarda en el catálogo una <b>copia</b> del producto con el precio rebajado (redondeado a 2 decimales). El producto que alguien ya tenía en la mano no cambia. Un código que no existe lanza <code>KeyNotFoundException</code>.',
      pistas: [
        '<code>p with { Precio = nuevo }</code> crea un record nuevo igual a <code>p</code> salvo el precio. El original queda como estaba.',
        'Precio rebajado: <code>Math.Round(p.Precio * (100 - porcentaje) / 100, 2)</code>. Y buscar con <code>_productos[codigo]</code> ya lanza <code>KeyNotFoundException</code> si no existe.',
      ],
    },
    {
      titulo: 'Una copia inesperada',
      consigna: '<code>Entrada</code> ya está escrito, pero no funciona: la cantidad sigue en 0. <code>Existencia</code> es un <b>struct</b> y al leerlo del diccionario obtienes una copia. Arréglalo y completa <code>Salida</code>: lanza <code>InvalidOperationException</code> si no hay suficiente, y <code>ArgumentOutOfRangeException</code> si la cantidad es 0 o negativa (en los dos métodos).',
      pistas: [
        '<code>var e = _stock[codigo];</code> copia el struct. Cambiar <code>e.Cantidad</code> cambia la copia, no lo que está guardado.',
        'Vuelve a guardar la copia cambiada: <code>_stock[codigo] = e;</code>. Para validar: <code>ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);</code>',
      ],
    },
    {
      titulo: 'Sin nulls sorpresa',
      consigna: 'Completa <code>Buscar(codigo)</code>, que devuelve el producto o <code>null</code> si no existe, y <code>Describir(codigo)</code>: <code>Café · 11.25 · 7 en stock</code>, o <code>No existe el producto PAN-09</code>. Ninguno de los dos lanza excepciones.',
      pistas: [
        '<code>_productos.GetValueOrDefault(codigo)</code> devuelve <code>null</code> cuando la clave no está.',
        'En <code>Describir</code>: <code>if (Buscar(codigo) is not { } p) return $"No existe el producto {codigo}";</code>. Después de esa línea, <code>p</code> ya no puede ser null.',
      ],
    },
    {
      titulo: 'Historial y valor',
      consigna: 'Cada <code>Entrada</code> y <code>Salida</code> exitosa agrega un <code>Movimiento</code> al historial. Completa <code>Historial</code> (que desde afuera <b>no se pueda modificar</b>) y <code>ValorTotal()</code>: la suma de cantidad × precio de todos los productos.',
      pistas: [
        '<code>Movimiento</code> es un <code>readonly record struct</code>: se crea con <code>new Movimiento(codigo, TipoMovimiento.Entrada, cantidad)</code> y también se compara por valor.',
        'Si devuelves tu <code>List</code>, cualquiera puede hacer <code>(List&lt;Movimiento&gt;)inv.Historial</code> y agregarle cosas. Devuelve <code>_historial.AsReadOnly()</code>.',
      ],
    },
  ],
} satisfies GuiaProyecto;
