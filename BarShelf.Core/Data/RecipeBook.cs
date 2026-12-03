using BarShelf.Core.Components;

namespace BarShelf.Core.Data
{
    public static class RecipeBook
    {
        public static List<Cocktail> Cocktails = [];

        public static void LoadRecipies()
        {
            Cocktails.Add( new Cocktail
                {
                    id = 1,
                    name = "RedBull Vodka",
                    ingredients = new HashSet<Ingredient>
                    {
                        new Ingredient
                        {
                            name = "redbull",
                            type = Core.Components.Enums.IngredientCategory.Soda

                        },
                        new Ingredient
                        {
                            name = "vodka",
                            type = Core.Components.Enums.IngredientCategory.Liquour
                        }
                    }
                }
            );

            
            Cocktails.Add( new Cocktail
                {
                    id = 2,
                    name = "Bourbon and Coke",
                    ingredients = new HashSet<Ingredient>
                    {
                        new Ingredient
                        {
                            name = "coke",
                            type = Core.Components.Enums.IngredientCategory.Soda

                        },
                        new Ingredient
                        {
                            name = "bourbon",
                            type = Core.Components.Enums.IngredientCategory.Liquour
                        }
                    }
                }
            );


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

            Cocktails.Add(new Cocktail
            {
                id = 4,
                name = "Cuba Libre",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "white rum", type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "coke",      type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredient { name = "lime",      type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 5,
                name = "Screwdriver",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "vodka",        type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "orange juice", type = Core.Components.Enums.IngredientCategory.Fruit }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 6,
                name = "Moscow Mule",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "vodka",       type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "ginger beer", type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredient { name = "lime",        type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 7,
                name = "Dark and Stormy",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "dark rum",    type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "ginger beer", type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredient { name = "lime",        type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 8,
                name = "Vodka Cranberry",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "vodka",           type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "cranberry juice", type = Core.Components.Enums.IngredientCategory.Fruit }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 9,
                name = "Whisky Ginger",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "whisky",     type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "ginger ale", type = Core.Components.Enums.IngredientCategory.Soda }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 10,
                name = "Paloma",
                ingredients = new HashSet<Ingredient>
                {
                    new Ingredient { name = "tequila",          type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredient { name = "grapefruit soda",  type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredient { name = "lime",             type = Core.Components.Enums.IngredientCategory.Garnish }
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

        }
    }
}