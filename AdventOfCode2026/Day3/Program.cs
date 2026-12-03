using Shared;

var input = Map.LoadFromFile("input.txt");

Map.Draw(input);

int part1 = Counter.CountSquares(input);
int part2 = Counter.CountRotatedSquares(input);

Console.WriteLine($"Squares: {part1}");
Console.WriteLine($"Rotated Squares {part2}");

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

    public static int CountRotatedSquares(char[][] map)
    {
        int count = 0;
        for (var y = 0; y < map.Length - 1; y++)
        {
            var row = map[y];

            for (var x = 0; x < row.Length - 1; x++)
            {
                if (map[y][x] != '#') continue;

                // Find the next # that is to the right and below this one.
                for (var y2 = y; y2 < row.Length; y2++)
                {
                    var row2 = map[y2];
                    for (var x2 = x + 1; x2 < row2.Length; x2++) 
                    {
                        if (x == x2 && y == y2) continue;
                        if (map[y2][x2] != '#') continue;

                        var dx = x2 - x;
                        var dy = y2 - y;

                        (int x3, int y3) = (x2 - dy, y2 + dx); // continue clockwise right from point 2 
                        (int x4, int y4) = (x - dy, y + dx); // anticlockwise from start

                        if (y3 >= map.Length || y4 >= map.Length || x3 < 0 || x4 < 0) continue;

                        if (map[y3][x3] == '#' && map[y4][x4] == '#') 
                        {
                            Console.WriteLine($"Square found: [({x},{y}), ({x2},{y2}), ({x3},{y3}), ({x4},{y4})]");
                            count++;
                        }

                    }
                }

                
            }
        }

        return count;
    }
}