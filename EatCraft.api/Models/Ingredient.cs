public class Ingredient
{
    public Guid Id { get; set;}
    public string? Name { get; set;}
    public string? Description { get; set;}
    public string?  Source { get; set;}

    //cardinality
    public ICollection<RecipeIngredient>? RecipeIngredients { get; set;} 
}