namespace y2026
{

    public static class Day2
    {

        public static void Main(string[] args)
        {
            var input = Parse();
            Console.WriteLine("part1: " + Part1(input));
            Console.WriteLine("part2: " + Part2(input));
        }

        #region Instructions

        private static int Append(int num, int digit)
        {
            return 10 * num + digit;
        }

        private static int Multiply(int num, int digit)
        {
            return num * digit;
        }

        private static int Divide(int num, int digit)
        {
            return num / digit;
        }

        private static int Replace(int num, int oldDigit, int newDigit)
        {
            string newNum = num.ToString();
            newNum = newNum.Replace(oldDigit.ToString()[0], newDigit.ToString()[0]);
            return Convert.ToInt32(newNum);
        }

        private static int Oct(int num)
        {
            string oct = Convert.ToString(num, 8);
            return Convert.ToInt32(oct);
        }

        private static int Backspace(int num)
        {
            return num / 10;
        }

        private static int ParseInstructions(string instr, int num)
        {
            if (instr.Length == 1)
            {
                return Append(num, Convert.ToInt32(instr));
            }
            else if (instr[0] == '*')
            {
                return Multiply(num, Convert.ToInt32(instr[1].ToString()));
            }
            else if (instr[0] == '/')
            {
                return Divide(num, Convert.ToInt32(instr[1].ToString()));
            }
            else if (instr == "oct")
            {
                return Oct(num);
            }
            else if (instr == "bksp")
            {
                return Backspace(num);
            }
            else
            {
                // A->B
                var split = instr.Split("->");
                return Replace(num, Convert.ToInt32(split[0].ToString()), Convert.ToInt32(split[1].ToString()));
            }
        }

        #endregion

        #region Part1

        public static string Part1(string[] instructions)
        {
            HashSet<int> outcomes = [0];

            for (int index = 0; index < instructions.Length; index++)
            {
                outcomes.UnionWith(Part1Helper(instructions, 0, index, 0));
            }

            return outcomes.Sum().ToString();
        }

        private static HashSet<int> Part1Helper(string[] instructions, int num, int index, int depth)
        {
            if (depth == 3) return [];
            HashSet<int> ret = [];
            string instr = instructions[index];
            int newNum = ParseInstructions(instr, num);
            ret.Add(newNum);
            for (int i = 0; i < instructions.Length; i++)
            {
                ret.UnionWith(Part1Helper(instructions, newNum, i, depth + 1));
            }
            return ret;
        }

        #endregion

        #region Part2

        public static string Part2(string[] instructions)
        {
            HashSet<int> outcomes = [0];

            for (int index = 0; index < instructions.Length; index++)
            {
                Part2Helper(instructions, outcomes, 0, index);
            }

            return outcomes.Sum().ToString();
        }

        private static void Part2Helper(string[] instructions, HashSet<int> outcomes, int num, int index)
        {
            string instr = instructions[index];
            int newNum = ParseInstructions(instr, num);
            if (newNum >= 10_000 || outcomes.Contains(newNum)) return;
            outcomes.Add(newNum);
            for (int i = 0; i < instructions.Length; i++)
            {
                Part2Helper(instructions, outcomes, newNum, i);
            }
        }


        #endregion

        #region Parse Input

        public static string[] Parse()
        {
            string file = "../Input/day5.txt";
            if (File.Exists(file))
            {
                string line = File.ReadAllLines(file)[0];
                List<string> instructions = [];
                var split = line.Split(' ');
                foreach (string s in split)
                {
                    var n = s.Replace("[", string.Empty).Replace("]", string.Empty);
                    instructions.Add(n);
                }
                return instructions.ToArray();
            }
            else
            {
                throw new FileNotFoundException(file);
            }
        }
        #endregion
    }
}