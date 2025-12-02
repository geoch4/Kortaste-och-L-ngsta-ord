namespace Kortaste_och_Längsta_ord
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // 1. Skapa en lista
            List<string> words = new List<string>();// Skapar en tom lista där vi ska lagra orden

            // 2. Be användaren mata in 5 ord
            for (int i = 0; i < 5; i++) // Loopar 5 gånger (vi vill ha 5 ord)
            {
                Console.Write("Skriv ett ord: ");
                words.Add(Console.ReadLine()); // Lägger till ordet i listan
            }

            // 3. Hitta kortaste ordet
            string shortest = words  // Utgår från listan
                .OrderBy(w => w.Length)  // Sorterar listan enligt ordets längd (kortast först)
                .First();                    // Tar det första ordet = kortaste ordet

            // 4. Hitta längsta ordet
            string longest = words   // Utgår från listan igen
                .OrderByDescending(w => w.Length) // Sorterar längsta först
                .First();  // Tar det första ordet = längsta ordet

            // 5. Skriv ut resultat
            Console.WriteLine($"Kortaste ordet: {shortest}"); // Skriver ut kortaste ordet
            Console.WriteLine($"Längsta ordet: {longest}"); // Skriver ut längsta ordet
        }
    }
}
    


//3.Kortaste och Längsta Ord
//Givet en lista med ord, skriv ut det kortaste och längsta ordet.
// 💡 Tips: Använd.Sort() eller LINQ med .OrderBy().