namespace arrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple!");

            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "london", "Helsingi");
            //masiiv e array on muutuja , kus on mitu väärtust sees 

            Console.WriteLine("Euroopa linn: " + cities.Item4);
        }
    }
}
