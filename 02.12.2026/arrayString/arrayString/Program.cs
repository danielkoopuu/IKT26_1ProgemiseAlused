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
            Console.WriteLine("------------------------------");

            //näide 2 
            string[] city = { "tallinn", "Pariis", "rooma ", "london", " helsingi" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("euroopa linn" + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsooli . kui lisan, siis see tähendab , et 
            //muutuja on masiiv e array 
            Console.WriteLine("---------------------------------------");

            //näide
            Console.WriteLine("euroopa linn:" + city[2]);

            //näide 4
            //kasutada randomit ja kuvada konsoolis linna nimi
            
            Random random = new Random();

            int randomCity = random.Next(0, city.Length);

            Console.WriteLine(" Euroopa linn: " + city[randomCity]);

        }
    }
}
