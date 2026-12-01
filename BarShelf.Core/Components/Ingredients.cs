using BarShelf.Core.Components.Enums;

namespace BarShelf.Core.Components
{
    public class Ingredients
    {

        public required string name;

        public string? description;

        public string? preperation;

        public required IngredientCategory type; 

        public Boolean isRequired;

        public Amount amount;

    }
}