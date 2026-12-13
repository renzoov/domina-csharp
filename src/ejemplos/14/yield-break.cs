Console.WriteLine(string.Join(" ", HastaElCero([4, 7, 0, 9, 2])));

IEnumerable<int> HastaElCero(int[] xs)
{
    foreach (int x in xs)
    {
        if (x == 0) yield break;
        yield return x;
    }
}
