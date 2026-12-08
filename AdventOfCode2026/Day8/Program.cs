using Shared;
using System.Diagnostics;

var input = File.ReadAllLines("input.txt");

var seed =  input[0].Split(": ")[1];
var start =  int.Parse(input[1].Split(": ")[1]);
var length =  int.Parse(input[2].Split(": ")[1]);

var sw = Stopwatch.StartNew();
var pwd = SolvePart1(seed, start, length);
sw.Stop();
Console.WriteLine($"Password: {pwd} ({sw.FormatPretty()})");

string SolvePart1(string seed, int start, int length)
{
    var pwd = seed;
    int n = 1;

    // There's no way it's this simple.
    while (pwd.Length < start + length)
    {
        var append = new string(pwd.Substring(n-1, n).Reverse().ToArray());
        pwd = string.Concat(pwd, append);
        n++;
    }

    Console.WriteLine(pwd);

    return pwd.Substring(start - 1, length);
}