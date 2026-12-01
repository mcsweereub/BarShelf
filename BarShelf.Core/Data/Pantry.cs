using BarShelf.Core.Components;

namespace BarShelf.Core.Data
{
    public class Pantry
    {
        public static HashSet<String> items = ["coke", "redbull", "vodka", "gin", "tonic"];

        public static void AddNewIngredients()
        {
            string? item = "";
            
            Console.WriteLine("Add to Pantry: type done to close");
            while (item is not null && !item.Equals("done"))
            {
                item = Console.ReadLine()?.ToLowerInvariant();

                if (item is not null && !item.Equals("") && !item.Equals("done"))
                {
                    Pantry.items.Add(item);
                }
            }

            Console.WriteLine("\nYour Pantry:");
            foreach(string thing in items)
            {
                Console.Write(thing + " ");
            }
            Console.WriteLine();
        }


    }
}