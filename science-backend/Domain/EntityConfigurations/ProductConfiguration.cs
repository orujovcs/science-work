using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Domain.EntityConfigurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("product", "cw");

            builder.HasKey(e => e.Id).HasName("product_pkey");

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            builder.Property(e => e.Name)
                .HasMaxLength(120)
                .HasColumnName("name");

            builder.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");

            builder.Property(e => e.Price)
                .HasColumnName("price");

            builder.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");

            builder.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_date");

            builder.Property(e => e.CreatedUserId)
                .HasColumnName("created_user_id");

            builder.Property(e => e.LastModifiedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("last_modified_date");

            builder.Property(e => e.LastModifiedUserId)
                .HasColumnName("last_modified_user_id");

            builder.Property(e => e.DeletedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleted_date");

            builder.Property(e => e.DeletedUserId)
                .HasColumnName("deleted_user_id");
        }
    }
}
