public class Order
{
    public Guid Id { get; set;}
    public DateTime date { get; set;}
    public OrderStatus Status { get; set;}
    public Guid UserId { get; set;}
}

public enum OrderStatus
{
    Pending,
    InProgress,
    Completed,
    Cancelled
}