internal static class Program
{
    public const string WAYPOINTS = "roygbv";

    public static void Main(string[] args)
    {
        string program = File.ReadAllText("Input.txt");
        int totalDistance = GetTotalDistance(program);
        Console.WriteLine($"Total distance: {totalDistance}");

        int rearrangedDistance = GetRearrangedDistance(program);
        Console.WriteLine($"Rearranged distance: {rearrangedDistance}");
    }

    private static int GetRearrangedDistance(string program)
    {
        Dictionary<char, int> counter = [];

        for (int i = 0; i < WAYPOINTS.Length; i++)
            counter[WAYPOINTS[i]] = program.Count(WAYPOINTS[i]);

        // Apparently theres no b??
        //foreach (var i in counter)
        //    Console.WriteLine($"{i.Key}, {i.Value}");

        char currentWaypoint = 'r';

        int sum = counter.Values.Sum();

        int totalDistance = 0;

        for (int j = 0; j < sum; j++)
        {
            char maxDistanceChar = ' ';
            int maxDistance = 0;

            for (int i = 0; i < counter.Count; i++)
            {
                var keyValuePair = counter.ElementAt(i);
                if (keyValuePair.Value > 0)
                {
                    int distance = GetDistance(currentWaypoint, keyValuePair.Key);
                    if (distance > maxDistance)
                    {
                        maxDistance = distance;
                        maxDistanceChar = keyValuePair.Key;
                    }
                }
            }

            counter[maxDistanceChar]--;
            totalDistance += maxDistance;

            currentWaypoint = maxDistanceChar;
        }

        return totalDistance;
    }

    private static int GetTotalDistance(string program)
    {

        int distanceTotal = 0;
        char currentWaypoint = 'r';

        for (int i = 0; i < program.Length; i++)
        {
            if (char.IsWhiteSpace(program[i]))
                continue;

            char nextWaypoint = program[i];

            int distance = GetDistance(nextWaypoint, currentWaypoint);

            distanceTotal += distance;

            currentWaypoint = nextWaypoint;
        }

        return distanceTotal;
    }

    private static int GetDistance(char start, char end)
    {
        int distance = WAYPOINTS.IndexOf(start) - WAYPOINTS.IndexOf(end);

        if (distance <= 0)
            distance = 6 - Math.Abs(distance);

        return distance;
    }
}
