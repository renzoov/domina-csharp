namespace ColaDeTrabajos;

public record Trabajo(int Id);

// Cómo terminó Procesar: cuántos trabajos salieron bien y cuáles fallaron (sus Id, de menor a mayor).
public record Resumen(int Procesados, IReadOnlyList<int> Fallidos);
