namespace y2026
{

    public static class Day8
    {
        public static void Main(string[] args)
        {
            var input = Parse();
            Console.WriteLine("part1: " + Part1(input));
            Console.WriteLine("part2: " + Part2(input));
        }

        public static string Part1(string[] input)
        {
            string seed = input[0].Split(" ")[1];
            int start = Convert.ToInt32(input[1].Split(" ")[2]);
            int len = Convert.ToInt32(input[2].Split(" ")[2]);
            int n = 1;
            while (seed.Length < start + len)
            {
                var sub = seed.Substring(n - 1, n).ToCharArray();
                Array.Reverse(sub);
                string rev = new(sub);
                seed += rev;
                n++;
            }
            return seed.Substring(start - 1, len);
        }

        public static string Part2(string[] input)
        {
            long target = 100_000_000_000_000 + Convert.ToInt32(input[1].Split(" ")[2]);
            long old = input[0].Split(" ")[1].Length;
            long n = input[0].Split(" ")[1].Length;
            int i = 1;
            while (n < target)
            {
                old = n;
                n += i;
                i++;
            }
            Console.WriteLine(old);
            Console.WriteLine(i);
            Console.WriteLine(target - old);
            return "";
        }

        public static string[] Parse()
        {
            string file = "../Input/day8.txt";
            if (File.Exists(file))
            {
                string[] lines = File.ReadAllLines(file);
                return lines;
            }
            else
            {
                throw new FileNotFoundException(file);
            }
        }
    }
}