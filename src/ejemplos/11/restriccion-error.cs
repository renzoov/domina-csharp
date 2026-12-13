Console.WriteLine(Mayor(new object(), new object()));

T Mayor<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;
