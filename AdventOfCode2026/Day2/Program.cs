long FollowRoute(string route)
{
    const string order = "roygbv";
    long total = 0;
    int idx = 0;

    foreach (var c in route)
    {
        int next = order.IndexOf(c);
        if (next < 0)
        {
            continue; // invalid char
        }

        int distance = next - idx;
        if (distance < 1)
        {
            distance += 6; //wrap
        }
        total += distance;
        idx = next;
    }

    return total;
}

long LongestRoute(string route)
{
    /*
     * Finding the longest route just means sorting it so that all distance 6s (r) are first, 
     * then all the distance 5s (v - which becomes distance 6 after the first),
     * then repeat for for the remaining letters.
     */
    const string priority = "rvbgyo"; 
    char[] routeArray = [.. route];
    routeArray.Sort((a, b) => priority.IndexOf(a) - priority.IndexOf(b));
    var newRoute = new string(routeArray);

    return FollowRoute(newRoute);
}

string route = File.ReadAllText("input.txt").Trim();

//part 1
var distance = FollowRoute(route);
Console.WriteLine(distance);

//part 2
var distance2 = LongestRoute(route);
Console.WriteLine(distance2);