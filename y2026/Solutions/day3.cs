using System.Reflection.Metadata;

namespace y2026
{

    public static class Day3
    {
        public static void Main(string[] args)
        {
            var input = Parse();
            Console.WriteLine("part1: " + CommonLogic(input, true));
            Console.WriteLine("part2: " + CommonLogic(input, false));
        }

        public static string CommonLogic(string[] instructions, bool part1)
        {
            int squares = 0;
            int rowLimit = instructions.Length;
            for (int row = 0; row < rowLimit; row++) 
            {
                int colLimit = instructions[row].Length;
                for (int col = 0; col < colLimit; col++)
                {
                    
                    if (instructions[row][col] == '.') continue;

                    for (int i = 1; i < instructions.Length; i++)
                    {
                        if (part1)
                        {
                            if (row + i >= instructions.Length) break;
                            if (col + i >= instructions[row].Length) break;
                            squares += Part1(instructions, row, col, i);
                        } 
                        else
                        {
                            squares += Part2(instructions, row, rowLimit, col, colLimit, i);
                        }
                    }
                }
            }
            return squares.ToString();
        }

        public static int Part1(string[] instructions, int row, int col, int i)
        {
            bool topright = instructions[row][col + i] == '#';
            bool bottomleft = instructions[row + i][col] == '#';
            bool bottomright = instructions[row + i][col + i] == '#';

            return (topright && bottomleft && bottomright) ? 1 : 0;
        }

        public static int Part2(string[] instructions, int row, int rowLimit, int col, int colLimit, int i)
        {
            int squares = 0;
            for (int offset = 0; offset < i; offset++)
            {
                if (row + offset >= rowLimit || 
                    row + i - offset < 0 || 
                    row + i - offset >= rowLimit ||
                    row + i >= rowLimit ||
                    col - offset < 0 ||
                    col + i - offset >= colLimit ||
                    col + i - 2 * offset < 0 || 
                    col + i - 2 * offset >= colLimit
                    ) continue;
                bool topright = instructions[row + offset][col + i - offset] == '#';
                bool bottomleft = instructions[row + i - offset][col - offset] == '#';
                bool bottomright = instructions[row + i][col + i - 2 * offset] == '#';

                if (topright && bottomleft && bottomright) squares++;                            
            }
            return squares;
        }

        public static string[] Parse()
        {
            string file = "../Input/day3.txt";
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