namespace BarShelf.Core.Components
{
    public class Cocktail
    {
        public required int id;

        public required string name;

        public string? description;

        public required HashSet<Ingredient> ingredients;

        public Glass? glass;
    }
}