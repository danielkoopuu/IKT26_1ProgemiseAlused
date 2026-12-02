namespace forlooparray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Vaja teha array H, e, l, l, o
            char[] letters = { 'H', 'e', 'l', 'l', 'o' };

            // Kasuta for loopi iga tähe välja printimisel 
            for (int i = 0; i < letters.Length; i++)
            {
                Console.WriteLine(letters[i]);
            }
        }
    }
}
