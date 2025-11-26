public class RecipeIngredient
{
    public Guid Id { get; set;}
    public double Quantity { get; set;}
    public MeasurementUnit Measurement { get; set;}
    public Guid RecipeId { get; set;}
    public Guid IngredientId { get; set;}

    //cardinality
    public Recipe? Recipe { get; set;} 
    public Ingredient? Ingredient { get; set;} 
}

public enum MeasurementUnit
{
    Gram,
    Kilogram,
    Liter,
    Milliliter,
    Cup,
    Tablespoon,
    Teaspoon
}