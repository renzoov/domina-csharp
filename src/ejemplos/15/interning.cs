string a = "domina";
string b = "domina";
string c = new string(['d', 'o', 'm', 'i', 'n', 'a']);

Console.WriteLine(a == c);                          // compara el contenido
Console.WriteLine(ReferenceEquals(a, b));           // los literales se comparten
Console.WriteLine(ReferenceEquals(a, c));           // c se creó en tiempo de ejecución
Console.WriteLine(ReferenceEquals(a, string.Intern(c)));
