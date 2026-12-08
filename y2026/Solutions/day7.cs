using System.Reflection.Metadata.Ecma335;

namespace y2026
{
    public class Instruction(string keyP, List<string> valuesP)
    {
        public string key = keyP;
        public List<string> values = valuesP;
    }


    public static class Day7
    {
        public static void Main(string[] args)
        {
            var input = Parse();
            var locations = Part1(input);
            //Console.WriteLine("part1: " + locations["SHOVEL"][0] + "," + locations["SHOVEL"][1]);
            Console.WriteLine("part2: " + Part2(input, locations));
        }

        public static Dictionary<string, int[]> Part1(List<Instruction> input)
        {
            Dictionary<string, int[]> locations = [];
            int changes;
            do
            {
                changes = 0;
                foreach (Instruction instruction in input)
                {
                    string key = instruction.key;
                    List<string> value = instruction.values;
                    if (locations.ContainsKey(key)) continue;

                    if (value[1] == "at")
                    {
                        var raw = value[2].Split(',');
                        locations[key] = [Convert.ToInt32(raw[0]), Convert.ToInt32(raw[1])];
                        changes++;
                    }
                    else if (value[1] == "between")
                    {
                        if (locations.TryGetValue(value[2], out int[]? value1) && locations.TryGetValue(value[4], out int[]? value2))
                        {
                            int x = (value1[0] + value2[0]) / 2;
                            int y = (value1[1] + value2[1]) / 2;
                            locations[key] = [x, y];
                            changes++;
                        }
                    }
                    else if (locations.TryGetValue(value.Last(), out int[]? value1))
                    {
                        // _ is [cord] from _
                        var raw = value[1].Split(',');
                        int x = value1[0] + Convert.ToInt32(raw[0]);
                        int y = value1[1] + Convert.ToInt32(raw[1]);
                        locations[key] = [x, y];
                        changes++;
                    }

                }
            } while (changes > 0);

            return locations;
        }

        // https://www.reddit.com/r/adventofcode/comments/1yez2i0/2026_day_7_part_2_why_your_solution_for_part_2/
        public static string Part2(List<Instruction> input, Dictionary<string, int[]> locations)
        {
            int changes;
            do
            {
                changes = 0;
                foreach (Instruction instruction in input)
                {
                    string key = instruction.key;
                    List<string> value = instruction.values;
                    if (value[1] == "at")
                    {
                        continue;
                    }
                    else if (value[1] == "between")
                    {
                        bool foundKey = locations.TryGetValue(key, out int[]? value0);
                        bool found1 = locations.TryGetValue(value[2], out int[]? value1);
                        bool found2 = locations.TryGetValue(value[4], out int[]? value2);

                        if (foundKey && found1 && found2)
                        {
                            continue;
                        }

                        if (found1 && found2)
                        {
                            int x = (value1[0] + value2[0]) / 2;
                            int y = (value1[1] + value2[1]) / 2;
                            locations[key] = [x, y];
                            changes++;
                        }
                        else if (foundKey && found1)
                        {
                            int difX = value1[0] - value0[0];
                            int difY = value1[1] - value0[1];
                            locations[value[4]] = [value0[0] - difX, value0[1] - difY];
                            changes++;
                        }
                        else if (foundKey && found2)
                        {
                            int difX = value2[0] - value0[0];
                            int difY = value2[1] - value0[1];
                            locations[value[2]] = [value0[0] - difX, value0[1] - difY];
                            changes++;
                        }
                    }
                    else
                    {
                        // _ is [cord] from _
                        if (locations.ContainsKey(key) && locations.ContainsKey(value.Last())) continue;

                        var raw = value[1].Split(',');
                        if (locations.TryGetValue(value.Last(), out int[]? value1))
                        {

                            int x = value1[0] + Convert.ToInt32(raw[0]);
                            int y = value1[1] + Convert.ToInt32(raw[1]);
                            locations[key] = [x, y];
                            changes++;
                        }
                        else if (locations.TryGetValue(key, out int[]? value0))
                        {
                            int x = value0[0] - Convert.ToInt32(raw[0]);
                            int y = value0[1] - Convert.ToInt32(raw[1]);
                            locations[value.Last()] = [x, y];
                            changes++;
                        }
                    }
                }
            } while (!locations.ContainsKey("X") && changes > 0);

            // foreach (var (key, value) in locations)
            // {
            //     Console.WriteLine(key + ": (" + value[0] + ", " + value[1] + ")");
            // }

            //return "";
            return locations["X"][0] + "," + locations["X"][1];
        }

        public static List<Instruction> Parse()
        {
            string file = "../Input/day7.txt";
            if (File.Exists(file))
            {
                string[] lines = File.ReadAllLines(file);
                List<Instruction> ret = [];
                foreach (var line in lines)
                {
                    var split = line.Split(" ");
                    List<string> list = [];
                    for (int i = 1; i < split.Length; i++)
                    {
                        list.Add(split[i]);
                    }
                    ret.Add(new Instruction(split[0], list));
                }
                return ret;
            }
            else
            {
                throw new FileNotFoundException(file);
            }
        }
    }
}