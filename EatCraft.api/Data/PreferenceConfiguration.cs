using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EatCraft.api.Data;

public class PreferenceConfiguration : IEntityTypeConfiguration<Preference>
{
    public void Configure(EntityTypeBuilder<Preference> builder)
    {
        builder.ToTable("tbl_preference");
        builder.HasKey(k => k.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Type)
            .HasColumnType("nvarchar(20)")
            .HasColumnName("type")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(p => p.Goals)
            .HasColumnType("nvarchar(20)")
            .HasColumnName("goals")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(p => p.UserId)
            .HasColumnName("user_id")
            .IsRequired();
    }

}
