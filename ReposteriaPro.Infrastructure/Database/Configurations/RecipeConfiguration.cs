using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReposteriaPro.Domain.Entities.Recipes;

namespace ReposteriaPro.Infrastructure.Database.Configurations;

public class RecipeConfiguration : IEntityTypeConfiguration<RecipeEntity>
{
    public void Configure(EntityTypeBuilder<RecipeEntity> builder)
    {
        builder.ToTable("recipes");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(r => r.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(r => r.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Description)
            .HasColumnName("description")
            .HasMaxLength(2000);

        builder.Property(r => r.Portions)
            .HasColumnName("portions")
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(r => r.UpdatedAt)
            .HasColumnName("updated_at");

        builder.OwnsMany(r => r.Ingredients, i =>
        {
            i.ToTable("recipe_ingredients");
            
            i.WithOwner().HasForeignKey("RecipeId");
            
            i.Property<Guid>("RecipeId")
                .HasColumnName("recipe_id");

            i.HasKey("Id");

            i.Property(ing => ing.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            i.Property(ing => ing.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();

            i.Property(ing => ing.Quantity)
                .HasColumnName("quantity")
                .HasPrecision(18, 2)
                .IsRequired();

            i.Property(ing => ing.Unit)
                .HasColumnName("unit")
                .HasMaxLength(50)
                .IsRequired();

            i.Property(ing => ing.CostPerUnit)
                .HasColumnName("cost_per_unit")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.HasIndex(r => r.UserId);
    }
}
