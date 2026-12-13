foreach (var (llueve, frio) in new[] { (true, true), (true, false), (false, true), (false, false) })
{
    string ropa = (llueve, frio) switch
    {
        (true, true) => "abrigo y paraguas",
        (true, false) => "paraguas",
        (false, true) => "abrigo",
        (false, false) => "polo",
    };
    Console.WriteLine($"llueve={llueve,-5} frío={frio,-5} → {ropa}");
}
