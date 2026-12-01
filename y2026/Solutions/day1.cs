namespace y2026
{

    public static class Day1
    {
        public static void Main(string[] args)
        {
            var input = Parse();
            var count = Count(input);
            Console.WriteLine("part1: " + Part1(count));
            Console.WriteLine("part2: " + Part2(count));
        }

        public static Dictionary<int, int> Count(List<int> input)
        {
            Dictionary<int, int> count = [];
            foreach (var num in input)
            {
                if (count.ContainsKey(num))
                {
                    count[num] += 1;
                }
                else
                {
                    count[num] = 1;
                }
            }
            return count;
        }

        public static string Part1(Dictionary<int, int> count)
        {
            var ordered = count.OrderByDescending(x => x.Value);
            var result = 1;
            int i = 0;
            foreach (var (key, value) in ordered)
            {
                if (i >= 3) break;

                result *= key;

                i += 1;
            }

            return result.ToString();
        }

        public static string Part2(Dictionary<int, int> count)
        {
            var ordered = count.OrderBy(x => x.Value);
            var result = 1;
            int i = 0;
            foreach (var (key, value) in ordered)
            {
                if (i >= 3) break;

                result *= key;

                i += 1;
            }

            return result.ToString();
        }

        public static List<int> Parse()
        {
            string file = "../Input/day1.txt";
            List<int> id = [];
            if (File.Exists(file))
            {
                string[] lines = File.ReadAllLines(file);
                foreach (var line in lines)
                {
                    try
                    {
                        id.Add(Convert.ToInt32(line));
                    }
                    catch (FormatException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
            }
            else
            {
                throw new FileNotFoundException(file);
            }
            return id;
        }
    }
}