using Shared;
using System.Diagnostics;

var input = Map.LoadFromFile("input.txt");

Counter.CountSquares(input);
Counter.CountRotatedSquares(input);
Counter.CountRotatedSquares2(input);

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
        Console.WriteLine($"Found {count} squares in {sw.FormatPretty()}");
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
                for (var y2 = y; y2 < map.Length - 1; y2++)
                {
                    var dy = y2 - y;
                    if (x < dy) break; // not enough room left for point 4.

                    // Limit x search to as much map height as we have left.
                    var maxX2 = Math.Min(x + map.Length - y2, map[y2].Length);
                    for (var x2 = x+1; x2 < maxX2; x2++) 
                    {
                        if (map[y2][x2] != '#') continue;

                        var dx = x2 - x;
                        
                        (int x3, int y3) = (x2 - dy, y2 + dx); // continue clockwise right from point 2 
                        (int x4, int y4) = (x - dy, y + dx); // anticlockwise from start

                        if (map[y3][x3] == '#' && map[y4][x4] == '#') 
                        {
                            count++;
                        }

                    }
                }
            }
        }
        sw.Stop();
        Console.WriteLine($"Found {count} rotated squares in {sw.FormatPretty()}");
    }

    public static void CountRotatedSquares2(char[][] map)
    {
        var sw = Stopwatch.StartNew();

        // Build a list of just the trees. 
        var trees = new List<(int x, int y)>();
        for (var y = 0; y < map.Length; y++)
        {
            for (var x = 0; x < map.Length; x++)
            {
                if (map[y][x] == '#')
                {
                    trees.Add((x, y));
                }
            }
        }

        int count = 0;
        for (var i = 0; i < trees.Count; i++)
        {
            var tree = trees[i];
            var (x, y) = tree;

            for (var j = i + 1; j < trees.Count; j++)
            {
                var next = trees[j];
                if (next.x <= x) continue; // trees are already in y order.

                var (x2, y2) = next;
                var dy = y2 - y;
                var dx = x2 - x;

                if (x < dy) break; // no room for point 4

                (int x3, int y3) = (x2 - dy, y2 + dx); // continue clockwise right from point 2 
                (int x4, int y4) = (x - dy, y + dx); // anticlockwise from start
                if (y3 >= map[0].Length) continue;

                if (map[y3][x3] == '#' && map[y4][x4] == '#')
                {
                    count++;
                }
            }
        }
        sw.Stop();
        Console.WriteLine($"Found {count} rotated squares (with index) in {sw.FormatPretty()}");
    }
}