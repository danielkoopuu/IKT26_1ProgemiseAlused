namespace METHODCALL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");
            //TEE MEETOD SAYHELLO JA SAYGOODBYE 
            //MÕLEMA MEEtodi sees on tekst , mis ütleb vastavalt 
            //hello ja goodbye 
            //peale seda tuleb meetod välja kutsuda 
            // Kutsume meetodid välja
            SayHello();
            SayGoodBye();
        }

        
        static void SayHello()
        {
            Console.WriteLine("Hello");
        }

        
        static void SayGoodBye()
        {
            Console.WriteLine("Goodbye");
        }
    }

    
}
