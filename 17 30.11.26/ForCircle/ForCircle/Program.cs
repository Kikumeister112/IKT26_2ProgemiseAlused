namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ring");

            double radius;
            double thickness = 0.4;
            char symbol = '*';

            do
            {
                Console.WriteLine("Enter radius");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0)
                {
                    Console.WriteLine("Radius must be positive number");
                    double ymbermoot = 2 * Math.PI * radius;
                    Console.WriteLine("");

                    //Ringi ümbermõõt ja pindala vaja välja arvutada 
                     
                }

                

        }
    }
}
