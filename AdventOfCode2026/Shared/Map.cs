namespace Shared;

public class Map
{
    public static char[][] LoadFromFile(string filename)
    {
        return [.. File.ReadAllLines(filename).Select(s => s.ToCharArray())];
    }

    public static char[][] LoadFromString(string map)
    {
        return [.. map.Split(Environment.NewLine).Select(s => s.Trim().ToCharArray())];
    }

    public static void Draw(char[][] map)
    {
        for (var y = 0; y < map.Length; y++)
        {
            Console.WriteLine(new string(map[y]));
        }
        Console.WriteLine();
    }
}
