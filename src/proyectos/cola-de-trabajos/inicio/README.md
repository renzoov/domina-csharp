# Cola de trabajos

Varios productores dejan trabajos en una cola y varios consumidores los toman y los hacen, todos al
mismo tiempo, en hilos de verdad. Lo difícil es que nada se pierda, nada se haga dos veces, la cola no
crezca sin fin y un trabajo que falla no tire abajo a los demás.

```
dotnet run --project src/ColaDeTrabajos
4 productores encolaron 2000 trabajos
4 consumidores procesaron 1980 en 1.3 s
Fallaron 20: 100, 200, 300, …
En espera, como máximo: 50 (capacidad 50)
```

## Cómo empezar

1. Abre esta carpeta en tu editor.
2. `dotnet test`: al principio fallan casi todas las pruebas.
3. Completa los `TODO` de `src/ColaDeTrabajos/`, en el orden de la guía.

Las pruebas de concurrencia corren muchas veces lo mismo con muchos hilos: un error de concurrencia
puede no aparecer en una corrida y sí en la siguiente. Si alguna pasa «a veces», todavía hay un problema.
