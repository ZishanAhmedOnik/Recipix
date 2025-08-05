namespace RecipeExtraction.Model
{
    public class Recipe
    {
        public string Name { get; set; } = "";
        public List<string> Ingredients { get; set; } = new();
        public List<string> Steps { get; set; } = new();
    }
}
