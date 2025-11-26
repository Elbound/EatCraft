public class Recipe
{
    public Guid Id { get; set;}
    public string? Steps { get; set;}
    public double CookingTime { get; set;}

    //cardinality
    public Food? Food { get; set;} 
    public ICollection<RecipeIngredient>? RecipeIngredients { get; set;} 
}