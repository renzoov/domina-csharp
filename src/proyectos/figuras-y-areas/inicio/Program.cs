// Aquí pruebas tus clases a mano con «Ejecutar ▶». Las pruebas de cada paso revisan las figuras.
List<Figura> figuras = [new Circulo(5), new Rectangulo(4, 3), new Triangulo(3, 4, 5)];

foreach (var f in figuras)
    Console.WriteLine(f.Describir());
