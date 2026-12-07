using Day7;
using Shared;
using System.Diagnostics;

string[] input = File.ReadAllLines("input.txt");

// Part 1
var digger = new Digger(input);
var sw = Stopwatch.StartNew();
var shovelNode = digger.Find("SHOVEL");
sw.Stop();
Console.WriteLine($"{shovelNode?.Id} at {shovelNode?.X},{shovelNode?.Y} ({sw.FormatPretty()})");

// Part 2
var solver = new Solver(input);
sw.Restart();
var x = solver.Find("X");
sw.Stop();
Console.WriteLine($"X at {x.X},{x.Y} ({sw.FormatPretty()})");

