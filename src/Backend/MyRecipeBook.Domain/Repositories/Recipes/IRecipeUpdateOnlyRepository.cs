namespace MyRecipeBook.Domain.Repositories.Recipes;

public interface IRecipeUpdateOnlyRepository
{
    Task<Entities.Recipe> GetById(Entities.User user, long recipeId);
    void Update(Entities.Recipe recipe);
}
