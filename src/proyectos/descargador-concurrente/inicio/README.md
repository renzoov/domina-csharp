# Descargador concurrente

Baja muchas páginas a la vez, pero con cuidado: con un límite de descargas simultáneas, reintentos
cuando el servidor falla, un tiempo máximo por página y la posibilidad de cancelarlo todo.

```
dotnet run --project src/Descargador -- https://example.com https://learn.microsoft.com https://no-existe.invalid
✓ https://example.com · 200 · 1256 bytes
✓ https://learn.microsoft.com · 200 · 241873 bytes
✗ https://no-existe.invalid · Error de red: No such host is known.
3 páginas en 0.8 s
```

## Cómo empezar

1. Abre esta carpeta en tu editor.
2. `dotnet test`: al principio fallan casi todas las pruebas.
3. Completa los `TODO` de `src/Descargador/Descargador.cs`, en el orden de la guía.

Las pruebas no usan internet: `tests/Descargador.Tests/ServidorFalso.cs` simula un servidor que tarda,
falla o se cae, y cuenta cuántas descargas llegan a la vez.
