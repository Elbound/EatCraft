using EatCraft.api.DTOs.Foods;

namespace EatCraft.api.Services;

public interface IManageFoodService
{
    Task CreateFoodDataAsync(FoodRequest request, CancellationToken cancellationToken);
    Task UpdateFoodDataAsync(Guid id, FoodRequest request, CancellationToken cancellationToken);
    Task DeleteFoodDataAsync(Guid id, CancellationToken cancellationToken); // sama repo: getby id trus delete 
    Task<IEnumerable<FoodResponse>> GetAllFoodDataAsync(CancellationToken cancellationToken);
    Task<IEnumerable<FoodListResponse>> GetAllFoodListAsync(CancellationToken cancellationToken);
    Task<FoodResponse> GetFoodDataByIdAsync(Guid id, CancellationToken cancellationToken); 


}
