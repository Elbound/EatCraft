using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EatCraft.api.Repositories.Data;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(EatCraftDbContext context) : base(context)
    {
    }

}
