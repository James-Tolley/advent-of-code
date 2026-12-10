namespace Day10
{
    public class Maze
    {
        public List<Node> Nodes { get; } = [];

        public Maze(char[][] map)
        {
            for (var y = 0; y < map.Length; y++)
            {
                Node? prev = null; // minor optimisation to avoid searching for west neighbour when we've just used it.
                for (var x = 0; x < map[y].Length; x++)
                {
                    if (map[y][x] == '#')
                    {
                        prev = null;
                        continue; // wall
                    }

                    var node = new Node(x, y, map[y][x]);

                    // Link north and west neighbours.
                    // Skip east and south as we'll link them when we get to them.
                    var north = Nodes.FirstOrDefault(n => n.X == x && n.Y == y - 1);
                    if (north != null)
                    {
                        north.Neighbours.Add(node);
                        node.Neighbours.Add(north);
                    }
                    if (prev != null)
                    {
                        prev.Neighbours.Add(node);
                        node.Neighbours.Add(prev);
                    }

                    Nodes.Add(node);
                    prev = node;
                }
            }
        }

        /// <summary>
        ///     Solves a maze using BFS.
        /// </summary>
        /// <remarks>Guarantees shortest path. Does not require weights or heuristics</remarks>
        public static List<Node> Solve(Node start)
        {
            var queue = new Queue<Node>();
            var visited = new HashSet<Node>();

            queue.Enqueue(start);
            visited.Add(start);

            while (queue.TryDequeue(out var current))
            {
                if (current.Value == 'S')
                {
                    // goal reached
                    return ReconstructPath(start, current);
                }

                foreach (var neighbour in current.Neighbours)
                {
                    if (visited.Contains(neighbour))
                    {
                        continue;
                    }
                    visited.Add(neighbour);
                    neighbour.Parent = current;
                    queue.Enqueue(neighbour);
                }
            }

            return []; // no path
        }

        private static List<Node> ReconstructPath(Node start, Node? current)
        {
            List<Node> path = [];
            while (current != null && current != start)
            {
                path.Add(current);
                current = current.Parent;
            }

            path.Reverse();
            return path;
        }
    }

    public class Node(int x, int y, char value)
    {
        public List<Node> Neighbours { get; } = [];

        public Node? Parent { get; set; }
        public int X { get; } = x;
        public int Y { get; } = y;
        public char Value { get; } = value;
    }
}