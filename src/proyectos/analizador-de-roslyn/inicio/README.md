# Tu propio analizador de Roslyn

`async void` es una trampa: nadie puede esperar al método, y si lanza una excepción no hay quien la
atrape y el proceso se cae. Solo tiene sentido en los manejadores de eventos. Vas a escribir una regla,
**DCS001**, que lo subraya en el editor, y un arreglo que lo cambia a `async Task` con un clic.

```
dotnet build ejemplo
ejemplo/Program.cs(10,7): warning DCS001: 'Guardar' es async void: nadie puede esperarlo ni atrapar sus excepciones. Usa async Task.
ejemplo/Program.cs(27,18): warning DCS001: 'Cargar' es async void: …
ejemplo/Program.cs(34,24): warning DCS001: Esta lambda async se convierte en un delegado que devuelve void: …
```

## Cómo empezar

1. Abre esta carpeta en tu editor.
2. `dotnet test`: al principio fallan casi todas las pruebas.
3. Completa los `TODO` de `src/Analizadores/`, en el orden de la guía.
4. `dotnet build ejemplo` para ver tu regla en un proyecto de verdad. Si el editor no la muestra,
   reinícialo: carga los analizadores al abrir la solución.

`tests/Analizadores.Tests/Prueba.cs` compila un pedazo de código con tu analizador y aplica tu arreglo:
mírala para entender cómo los usa el compilador.
