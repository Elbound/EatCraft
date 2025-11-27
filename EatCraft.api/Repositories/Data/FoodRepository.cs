using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class FoodRepository : Repository<Food>, IFoodRepository
{
    
    public FoodRepository(EatCraftDbContext context) : base(context)
    {
    }

}
