namespace y2026
{

    public static class Day2
    {
        private static readonly Dictionary<char, int> waypoints = new() { { 'r', 1 }, { 'o', 2 }, { 'y', 3 }, { 'g', 4 }, { 'b', 5 }, { 'v', 6 } };

        public static void Main(string[] args)
        {
            var input = Parse();
            Console.WriteLine("part1: " + Part1(input));
            Console.WriteLine("part2: " + Part2(input));
        }

        public static string Part1(string instructions)
        {
            char current = 'r';
            int count = 0;
            foreach (char i in instructions)
            {
                if (i == current)
                {
                    count += 6;
                }
                else if (waypoints[i] > waypoints[current])
                {
                    count += waypoints[i] - waypoints[current];
                }
                else
                {
                    count += 6 - waypoints[current];
                    count += waypoints[i];
                }
                current = i;
            }
            return count.ToString();
        }

        public static string Part2(string instructions)
        {
            // first do all red instructions
            int count = 6 * instructions.Count(f => f == 'r');
            count += CheckNextChar(instructions, 'v');
            count += CheckNextChar(instructions, 'b');
            count += CheckNextChar(instructions, 'g');
            count += CheckNextChar(instructions, 'y');
            count += CheckNextChar(instructions, 'o');

            return count.ToString();
        }

        public static int CheckNextChar(string instructions, char c)
        {
            if (instructions.Contains(c))
            {
                int count = 5;
                count += 6 * (instructions.Count(f => f == c) - 1);
                return count;
            }
            else
            {
                // offset for not jumping to violet
                return -1;
            }
        }

        public static string Parse()
        {
            string file = "../Input/day2.txt";
            if (File.Exists(file))
            {
                string[] lines = File.ReadAllLines(file);
                return lines[0];
            }
            else
            {
                throw new FileNotFoundException(file);
            }
        }
    }
}