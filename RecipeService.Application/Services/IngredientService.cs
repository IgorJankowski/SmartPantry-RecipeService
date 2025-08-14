using Microsoft.Extensions.Logging;
using RecipeService.Application.DTOs;
using System.Net.Http.Json;

namespace RecipeService.Application.Services;

public interface IIngredientService
{
    Task<IngredientDto?> GetIngredientAsync(int ingredientId);
    Task<List<IngredientSummaryDto>> GetIngredientsAsync(List<int> ingredientIds);
    Task<bool> ValidateIngredientsExistAsync(List<int> ingredientIds);
}

public class IngredientService : IIngredientService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<IngredientService> _logger;

    public IngredientService(HttpClient httpClient, ILogger<IngredientService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IngredientDto?> GetIngredientAsync(int ingredientId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/ingredients/{ingredientId}");
            
            if (response.IsSuccessStatusCode)
            {
                var ingredient = await response.Content.ReadFromJsonAsync<IngredientDto>();
                return ingredient;
            }
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            
            _logger.LogWarning("Failed to get ingredient {IngredientId}. Status: {StatusCode}", 
                ingredientId, response.StatusCode);
            
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ingredient {IngredientId}", ingredientId);
            return null;
        }
    }

    public async Task<List<IngredientSummaryDto>> GetIngredientsAsync(List<int> ingredientIds)
    {
        try
        {
            var idsParam = string.Join(",", ingredientIds);
            var response = await _httpClient.GetAsync($"/api/ingredients/batch?ids={idsParam}");
            
            if (response.IsSuccessStatusCode)
            {
                var ingredients = await response.Content.ReadFromJsonAsync<List<IngredientSummaryDto>>();
                return ingredients ?? new List<IngredientSummaryDto>();
            }
            
            _logger.LogWarning("Failed to get ingredients batch. Status: {StatusCode}", response.StatusCode);
            return new List<IngredientSummaryDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting ingredients batch");
            return new List<IngredientSummaryDto>();
        }
    }

    public async Task<bool> ValidateIngredientsExistAsync(List<int> ingredientIds)
    {
        try
        {
            var idsParam = string.Join(",", ingredientIds);
            var response = await _httpClient.GetAsync($"/api/ingredients/validate?ids={idsParam}");
            
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating ingredients");
            return false;
        }
    }
}
