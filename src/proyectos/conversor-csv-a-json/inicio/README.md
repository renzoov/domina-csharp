# Conversor de CSV a JSON

Una herramienta de consola que lee un archivo CSV de productos, valida cada fila y escribe un JSON
limpio. Las filas con errores no se pierden en silencio: el programa dice cuáles fallaron y por qué.

```
dotnet run --project src/CsvAJson -- datos/productos.csv productos.json
3 productos convertidos, 2 filas con errores:
  Línea 4: el precio «abc» no es un número
  Línea 6: el stock «-3» no es válido
```

## Cómo empezar

1. Abre esta carpeta en tu editor (Visual Studio, VS Code o Rider).
2. Corre las pruebas: `dotnet test`. Al principio fallan casi todas: es lo esperado.
3. Completa los `TODO` de `src/CsvAJson/`, en el orden de la guía, hasta que todas pasen.

## Qué hay adentro

- `src/CsvAJson/`: la herramienta. Cada archivo tiene sus `TODO`.
- `tests/CsvAJson.Tests/`: las pruebas, una clase por tarea. No hace falta cambiarlas.
- `datos/productos.csv`: un CSV de ejemplo, con dos filas que tienen errores a propósito.

La guía completa, con pistas, está en la página del proyecto en domina.csharp.
