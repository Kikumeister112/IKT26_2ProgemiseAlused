namespace ifElsemETHODcALL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //teha meetod nimega Bike ja kutsuda see main meetodis välja
            //Bike meetodis kuvab kirja, et see on bike või midagi muud
            bike();
        }

        static void bike()
        {
            Console.WriteLine("kui tahad, siis kirjuta bike");
            string input = Console.ReadLine();

            if (input == "bike")
            {
                Console.WriteLine("see on bike");
            }
            else
            {
                Console.WriteLine("see ei ole bike");
            }
        }
    }
}
