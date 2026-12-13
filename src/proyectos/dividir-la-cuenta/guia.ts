import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Una cuenta de restaurante con propina, repartida entre amigos. El reto: que <b>no se pierda ni un centavo</b> al dividir, y que cada uno pague lo que consumió.',
  ejemplo: `Consumo: 100.00 · propina 10 % · 3 personas
Propina: 10.00
Total: 110.00
Partes: 36.67 + 36.67 + 36.66
Por consumo: Ana 44.00 · Beto 66.00`,
  archivos: [{ nombre: 'Cuenta.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'La propina',
      consigna: 'Completa <code>Cuenta.Propina(total, porcentaje)</code>: el porcentaje del total, redondeado a centavos. Los medios centavos van hacia arriba: el 15 % de 87.50 es 13.125 y la propina es <b>13.13</b>.',
      pistas: [
        'Usa <code>decimal</code>: con dinero, <code>double</code> pierde centavos (0.1 + 0.2 no da 0.3 exacto).',
        '<code>Math.Round(valor, 2)</code> redondea «al par» (13.125 → 13.12). Para que el medio vaya hacia arriba: <code>Math.Round(valor, 2, MidpointRounding.AwayFromZero)</code>.',
      ],
    },
    {
      titulo: 'Partes iguales',
      consigna: 'Completa <code>Cuenta.Dividir(total, personas)</code>: devuelve un arreglo con lo que paga cada uno. Por ahora, para cuentas que se dividen exacto (90 entre 3 → 30, 30, 30). Si <code>personas</code> es menor que 1, lanza <code>ArgumentOutOfRangeException</code>.',
      pistas: [
        '<code>new decimal[personas]</code> crea el arreglo; llénalo con un <code>for</code>.',
        'Para validar: <code>ArgumentOutOfRangeException.ThrowIfLessThan(personas, 1);</code> o un <code>if</code> con <code>throw</code>.',
      ],
    },
    {
      titulo: 'Ni un centavo perdido',
      consigna: '100 entre 3 da 33.333…: si todos pagan 33.33 faltan 0.01. Reparte los centavos que sobran entre los primeros: <code>Dividir(100, 3)</code> → 33.34, 33.33, 33.33. La suma de las partes tiene que dar <b>exactamente</b> el total.',
      pistas: [
        'Trabaja en centavos enteros: <code>long centavos = (long)(total * 100);</code>',
        'Cada uno paga <code>centavos / personas</code>; los primeros <code>centavos % personas</code> pagan un centavo más. Al final divide entre 100m.',
      ],
    },
    {
      titulo: 'El resumen',
      consigna: 'Completa <code>Cuenta.Resumen(consumo, porcentaje, personas)</code>: devuelve una tupla con nombres <code>(Propina, Total, PorPersona)</code>. <code>PorPersona</code> es lo que paga el que más paga. Con 100, 10 % y 3 personas: (10.00, 110.00, 36.67).',
      pistas: [
        'Usa los métodos que ya tienes: <code>Propina</code> y <code>Dividir</code>.',
        'Una tupla se devuelve así: <code>return (propina, total, partes[0]);</code> El nombre de cada campo ya está en la firma del método.',
      ],
    },
    {
      titulo: 'Cada uno lo suyo',
      consigna: 'Completa <code>Cuenta.PorConsumo(consumos, porcentaje)</code>: cada uno paga lo que consumió más su propina. Si al redondear la suma no da el total con propina, la diferencia la paga <b>el que más consumió</b>. Ana 40 y Beto 60 con 10 % → Ana 44.00, Beto 66.00.',
      pistas: [
        'Para cada persona: <code>consumo + Propina(consumo, porcentaje)</code>. Guárdalo en un <code>Dictionary&lt;string, decimal&gt;</code> nuevo.',
        'El total correcto es <code>suma + Propina(suma, porcentaje)</code>. Compara con la suma de lo que calculaste y ajusta al que más consumió (<code>MaxBy</code> te lo encuentra).',
      ],
    },
  ],
} satisfies GuiaProyecto;
