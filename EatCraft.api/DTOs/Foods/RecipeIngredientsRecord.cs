namespace EatCraft.api.DTOs.Foods;

public record RecipeIngredientsRecord(
    double Quantity,
    MeasurementUnit MeasurementUnit,
    Guid IngredientId
);