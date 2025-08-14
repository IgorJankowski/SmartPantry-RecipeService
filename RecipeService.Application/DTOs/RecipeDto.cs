namespace RecipeService.Application.DTOs;

// DTOs for external communication with Ingredient Service
public record IngredientDto(int Id, string Name, string? Description);

public record IngredientSummaryDto(int Id, string Name);

// Request/Response DTOs for Recipe operations
public record CreateRecipeDto(
    string Title,
    string? Description,
    string? Instructions,
    int? PrepTimeMinutes,
    int? CookTimeMinutes,
    int? Servings,
    string Difficulty,
    List<CreateRecipeIngredientDto> Ingredients,
    List<string> Tags
);

public record CreateRecipeIngredientDto(
    int IngredientId,
    double Quantity,
    string Unit
);

public record RecipeDto(
    int Id,
    string Title,
    string? Description,
    string? Instructions,
    int? PrepTimeMinutes,
    int? CookTimeMinutes,
    int? Servings,
    string Difficulty,
    List<RecipeIngredientDto> Ingredients,
    List<string> Tags
);

public record RecipeIngredientDto(
    int IngredientId,
    string? IngredientName,
    double Quantity,
    string Unit
);
