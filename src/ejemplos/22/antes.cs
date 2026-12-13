var r = calc(new List<int> { 4, 8, 15, 16, 23, 42 }, 10);
Console.WriteLine(r.Item1 + " " + r.Item2);

(int, double) calc(List<int> l, int x)
{
    int c = 0; double s = 0;
    for (int i = 0; i < l.Count; i++)
    {
        if (l[i] > x) { c = c + 1; s = s + l[i]; }
    }
    if (c == 0) return (0, 0);
    return (c, s / c);
}
