using BarShelf.Core.Components;
using static BarShelf.Core.Components.Enums.IngredientCategory;

namespace BarShelf.Core.Services
{
    public class IngredientQuerier
    {

        public static (Ingredient ingredient, List<Cocktail> Cocktails) FindEffective(List<Cocktail> ct, HashSet<String> pantry)
        {
            var results = ct
            .Select(x => (Cocktail: x, Ingredient: x.ingredients
            .Where(n => !pantry.Contains(n.name) && n.type != Garnish).ToList()))
            .Where(m => m.Ingredient.Count == 1 )
            .GroupBy(x => x.Ingredient[0].name)
            .OrderByDescending(x => x.Count())
            .First();
                
            return (results.First().Ingredient[0], results.Select(x => x.Cocktail).ToList());
        }
    }
}