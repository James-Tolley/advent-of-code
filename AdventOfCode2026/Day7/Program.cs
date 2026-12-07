string[] input = File.ReadAllLines("input.txt");

Part1(input);

static void Part1(string[] instructions)
{
    var known = new Dictionary<string, Node>();
    // If shovel requires cross referencing two instructions we're in trouble.
    var shovel = instructions.Single(i => i.StartsWith("SHOVEL "));

    var shovelNode = Parse(shovel);
    Console.WriteLine($"{shovelNode.Id} at {shovelNode.X},{shovelNode.Y}");

    
    Node Parse(string instruction)
    {
        // [id] 'is' [location]
        var parts = instruction.Split(' ');
        string id = parts[0];

        // Check if we've already solved it
        if (known.TryGetValue(id, out var value)) return value;

        char c = parts[2][0];

        if (c == 'a') // at
        {
            // x is at [x,y]
            var coords = parts[3].Split(',');
            var node = new Node(id, int.Parse(coords[0]), int.Parse(coords[1]));
            known[id] = node;
            return node;
        }
        // else, do some digging (ha!)
        if (c == '+' || c == '-') // offset
        {
            var offsets = parts[2].Split(',').Select(int.Parse).ToArray();
            var offsetFrom = parts[4];
            var fromInstruction = instructions.Single(i => i.StartsWith($"{offsetFrom} "));
            var offsetNode = Parse(fromInstruction);

            var node = new Node
            {
                Id = id,
                X = offsetNode.X + offsets[0],
                Y = offsetNode.Y = offsetNode.Y + offsets[1]
            };
            known[id] = node;
            return node;
        }
        if (c == 'b') // between
        {
            var id1 = parts[3];
            var id2 = parts[5];

            var instruction1 = instructions.Single(i => i.StartsWith($"{id1} "));
            var instruction2 = instructions.Single(i => i.StartsWith($"{id2} "));

            var node1 = Parse(instruction1);
            var node2 = Parse(instruction2);

            var node = new Node
            {
                Id = id,
                X = (node1.X + node2.X) / 2,
                Y = (node1.Y + node2.Y) / 2
            };
            known[id] = node;
            return node;
        }

        throw new NotImplementedException($"Cannot parse {instruction}");
    }
}

record struct Node(string Id, int X, int Y);