using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EatCraft.api.Data;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("tbl_recipes");
        builder.HasKey(k => k.Id);
        builder.Property(p => p.Id)
            .HasColumnName("id");
        builder.Property(p => p.Steps)
            .HasColumnName("steps")
            .IsRequired();
        builder.Property(p => p.CookingTime)
            .HasColumnName("cooking_time")
            .IsRequired();
    }

}
