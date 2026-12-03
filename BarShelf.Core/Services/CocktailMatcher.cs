using BarShelf.Core.Components;
using BarShelf.Core.Data;
using static BarShelf.Core.Components.Enums.IngredientCategory;


namespace BarShelf.Core.Services
{
    public class CocktailMatcher
    {
        public static List<Cocktail> FindFullMatch(List<Cocktail> ct, HashSet<String> pantry)
        {
            List<Cocktail> results = [];

            foreach(Cocktail c in ct)
            {
                bool canMake = c.ingredients.All(n => pantry.Contains(n.name) || n.type == Garnish);
                if (canMake)
                {
                    results.Add(c);
                }
            }
            return results;
        }

        public static List<Match> FindNearMatch(List<Cocktail> ct, HashSet<String> pantry)
        {
            List<Match> match = [];

            foreach(Cocktail c in ct)
            {
                List<Ingredient> missing = c.ingredients.Where(n => !pantry.Contains(n.name) && n.type != Garnish).ToList();

                if(missing.Count() == 1)
                {
                    match.Add(new Match
                    {
                        cocktail = c,
                        missing = missing
                    });
                }
            }
            return match;
        }
    }
}