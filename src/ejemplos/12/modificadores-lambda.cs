var intentar = (string texto, out int valor) => int.TryParse(texto, out valor);
Console.WriteLine(intentar("42", out var n) ? n : -1);

TryParse<int> lector = (text, out result) => int.TryParse(text, out result);
Console.WriteLine(lector("7", out var m) ? m : -1);

delegate bool TryParse<T>(string text, out T result);
