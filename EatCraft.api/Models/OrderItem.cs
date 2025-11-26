public class OrderItem
{
    public Guid Id { get; set;}
    public int Quantity { get; set;}
    public Guid OrderId { get; set;}
    public Guid FoodId { get; set;}

    //cardinality
    public Order? Order { get; set;} 
    public Food? Food { get; set;} //contoh many to 1
}