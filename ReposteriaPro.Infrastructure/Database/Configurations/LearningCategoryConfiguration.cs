using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReposteriaPro.Domain.Entities.Learning;

namespace ReposteriaPro.Infrastructure.Database.Configurations;

public class LearningCategoryConfiguration : IEntityTypeConfiguration<LearningCategoryEntity>
{
    public void Configure(EntityTypeBuilder<LearningCategoryEntity> builder)
    {
        builder.ToTable("learning_categories");

        builder.HasKey(lc => lc.Id);

        builder.Property(lc => lc.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(lc => lc.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(lc => lc.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(lc => lc.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(lc => lc.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(lc => lc.UserId);
    }
}
