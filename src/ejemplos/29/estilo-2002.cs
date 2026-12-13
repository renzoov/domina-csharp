using System;
using System.Collections;

namespace Tienda
{
    public class Producto
    {
        private string nombre;
        private decimal precio;

        public Producto(string nombre, decimal precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }

        public string Nombre { get { return nombre; } }
        public decimal Precio { get { return precio; } }
    }

    public class Programa
    {
        public static void Main()
        {
            ArrayList productos = new ArrayList();
            productos.Add(new Producto("Teclado", 45m));
            productos.Add(new Producto("Monitor", 320m));
            productos.Add(new Producto("Ratón", 18m));

            ArrayList caros = new ArrayList();
            foreach (object o in productos)
            {
                Producto p = (Producto)o;
                if (p.Precio > 40m)
                    caros.Add(p);
            }

            foreach (Producto p in caros)
                Console.WriteLine(p.Nombre + ": " + p.Precio.ToString("F2"));
        }
    }
}
