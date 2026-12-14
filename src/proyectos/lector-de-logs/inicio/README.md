# Lector de logs sin asignaciones

Un servidor escribe una línea por pedido:

```
2026-03-14T10:22:31Z INFO GET /productos 200 35ms
```

`Ingenuo.cs` ya los analiza con `Split` y `string`: funciona, pero por cada línea crea siete strings y un
arreglo. Con un millón de líneas son cientos de megabytes de basura para el recolector. Vas a escribir
la misma cuenta con `Span<char>`, `ArrayPool` y búsquedas por span, sin crear nada por línea, y a
medirlo.

```
dotnet run -c Release --project src/LectorDeLogs -- generar app.log 1000000
dotnet run -c Release --project src/LectorDeLogs -- app.log
1.000.000 líneas · 20.177 errores
Tu versión:  0,31 s · pidió 8 KB
La ingenua:  0,45 s · pidió 443.056 KB
/carrito       167.414 pedidos · 59,9 ms de promedio
/              167.252 pedidos · 60,0 ms de promedio
…
```

## Cómo empezar

1. Abre esta carpeta en tu editor.
2. `dotnet test`: al principio fallan casi todas las pruebas.
3. Completa los `TODO` de `src/LectorDeLogs/`, en el orden de la guía.
4. Al final, `dotnet run -c Release --project benchmarks/LectorDeLogs.Benchmarks` compara las dos
   versiones con BenchmarkDotNet (tarda unos minutos).

Las pruebas miden cuánta memoria pide cada método con `GC.GetAllocatedBytesForCurrentThread()`:
si piden de más, fallan aunque el resultado esté bien.
