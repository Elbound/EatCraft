
public class User
{
    public Guid Id {get; set;}
    public string? Name {get; set;} 
    public string? Email {get; set;}
    public string? Password {get; set;}
    public uint? Otp { get; set; }
    public DateTime? Expired { get; set; }
    public bool IsUsed { get; set; }
    public UserRoles Role {get; set;}

    //cardinality
    public Preference? Preference { get; set;} 
    public ICollection<Order>? Orders { get; set;}
}

public enum UserRoles
{
    Admin,
    Customer,
    Guest
}