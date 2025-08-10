using Microsoft.AspNetCore.Mvc;
using MealMind.API.Models;

namespace MealMind.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MealPlansController : ControllerBase
    {
        // Same sample recipes as before
        private static List<Recipe> _recipes = new()
        {
            new Recipe { Id = 1, Name = "Spaghetti Carbonara", Cost = 4.50m, PrepTimeMinutes = 20, Ingredients = new() { "spaghetti", "eggs", "bacon", "parmesan" }, Instructions = "Cook pasta, fry bacon, mix with eggs and cheese" },
            new Recipe { Id = 2, Name = "Chicken Stir Fry", Cost = 5.20m, PrepTimeMinutes = 15, Ingredients = new() { "chicken breast", "vegetables", "soy sauce", "rice" }, Instructions = "Stir fry chicken and vegetables, serve with rice" },
            new Recipe { Id = 3, Name = "Bean Toast", Cost = 2.10m, PrepTimeMinutes = 5, Ingredients = new() { "bread", "baked beans", "butter" }, Instructions = "Toast bread, heat beans, serve" },
            new Recipe { Id = 4, Name = "Egg Fried Rice", Cost = 3.30m, PrepTimeMinutes = 12, Ingredients = new() { "rice", "eggs", "soy sauce", "vegetables" }, Instructions = "Cook rice, scramble eggs, mix together" }
        };

        [HttpPost("generate")]
        public ActionResult<MealPlan> GenerateMealPlan([FromBody] MealPlanRequest request)
        {
            // Simple algorithm: pick random recipes that fit the budget
            var selectedRecipes = new List<Recipe>();
            var remainingBudget = request.Budget;
            var random = new Random();

            // Try to fill the week with recipes
            for (int day = 0; day < request.DaysCount && remainingBudget > 0; day++)
            {
                var affordableRecipes = _recipes.Where(r => r.Cost <= remainingBudget).ToList();
                if (!affordableRecipes.Any()) break;

                var selectedRecipe = affordableRecipes[random.Next(affordableRecipes.Count)];
                selectedRecipes.Add(selectedRecipe);
                remainingBudget -= selectedRecipe.Cost;
            }

            var mealPlan = new MealPlan
            {
                Id = 1,
                Budget = request.Budget,
                Recipes = selectedRecipes,
                TotalCost = selectedRecipes.Sum(r => r.Cost)
            };

            return Ok(mealPlan);
        }

        [HttpGet("{id}/shopping-list")]
        public ActionResult<List<string>> GetShoppingList(int id)
        {
            // For now, just return all ingredients from our sample recipes
            // In real version, this would come from the saved meal plan
            var allIngredients = _recipes
                .SelectMany(r => r.Ingredients)
                .Distinct()
                .OrderBy(i => i)
                .ToList();

            return Ok(allIngredients);
        }
    }
}