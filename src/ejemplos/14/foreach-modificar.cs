List<int> numeros = [1, 2, 3, 4];
foreach (int n in numeros)
    if (n % 2 == 0) numeros.Remove(n);
