using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(EatCraftDbContext context) : base(context)
    {
    }

}
