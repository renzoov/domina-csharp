using System.Numerics;
using System.Runtime.Intrinsics;

float[] a = Enumerable.Range(1, 16).Select(i => (float)i).ToArray();
float[] b = Enumerable.Repeat(0.5f, 16).ToArray();

var va = Vector128.Create(1f, 2f, 3f, 4f);
var vb = Vector128.Create(10f, 20f, 30f, 40f);
Console.WriteLine(va + vb);                   // cuatro sumas en una instrucción

Console.WriteLine($"Producto punto: {ProductoPunto(a, b)}");
Console.WriteLine($"Suma vectorizada: {SumarVectorizado(a)}");

static float ProductoPunto(ReadOnlySpan<float> x, ReadOnlySpan<float> y)
{
    var acumulado = Vector128<float>.Zero;
    int i = 0;
    for (; i <= x.Length - 4; i += 4)
        acumulado += Vector128.Create(x[i..]) * Vector128.Create(y[i..]);
    float total = Vector128.Sum(acumulado);
    for (; i < x.Length; i++) total += x[i] * y[i];   // los que sobran
    return total;
}

static float SumarVectorizado(ReadOnlySpan<float> x)
{
    var acc = Vector128<float>.Zero;
    int i = 0;
    for (; i <= x.Length - 4; i += 4) acc += Vector128.Create(x[i..]);
    float t = Vector128.Sum(acc);
    for (; i < x.Length; i++) t += x[i];
    return t;
}
