namespace MealMind.API.Models
{
    public class MealPlan
    {
        public int Id { get; set; }
        public decimal Budget { get; set; }
        public List<Recipe> Recipes { get; set; } = new();
        public decimal TotalCost { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class MealPlanRequest
    {
        public decimal Budget { get; set; }
        public int DaysCount { get; set; } = 7;
    }
}