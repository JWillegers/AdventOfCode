static void Main(string[] args)
{
    string file = "../Input/day1.txt";
    if (File.Exists(file))
    {
        string[] lines = File.ReadAllLines(file);
    }
    else
    {
        throw new FileNotFoundException(file);
    }
}