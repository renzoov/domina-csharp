using System.Collections.Immutable;

namespace Tareas;

public enum Prioridad { Baja, Media, Alta }

public record Tarea(int Id, string Titulo, Prioridad Prioridad, DateOnly? Vence, bool Hecha, IReadOnlyList<string> Etiquetas);

// Lo que se puede pedir por la línea de comandos: uno de estos, y nada más.
public record Agregar(string Titulo, Prioridad Prioridad, DateOnly? Vence, IReadOnlyList<string> Etiquetas);
public record Completar(int Id);
public record Borrar(int Id);
public enum Orden { Id, Vence, Prioridad }
public record Listar(bool SoloPendientes, string? Etiqueta, Orden Orden);
public record ErrorDeUso(string Mensaje);

public union Comando(Agregar, Completar, Borrar, Listar, ErrorDeUso);

// Lo que sale de aplicar un comando al tablero: el tablero nuevo, o por qué no se pudo.
public record Cambio(Tablero Tablero, string Mensaje);
public record Problema(string Mensaje);

public union Salida(Cambio, Problema);

// Lo que cuenta «listar» al final.
public record Resumen(int Pendientes, int Hechas, IReadOnlyList<Tarea> Vencidas, IReadOnlyDictionary<string, int> PorEtiqueta);
