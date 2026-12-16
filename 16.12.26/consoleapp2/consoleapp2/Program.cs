namespace consoleapp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("kirjutab faili läbi konsooli!");

            string filepath = " C:\\Users\\opilane\\Desktop/writetofile.txt" +
                "" +
                "";
            string input = Console.ReadLine();

            File.WriteAllText(filepath, input);
        }
    }
}
