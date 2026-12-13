using System.Text;

var sb = new StringBuilder();
sb.Append("Boleta").AppendLine(" N.º 0042");
sb.AppendLine(new string('-', 24));
foreach (var (producto, precio) in new[] { ("Café", 12.5m), ("Pan", 0.4m), ("Queso fresco", 18m) })
    sb.AppendLine($"{producto,-15}{precio,9:F2}");
sb.AppendLine(new string('-', 24));
sb.Insert(0, "*** ");
sb.Replace("Boleta", "BOLETA");
Console.Write(sb);
Console.WriteLine($"Largo: {sb.Length}");
