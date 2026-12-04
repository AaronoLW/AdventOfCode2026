internal static class Program
{
    public static void Main(string[] args)
    {
        IEnumerable<int> inputs = File.ReadAllText("Input.txt").Split('\n').Where(s => s != string.Empty).Select(n => int.Parse(n));

        Dictionary<int, int> counter = new();

        foreach (int input in inputs)
        {
            if (!counter.TryAdd(input, 1))
            {
                counter[input]++;
            }
        }

        var ordered = counter.OrderBy(e => e.Value).Reverse();

        //foreach (var entry in ordered)
        //    Console.WriteLine($"{entry.Key}: {entry.Value}");

        Console.WriteLine("Product of most common: " + (ordered.ElementAt(0).Key * ordered.ElementAt(1).Key * ordered.ElementAt(2).Key));

        int length = ordered.Count();

        Console.WriteLine("Product of least common: " + (ordered.ElementAt(length - 1).Key * ordered.ElementAt(length - 2).Key * ordered.ElementAt(length - 3).Key));
    }
}
