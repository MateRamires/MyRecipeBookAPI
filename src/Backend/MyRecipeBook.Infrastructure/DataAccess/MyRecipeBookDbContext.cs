using Microsoft.EntityFrameworkCore;
using MyRecipeBook.Domain.Entities;

namespace MyRecipeBook.Infrastructure.DataAccess;

public class MyRecipeBookDbContext : DbContext
{
    public MyRecipeBookDbContext(DbContextOptions options) : base(options) { } //base passa esse parametro para o construtor da classe pai (DbContext nesse caso)

    public DbSet<User> Users { get; set; }
    public DbSet<Recipe> Recipes { get; set; } //Nao eh necessario fazer o dbSet para as classes filhas de recipes, pois vamos acessar essas classes filhas atraves da propria recipe.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyRecipeBookDbContext).Assembly);
    }

}