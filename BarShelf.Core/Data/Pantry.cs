using BarShelf.Core.Components;

namespace BarShelf.Core.Data
{
    public class Pantry
    {
        public static HashSet<String> items = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {"coke", "redbull", "vodka", "gin", "tonic"};

        public static void AddIngredient(string item)
        {
            Pantry.items.Add(item);
        }


    }
}