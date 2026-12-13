// El tamaño de una dirección de memoria depende de la plataforma.
Console.WriteLine($"Una dirección ocupa {IntPtr.Size} bytes");
Console.WriteLine($"Proceso de 64 bits: {Environment.Is64BitProcess}");
