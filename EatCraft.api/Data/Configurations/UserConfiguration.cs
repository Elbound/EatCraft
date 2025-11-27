using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EatCraft.api.Data;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("tbl_user"); //ubah nama tabel
        builder.HasKey(k => k.Id); //bikin PK jadi Id

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Name)
            .HasColumnType("nvarchar(10)") //ubah jadi nvarchar(limit) klo gk dia auto jadi nvarchar(max)
            .HasColumnName("name") //ubah nama kolom itu kan di cs kita pascal jadi kapital di db jd kecil semua
            .IsRequired();

        builder.Property(p => p.Email)
            .HasColumnType("nvarchar(100)")
            .HasColumnName("email")
            .IsRequired();

        builder.Property(p => p.Password)
            .HasColumnName("password")
            .IsRequired();

        builder.Property(p => p.Otp)
            .HasColumnType("smallint")
            .HasColumnName("otp");

        builder.Property(p => p.Expired)
            .HasColumnName("expired");

        builder.Property(p => p.IsUsed)
            .HasColumnName("is_used")
            .IsRequired();

        builder.Property(p => p.Role)
            .HasColumnType("nvarchar(20)")
            .HasColumnName("role")
            .HasConversion<string>() //contoh enum ke string
            .IsRequired();
    }

}
