using Microsoft.EntityFrameworkCore;
using RecipeService.Application.DTOs;
using RecipeService.Application.Services;
using RecipeService.Domain.Entity;
using RecipeService.Infrastructure.Data;

namespace RecipeService.Application.Services;

public interface IRecipeService
{
    Task<RecipeDto?> GetRecipeAsync(int id);
    Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createRecipeDto);
    Task<List<RecipeDto>> GetRecipesAsync();
}

public class RecipeServiceImpl : IRecipeService
{
    private readonly RecipeDbContext _context;
    private readonly IIngredientService _ingredientService;

    public RecipeServiceImpl(RecipeDbContext context, IIngredientService ingredientService)
    {
        _context = context;
        _ingredientService = ingredientService;
    }

    public async Task<RecipeDto?> GetRecipeAsync(int id)
    {
        var recipe = await _context.Set<Recipe>()
            .Include(r => r.RecipeIngredients)
            .Include(r => r.Tags)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
            return null;

        // Get ingredient names from the Ingredient Service
        var ingredientIds = recipe.RecipeIngredients.Select(ri => ri.IngredientId).ToList();
        var ingredients = await _ingredientService.GetIngredientsAsync(ingredientIds);
        var ingredientDict = ingredients.ToDictionary(i => i.Id, i => i.Name);

        return new RecipeDto(
            recipe.Id,
            recipe.Title,
            recipe.Description,
            recipe.Instructions,
            recipe.PrepTimeMinutes,
            recipe.CookTimeMinutes,
            recipe.Servings,
            recipe.Difficulty.ToString(),
            recipe.RecipeIngredients.Select(ri => new RecipeIngredientDto(
                ri.IngredientId,
                ingredientDict.GetValueOrDefault(ri.IngredientId) ?? ri.IngredientName,
                ri.Quantity,
                ri.Unit
            )).ToList(),
            recipe.Tags.Select(t => t.Value).ToList()
        );
    }

    public async Task<RecipeDto> CreateRecipeAsync(CreateRecipeDto createRecipeDto)
    {
        // Validate ingredients exist in the Ingredient Service
        var ingredientIds = createRecipeDto.Ingredients.Select(i => i.IngredientId).ToList();
        var ingredientsExist = await _ingredientService.ValidateIngredientsExistAsync(ingredientIds);
        
        if (!ingredientsExist)
        {
            throw new ArgumentException("One or more ingredients do not exist");
        }

        // Get ingredient names for caching
        var ingredients = await _ingredientService.GetIngredientsAsync(ingredientIds);
        var ingredientDict = ingredients.ToDictionary(i => i.Id, i => i.Name);

        var recipe = new Recipe
        {
            Title = createRecipeDto.Title,
            Description = createRecipeDto.Description,
            Instructions = createRecipeDto.Instructions,
            PrepTimeMinutes = createRecipeDto.PrepTimeMinutes,
            CookTimeMinutes = createRecipeDto.CookTimeMinutes,
            Servings = createRecipeDto.Servings,
            Difficulty = Enum.Parse<DifficultyLevel>(createRecipeDto.Difficulty),
        };

        _context.Set<Recipe>().Add(recipe);
        await _context.SaveChangesAsync();

        // Add ingredients
        var recipeIngredients = createRecipeDto.Ingredients.Select(i => new RecipeIngredient
        {
            RecipeId = recipe.Id,
            IngredientId = i.IngredientId,
            Quantity = i.Quantity,
            Unit = i.Unit,
            IngredientName = ingredientDict.GetValueOrDefault(i.IngredientId)
        }).ToList();

        _context.Set<RecipeIngredient>().AddRange(recipeIngredients);

        // Add tags
        var recipeTags = createRecipeDto.Tags.Select(tag => new RecipeTag
        {
            RecipeId = recipe.Id,
            Value = tag
        }).ToList();

        _context.Set<RecipeTag>().AddRange(recipeTags);
        await _context.SaveChangesAsync();

        return new RecipeDto(
            recipe.Id,
            recipe.Title,
            recipe.Description,
            recipe.Instructions,
            recipe.PrepTimeMinutes,
            recipe.CookTimeMinutes,
            recipe.Servings,
            recipe.Difficulty.ToString(),
            recipeIngredients.Select(ri => new RecipeIngredientDto(
                ri.IngredientId,
                ri.IngredientName,
                ri.Quantity,
                ri.Unit
            )).ToList(),
            createRecipeDto.Tags
        );
    }

    public async Task<List<RecipeDto>> GetRecipesAsync()
    {
        var recipes = await _context.Set<Recipe>()
            .Include(r => r.RecipeIngredients)
            .Include(r => r.Tags)
            .ToListAsync();

        var allIngredientIds = recipes
            .SelectMany(r => r.RecipeIngredients.Select(ri => ri.IngredientId))
            .Distinct()
            .ToList();

        var ingredients = await _ingredientService.GetIngredientsAsync(allIngredientIds);
        var ingredientDict = ingredients.ToDictionary(i => i.Id, i => i.Name);

        return recipes.Select(recipe => new RecipeDto(
            recipe.Id,
            recipe.Title,
            recipe.Description,
            recipe.Instructions,
            recipe.PrepTimeMinutes,
            recipe.CookTimeMinutes,
            recipe.Servings,
            recipe.Difficulty.ToString(),
            recipe.RecipeIngredients.Select(ri => new RecipeIngredientDto(
                ri.IngredientId,
                ingredientDict.GetValueOrDefault(ri.IngredientId) ?? ri.IngredientName,
                ri.Quantity,
                ri.Unit
            )).ToList(),
            recipe.Tags.Select(t => t.Value).ToList()
        )).ToList();
    }
}
