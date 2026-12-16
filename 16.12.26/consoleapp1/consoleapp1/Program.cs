namespace consoleapp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Meetodi kutsumine!");

            Console.WriteLine("Vali meetod:");
            Console.WriteLine("1 - ForLoop");
            Console.WriteLine("2 - WhileLoop");

            string valik = Console.ReadLine();

            if (valik == "1")
            {
                ForLoop();
            }
            else if (valik == "2")
            {
                WhileLoop();
            }
            else
            {
                Console.WriteLine("Vale valik!");
            }
        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Tere tulemast!");
            }
        }

        static void WhileLoop()
        {
            int i = 0;

            while (i < 3)
            {
                Console.WriteLine("Tere tulemast while loop!");
                i++;
            }
        }
    }
}