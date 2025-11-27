using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EatCraft.api.Data;

public class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.ToTable("tbl_recipe_ingredient");
        builder.HasKey(k => k.Id);
        builder.Property(p => p.Id)
            .HasColumnName("id");
        builder.Property(p=> p.Quantity)
            .HasColumnName("quantity")
            .IsRequired();
        builder.Property(p => p.Measurement)
            .HasColumnType("nvarchar(20)")
            .HasColumnName("measurement")
            .HasConversion<string>()
            .IsRequired();
        builder.Property(p => p.RecipeId)
            .HasColumnName("recipe_id")
            .IsRequired();
        builder.Property(p => p.IngredientId)
            .HasColumnName("ingredient_id")
            .IsRequired();
    }

}
