using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Domain.EntityConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user", "acc");

        builder.HasKey(e => e.Id).HasName("user_pkey");

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(e => e.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired()
            .HasColumnName("phone_number");

        builder.Property(e => e.PasswordHash)
            .HasMaxLength(256)
            .IsRequired()
            .HasColumnName("password_hash");

        builder.Property(e => e.Email)
            .HasMaxLength(150)
            .IsRequired()
            .HasColumnName("email");

        builder.Property(e => e.BirthDate)
            .HasColumnType("date")
            .HasColumnName("birth_date");

        builder.Property(e => e.IsBlocked)
            .HasDefaultValue(false)
            .HasColumnName("is_blocked");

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

        builder.HasIndex(e => e.PhoneNumber).IsUnique().HasDatabaseName("user_phone_number_uindex");
        builder.HasIndex(e => e.Email).IsUnique().HasDatabaseName("user_email_uindex");
    }
}
