using Microsoft.AspNetCore.Mvc;
using MealMind.API.Models;

namespace MealMind.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        // Sample data - we'll replace with database later
        private static List<Recipe> _recipes = new()
        {
            new Recipe
            {
                Id = 1,
                Name = "Spaghetti Carbonara",
                Cost = 4.50m,
                PrepTimeMinutes = 20,
                Ingredients = new() { "spaghetti", "eggs", "bacon", "parmesan" },
                Instructions = "Cook pasta, fry bacon, mix with eggs and cheese"
            },
            new Recipe
            {
                Id = 2,
                Name = "Chicken Stir Fry",
                Cost = 5.20m,
                PrepTimeMinutes = 15,
                Ingredients = new() { "chicken breast", "vegetables", "soy sauce", "rice" },
                Instructions = "Stir fry chicken and vegetables, serve with rice"
            }
        };

        [HttpGet]
        public ActionResult<List<Recipe>> GetRecipes()
        {
            return Ok(_recipes);
        }

        [HttpGet("{id}")]
        public ActionResult<Recipe> GetRecipe(int id)
        {
            var recipe = _recipes.FirstOrDefault(r => r.Id == id);
            if (recipe == null) return NotFound();
            return Ok(recipe);
        }
    }
}