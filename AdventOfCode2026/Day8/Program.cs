using Day8;
using Shared;
using System.Diagnostics;

var input = File.ReadAllLines("input.txt");

var seed =  input[0].Split(": ")[1];
var start =  int.Parse(input[1].Split(": ")[1]);
var length =  int.Parse(input[2].Split(": ")[1]);

var sw = Stopwatch.StartNew();
var pwd = SolveBruteForce(seed, start, length);
sw.Stop();
Console.WriteLine($"Password: {pwd} ({sw.FormatPretty()})");

sw.Restart();
pwd = Solve(seed, start + 100000000000000, length);
sw.Stop();
Console.WriteLine($"Part 2 Password: {pwd} ({sw.FormatPretty()})");

// Brute part 1 solver. This does not scale
string SolveBruteForce(string seed, int start, int length)
{
    var pwd = seed;
    int n = 1;

    while (pwd.Length < start + length)
    {
        var append = new string(pwd.Substring(n-1, n).Reverse().ToArray());
        pwd = string.Concat(pwd, append);
        n++;
    }

    return pwd.Substring(start - 1, length);
}

string Solve(string seed, long start, int length)
{
    Node<char> rope = new Rope<char>(seed.AsMemory());

    var n = 0;
    while (rope.Length < start + length)
    {
        rope = rope.Concat(rope.Slice(n, n + 1).Reverse());
        n++;
    }

    rope = rope.Slice(start - 1, length);

    return new string(rope.ToArray());
}