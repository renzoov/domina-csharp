using System.Text.RegularExpressions;

string[] log =
[
    "[09:15] INFO: servidor iniciado",
    "[09:16] WARN: memoria al 80%",
    "[09:20] INFO: 12 usuarios conectados",
    "[09:31] ERROR: no se pudo conectar a la base de datos",
    "[09:32] INFO: reintentando",
];

// Extrae hora y nivel de cada línea con una regex, y cuenta las líneas por nivel.
// Formato: «INFO: 3»
var patron = new Regex(@"^\[(?<hora>\d{2}:\d{2})\] (?<nivel>\w+):");
foreach (var (nivel, cantidad) in log.Select(l => patron.Match(l)).CountBy(m => m.Groups["nivel"].Value))
    Console.WriteLine($"{nivel}: {cantidad}");
