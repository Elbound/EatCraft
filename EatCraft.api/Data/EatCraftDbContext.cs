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
        //User Table Config
       // User Table Config
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("tbl_user"); //ubah nama tabel
            e.HasKey(k => k.Id); //bikin PK jadi Id

            e.Property(p => p.Id)
                .HasColumnName("id");

            e.Property(p => p.Name)
                .HasColumnType("nvarchar(100)") //ubah jadi nvarchar(limit) klo gk dia auto jadi nvarchar(max)
                .HasColumnName("name") //ubah nama kolom itu kan di cs kita pascal jadi kapital di db jd kecil semua
                .IsRequired();

            e.Property(p => p.Email)
                .HasColumnType("nvarchar(100)")
                .HasColumnName("email")
                .IsRequired();

            e.Property(p => p.Password)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("password")
                .IsRequired();

            e.Property(p => p.Otp)
                .HasColumnName("otp");

            e.Property(p => p.Expired)
                .HasColumnName("expired");

            e.Property(p => p.IsUsed)
                .HasColumnName("is_used")
                .IsRequired();

            e.Property(p => p.Role)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("role")
                .HasConversion<string>() //contoh enum ke string
                .IsRequired();
        });

        
         //Food Table Config
        // Food Table Config
        modelBuilder.Entity<Food>(e =>
        {
            e.ToTable("tbl_food");
            e.HasKey(k => k.Id);

            e.Property(p => p.Id)
                .HasColumnName("id");

            e.Property(p => p.Name)
                .HasColumnType("nvarchar(100)")
                .HasColumnName("name")
                .IsRequired();

            e.Property(p => p.Description)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("description")
                .IsRequired();

            e.Property(p => p.Price)
                .HasColumnName("price")
                .IsRequired();

            e.Property(p => p.RecipeId)
                .HasColumnName("recipe_id")
                .IsRequired();
        });

        
        //Ingredient Table Config
        // Food Table Config
        modelBuilder.Entity<Food>(e =>
        {
            e.ToTable("tbl_food");
            e.HasKey(k => k.Id);

            e.Property(p => p.Id)
                .HasColumnName("id");

            e.Property(p => p.Name)
                .HasColumnType("nvarchar(100)")
                .HasColumnName("name")
                .IsRequired();

            e.Property(p => p.Description)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("description")
                .IsRequired();

            e.Property(p => p.Price)
                .HasColumnName("price")
                .IsRequired();

            e.Property(p => p.RecipeId)
                .HasColumnName("recipe_id")
                .IsRequired();
        });


        //Recipe Table Config
        modelBuilder.Entity<Recipe>(e=>
        {
            e.ToTable("tbl_recipes");
            e.HasKey(k => k.Id);
            e.Property(p => p.Id)
                .HasColumnName("id");
            e.Property(p => p.Steps)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("steps")
                .IsRequired();
            e.Property(p => p.CookingTime)
                .HasColumnName("cooking_time")
                .IsRequired();
        });

        //RecipeIngredient Table Config
        modelBuilder.Entity<RecipeIngredient>(e =>
        {
            e.ToTable("tbl_recipe_ingredient");
            e.HasKey(k => k.Id);
            e.Property(p => p.Id)
                .HasColumnName("id");
            e.Property(p=> p.Quantity)
                .HasColumnName("quantity")
                .IsRequired();
            e.Property(p => p.Measurement)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("measurement")
                .HasConversion<string>()
                .IsRequired();
            e.Property(p => p.RecipeId)
                .HasColumnName("recipe_id")
                .IsRequired();
            e.Property(p => p.IngredientId)
                .HasColumnName("ingredient_id")
                .IsRequired();
        });

        // Order Table Config
        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("tbl_order");
            e.HasKey(k => k.Id);
            e.Property(p => p.Id)
                .HasColumnName("id");
            e.Property(p => p.date)
                .HasColumnName("order_date")
                .IsRequired();
            e.Property(p => p.Status)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("status")
                .HasConversion<string>()
                .IsRequired();
            e.Property(p => p.UserId)
                .HasColumnName("user_id")
                .IsRequired();
        });

        // OrderItem Table Config
        modelBuilder.Entity<OrderItem>(e =>
        {
            e.ToTable("tbl_order_item");
            e.HasKey(k => k.Id);

            e.Property(p => p.Id)
                .HasColumnName("id");

            e.Property(p => p.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            e.Property(p => p.OrderId)
                .HasColumnName("order_id")
                .IsRequired();

            e.Property(p => p.FoodId)
                .HasColumnName("food_id")
                .IsRequired();
        });

        // Preference Table Config
        modelBuilder.Entity<Preference>(e =>
        {
            e.ToTable("tbl_preference");
            e.HasKey(k => k.Id);

            e.Property(p => p.Id)
                .HasColumnName("id");

            e.Property(p => p.Type)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("type")
                .HasConversion<string>()
                .IsRequired();

            e.Property(p => p.Goals)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("goals")
                .HasConversion<string>()
                .IsRequired();

            e.Property(p => p.UserId)
                .HasColumnName("user_id")
                .IsRequired();
        });



    }

}