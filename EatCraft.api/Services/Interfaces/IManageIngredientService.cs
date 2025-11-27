using Azure;
using EatCraft.api.DTOs.Foods;

namespace EatCraft.api.Services.Interfaces;

public interface IManageIngredientService
{
    Task CreateIngredientDataAsync(IngredientRequest request, CancellationToken cancellationToken);
    Task UpdateIngredientDataAsync(Guid id, IngredientRequest request, CancellationToken cancellationToken);
    Task DeleteIngredientDataAsync(Guid id, CancellationToken cancellationToken); // sama repo: getby id trus delete 
    Task<IEnumerable<Ingredient>> GetAllIngredientDataAsync(CancellationToken cancellationToken);
    Task<IEnumerable<IngredientListResponse>> GetIngredientListAsync(CancellationToken cancellationToken);
    
    Task<IngredientResponse> GetIngredientDataByIdAsync(Guid id, CancellationToken cancellationToken);  
}
