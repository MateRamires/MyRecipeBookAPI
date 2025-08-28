namespace MyRecipeBook.Domain.Repositories.Recipes;

public interface IRecipeWriteOnlyRepository
{
    Task Add(Entities.Recipe recipe);

    Task Delete(long recipeId);
}
