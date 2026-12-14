using Tareas;

var ruta = Environment.GetEnvironmentVariable("TAREAS_ARCHIVO") ?? Path.Combine(Environment.CurrentDirectory, "tareas.json");
return await App.EjecutarAsync(args, Console.Out, new Almacen(ruta), DateOnly.FromDateTime(DateTime.Today));
