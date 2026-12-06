using Shared;
using System.Diagnostics;

var lines = File.ReadAllLines("input.txt");

var sw = Stopwatch.StartNew();
var centre = Part1(lines);
sw.Stop();
Console.WriteLine($"Center node = {centre} ({sw.FormatPretty()})");

static string Part1(string[] instructions)
{
    var graph = new Graph();
    graph.Load(instructions);
    graph.CalcualateBoundaryDistances();

    return graph.Nodes.MaxBy(x => x.Value.BoundaryDistance).Key;
}

class Graph 
{
    public void Load(string[] instructions)
    {
        Nodes.Clear();

        foreach (var i in instructions)
        {
            var segments = i.Split("-");
            var id = segments[0];
            var neighbours = segments[1].Split(",");

            if (!Nodes.TryGetValue(id, out var node))
            {
                node = new Node(id);
                Nodes.Add(id, node);
            }

            foreach (var n in neighbours)
            {
                if (!Nodes.TryGetValue(n, out var neighbour))
                {
                    neighbour = new Node(n);
                    Nodes.Add(n, neighbour);
                }

                node.Neighbours.Add(neighbour);
                neighbour.Neighbours.Add(node);
            }
        }
    }

    public void CalcualateBoundaryDistances()
    {
        // Walk the graph from each boundary
        foreach (var node in Nodes.Values.Where(n => n.Neighbours.Count < 4))
        {
            Console.WriteLine($"{node.Id} is a boundary node");
            node.BoundaryDistance = 0;
            Walk(node);
        }

        static void Walk(Node current)
        {
            int distance = current.BoundaryDistance + 1;
            foreach (var n in current.Neighbours)
            {
                if (n.Neighbours.Count < 4) continue; // hit a boundary

                if (n.BoundaryDistance > distance)
                {
                    // Found a shorter route.
                    n.BoundaryDistance = current.BoundaryDistance + 1;
                    Walk(n);
                }
            }
        }
    }

    public Dictionary<string, Node> Nodes { get; } = [];

}


class Node(string id)
{
    public HashSet<Node> Neighbours = new();
    public string Id { get; } = id;
    public int BoundaryDistance { get; set; } = int.MaxValue;
}