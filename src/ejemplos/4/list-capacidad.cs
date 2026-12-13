var lista = new List<int>();
int capacidadAnterior = -1;
for (int i = 0; i < 20; i++)
{
    lista.Add(i);
    if (lista.Capacity != capacidadAnterior)
    {
        Console.WriteLine($"Count = {lista.Count,2} → Capacity = {lista.Capacity}");
        capacidadAnterior = lista.Capacity;
    }
}
