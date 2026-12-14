using System.Numerics;

namespace TileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            //kutsume meetodi nimega FileWordReader välja
            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    while(sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();

                        


                        //mida peaks tegema,et hakkaks kuvama faili sisu konsoolis
                        
                        Console.WriteLine(line + " " + line.Length);
                    }

                }
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
