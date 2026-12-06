namespace y2026
{

    public static class Day6
    {
        public static void Main(string[] args)
        {
            var input = Parse();
            var connections = CreateConnections(input);
            var matrix = CreateMatrix(connections);
            Console.WriteLine("part1: " + Part1(matrix));
            Console.WriteLine("part2: " + Part2(matrix));
        }

        #region Build Matrix

        public static Dictionary<int, HashSet<int>> CreateConnections(string[] input)
        {
            Dictionary<int, HashSet<int>> connections = [];
            foreach (var line in input)
            {
                var dash = line.Split('-');
                var comma = dash[1].Split(',');
                int source = Convert.ToInt32(dash[0]);
                if (!connections.ContainsKey(source))
                {
                    connections[source] = [];
                }

                foreach (string value in comma)
                {
                    int dest = Convert.ToInt32(value);
                    if (!connections.ContainsKey(dest))
                    {
                        connections[dest] = [];
                    }

                    connections[source].Add(dest);
                    connections[dest].Add(source);
                }
            }


            return connections;
        }

        public static List<List<int>> CreateMatrix(Dictionary<int, HashSet<int>> connections)
        {
            List<List<int>> matrix = [];
            // find a corner
            foreach (var (key, value) in connections)
            {
                if (value.Count == 2)
                {
                    matrix.Add([key]);
                    break;
                }
            }

            // top left half of the matrix
            do
            {
                int max = matrix.Count;
                for (int i = 0; i < max; i++)
                {
                    // for the first element find its right neighbour
                    if (i == 0)
                    {
                        var elem = matrix[i].Last();
                        foreach (var neighbour in connections[elem])
                        {
                            if (connections[neighbour].Count <= 3)
                            {
                                if (matrix[i].Count == 1 || neighbour != matrix[i][^2])
                                {
                                    matrix[i].Add(neighbour);
                                    break;
                                }
                            }
                        }
                    }
                    // for all elements: find its bottom neighbour
                    if (i + 1 == max)
                    {
                        foreach (var neighbour in connections[matrix[i][0]])
                        {
                            if (connections[neighbour].Count <= 3)
                            {
                                if (matrix.Count == 1)
                                {
                                    if (!matrix[0].Contains(neighbour))
                                    {
                                        matrix.Add([neighbour]);
                                        break;
                                    }
                                }
                                else if (matrix[i - 1][0] != neighbour)
                                {
                                    matrix.Add([neighbour]);
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        var set1 = connections[matrix[i][^2]];
                        var set2 = connections[matrix[i + 1].Last()];
                        var setI = set1.Intersect(set2);
                        foreach (var element in setI)
                        {
                            if (!matrix[i].Contains(element))
                            {
                                matrix[i + 1].Add(element);
                                break;
                            }
                        }

                    }
                }
            } while (connections[matrix.Last()[0]].Count > 2);
            // while bottom left element is not a corner
            if (connections[matrix[0].Last()].Count > 2)
            {
                throw new Exception("Failed asserting top right corner");
            }

            // bottom right half of the matrix
            int min = 0;
            do
            {
                for (int i = min; i < matrix.Count; i++)
                {
                    // for all elements: find its bottom neighbour
                    if (i + 1 == matrix.Count)
                    {
                        if (matrix[i].Count == matrix[i - 1].Count) break;
                        foreach (var neighbour in connections[matrix[i].Last()])
                        {
                            if (connections[neighbour].Count <= 3)
                            {
                                if (matrix[i].Count == 1)
                                {
                                    if (!matrix[i - 1].Contains(neighbour))
                                    {
                                        matrix[i].Add(neighbour);
                                        break;
                                    }
                                }
                                else if (matrix[i][^2] != neighbour)
                                {
                                    matrix[i].Add(neighbour);
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        var set1 = (i == min) ? connections[matrix[i].Last()] : connections[matrix[i][^2]];
                        var set2 = connections[matrix[i + 1].Last()];
                        var setI = set1.Intersect(set2);
                        foreach (var element in setI)
                        {
                            if (!matrix[i].Contains(element))
                            {
                                matrix[i + 1].Add(element);
                                break;
                            }
                        }

                    }
                }
                min++;
            } while (connections[matrix.Last().Last()].Count > 2);
            // while bottom right element is not a corner



            return matrix;
        }

        #endregion

        #region Find Solutions

        public static int Part1(List<List<int>> matrix)
        {
            int i = matrix.Count / 2;
            return matrix[i][i];
        }

        public static string Part2(List<List<int>> matrix)
        {
            var (r1, c1) = FindCord(matrix, 1); //47,30
            var (r2, c2) = FindCord(matrix, 2); //56,35
            var (r6, c6) = FindCord(matrix, 2026); //??,??

            int newRow;
            int newCol;
            int r1known = 47;
            int c1known = 30;
            int expectedRowDifference = 56 - r1known;
            int expectedColDifference = 35 - c1known;


            if (r2 - r1 == expectedRowDifference)
            {
                if (c2 - c1 == expectedColDifference)
                {
                    /* 
                    (0, 0) (0, 1)
                    (1, 0) (1, 1)
                    */
                    newRow = r1known + (r6 - r1);
                    newCol = c1known + (c6 - c1);
                }
                else
                {
                    /* 
                    (0, 1) (0, 0) 
                    (1, 1) (1, 0) 
                    */
                    newRow = r1known + (r6 - r1);
                    newCol = c1known - (c6 - c1);
                }
            }
            else if (r2 - r1 == -expectedRowDifference)
            {
                if (c2 - c1 == expectedColDifference)
                {
                    /*
                    (1, 0) (1, 1)
                    (0, 0) (0, 1)
                    */
                    newRow = r1known - (r6 - r1);
                    newCol = c1known + (c6 - c1);
                }
                else
                {
                    /*
                    (1, 1) (1, 0) 
                    (0, 1) (0, 0) 
                    */
                    newRow = r1known - (r6 - r1);
                    newCol = c1known - (c6 - c1);
                }
            }
            else if (r2 - r1 == expectedColDifference)
            {
                if (c2 - c1 == expectedRowDifference)
                {
                    /* 
                    (0, 0) (1, 0)
                    (0, 1) (1, 1)
                    */
                    newRow = r1known + (c6 - c1);
                    newCol = c1known + (r6 - r1);
                }
                else
                {
                    /* 
                    (1, 0) (0, 0) 
                    (1, 1) (0, 1) 
                    */
                    newRow = r1known - (c6 - c1);
                    newCol = c1known + (r6 - r1);
                }
            }
            else if (c2 - c1 == expectedRowDifference)
            {
                /*
                (0, 1) (1, 1)
                (0, 0) (1, 0)
                */
                newRow = r1known + (c6 - c1);
                newCol = c1known - (r6 - r1);
            }
            else
            {
                /*
                (1, 1) (0, 1) 
                (1, 0) (0, 0) 
                */
                newRow = r1known - (c6 - c1);
                newCol = c1known - (r6 - r1);
            }

            return newRow + "," + newCol;
        }

        public static (int, int) FindCord(List<List<int>> matrix, int id)
        {
            for (int row = 0; row < matrix.Count; row++)
            {
                if (matrix[row].Contains(id))
                {
                    int col = matrix[row].IndexOf(id);
                    return (row, col);
                }
            }
            return (-1, -1);
        }

        #endregion


        public static string[] Parse()
        {
            string file = "../Input/day6.txt";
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