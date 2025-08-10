namespace MealMind.API.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public int PrepTimeMinutes { get; set; }
        public List<string> Ingredients { get; set; } = new();
        public string Instructions { get; set; } = string.Empty;
    }
}