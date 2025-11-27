using EatCraft.api.DTOs.Foods;
using EatCraft.api.Repositories;
using EatCraft.api.Repositories.Interfaces;

namespace EatCraft.api.Services;

public class ManageFoodService : IManageFoodService
{
    private readonly IFoodRepository _foodRepository;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IRecipeIngredientRepository _recipeIngredientRepository;

    private readonly IUnitOfWork _unitOfWork;

    public ManageFoodService(IFoodRepository ifood, IRecipeRepository irecipe, IRecipeIngredientRepository irecipeIn, IUnitOfWork unitOfWork)
    {
        _foodRepository = ifood;
        _recipeRepository = irecipe;
        _recipeIngredientRepository = irecipeIn;
        _unitOfWork = unitOfWork;
    }
    


    public async Task CreateFoodDataAsync(FoodRequest request, CancellationToken cancellationToken)
    {
        //membuat id statis baru
        Guid _newfoodId = Guid.NewGuid();
        Guid _newRecipeId = Guid.NewGuid();

        //membuat food baru dari data request
        var food = new Food{
            Id = _newfoodId,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            RecipeId = _newRecipeId
        };

        //membuat recipe baru dari data request
        var recipe = new Recipe
        {
            Id = _newRecipeId, 
            Steps = request.Steps,
            CookingTime = request.CookingTime
        };


        List<RecipeIngredient> ri = new List<RecipeIngredient>();
        //membuat recipe ingredients baru dari data request
        foreach (var ingredient in request.RecipeIngredients)
        {
            Guid _newRecipeIngredientId = Guid.NewGuid();
            ri.Add(new RecipeIngredient
            {
                Id =  _newRecipeIngredientId,
                RecipeId = _newRecipeId,
                IngredientId = ingredient.IngredientId,
                Quantity = ingredient.Quantity,
                Measurement = ingredient.MeasurementUnit

            });
        }

        //transaksi
        await _unitOfWork.CommitTransactionAsync(async () =>
        {
            await _foodRepository.CreateAsync(food, cancellationToken);
            await _recipeRepository.CreateAsync(recipe, cancellationToken);
        },cancellationToken);

    }

    public async Task UpdateFoodDataAsync(Guid id, FoodRequest request, CancellationToken cancellationToken)
    {
        var food = await _foodRepository.GetByIdAsync(id, cancellationToken);
        var recipe = await _recipeRepository.GetByIdAsync(food.RecipeId, cancellationToken);
        var recipeIngredients = await _recipeIngredientRepository.GetByRecipeIdAsync(food.RecipeId, cancellationToken);

        if(food.Name != request.Name)
        {
            throw new Exception("Food Name mismatch.");
        }

        //update food sama recipe property value
        food.Name = request.Name;
        food.Description = request.Description;
        food.Price = request.Price;

        recipe.Steps = request.Steps;
        recipe.CookingTime = request.CookingTime;
        
        await _unitOfWork.ClearTracksAsync(cancellationToken);
        
        await _unitOfWork.CommitTransactionAsync(async () =>
        {
            await _foodRepository.UpdateAsync(food);
            await _recipeRepository.UpdateAsync(recipe); 
            
            foreach (var i in request.RecipeIngredients)
            {
                var ri = recipeIngredients.FirstOrDefault(ri => ri.IngredientId == i.IngredientId);
                if (ri != null)
                {
                    //ada existing recipe ingredient
                    ri.Quantity = i.Quantity;
                    ri.Measurement = i.MeasurementUnit;
                    await _recipeIngredientRepository.UpdateAsync(ri);
                }
                else
                {
                    //buat recipe_ingredient baru
                    Guid _newRecipeIngredientId = Guid.NewGuid();
                    await _recipeIngredientRepository.CreateAsync(new RecipeIngredient
                    {
                        Id = _newRecipeIngredientId,
                        RecipeId = recipe.Id,
                        IngredientId = i.IngredientId,
                        Quantity = i.Quantity,
                        Measurement = i.MeasurementUnit

                    }, cancellationToken);
                }
        
            }
        },cancellationToken);

        
         
    }

