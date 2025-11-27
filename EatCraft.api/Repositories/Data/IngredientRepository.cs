using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class IngredientRepository : Repository<Ingredient>, IIngredientRepository
{
    public IngredientRepository(EatCraftDbContext context) : base(context)
    {
    }

}
