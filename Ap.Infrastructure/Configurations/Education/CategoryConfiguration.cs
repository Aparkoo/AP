using Ap.Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ap.Infrastructure.Configurations.Education
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categorie", "edo");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description)
                .HasMaxLength(4000);

            builder.Property(c => c.Slug)
                .HasMaxLength(10)
                .IsRequired();

            builder.HasIndex(c => c.Slug)
                .IsUnique()
                .HasDatabaseName("IX_Categorie_Slug");

            builder.HasIndex(c => c.Name)
                .HasDatabaseName("IX_Categorie_Name");
           
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}