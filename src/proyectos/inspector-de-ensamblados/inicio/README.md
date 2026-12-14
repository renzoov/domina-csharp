# Inspector de ensamblados

Un `.dll` no es código de máquina: es una tabla de **metadatos** (qué tipos hay, qué métodos, a qué
otros ensamblados llama) y el **IL** de cada método, que el JIT compila recién al ejecutarlo. Vas a
escribir una herramienta que lo lee con `System.Reflection.Metadata`, como hacen ILSpy o el propio
compilador, y que encuentra lo que Native AOT no va a poder compilar de antemano.

```
dotnet build muestra -c Release
dotnet run --project src/Inspector -- muestra/bin/Release/net11.0/Muestra.dll il Muestra.Calculadora.Factorial
IL_0000: ldc.i4.1
IL_0001: stloc.0
IL_0002: ldc.i4.2
IL_0003: stloc.1
IL_0004: br.s IL_000e
…
```

## Cómo empezar

1. Abre esta carpeta en tu editor.
2. `dotnet test`: al principio fallan casi todas las pruebas.
3. Completa los `TODO` de `src/Inspector/Inspector.cs`, en el orden de la guía.
4. Compila `muestra` en Debug y en Release y compara el IL del mismo método. Y prueba
   `dotnet publish muestra -c Release -r win-x64 -p:PublishAot=true` (o `linux-x64`, `osx-arm64`):
   los avisos IL2057 y IL3050 son lo mismo que encuentra tu inspector.

Las pruebas inspeccionan `muestra/` ya compilada: mira `muestra/Muestra.cs` para saber qué esperar.
