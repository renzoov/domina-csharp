long antes = GC.GetAllocatedBytesForCurrentThread();
string s = "";
for (int i = 0; i < 1000; i++)
    s += "x";
long conMas = GC.GetAllocatedBytesForCurrentThread() - antes;

antes = GC.GetAllocatedBytesForCurrentThread();
var sb = new System.Text.StringBuilder();
for (int i = 0; i < 1000; i++)
    sb.Append('x');
string t = sb.ToString();
long conBuilder = GC.GetAllocatedBytesForCurrentThread() - antes;

Console.WriteLine($"Mismo resultado: {s == t}");
Console.WriteLine($"Con +=: unos {conMas / 1024} KB asignados");
Console.WriteLine($"Con StringBuilder: unos {conBuilder / 1024} KB asignados");
