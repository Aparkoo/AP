using Ap.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ap.Infrastructure.Configurations.Education
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Table name
            builder.ToTable("Product", "edo");

            // Primary key
            builder.HasKey(p => p.Id);

            // Properties
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("ProductName");

            builder.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValueSql("NEWID()");

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.Description)
                .HasMaxLength(4000);

            builder.Property(p => p.StockQuantity)
                .HasDefaultValue(0);

            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(p => p.Name)
                .HasDatabaseName("IX_Product_Name");

            builder.HasIndex(p => p.Code)
                .IsUnique()
                .HasDatabaseName("IX_Product_Code");

            builder.HasIndex(p => new { p.CategoryId, p.IsActive })
                .HasDatabaseName("IX_Product_CategoryId_IsActive");

            // Relationships
            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Products_Categorie");

            // Query filter
            builder.HasQueryFilter(p => !p.IsDeleted && p.IsActive);
        }
    }
}