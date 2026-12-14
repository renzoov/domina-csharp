# Detective de memoria

`src/Fuga` es un servidor de mentira que atiende más de mil pedidos por segundo… y pierde memoria.
Nadie se olvidó de liberar nada a mano: en .NET el recolector libera todo lo que ya no se puede
alcanzar. El problema es lo que **sigue alcanzable** sin que nadie lo use. Hay cinco culpables.

```
dotnet run -c Release --project src/Fuga
Fuga · pid 18244 · Ctrl+C para salir
   2 s ·    2.800 pedidos · heap   16 MB · gen2:  83
   4 s ·    4.800 pedidos · heap   28 MB · gen2: 115
   6 s ·    6.400 pedidos · heap   32 MB · gen2: 133     ← con las fugas

   2 s ·    3.100 pedidos · heap    2 MB · gen2:   0
   4 s ·    6.300 pedidos · heap    2 MB · gen2:   0
   6 s ·    9.500 pedidos · heap    1 MB · gen2:   0     ← arreglado
```

## Cómo empezar

1. Instala la herramienta: `dotnet tool install -g dotnet-counters`
2. Corre el servidor y, en otra terminal, `dotnet-counters monitor -n Fuga`: mira cómo crece
   *GC Heap Size* y cuántas veces pasa el recolector de la generación 2.
3. `dotnet test`: cada clase de pruebas encierra a un culpable.
4. Arregla los `TODO` de `src/Fuga/`, en el orden de la guía, y vuelve a mirar los contadores.

`Servidor.cs` usa todas las piezas; no hace falta cambiarlo.
