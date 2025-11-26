using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EatCraft.api.Data;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("tbl_order");
        builder.HasKey(k => k.Id);
        builder.Property(p => p.Id)
            .HasColumnName("id");
        builder.Property(p => p.date)
            .HasColumnName("order_date")
            .IsRequired();
        builder.Property(p => p.Status)
            .HasColumnType("nvarchar(20)")
            .HasColumnName("status")
            .HasConversion<string>()
            .IsRequired();
        builder.Property(p => p.UserId)
            .HasColumnName("user_id")
            .IsRequired();
    }

}
