string[] input = File.ReadAllLines("input.txt");
var digger = new Digger(input);

// Part 1
var shovelNode = digger.Find("SHOVEL");
Console.WriteLine($"{shovelNode?.Id} at {shovelNode?.X},{shovelNode?.Y}");

// Part2
digger.FindAll();

class Digger(string[] instructions)
{
    private readonly string[] _instructions = instructions;
    public Dictionary<string, Node> Known { get; } = [];

    public Node? Find(string id)
    {
        if (Known.TryGetValue(id, out var value))
        {
            return value;
        }

        // If id requires cross referencing two instructions we're in trouble.
        var target = _instructions.FirstOrDefault(i => i.StartsWith($"{id} "));
        if (target == null)
        {
            return null;
        }

        return Parse(target);
    }

    // Find the coordinates of every id that can be found (some can't)
    public void FindAll()
    {
        int foundCount = 0;
        int nullCount = 0;
        foreach (var i in _instructions)
        {
            var found = Parse(i);
            if (found is null)
            {
                nullCount++;
            } else
            {
                foundCount++;
            }
        }

        Console.WriteLine($"Found {foundCount} out of {foundCount + nullCount} ids");
    }

    private Node? Parse(string instruction)
    {
        // [id] 'is' [location]
        var parts = instruction.Split(' ');
        string id = parts[0];

        // Check if we've already solved it
        if (Known.TryGetValue(id, out var value)) return value;

        char c = parts[2][0];

        var node = c switch
        {
            'a' => FindByCoords(id, parts[3]),
            '+' => FindByOffset(id, parts[2], parts[4]),
            '-' => FindByOffset(id, parts[2], parts[4]),
            'b' => FindBetween(id, parts[3], parts[5]),
            _ => throw new NotImplementedException($"Cannot parse {instruction}")
        };

        if (node is not null)
        {
            Known[id] = node.Value;
        }
        return node;
    }

    private Node FindByCoords(string id, string coords)
    {
        var xy = coords.Split(',');
        return new Node(id, int.Parse(xy[0]), int.Parse(xy[1]));
    }

    private Node? FindByOffset(string id, string offset, string fromId)
    {
        var offsets = offset.Split(',').Select(int.Parse).ToArray();
        var offsetNode = Find(fromId);
        if (offsetNode is null)
        {
            return null;
        }

        var node = new Node
        {
            Id = id,
            X = offsetNode.Value.X + offsets[0],
            Y = offsetNode.Value.Y + offsets[1]
        };
        return node;
    }

    private Node? FindBetween(string id, string fromId, string toId)
    {
        var from = Find(fromId);
        var to = Find(toId);

        if (from is null || to is null)
        {
            return null;
        }

        var node = new Node
        {
            Id = id,
            X = (from.Value.X + to.Value.X) / 2,
            Y = (from.Value.Y + to.Value.Y) / 2
        };
        return node;
    }
}

record struct Node(string Id, int X, int Y);