    public async Task DeleteFoodDataAsync(Guid id, CancellationToken cancellationToken)
    {
        var deleteFood = await _foodRepository.GetByIdAsync(id, cancellationToken);
        if(deleteFood is null) throw new Exception("No Food to delete");
        var deleteRecipe = await _recipeRepository.GetByIdAsync(deleteFood.RecipeId, cancellationToken);
        if(deleteRecipe is null) throw new Exception("No Recipe to delete");
        var deleteRecipeIngredients = await _recipeIngredientRepository.GetByRecipeIdAsync(deleteRecipe.Id, cancellationToken);
        if(deleteRecipeIngredients is null) throw new Exception("No foodIngredient");
        

        await _unitOfWork.ClearTracksAsync(cancellationToken);

        await _unitOfWork.CommitTransactionAsync(async () =>
        { 
            await _foodRepository.DeleteAsync(deleteFood);
            await _recipeRepository.DeleteAsync(deleteRecipe);
            foreach (var i in deleteRecipeIngredients)
            {
                await _recipeIngredientRepository.DeleteAsync(i);
            }
        } ,cancellationToken);

    }

    public async Task<IEnumerable<FoodResponse>> GetAllFoodDataAsync(CancellationToken cancellationToken)
    {
        var getFoods = await _foodRepository.GetAllAsync(cancellationToken); 
        if(!getFoods.Any()) throw new Exception("No Food");
        var getRecipes = await _recipeRepository.GetAllAsync(cancellationToken);
        if(!getRecipes.Any()) throw new Exception("No Recipe");
        var getRecipesList = await _recipeIngredientRepository.GetAllAsync(cancellationToken);
        if(!getRecipesList.Any()) throw new Exception("No recipeIngredient");
        

        var foodResponses = getFoods.Select(f =>
        {
            var recipe = getRecipes.FirstOrDefault(r => r.Id == f.RecipeId);
            var recipeIngredients = getRecipesList
                .Where(ri => ri.RecipeId == f.RecipeId)
                .Select(ri => new RecipeIngredientsRecord(
                    ri.Quantity,
                    ri.Measurement,
                    ri.IngredientId
                )).ToList();

            return new FoodResponse(
                f.Name,
                f.Description,
                f.Price,
                recipe?.Steps,
                recipe?.CookingTime ?? 0,
                recipeIngredients
            );
        });

        return foodResponses;
    }

    public async Task<IEnumerable<FoodListResponse>> GetAllFoodListAsync(CancellationToken cancellationToken)
    {
        var getFoodList = await _foodRepository.GetAllAsync(cancellationToken);
        
        if(!getFoodList.Any())
        {
            throw new Exception("No foods found.");
        }

        var foodListResponses = getFoodList.Select(f => new FoodListResponse(
            f.Name,
            f.Description
        ));

        return foodListResponses;
    }

    public async Task<FoodResponse> GetFoodDataByIdAsync(Guid id, CancellationToken cancellationToken)
    {
    
        var getFood = await _foodRepository.GetByIdAsync(id, cancellationToken);
        if(getFood is null) throw new Exception("No Food");
        var getRecipe = await _recipeRepository.GetByIdAsync(getFood.RecipeId, cancellationToken);
        if(getRecipe is null) throw new Exception("No Recipe");
        var getRecipeIngredients = await _recipeIngredientRepository.GetByRecipeIdAsync(getFood.RecipeId, cancellationToken);
        if(getRecipeIngredients is null) throw new Exception("No ingredients in recipe");
        

        var recipeIngredients = getRecipeIngredients.Select(ri => new RecipeIngredientsRecord(
            ri.Quantity,
            ri.Measurement,
            ri.IngredientId
        )).ToList();

        var foodResponse = new FoodResponse(
            getFood.Name,
            getFood.Description,
            getFood.Price,
            getRecipe.Steps,
            getRecipe.CookingTime,
            recipeIngredients
        );

        return foodResponse;

    }

}
