using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Repositories.Data;

public class RecipeIngredientRepository : Repository<RecipeIngredient>, IRecipeIngredientRepository
{
    private readonly IRecipeRepository _recipeRepository;
    public RecipeIngredientRepository(EatCraftDbContext context) : base(context)
    {
        
    }

    public async Task<IEnumerable<RecipeIngredient>> GetByRecipeIdAsync(Guid recipeId, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(recipeId, cancellationToken);
        var allRecipeIngredients = await GetAllAsync(cancellationToken);
        var recipeIngredients = allRecipeIngredients.Where(ri => ri.RecipeId == recipeId);
        return recipeIngredients;
    }
}
