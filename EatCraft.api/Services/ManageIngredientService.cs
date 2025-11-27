using EatCraft.api.DTOs.Foods;
using EatCraft.api.Repositories;
using EatCraft.api.Repositories.Interfaces;
using EatCraft.api.Services.Interfaces;

namespace EatCraft.api.Services;

public class ManageIngredientService : IManageIngredientService
{
    private readonly IIngredientRepository _ingredientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ManageIngredientService(IIngredientRepository ii, IUnitOfWork unitOfWork)
    {
        _ingredientRepository = ii;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateIngredientDataAsync(IngredientRequest request, CancellationToken cancellationToken)
    {
        var newIngredient = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Source = request.Source
        };

        await _unitOfWork.CommitTransactionAsync(async () =>
        {
            await _ingredientRepository.CreateAsync(newIngredient, cancellationToken);
        } , cancellationToken);
    }

    public async Task UpdateIngredientDataAsync(Guid id, IngredientRequest request, CancellationToken cancellationToken)
    {
        var updateIngredient = await _ingredientRepository.GetByIdAsync(id, cancellationToken);

        updateIngredient.Name = request.Name;
        updateIngredient.Description = request.Description;
        updateIngredient.Source = request.Source;

        await _unitOfWork.ClearTracksAsync(cancellationToken);

        await _unitOfWork.CommitTransactionAsync(async () =>
        {
            _ingredientRepository.UpdateAsync(updateIngredient);
        },cancellationToken);
        
    }

    public async Task DeleteIngredientDataAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleteIngredient = await _ingredientRepository.GetByIdAsync(id, cancellationToken);
        if(deleteIngredient is null) throw new Exception("No such ingredient");

        await _unitOfWork.ClearTracksAsync(cancellationToken);

        await _unitOfWork.CommitTransactionAsync(async () =>
        {
            _ingredientRepository.DeleteAsync(deleteIngredient);
        },cancellationToken);
    }

    public async Task<IEnumerable<Ingredient>> GetAllIngredientDataAsync(CancellationToken cancellationToken)
    {
        var getIngredients = await _ingredientRepository.GetAllAsync(cancellationToken);
        if (!getIngredients.Any())
        {
            throw new Exception("No ingredients found.");
        }

        return getIngredients;
    }

    public async Task<IngredientResponse> GetIngredientDataByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var ingredient = await _ingredientRepository.GetByIdAsync(id, cancellationToken);
        if (ingredient == null)
        {
            throw new Exception("Ingredient not found.");
        }

        var ingredientResponse = new IngredientResponse(
            ingredient.Name,
            ingredient.Description,
            ingredient.Source
        );

        return ingredientResponse;
    }

    public async Task<IEnumerable<IngredientListResponse>> GetIngredientListAsync(CancellationToken cancellationToken)
    {
        var ingredientList = await _ingredientRepository.GetAllAsync(cancellationToken);
        if(!ingredientList.Any()) throw new Exception("No Ingredient");
        
        var list = ingredientList.Select(i => new IngredientListResponse(
            i.Name,
            i.Description,
            i.Source
        ));
        
        return list;
    }
}
