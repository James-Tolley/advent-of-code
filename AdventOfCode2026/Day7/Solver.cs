namespace Day7
{
    /*
     * We can treat instructions as equations to find coord (x,y) given terms A,B,C
     * A is at x,y          => A = (x,y)
     * A is dx,dy from B    => A = B + (dx,dy) 
     *                      => A - B = (dx,dy)
     * A is between B and C => A = (B + C) / 2 
     *                      => 2A = (B + C)
     *                      => 2A - B - C = (0,0)
     *                      
     * Then use Guassian Elimination to collapse the equiations https://en.wikipedia.org/wiki/Gaussian_elimination
     */
    internal class Solver(string[] instructions)
    {
        private readonly string[] _instructions = instructions;

        public Point Find(string id)
        {

            SortedDictionary<string, Equation> seen = new();

            foreach (var i in _instructions)
            {
                var equation = Equation.Parse(i);

                // Guassian elimination
                while (equation.Terms.Count > 0)
                {
                    var term = equation.Terms.First();
                    if (!seen.TryGetValue(term.Key, out var eq2))
                    {
                        equation.Normalize();
                        seen[term.Key] = equation;
                        break;
                    }

                    // Eliminate the term
                    equation.Subtract(eq2, term.Value.Value);
                }
            }

            // Solve for target.
            var target = new Equation();
            target.Terms.Add(id, new(1));

            double x = 0; 
            double y = 0;
            foreach (var eq2 in seen)
            {
                if (target.Terms.TryGetValue(eq2.Key, out var factor))
                {
                    target.Subtract(eq2.Value, factor.Value);

                    // Adjust found coordinates
                    x += eq2.Value.Coords.X * factor.Value;
                    y += eq2.Value.Coords.Y * factor.Value;
                }
            }

            return new(x, y);
        }
    }

    public record struct Point(double X, double Y);


    public class Equation 
    {
        public static Equation Parse(string instruction)
        {
            var parts = instruction.Split(' ');
            string id = parts[0];
            char c = parts[2][0];

            var equation = new Equation();
           
            if (c == 'a') // at
            {
                equation.Terms[id] = new(1);
                string[] xy = parts[3].Split(',');
                equation.Coords = new(int.Parse(xy[0]), int.Parse(xy[1]));

                return equation;
            } 

            if (c == 'b') // between
            {
                equation.Terms[id] = new(2); // 2A
                equation.Terms[parts[3]] = new(-1); // -B
                equation.Terms[parts[5]] = new(-1); // -C
                equation.Coords = new(0, 0);

                return equation;
            }

            if (c == '+' || c == '-') //offset
            {
                equation.Terms[id] = new(1);
                equation.Terms[parts[4]] = new(-1); // -B
                var offset = parts[2].Split(',');
                equation.Coords = new(int.Parse(offset[0]), int.Parse(offset[1]));
                return equation;
            }

            throw new NotImplementedException($"Can't parse {instruction}");

        }

        // Divides the equation by the first value so the initial term coefficient is 1.
        public void Normalize()
        {
            var divisor = Terms.First().Value.Value; // God this is a mess.
            foreach (var term in Terms.Values)
            {
                term.Value = term.Value / divisor;
            }

            Coords = new(Coords.X / divisor, Coords.Y / divisor);
        }

        public void Subtract(Equation other, double factor)
        {
            foreach (var otherTerm in other.Terms)
            {
                Terms.TryGetValue(otherTerm.Key, out var termValue);
                var value = termValue?.Value ?? 0;
                value -= otherTerm.Value.Value * factor;

                if (Math.Abs(value) <= 0.00001)
                {
                    Terms.Remove(otherTerm.Key); // Cancelled it out.
                }
                else
                {
                    Terms[otherTerm.Key] = new(value);
                }
            }

            Coords = new(Coords.X - other.Coords.X * factor, Coords.Y - other.Coords.Y * factor);
        }

        // A = A:1, 2B = B:2, -C = C:-1 etc.
        public SortedDictionary<string, Term> Terms { get; } = [];
        public Point Coords { get; set; } = new(0, 0);
    }

    public class Term(double value)
    {
        public double Value { get; set; } = value;
    }

    

}
