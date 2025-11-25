public class OrderItem
{
    public Guid Id { get; set;}
    public int Quantity { get; set;}
    public Guid OrderId { get; set;}
    public Guid FoodId { get; set;}
}