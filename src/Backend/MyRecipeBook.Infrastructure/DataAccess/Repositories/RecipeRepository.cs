using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using MyRecipeBook.Domain.Dtos;
using MyRecipeBook.Domain.Entities;
using MyRecipeBook.Domain.Extensions;
using MyRecipeBook.Domain.Repositories.Recipes;
using System.Linq;

namespace MyRecipeBook.Infrastructure.DataAccess.Repositories;

public sealed class RecipeRepository : IRecipeWriteOnlyRepository, IRecipeReadOnlyRepository, IRecipeUpdateOnlyRepository
{
    private readonly MyRecipeBookDbContext _dbContext;
    public RecipeRepository(MyRecipeBookDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Recipe recipe) => await _dbContext.Recipes.AddAsync(recipe);

    public async Task Delete(long recipeId)
    {
        var recipe = await _dbContext.Recipes.FindAsync(recipeId); //Nos temos que recuperar a receita de novo aqui, pois la no useCase, usamos a funcao GetById, que tem o asnotracking, se passasemos a receita do useCase direto para ca, nao seria possivel remover, por causa do asNoTracking.

        _dbContext.Recipes.Remove(recipe!);
    }

    public async Task<IList<Recipe>> Filter(User user, FilterRecipesDto filters)
    {
        var query = _dbContext
            .Recipes
            .AsNoTracking()
            .Include(recipe => recipe.Ingredients)//Temos que colocar esse include para o c# incluir (inner join) as tabelas filhas na query, sem isso, nao sera possivel acessar os dados da tabelas filhas.
            .Where(recipe => recipe.Active && recipe.UserId == user.Id);

        if (filters.Difficulties.Any()) 
        {
            query = query.Where(recipe => recipe.Difficulty.HasValue && filters.Difficulties.Contains(recipe.Difficulty.Value));
        }

        if (filters.CookingTimes.Any())
        {
            query = query.Where(recipe => recipe.CookingTime.HasValue && filters.CookingTimes.Contains(recipe.CookingTime.Value));
        }

        if (filters.DishTypes.Any()) 
        {
            query = query.Where(recipe => recipe.DishTypes.Any(dishType => filters.DishTypes.Contains(dishType.Type)));
        }

        if (filters.RecipeTitle_Ingredient.NotEmpty()) 
        {
            query.Where(
                recipe => recipe.Title.Contains(filters.RecipeTitle_Ingredient)
                || recipe.Ingredients.Any(Ingredient => Ingredient.Item.Contains(filters.RecipeTitle_Ingredient)));
        }

        return await query.ToListAsync();
    }

    async Task<Recipe?> IRecipeReadOnlyRepository.GetById(User user, long recipeId) //Temos 2 funcoes com o mesmo nome, mesmos parametros e mesmo retorno, mas cada uma com uma caracteristica diferente, para diferencia-las, colocamos o nome da interface a qual ela pertence, essa aqui, pertence a interface readOnly, a de baixo percente a de updateOnly, se colocarmos a interface, o c# vai conseguir diferencia-las.
    {
        return await GetFullRecipe()
            .AsNoTracking()
            .FirstOrDefaultAsync(recipe => recipe.Active && recipe.Id == recipeId && recipe.UserId == user.Id); //o firstOrDefault tem que ser duplicado, pois nao conseguimos chamar o asNoTracking depois dessa linha, e como apenas essa funcao tem o asNoTracking (o get de baixo nao tem), precisamos nesse caso ter 2 linhas iguais nas 2 funcoes.
    }

    async Task<Recipe?> IRecipeUpdateOnlyRepository.GetById(User user, long recipeId) 
    {
        return await GetFullRecipe()
                .FirstOrDefaultAsync(recipe => recipe.Active && recipe.Id == recipeId && recipe.UserId == user.Id);  
    }

    public void Update(Recipe recipe)
    {
        _dbContext.Recipes.Update(recipe);
    }

    private IIncludableQueryable<Recipe, IList<DishType>> GetFullRecipe() //Estamos criando essa funcao pois usamos em 2 lugares esse codigo que pega uma receita, entao para evitar duplicacao de codigo, criamos essa funcao,
    {
        return _dbContext
            .Recipes
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Instructions)
            .Include(recipe => recipe.DishTypes);
    }

    public async Task<IList<Recipe>> GetForDashboard(User user)
    {
        return await _dbContext
            .Recipes
            .AsNoTracking()
            .Include(recipe => recipe.Ingredients)
            .Where(recipe => recipe.Active && recipe.UserId == user.Id)
            .OrderByDescending(r => r.CreatedOn)
            .Take(5)
            .ToListAsync();
    }
}
