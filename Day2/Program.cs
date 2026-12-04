internal static class Program
{
    public static void Main(string[] args)
    {
        const string waypoints = "roygbv";
        string program = File.ReadAllText("Input.txt");

        int distanceTotal = 0;
        char currentWaypoint = 'r';

        for (int i = 0; i < program.Length; i++)
        {
            if (char.IsWhiteSpace(program[i]))
                continue;

            char nextWaypoint = program[i];

            int distance = waypoints.IndexOf(nextWaypoint) - waypoints.IndexOf(currentWaypoint);

            if (distance <= 0)
            {
                distance = 6 - Math.Abs(distance);
            }

            distanceTotal += distance;

            currentWaypoint = nextWaypoint;
        }

        Console.WriteLine(distanceTotal);
    }
}
