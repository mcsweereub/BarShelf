using BarShelf.Core;
using BarShelf.Core.Components;
using BarShelf.Core.Services;
using BarShelf.Core.Data;

namespace BarShelf.App
{
    public static class Controller
    {

        public static void Setup()
        {
            ActionSelection();
        }

        public static void ActionSelection()
        {
            string? action = "";

            while (action is not null && !action.Equals("quit"))
            {
                Console.WriteLine("\nSelect Action: Add, Find, Quit");
                action = Console.ReadLine()?.ToLowerInvariant();

                switch (action)
                {
                    case "add":
                        Pantry.AddNewIngredients();
                        break;
                    case "find":
                        FindCocktails();
                        break;
                    default:
                        break;
                }
            }
        }

        public static void FindCocktails()
        {
            Console.WriteLine("\nFinding Cocktails...");
            List<Cocktail> fullMatch = CocktailMatcher.FindFullMatch();
            List<Match> nearMatch = CocktailMatcher.FindNearMatch();

            foreach (Cocktail f in fullMatch)
            {
                Console.WriteLine("\n" + f.name + " is able to be made");
            }

            foreach (Match f in nearMatch)
            {
                Console.Write("\n" + f.cocktail.name + " is almost able to be made but is missing: ");
                if(f.missing is null) continue;
                foreach( Ingredients i in f.missing)
                {
                    Console.Write(i.name + " ");
                }
            }
            Console.WriteLine();
        }
    }
}