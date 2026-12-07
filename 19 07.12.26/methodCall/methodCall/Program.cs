using System;

namespace methodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");
            Console.WriteLine("1 - For loop");
            Console.WriteLine("2 - While loop");
            Console.WriteLine("3 - Liitmine");
            Console.WriteLine("4 - Vanuse küsimine");
            Console.Write("Teie valik (1-4): ");

            string valik = Console.ReadLine();

            if (valik == "1")
            {
                ForLoopExample();
            }
            else if (valik == "2")
            {
                WhileLoopExample();
            }
            else if (valik == "3")
            {
                AdditionExample();
            }
            else if (valik == "4")
            {
                AgeExample();
            }
            else
            {
                Console.WriteLine("Vigane valik! Palun sisesta number 1 kuni 4.");
            }
        }

        // 1. For loop meetod
        static void ForLoopExample()
        {
            Console.WriteLine("\n--- For Loop ---");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"Loenduri väärtus: {i}");
            }
        }

        // 2. While loop meetod
        static void WhileLoopExample()
        {
            Console.WriteLine("\n--- While Loop ---");
            int i = 1;
            while (i <= 5)
            {
                Console.WriteLine($"Loenduri väärtus: {i}");
                i++;
            }
        }

        // 3. Liitmise meetod
        static void AdditionExample()
        {
            Console.WriteLine("\n--- Liitmine ---");
            Console.Write("Sisesta esimene arv: ");
            double arv1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Sisesta teine arv: ");
            double arv2 = Convert.ToDouble(Console.ReadLine());

            double tulemus = arv1 + arv2;
            Console.WriteLine($"Summa on: {tulemus}");
        }

        // 4. Vanuse küsimise meetod
        static void AgeExample()
        {
            Console.WriteLine("\n--- Vanuse küsimine ---");
            Console.Write("Sisesta oma vanus: ");
            int vanus = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Sa oled {vanus} aastat vana.");
        }
    }
}
