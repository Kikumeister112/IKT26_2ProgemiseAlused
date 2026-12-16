namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Intro meetodi väljakutsumine parameetritega
            Intro("Mari", 25);
        }

        // Meetod, mis võtab vastu nime ja vanuse ning trükib need välja
        static void Intro(string name, int age)
        {
            Console.WriteLine($"Tere, minu nimi on {name} ja ma olen {age} aastat vana.");
        }
    }
}
