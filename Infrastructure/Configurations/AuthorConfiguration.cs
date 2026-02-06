using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.FullName).HasMaxLength(150).IsRequired();
        builder.Property(g => g.BirthDate).IsRequired();
        builder.Property(g => g.Country).HasMaxLength(100).IsRequired();
    }
}