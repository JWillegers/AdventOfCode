namespace y2026
{

    public static class Day4
    {
        public static void Main(string[] args)
        {
            var input = Parse();
            Console.WriteLine("part1: " + Part1(input));
            Console.WriteLine("part2: " + Part2(input));
        }

        public static string Part1(string[] input)
        {
            int sum = 0;
            foreach (string line in input)
            {
                // line consists of only 1 character
                if (line.ToHashSet().Count == 1)
                {
                    sum += 1;
                    continue;
                }

                int instructions = 0;
                bool foundAnswer = false;
                while (!foundAnswer && instructions < line.Length)
                {
                    instructions++;
                    bool breakFor = false;
                    char[] substring = line[..instructions].ToCharArray();
                    // for each symbol in the instructions
                    for (int i = 0; i < instructions; i++)
                    {
                        // check if all further colors align
                        for (int j = i + instructions; j < line.Length; j += instructions)
                        {
                            if (line[j] == '?') continue;
                            if (substring[i] == '?') substring[i] = line[j];
                            else if (substring[i] != line[j]) breakFor = true;
                            if (breakFor) break;
                        }
                        if (breakFor) break;
                    }
                    if (!breakFor) foundAnswer = true;
                }
                sum += instructions;
            }
            return sum.ToString();
        }

        public static string Part2(string[] input)
        {
            string concat = "";
            foreach (string s in input) concat += s;
            return Part1([concat]);
        }

        public static string[] Parse()
        {
            string file = "../Input/day4.txt";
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