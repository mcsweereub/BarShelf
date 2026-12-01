using BarShelf.Core.Components;

namespace BarShelf.Core.Data
{
    public static class RecipeBook
    {
        public static List<Cocktail> Cocktails = new List<Cocktail>{};

        public static void LoadRecipies()
        {
            Cocktails.Add( new Cocktail
                {
                    id = 1,
                    name = "RedBull Vodka",
                    ingredients = new HashSet<Ingredients>
                    {
                        new Ingredients
                        {
                            name = "redbull",
                            type = Core.Components.Enums.IngredientCategory.Soda

                        },
                        new Ingredients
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
                    ingredients = new HashSet<Ingredients>
                    {
                        new Ingredients
                        {
                            name = "coke",
                            type = Core.Components.Enums.IngredientCategory.Soda

                        },
                        new Ingredients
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
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "gin",   type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "tonic", type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredients { name = "lime",  type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 4,
                name = "Cuba Libre",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "white rum", type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "coke",      type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredients { name = "lime",      type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 5,
                name = "Screwdriver",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "vodka",        type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "orange juice", type = Core.Components.Enums.IngredientCategory.Fruit }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 6,
                name = "Moscow Mule",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "vodka",       type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "ginger beer", type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredients { name = "lime",        type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 7,
                name = "Dark and Stormy",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "dark rum",    type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "ginger beer", type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredients { name = "lime",        type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 8,
                name = "Vodka Cranberry",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "vodka",           type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "cranberry juice", type = Core.Components.Enums.IngredientCategory.Fruit }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 9,
                name = "Whisky Ginger",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "whisky",     type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "ginger ale", type = Core.Components.Enums.IngredientCategory.Soda }
                }
            });

            Cocktails.Add(new Cocktail
            {
                id = 10,
                name = "Paloma",
                ingredients = new HashSet<Ingredients>
                {
                    new Ingredients { name = "tequila",          type = Core.Components.Enums.IngredientCategory.Liquour },
                    new Ingredients { name = "grapefruit soda",  type = Core.Components.Enums.IngredientCategory.Soda },
                    new Ingredients { name = "lime",             type = Core.Components.Enums.IngredientCategory.Garnish }
                }
            });

        }
    }
}