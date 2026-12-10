using Day10;
using Shared;
using System.Diagnostics;

var lines = File.ReadAllLines("input.txt");

var regions = ReadRegions(lines);

Console.WriteLine($"Found {regions.Count} regions");

var sw = Stopwatch.StartNew();
var total = SolvePart1(regions);
sw.Stop();
Console.WriteLine($"Product of region sums = {total}, ({sw.FormatPretty()})");

long SolvePart1(List<List<string>> regions)
{
    long total = 1;
    foreach (var region in regions)
    {
        char[][] input = [.. region.Select(s => s.ToCharArray())];
        var maze = new Maze(input);

        var starts = maze.Nodes.Where(n => n.Value == '@');
        var regionSum = starts.Sum(s => Maze.Solve(s).Count);

        total *= regionSum;
    }
    return total;
}

List<List<string>> ReadRegions(string[] lines)
{
    var regions = new List<List<string>>();
    var currentRegion = new List<string>();
    foreach (var line in lines)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            // start a new region
            if (currentRegion.Count > 0)
            {
                regions.Add(currentRegion);
            }
            currentRegion = new List<string>();
            continue;
        }

        currentRegion.Add(line);
    }
    regions.Add(currentRegion); // Add final region

    return regions;
}