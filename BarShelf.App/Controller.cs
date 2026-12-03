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
            RecipeBook.LoadRecipies();
            ActionSelection();
        }

        public static void ActionSelection()
        {
            string? action = "";

            while (action is not null && !action.Equals("quit"))
            {
                Console.WriteLine("\nSelect Action: Add, Find, Buy, Quit");
                action = Console.ReadLine()?.ToLowerInvariant();

                switch (action)
                {
                    case "add":
                        AddNewIngredients();
                        break;
                    case "find":
                        FindCocktails();
                        break;
                    case "buy":
                        FindEffectiveIngredient();
                        break;
                    default:
                        break;
                }
            }
        }

        public static void FindCocktails()
        {
            Console.WriteLine("\nFinding Cocktails...");
            List<Cocktail> fullMatch = CocktailMatcher.FindFullMatch(RecipeBook.Cocktails, Pantry.items);
            List<Match> nearMatch = CocktailMatcher.FindNearMatch(RecipeBook.Cocktails, Pantry.items);

            foreach (Cocktail f in fullMatch)
            {
                Console.WriteLine("\n" + f.name + " is able to be made");
            }

            foreach (Match f in nearMatch)
            {
                Console.Write("\n" + f.cocktail.name + " is almost able to be made but is missing: ");
                if(f.missing is null) continue;
                foreach(Ingredient i in f.missing)
                {
                    Console.Write(i.name + " ");
                }
            }
            Console.WriteLine();
        }

        public static void AddNewIngredients()
        {
            string? item = "";
            
            Console.WriteLine("Add to Pantry: type done to close");
            while (item is not null && !item.Equals("done"))
            {
                item = Console.ReadLine()?.ToLowerInvariant();

                if (item is not null && !item.Equals("") && !item.Equals("done"))
                {
                    Pantry.AddIngredient(item);
                }
            }

            Console.WriteLine("\nYour Pantry:");
            foreach(string thing in Pantry.items)
            {
                Console.Write(thing + " ");
            }
            Console.WriteLine();
        }

        public static void FindEffectiveIngredient()
        {
            var best = IngredientQuerier.FindEffective(RecipeBook.Cocktails, Pantry.items);

            Console.WriteLine("The ingredient to unlock the most cocktails is: " + best.ingredient.name);
            Console.WriteLine("This will unlock: ");
            foreach(Cocktail c in best.Cocktails){
                Console.Write(c.name + " ");
            }
            Console.WriteLine();
        }
    }
}