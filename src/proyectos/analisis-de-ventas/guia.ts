import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Un año de ventas de una tienda en tres listas: clientes, productos y ventas. Con <b>LINQ</b> vas a responder lo que pregunta el dueño: cuánto se vendió, qué compró cada uno, cómo fue cada mes, quiénes son los mejores clientes y qué productos nadie compra.',
  ejemplo: `Unidades vendidas en marzo: 9
Ventas por mes:
  1: 156.00
  3: 388.50
  6: 162.00
Mejores clientes: Lucía (366.00), Beto (177.00)
Nadie compra: Linterna, Termo`,
  archivos: [{ nombre: 'Analisis.cs' }, { nombre: 'Datos.cs', soloLectura: true }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'Filtrar y sumar',
      consigna: 'Completa <code>Analisis.Unidades(ventas, mes)</code>: cuántas unidades se vendieron en ese mes (la suma de <code>Cantidad</code> de las ventas cuya <code>Fecha.Month</code> es ese mes). Un mes sin ventas da 0.',
      pistas: [
        '<code>Where</code> filtra y <code>Sum</code> suma: <code>ventas.Where(v =&gt; v.Fecha.Month == mes).Sum(v =&gt; v.Cantidad)</code>.',
        '<code>Sum</code> de una secuencia vacía da 0: no hace falta revisarlo aparte.',
      ],
    },
    {
      titulo: 'Unir ventas y productos',
      consigna: 'Una venta solo guarda el <code>ProductoId</code>. Completa <code>Analisis.Lineas(ventas, productos)</code>: por cada venta, una <code>Linea</code> con la fecha, el nombre del producto y el importe (<code>Cantidad × Precio</code>), en el mismo orden que las ventas.',
      pistas: [
        '<code>ventas.Join(productos, v =&gt; v.ProductoId, p =&gt; p.Id, (v, p) =&gt; new Linea(...))</code>: une cada venta con el producto que tiene ese <code>Id</code>.',
        'En sintaxis de consulta: <code>from v in ventas join p in productos on v.ProductoId equals p.Id select new Linea(v.Fecha, p.Nombre, v.Cantidad * p.Precio)</code>.',
      ],
    },
    {
      titulo: 'Agrupar por mes',
      consigna: 'Completa <code>Analisis.PorMes(ventas, productos)</code>: el total vendido de cada mes que tuvo ventas, como una lista de <code>(Mes, Total)</code> ordenada por mes.',
      pistas: [
        'Parte de tus <code>Lineas</code> y agrupa: <code>GroupBy(l =&gt; l.Fecha.Month)</code>. Cada grupo tiene su <code>Key</code> (el mes) y sus líneas.',
        '<code>.Select(g =&gt; (Mes: g.Key, Total: g.Sum(l =&gt; l.Importe))).OrderBy(x =&gt; x.Mes).ToList()</code>.',
      ],
    },
    {
      titulo: 'Los mejores clientes',
      consigna: 'Completa <code>Analisis.MejoresClientes(ventas, productos, clientes, cuantos)</code>: los <code>cuantos</code> clientes que más gastaron, como <code>(Nombre, Total)</code>, del que más gastó al que menos. Si dos gastaron lo mismo, por nombre.',
      pistas: [
        'Agrupa las ventas por <code>ClienteId</code>, suma cantidad × precio de cada una (buscando el producto) y después une con <code>clientes</code> para tener el nombre.',
        '<code>OrderByDescending(x =&gt; x.Total).ThenBy(x =&gt; x.Nombre).Take(cuantos)</code>.',
      ],
    },
    {
      titulo: 'Lo que nadie compra',
      consigna: 'Completa <code>Analisis.SinVentas(ventas, productos)</code>: los nombres de los productos que no aparecen en ninguna venta, en orden alfabético.',
      pistas: [
        'Arma primero el conjunto de los vendidos: <code>var vendidos = ventas.Select(v =&gt; v.ProductoId).ToHashSet();</code>. Buscar en un <code>HashSet</code> es instantáneo.',
        '<code>productos.Where(p =&gt; !vendidos.Contains(p.Id)).Select(p =&gt; p.Nombre).Order().ToList()</code>.',
      ],
    },
  ],
} satisfies GuiaProyecto;
