using Shared;
using System.Diagnostics;

var input = Map.LoadFromFile("input.txt");

Counter.CountSquares(input);
Counter.CountRotatedSquares(input);

public static class Counter
{

    public static void CountSquares(char[][] map)
    {
        var sw = Stopwatch.StartNew();

        int count = 0;
        for (var y = 0; y < map.Length - 1; y++)
        {
            var row = map[y];

            for (var x = 0; x < row.Length - 1; x++)
            {
                // Find top left corner
                if (map[y][x] != '#') continue;

                // Find top right corner
                // Limit x search to as much map height as we have left.
                var maxX = Math.Min(x + map.Length - y, row.Length);

                for (var x2 = x + 1; x2 < maxX; x2++)
                {
                    if (map[y][x2] != '#') continue;

                    // Check bottom corners
                    int y2 = y + x2 - x;
                    if (map[y2][x] == '#' && map[y2][x2] == '#')
                    {
                        count++;
                    }
                }
            }
        }

        sw.Stop();
        Console.WriteLine($"Found {count} squares in {Time.FormatTicks(sw.ElapsedTicks)}");
    }

    public static void CountRotatedSquares(char[][] map)
    {
        var sw = Stopwatch.StartNew();

        int count = 0;
        for (var y = 0; y < map.Length - 1; y++)
        {
            var row = map[y];

            for (var x = 0; x < row.Length - 1; x++)
            {
                if (map[y][x] != '#') continue;

                // Find the next # that is to the right and below this one.
                var remainingHeight = map.Length - y;

                for (var y2 = y; y2 < map.Length - 1; y2++)
                {
                    // Limit x search to as much map height as we have left.
                    var maxX2 = Math.Min(x + map.Length - y2, map[y2].Length);
                    for (var x2 = x + 1; x2 < maxX2; x2++) 
                    {
                        if (map[y2][x2] != '#') continue;

                        var dx = x2 - x;
                        var dy = y2 - y;

                        (int x3, int y3) = (x2 - dy, y2 + dx); // continue clockwise right from point 2 
                        (int x4, int y4) = (x - dy, y + dx); // anticlockwise from start

                        if (y3 >= map.Length || x4 < 0) continue;

                        if (map[y3][x3] == '#' && map[y4][x4] == '#') 
                        {
                            count++;
                        }

                    }
                }
            }
        }

        Console.WriteLine($"Found {count} rotated squares in {Time.FormatTicks(sw.ElapsedTicks)}");
    }
}