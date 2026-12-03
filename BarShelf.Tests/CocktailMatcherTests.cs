using BarShelf.Core.Components;
using BarShelf.Core.Services;

namespace BarShelf.Tests;

public class CocktailMatcherTests
{
    [Fact]
    public void FindNearMatch_WhenOneIngredientMissing_ReturnsCocktail()
    {
        HashSet<String> pantry = ["white rum", "lime juice"];
        List<Cocktail> Cocktails = [];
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

        List<Match> results = CocktailMatcher.FindNearMatch(Cocktails, pantry);

        Assert.Contains(results, x => x.cocktail.name == "Mojito");

    }

    [Fact]
    public void FindFullMatch_WhenOneGarnishMissing_ReturnsCocktail()
    {
        HashSet<String> pantry = ["gin", "tonic"];
        List<Cocktail> Cocktails = [];
        Cocktails.Add(new Cocktail
        {
            id = 3,
            name = "Gin and Tonic",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "gin",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "tonic", type = Core.Components.Enums.IngredientCategory.Soda },
                new Ingredient { name = "lime",  type = Core.Components.Enums.IngredientCategory.Garnish }
            }
        });

        List<Cocktail> results = CocktailMatcher.FindFullMatch(Cocktails, pantry);

        Assert.Contains(results, x => x.name == "Gin and Tonic");

    }

    [Fact]
    public void FindFullMatch_WhenPantryEmpty_ReturnsEmpty()
    {
        HashSet<String> pantry = [];
        List<Cocktail> Cocktails = [];
        Cocktails.Add(new Cocktail
        {
            id = 3,
            name = "Gin and Tonic",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "gin",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "tonic", type = Core.Components.Enums.IngredientCategory.Soda },
                new Ingredient { name = "lime",  type = Core.Components.Enums.IngredientCategory.Garnish }
            }
        });

        List<Cocktail> results = CocktailMatcher.FindFullMatch(Cocktails, pantry);

        Assert.Empty(results);

    }

    [Fact]
    public void FindFullMatch_WhenNoIngredientsMissing_ReturnsCocktail()
    {
        HashSet<String> pantry = ["Redbull", "vodka"];
        List<Cocktail> Cocktails = [];
        Cocktails.Add(new Cocktail
        {
            id = 1,
            name = "Redbull Vodka",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "vodka",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "Redbull", type = Core.Components.Enums.IngredientCategory.Soda }
            }
        });

        List<Cocktail> results = CocktailMatcher.FindFullMatch(Cocktails, pantry);

        Assert.Contains(results, x => x.name == "Redbull Vodka");

    }

    [Fact]
    public void FindNearMatch_WhenOneIngredientMissing_ReturnsMissingIngredient()
    {
        HashSet<String> pantry = ["Redbull"];
        List<Cocktail> Cocktails = [];
        Cocktails.Add(new Cocktail
        {
            id = 1,
            name = "Redbull Vodka",
            ingredients = new HashSet<Ingredient>
            {
                new Ingredient { name = "vodka",   type = Core.Components.Enums.IngredientCategory.Liquour },
                new Ingredient { name = "Redbull", type = Core.Components.Enums.IngredientCategory.Soda }
            }
        });

        List<Match> results = CocktailMatcher.FindNearMatch(Cocktails, pantry);

        Assert.Contains(results, x => x.missing?.Any(n => n.name == "vodka") == true);

    }

    [Fact]
    public void FindNearMatch_WhenTwoIngredientMissing_ReturnsEmpty()
    {
        HashSet<String> pantry = ["white rum"];
        List<Cocktail> Cocktails = [];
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

        List<Match> results = CocktailMatcher.FindNearMatch(Cocktails, pantry);

        Assert.Empty(results);

    }


}
