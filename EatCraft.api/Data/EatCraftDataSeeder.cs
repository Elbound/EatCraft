namespace EatCraft.api.Data;

public static class EatCraftDataSeeder
{
    private static readonly Guid _firstAdminId = new Guid("10000000-0000-0000-0000-000000000001");
    private static readonly Guid _secondAdminId = new Guid("10000000-0000-0000-0000-000000000002");


    

    public static List<User> GetDefaultUsers()
    {       
        return new List<User>{
            new User
            {
                Id = _firstAdminId,
                Name = "admin",
                Email = "admin1@gmail.com",
                Password = "admin123", 
                Role = UserRoles.Admin
            },
            new User
            {
                Id = _secondAdminId,
                Name = "admin2",
                Email = "admin2@gmail.com",
                Password = "admin123",
                Role = UserRoles.Admin
                
            }
        };
    }
    
}
