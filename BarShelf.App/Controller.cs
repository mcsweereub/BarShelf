using BarShelf.Core;
using BarShelf.Core.Components;

namespace BarShelf.App
{
    public static class Controller
    {
        public static HashSet<String> Pantry = new HashSet<string>{"coke", "redbull", "vodka", "gin", "tonic"};
        public static List<Cocktail> Cocktails = [];

        public static void Setup()
        {
            RecipeBook.LoadRecipies();
            Cocktails = RecipeBook.Cocktails;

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
                        AddNewIngredients();
                        break;
                    case "find":
                        FindCocktails();
                        break;
                    default:
                        break;
                }
            }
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
                    Pantry.Add(item.ToLower());
                }
            }

            Console.WriteLine("\nYour Pantry:");
            foreach(string thing in Pantry)
            {
                Console.Write(thing + " ");
            }
            Console.WriteLine();
        }

        public static void FindCocktails()
        {
            Console.WriteLine("\nFinding Cocktails...");
            List<Cocktail> fullMatch = FindFullMatch();
            List<Matches> nearMatch = FindNearMatch();

            foreach (Cocktail f in fullMatch)
            {
                Console.WriteLine("\n" + f.name + " is able to be made");
            }

            foreach (Matches f in nearMatch)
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

        public static List<Cocktail> FindFullMatch()
        {
            List<Cocktail> results = [];

            foreach(Cocktail c in Cocktails)
            {
                bool canMake = c.ingredients.All(n => Pantry.Contains(n.name) || n.type == Core.Components.Enums.IngredientCategory.Garnish);
                if (canMake)
                {
                    results.Add(c);
                }
            }
            return results;
        }

        public static List<Matches> FindNearMatch()
        {
            List<Matches> match = [];

            foreach(Cocktail c in Cocktails)
            {
                List<Ingredients> missing = c.ingredients.Where(n => !Pantry.Contains(n.name)).ToList();
                if (missing.Count() == 1)
                {
                    match.Add(new Matches
                    {
                        cocktail = c,
                        missing = missing
                    });
                }
                else
                {
                    int garnCount = 0;
                    foreach(var m in missing)
                    {
                        if(m.type == Core.Components.Enums.IngredientCategory.Garnish)
                        {
                            garnCount++;
                        }
                    }

                    if((missing.Count() - garnCount) == 1)
                    {
                        match.Add(new Matches
                        {
                            cocktail = c,
                            missing = missing
                        });
                    }
                }
            }
            return match;
        }
    }
}