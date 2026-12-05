internal static class Program
{
    public static void Main(string[] args)
    {
        string[] input = [.. File.ReadAllText("Input.txt").Split('\n').Where(s => s != string.Empty)];

        int totalSquares = 0;
        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                if (input[y][x] != '#')
                    continue;

                // Check for tree on the right
                for (int z = x + 1; z < input[y].Length; z++)
                {
                    if (input[y][z] != '#')
                        continue;

                    // Check for trees diagonally
                    for (int diag = 0; diag < input[y].Length; diag++)
                    {
                        if (y + diag >= input.Length ||
                            x + diag >= input.Length)
                            break;

                        if (input[y + diag][x + diag] == '#' && input[y + diag][x] == '#' && x + diag == z)
                            totalSquares++;
                    }
                }
            }
        }

        Console.WriteLine($"Total squares: {totalSquares}");
    }
}
