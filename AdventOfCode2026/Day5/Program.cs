
// input is so small I'm going to be lazy and not even attempt to parse the instructions
var input = "[5] [*7] [*6] [1->9] [oct] [bksp] [9] [/2] [0->8]".Split(' ');

Console.WriteLine(Part1(input));

// 3 presses from 9 buttons is 9^3 = 729 combinations (order matters)
int Part1(string[] instructions)
{
    int total = 0;
    HashSet<int> seen = new();

    // lazy - brute force
    foreach (var instruction1 in instructions)
    {
        foreach (var instruction2 in instructions)
        {
            foreach (var instruction3 in instructions)
            {
                int value = 0;
                value = Execute(value, instruction1);
                value = Execute(value, instruction2);
                value = Execute(value, instruction3);

                if (seen.Contains(value)) continue;
                seen.Add(value);
                total += value;
            }
        }
    }

    return total;
}

static int Execute(int value, string instruction)
{
    return instruction switch
    {
        "[5]" => value == 0 ? 5 : int.Parse(value.ToString() + "5"),
        "[*7]" => value * 7,
        "[*6]" => value * 6,
        "[1->9]" => int.Parse(value.ToString().Replace('1', '9')),
        "[oct]" => int.Parse(Convert.ToString(value, 8)),
        "[bksp]" => value <= 9 ? 0 : int.Parse(value.ToString()[..^1]),
        "[9]" => value == 0 ? 9 : int.Parse(value.ToString() + "9"),
        "[/2]" => value /= 2,
        "[0->8]" => int.Parse(value.ToString().Replace('0', '8')),
        _ => throw new NotImplementedException(nameof(instruction))
    };
}