namespace EatCraft.api.DTOs.Foods;

public record IngredientRequest
(
    string Name,
    string Description,
    string Source
);
