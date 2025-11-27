namespace EatCraft.api.Repositories.Interfaces;

public interface IRecipeIngredientRepository: IRepository<RecipeIngredient>
{
    Task<IEnumerable<RecipeIngredient>> GetByRecipeIdAsync(Guid recipeId, CancellationToken cancellationToken);
}
