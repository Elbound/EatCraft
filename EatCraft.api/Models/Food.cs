public class Food
{
    public Guid Id { get; set;}
    public string? Name { get; set;}
    public string? Description { get; set;}
    public double Price { get; set;}
    public Guid RecipeId { get; set;}


    //cardinality
    public Recipe? Recipe { get; set;} //contoh 1 to 1
    public ICollection<OrderItem>? OrderItems { get; set;} //contoh 1 to many
}