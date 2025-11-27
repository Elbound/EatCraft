namespace EatCraft.api.DTOs.Foods;

public record  FoodRequest
(
    string Name,
    string Description,
    double Price,
    string Steps,
    double CookingTime,
    List<RecipeIngredientsRecord> RecipeIngredients
);

