using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
namespace ResourceApi.Data;

public class ResourceDbContext(DbContextOptions<ResourceDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes { get; set; } = default!;
    public DbSet<Ingredient> Ingredients { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Seed the Recipe
        modelBuilder.Entity<Recipe>().HasData(new Recipe
        {
            Id = 1,
            Title = "Sinigang",
            InternalComments = "Favorite",
            Instruction = "Boil pork with water, add vegetables, and season with tamarind soup base."
        });

        // 2. Seed the Ingredients (Linked by RecipeId = 1)
        modelBuilder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1, Description = "Pork Belly", Quantity = "1", UnitofMeasure = "kg", RecipeId = 1 },
            new Ingredient { Id = 2, Description = "Tamarind Soup Base", Quantity = "1", UnitofMeasure = "pack", RecipeId = 1 },
            new Ingredient { Id = 3, Description = "Water", Quantity = "8", UnitofMeasure = "cups", RecipeId = 1 },
            new Ingredient { Id = 4, Description = "Radish", Quantity = "1", UnitofMeasure = "medium", RecipeId = 1 },
            new Ingredient { Id = 5, Description = "Eggplant", Quantity = "2", UnitofMeasure = "pieces", RecipeId = 1 },
            new Ingredient { Id = 6, Description = "Long Green Chili", Quantity = "2", UnitofMeasure = "pieces", RecipeId = 1 },
            new Ingredient { Id = 7, Description = "Kangkong (Water Spinach)", Quantity = "1", UnitofMeasure = "bunch", RecipeId = 1 },
            new Ingredient { Id = 8, Description = "Tomatoes", Quantity = "2", UnitofMeasure = "medium", RecipeId = 1 },
            new Ingredient { Id = 9, Description = "Onion", Quantity = "1", UnitofMeasure = "medium", RecipeId = 1 }
        );
    }
}
