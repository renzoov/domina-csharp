namespace Tareas;

public static class App
{
    public static async Task<int> EjecutarAsync(string[] args, TextWriter salida, Almacen almacen, DateOnly hoy)
    {
        var comando = Interprete.Leer(args);
        if (comando is ErrorDeUso error)
        {
            await salida.WriteLineAsync(error.Mensaje);
            return 1;
        }

        Tablero tablero;
        try
        {
            tablero = await almacen.CargarAsync();
        }
        catch (InvalidDataException e)
        {
            await salida.WriteLineAsync(e.Message);
            return 2;
        }

        if (comando is Listar pedido)
        {
            var lista = Consultas.Filtrar(tablero.Tareas, pedido).ToList();
            if (lista.Count == 0) await salida.WriteLineAsync("No hay tareas.");
            foreach (var t in lista) await salida.WriteLineAsync(Formato.Linea(t, hoy));
            var r = Consultas.Resumir(tablero.Tareas, hoy);
            await salida.WriteLineAsync($"{r.Pendientes} pendientes · {r.Hechas} hechas · {r.Vencidas.Count} vencidas");
            return 0;
        }

        switch (tablero.Aplicar(comando))
        {
            case Cambio cambio:
                await almacen.GuardarAsync(cambio.Tablero);
                await salida.WriteLineAsync(cambio.Mensaje);
                return 0;
            case Problema problema:
                await salida.WriteLineAsync(problema.Mensaje);
                return 1;
        }
        return 1;
    }
}
