namespace animal_method
{
    class Program
    {
        static void Main()
        {
           
            string[] animalname = { "koer", "kass", "janes", "sipelgasiil", "lendorav" };

            string longestAnimal = animalname[0];
            int maxLength = GetLength(animalname[0]);

            
            for (int i = 0; i < animalname.Length; i++)
            {
                int currentLength = GetLength(animalname[i]);
                Console.WriteLine($"{animalname[i]} pikkus on {currentLength} tähemärki.");

                
                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                    longestAnimal = animalname[i];
                }
            }

            
            Console.WriteLine($"\nKõige pikem loomanimi on: {longestAnimal}");
        }

       
        public static int GetLength(string name)
        {
            return name.Length;
        }
    }
}
