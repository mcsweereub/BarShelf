using BarShelf.Core.Components;
using BarShelf.Core.Services;

namespace BarShelf.Tests;

public class IngredientQuerierTests
{
    [Fact]
    public void FindEffectiveIngredient_WhenOneOption_ReturnsIngredient()
    {
        HashSet<String> pantry = ["white rum", "lime juice"];
        List<Cocktail> Cocktails = [];
        Cocktails.Add(new Cocktail
        {
            id = 13,
            name = "Blue Mojito",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "white rum",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "Lemon juice",  type = Core.Components.Enums.IngredientCategory.Fruit },
                new Ingredient { name = "soda water",  type = Core.Components.Enums.IngredientCategory.Soda },
                new Ingredient { name = "mint",        type = Core.Components.Enums.IngredientCategory.Garnish }
            }
        });
        Cocktails.Add(new Cocktail
        {
            id = 11,
            name = "Mojito",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "white rum",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "lime juice",  type = Core.Components.Enums.IngredientCategory.Fruit },
                new Ingredient { name = "soda water",  type = Core.Components.Enums.IngredientCategory.Soda },
                new Ingredient { name = "mint",        type = Core.Components.Enums.IngredientCategory.Garnish }
            }
        });
        Cocktails.Add(new Cocktail
        {
            id = 12,
            name = "Yellow Mojito",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "white rum",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "lime juice",  type = Core.Components.Enums.IngredientCategory.Fruit },
                new Ingredient { name = "soda water",  type = Core.Components.Enums.IngredientCategory.Soda },
                new Ingredient { name = "mint",        type = Core.Components.Enums.IngredientCategory.Garnish }
            }
        });

        var results = IngredientQuerier.FindEffective(Cocktails, pantry);
        Assert.Equal("soda water", results.ingredient.name);
        Assert.Contains(results.Cocktails, x => x.name == "Mojito");
        Assert.Contains(results.Cocktails, x => x.name == "Yellow Mojito");
    }
}
