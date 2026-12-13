static class Paso1
{
    [Prueba("Acepta 10, 20, 50, 100 y 200")]
    static void Validas() { foreach (var c in new[] { 10, 20, 50, 100, 200 }) Afirmar.Verdadero(Maquina.EsMonedaValida(c), $"EsMonedaValida({c})"); }

    [Prueba("Rechaza las de 5 y las de 500")]
    static void Invalidas() { foreach (var c in new[] { 5, 500, 30 }) Afirmar.Falso(Maquina.EsMonedaValida(c), $"EsMonedaValida({c})"); }

    [Prueba("Rechaza 0 y montos negativos")]
    static void Raras() { foreach (var c in new[] { 0, -100 }) Afirmar.Falso(Maquina.EsMonedaValida(c), $"EsMonedaValida({c})"); }
}
