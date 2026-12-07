namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var countries = new Dictionary<string, string>()
            {
                {"fi", "Finland" },
                {"se", "sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es ", "Spain" },

            };

            //küsi kasutajalt riigikoodi.
            //kui kood on sõnastikus, kuva vastava riigi nimi.
            //kui koodi ei leidu, kuva teade: "sellist riiki ei leitud."
            //kuva foreach-tsükliga kõik riigikoodid ja riikide nimed.
            Console.WriteLine("sisesada riigikood");
            string code = Console.ReadLine();

            //
            if (countries.ContainsKey(code))
            {
                Console.WriteLine("Riik on: " + countries[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei ole");
            }
        }
    }
}
