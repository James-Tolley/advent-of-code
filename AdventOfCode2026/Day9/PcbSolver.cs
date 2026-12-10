namespace Day9
{
    public class PcbSolver
    {
        private readonly Cell[][] _map;

        public PcbSolver(char[][] map) => _map = [.. map.Select(r => r.Select(c => new Cell(c)).ToArray())];

        public void Draw()
        {
            for (var y = 0; y < _map.Length; y++)
            {
                for (var x = 0; x < _map[y].Length; x++)
                {
                    Console.Write(_map[y][x].Char);
                }
                Console.WriteLine();
            }
        }

        public void DrawExits()
        {
            for (var y = 0; y < _map.Length; y++)
            {
                for (var x = 0; x < _map[y].Length; x++)
                {
                    Console.Write(_map[y][x].PossibleExitCount);
                }
                Console.WriteLine();
            }
        }

        public long CalculatePrintTime()
        {
            long printTime = 0;
            for (var y = 0; y < _map.Length; y++)
            {
                for (var x = 0; x < _map[y].Length; x++)
                {
                    var cell = _map[y][x];
                    if (cell.Char == '.' || cell.Char == '#') continue;

                    long baseCost = cell.Char switch
                    {
                        'L' => 11,
                        '|' => 2,
                        'J' => 13,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        _ => throw new NotSupportedException($"No cost defined for {cell.Char}")
                    };

                    long factor = 1 + y + (1000 * x);
                    printTime += checked(baseCost * factor);
                }
            }
            return printTime;
        }

        public Cell[][] Solve()
        {
            for (var y = 0; y < _map.Length; y++)
            {
                for (var x = 0; x < _map[y].Length; x++)
                {
                    TryUpdateCell(x, y);
                }
            }

            return _map;
        }

        private void TryUpdateCell(int x, int y)
        {
            var stack = new Stack<(int x, int y)>();
            stack.Push((x, y));

            while (stack.TryPop(out var c))
            {
                if (c.x < 0 || c.y < 0 || c.y >= _map.Length || c.x >= _map[y].Length)
                {
                    continue; // out of bounds
                }

                var cell = _map[c.y][c.x];
                var exits = CalculateExits(c.x, c.y);
                if (exits.Count(-1) == 3)
                {
                    // If 3 are blocked, all are
                    exits = [-1, -1, -1, -1];
                }

                if (!cell.Exits.SequenceEqual(exits))
                {
                    cell.Exits = exits;
                    cell.CheckExits();
                    if (cell.PossibleExitCount <= 2)
                    {
                        cell.Char = GetChar(cell.Exits);
                    }

                    stack.Push((c.x + 1, c.y));
                    stack.Push((c.x - 1, c.y));
                    stack.Push((c.x, c.y + 1));
                    stack.Push((c.x, c.y - 1)); ;
                }
            }


        }

        public int[] CalculateExits(int x, int y)
        {
            var cell = _map[y][x];
            if (cell.Char != '.')
            {
                return GetExits(cell); // Assume this is correct
            }

            // otherwise attempt to calculate from neighbours
            int[] exits = [.. cell.Exits];

            if (y == 0)
            {
                exits[ExitTypes.N] = -1;
            }
            else
            {
                var n = GetExits(_map[y - 1][x]);
                exits[ExitTypes.N] = n[ExitTypes.S];
            }

            if (y >= _map.Length - 1)
            {
                exits[ExitTypes.S] = -1;
            }
            else
            {
                var n = GetExits(_map[y + 1][x]);
                exits[ExitTypes.S] = n[ExitTypes.N];
            }

            if (x == 0)
            {
                exits[ExitTypes.W] = -1;
            }
            else
            {
                var n = GetExits(_map[y][x - 1]);
                exits[ExitTypes.W] = n[ExitTypes.E];
            }

            if (x >= _map[y].Length - 1)
            {
                exits[ExitTypes.E] = -1;
            }
            else
            {
                var n = GetExits(_map[y][x + 1]);
                exits[ExitTypes.E] = n[ExitTypes.W];
            }

            return exits;
        }

        private static int[] GetExits(Cell cell)
        {
            return cell.Char switch
            {
                'L' => [1, 1, -1, -1],
                '|' => [1, -1, 1, -1],
                'J' => [1, -1, -1, 1],
                '-' => [-1, 1, -1, 1],
                'F' => [-1, 1, 1, -1],
                '7' => [-1, -1, 1, 1],
                '#' => [-1, -1, -1, -1],
                _ => cell.Exits
            };
        }

        private static char GetChar(int[] exits)
        {
            if (exits[ExitTypes.N] == 1)
            {
                if (exits[ExitTypes.E] == 1) return 'L';
                if (exits[ExitTypes.S] == 1) return '|';
                if (exits[ExitTypes.W] == 1) return 'J';
            }
            if (exits[ExitTypes.S] == 1)
            {
                if (exits[ExitTypes.E] == 1) return 'F';
                if (exits[ExitTypes.W] == 1) return '7';
            }
            if (exits[ExitTypes.W] == 1)
            {
                if (exits[ExitTypes.E] == 1) return '-';
            }
            if (exits.SequenceEqual(ExitTypes.None)) return '#';
            throw new NotSupportedException($"{string.Join(',', exits)}");
        }
    }


    public static class ExitTypes
    {
        public const int N = 0;
        public const int E = 1;
        public const int S = 2;
        public const int W = 3;

        public static int[] None { get; } = [-1, -1, -1, -1];

        public static int[] Unknown { get; } = [0, 0, 0, 0];
    }


    public class Cell(char c)
    {
        public char Char { get; set; } = c;

        public int[] Exits { get; set; } = [0, 0, 0, 0]; // -1 = no, 1 = yes, 0 = maybe

        public int PossibleExitCount => Exits.Count(e => e >= 0);
        public int DefiniteExitCount => Exits.Count(e => e > 0);

        public void CheckExits()
        {
            if (PossibleExitCount == 1)
            {
                // There are no exits
                Exits = [.. ExitTypes.None];
            }
            else if (DefiniteExitCount == 2)
            {
                // All possible exits are not exits
                for (var i = 0; i < 4; i++)
                {
                    if (Exits[i] == 0)
                    {
                        Exits[i] = -1;
                    }
                }
            }
            else if (PossibleExitCount == 2)
            {
                // Possible exits are definitely exits
                for (var i = 0; i < 4; i++)
                {
                    if (Exits[i] == 0)
                    {
                        Exits[i] = 1;
                    }
                }
            }
        }
    }
}