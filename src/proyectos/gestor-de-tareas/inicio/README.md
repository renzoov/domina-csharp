# Gestor de tareas de consola

El proyecto final: una herramienta de consola de verdad, con todo lo que aprendiste junto. Comandos
como una unión, un tablero inmutable, consultas con LINQ, persistencia en JSON con async y, para
todo, pruebas.

```
dotnet run --project src/Tareas -- agregar "Pagar la luz" --prioridad alta --vence 2026-12-15 --etiqueta casa
Agregada la tarea 1: Pagar la luz
dotnet run --project src/Tareas -- listar --orden prioridad
[ ]   1  Pagar la luz · alta · vence en 2 días · #casa
[ ]   2  Leer el capítulo 7 · vence mañana · #estudio
[x]   3  Comprar pan · baja · #casa
2 pendientes · 1 hechas · 0 vencidas
```

Las tareas se guardan en `tareas.json`, en la carpeta donde lo corres (o donde diga la variable
`TAREAS_ARCHIVO`).

## Cómo empezar

1. Abre esta carpeta en tu editor.
2. `dotnet test`: al principio fallan casi todas las pruebas.
3. Completa los `TODO` de `src/Tareas/`, en el orden de la guía.

`Modelo.cs`, `Formato.cs` y `Program.cs` ya están hechos. Para instalarla como una herramienta más:
`dotnet publish src/Tareas -c Release -o ~/bin/tareas` y agrega esa carpeta al PATH.
