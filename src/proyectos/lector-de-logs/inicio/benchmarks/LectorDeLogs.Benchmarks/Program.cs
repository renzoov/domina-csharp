using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using LectorDeLogs;

// dotnet run -c Release --project benchmarks/LectorDeLogs.Benchmarks
BenchmarkRunner.Run<Comparacion>(args: args);

// [InProcess]: mide dentro de este mismo proceso, en vez de generar y compilar un proyecto aparte.
// Es un poco menos aislado, pero arranca más rápido y no depende de que BenchmarkDotNet ya
// reconozca la versión de .NET que tienes instalada.
[InProcess]
[MemoryDiagnoser]
public class Comparacion
{
    private string _log = "";

    [Params(10_000, 100_000)]
    public int Lineas { get; set; }

    [GlobalSetup]
    public void Preparar() => _log = string.Join('\n', Generador.Lineas(Lineas));

    [Benchmark(Baseline = true)]
    public int ConSplit() => Ingenuo.Analizar(new StringReader(_log)).Lineas;

    [Benchmark]
    public int ConSpan() => LectorDeLineas.Analizar(new StringReader(_log)).Lineas;
}
