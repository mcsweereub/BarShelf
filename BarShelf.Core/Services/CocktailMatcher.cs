using BarShelf.Core.Components;
using BarShelf.Core.Data;
using static BarShelf.Core.Components.Enums.IngredientCategory;


namespace BarShelf.Core.Services
{
    public class CocktailMatcher
    {
        public static List<Cocktail> Cocktails = RecipeBook.Cocktails;

        public static List<Cocktail> FindFullMatch()
        {
            List<Cocktail> results = [];

            foreach(Cocktail c in Cocktails)
            {
                bool canMake = c.ingredients.All(n => Pantry.items.Contains(n.name) || n.type == Garnish);
                if (canMake)
                {
                    results.Add(c);
                }
            }
            return results;
        }

        public static List<Match> FindNearMatch()
        {
            List<Match> match = [];

            foreach(Cocktail c in Cocktails)
            {
                List<Ingredients> missing = c.ingredients.Where(n => !Pantry.items.Contains(n.name)).ToList();
                if (missing.Count() == 1)
                {
                    match.Add(new Match
                    {
                        cocktail = c,
                        missing = missing
                    });
                }
                else
                {

                    int garnCount = missing.Count(m => m.type == Garnish);

                    if((missing.Count() - garnCount) == 1)
                    {
                        match.Add(new Match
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