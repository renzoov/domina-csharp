namespace Descargador;

// Lo que sale de bajar una página: la página, o por qué no se pudo.
public record Pagina(string Url, int Estado, int Bytes);
public record Fallo(string Url, string Motivo);

public union Descarga(Pagina, Fallo);
