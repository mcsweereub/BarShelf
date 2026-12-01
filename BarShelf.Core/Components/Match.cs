using BarShelf.Core.Components;

namespace BarShelf.Core
{
    public class Match
    {
        public required Cocktail cocktail;
        
        public List<Ingredients>? missing;

    }
}