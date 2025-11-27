namespace EatCraft.api.DTOs.Foods;

public record FoodResponse
(
    string Name,
    string Description,
    double Price,
    string Steps,
    double CookingTime,
    List<RecipeIngredientsRecord> RecipeIngredients
);
