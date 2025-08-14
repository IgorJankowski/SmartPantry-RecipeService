using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeService.Domain.Entity;

public class Recipe
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }

    public int? PrepTimeMinutes { get; set; }
    public int? CookTimeMinutes { get; set; }
    public int? Servings { get; set; }

    public DifficultyLevel Difficulty { get; set; }

    // Navigation properties
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    public ICollection<RecipeTag> Tags { get; set; } = new List<RecipeTag>();
}

public enum DifficultyLevel
{
    Easy,
    Medium,
    Hard
}

// RecipeIngredient now only stores references to ingredients, not full entities
public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;

    // Only store the ID reference to the ingredient from the other microservice
    public int IngredientId { get; set; }
    public double Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;

    // Optional: Cache ingredient name for performance (but sync carefully)
    public string? IngredientName { get; set; }
}

public class RecipeTag
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;

    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
}