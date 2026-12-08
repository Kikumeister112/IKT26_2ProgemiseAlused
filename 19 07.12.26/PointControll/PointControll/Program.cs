using System;

class Program
{
    static void Main()
    {
        Console.Write("Sisesta oma vanus: ");

        // Kontrollime, kas sisend on korrektne täisarv
        if (int.TryParse(Console.ReadLine(), out int vanus))
        {
            // if/else tingimus
            if (vanus >= 18)
            {
                Console.WriteLine("Oled täisealine.");
            }
            else
            {
                Console.WriteLine("Oled alaealine.");
            }
        }
        else
        {
            Console.WriteLine("Viga: palun sisesta kehtiv number.");
        }

        Console.WriteLine("\nVajuta suvalist klahvi väljumiseks...");
        Console.ReadKey();
    }
}
