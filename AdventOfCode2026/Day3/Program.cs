using Shared;

var input = Map.LoadFromFile("input.txt");
Map.Draw(input);

int part1 = Counter.CountSquares(input);

Console.WriteLine(part1);

public static class Counter
{

    public static int CountSquares(char[][] map)
    {
        int count = 0;
        for (var y = 0; y < map.Length - 1; y++)
        {
            var row = map[y];

            for (var x = 0; x < row.Length - 1; x++)
            {
                if (map[y][x] != '#') continue;

                // Scan for top right corner
                for (var x2 = x + 1; x2 < row.Length; x2++)
                {
                    if (map[y][x2] != '#') continue;

                    // Check bottom corners
                    int d = x2 - x;
                    if ((y + d) >= map.Length) continue; // out of bounds

                    int y2 = y + d;
                    if (map[y2][x] == '#' && map[y2][x2] == '#')
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }
}