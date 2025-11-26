public class Employee
{
    public Guid Id { get; set;}
    public string? Name { get; set;}
    public Guid? ManagerId { get; set;}

    //cardinality
    public Employee? Manager { get; set;} //contoh many to 1
    public ICollection<Employee>? Employees { get; set;} //contoh 1 to many
   
}