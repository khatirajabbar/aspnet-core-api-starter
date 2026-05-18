using firstapi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace firstapi.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.CreatedDate).IsRequired();
        builder.Property(c => c.UpdatedDate).IsRequired(false);

        // seeding data
        builder.HasData(
            new Category
            {
                Id = 1,
                Name = "Electronics",
                Description = "Electronic devices and gadgets",
                CreatedDate = DateTime.Now
            },
            new Category
            {
                Id = 2,
                Name = "Books",
                Description = "All kinds of books and literature",
                CreatedDate = DateTime.Now
            },
            new Category
            {
                Id = 3,
                Name = "Clothing",
                Description = "Apparel and fashion items",
                CreatedDate = DateTime.Now
            }
        );
    }
}
