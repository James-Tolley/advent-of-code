using Day9;
using Shared;
using System.Diagnostics;

//var map = Map.LoadFromString(@"...#..
//......
//F...F.
//L..7..
//......
//...#..");

var map = Map.LoadFromFile("input.txt");

var solver = new PcbSolver(map);
var sw = Stopwatch.StartNew();
solver.Solve();
sw.Stop();
solver.Draw();
var printTime = solver.CalculatePrintTime();
Console.WriteLine($"Print time: {printTime}us. Solved in {sw.FormatPretty()}");

