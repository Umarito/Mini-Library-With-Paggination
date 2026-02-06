using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.FullName).HasMaxLength(150).IsRequired();
        builder.HasIndex(g => g.Email).IsUnique();
        builder.Property(g => g.RegisteredAt).HasMaxLength(100).HasDefaultValueSql("NOW()");
    }
}