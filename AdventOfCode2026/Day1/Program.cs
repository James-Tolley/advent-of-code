var lines = File.ReadAllLines("input.txt");

var counts = lines
    .CountBy(i => i)
    .OrderBy(g => g.Value)
    .ToArray();

var part1 = counts[^3..].Aggregate(1, (i, g) => i *= int.Parse(g.Key));
var part2 = counts[..3].Aggregate(1, (i, g) => i *= int.Parse(g.Key));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");
