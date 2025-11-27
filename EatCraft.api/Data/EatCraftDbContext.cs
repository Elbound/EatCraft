using Microsoft.EntityFrameworkCore;

namespace EatCraft.api.Data;

public class EatCraftDbContext : DbContext

{
    public EatCraftDbContext(DbContextOptions<EatCraftDbContext> options) : base(options)
    {
    }

    public DbSet<Food> Foods { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Preference> Preferences { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //build configuration
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EatCraftDbContext).Assembly);

        // modelBuilder.Entity<Employee>()
        //     .HasOne(e => e.Manager)
        //     .WithMany(m => m.Employees)
        //     .HasForeignKey(e => e.ManagerId);

        //add cardinality relation
        //one food to one recipe
        modelBuilder.Entity<Food>()
            .HasOne(f => f.Recipe)
            .WithOne(r => r.Food)
            .HasForeignKey<Food>(f => f.RecipeId)//tentuin foreign key di entity mana
            .OnDelete(DeleteBehavior.Cascade);//kondisi supaya klo 1 ke apus 1 lagi ke apus juga
        
        //one user to one preference
        modelBuilder.Entity<User>()
            .HasOne(u=> u.Preference)
            .WithOne(p=> p.User)
            .HasForeignKey<Preference>(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);


        //one user to many orders
        modelBuilder.Entity<Order>()
            .HasOne(u => u.User)
            .WithMany(o => o.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //one recipe to many recipeingredients
        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Recipe)
            .WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        //one ingredient to many recipeingredients
        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Ingredient)
            .WithMany(i => i.RecipeIngredients)
            .HasForeignKey(ri => ri.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        //one order to many orderitems
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        //one food to many orderitems
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Food)
            .WithMany(f => f.OrderItems)
            .HasForeignKey(oi => oi.FoodId)
            .OnDelete(DeleteBehavior.Restrict);


        //ddefault data from seed
        modelBuilder.Entity<User>().HasData(EatCraftDataSeeder.GetDefaultUsers());
    }

}