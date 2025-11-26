public class Order
{
    public Guid Id { get; set;}
    public DateTime date { get; set;}
    public OrderStatus Status { get; set;}
    public Guid UserId { get; set;}

    //cardinality
    public User? User { get; set;} //contoh many to 1
    public ICollection<OrderItem>? OrderItems { get; set;} //contoh 1 to many
}

public enum OrderStatus
{
    Pending,
    InProgress,
    Completed,
    Cancelled
}