using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class RecipeRepository : Repository<Recipe>, IRecipeRepository
{
    public RecipeRepository(EatCraftDbContext context) : base(context)
    {
    }

}
