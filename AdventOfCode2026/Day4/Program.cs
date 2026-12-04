
using Shared;
using System.Diagnostics;

var lines = File.ReadAllLines("input.txt");

var sw = Stopwatch.StartNew();
var part1Total = lines.Sum(SequenceSolver.FindLength);
sw.Stop();

Console.WriteLine($"Sum of sequence lengths: {part1Total} in {Time.FormatTicks(sw.ElapsedTicks)}");


var wholeCode = string.Join(null, lines);
sw.Restart();
var part2Total = SequenceSolver.FindLength(wholeCode);
sw.Stop();
Console.WriteLine($"Whole code sequence length: {part2Total} in {Time.FormatTicks(sw.ElapsedTicks)}");


public static class SequenceSolver
{
    public static int FindLength(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return 0;
        }

        for (var i = 1; i <= code.Length; i++)
        {
            var sequence = code[..i];
            if (SequenceMatch(sequence.ToCharArray()))
            {
                return i;
            }
        }

        return code.Length;

        bool SequenceMatch(char[] sequence)
        {
            var chunks = code.Chunk(sequence.Length);

            foreach (var chunk in chunks)
            {
                for (var j = 0; j < chunk.Length; j++)
                {
                    if (chunk[j] == sequence[j] || chunk[j] == '?') continue;
                    if (sequence[j] == '?')
                    {
                        // Replace '?' in the sequence with this character.
                        sequence[j] = chunk[j];
                        continue;
                    }
                    return false;
                }
            }
            return true;
        }
    }
}