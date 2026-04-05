using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReposteriaPro.Domain.Entities.Learning;

namespace ReposteriaPro.Infrastructure.Database.Configurations;

public class LearningLinkConfiguration : IEntityTypeConfiguration<LearningLinkEntity>
{
    public void Configure(EntityTypeBuilder<LearningLinkEntity> builder)
    {
        builder.ToTable("learning_links");

        builder.HasKey(ll => ll.Id);

        builder.Property(ll => ll.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(ll => ll.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(ll => ll.CategoryId)
            .HasColumnName("category_id")
            .IsRequired();

        builder.Property(ll => ll.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(ll => ll.Url)
            .HasColumnName("url")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(ll => ll.Platform)
            .HasColumnName("platform")
            .IsRequired();

        builder.Property(ll => ll.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(ll => ll.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(ll => ll.UserId);
        builder.HasIndex(ll => ll.CategoryId);
    }
}
