using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(EatCraftDbContext context) : base(context)
    {
    }

}
