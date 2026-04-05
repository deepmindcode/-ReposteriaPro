using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReposteriaPro.Domain.Entities.Quotes;

namespace ReposteriaPro.Infrastructure.Database.Configurations;

public class QuoteConfiguration : IEntityTypeConfiguration<QuoteEntity>
{
    public void Configure(EntityTypeBuilder<QuoteEntity> builder)
    {
        builder.ToTable("quotes");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(q => q.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(q => q.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.Property(q => q.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(q => q.LaborCost)
            .HasColumnName("labor_cost")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(q => q.Margin)
            .HasColumnName("margin")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(q => q.Total)
            .HasColumnName("total")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(q => q.Notes)
            .HasColumnName("notes")
            .HasMaxLength(2000);

        builder.Property(q => q.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(q => q.UpdatedAt)
            .HasColumnName("updated_at");

        builder.OwnsMany(q => q.Items, item =>
        {
            item.ToTable("quote_items");
            
            item.WithOwner().HasForeignKey("QuoteId");
            
            item.Property<Guid>("QuoteId")
                .HasColumnName("quote_id");

            item.HasKey("Id");

            item.Property(i => i.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            item.Property(i => i.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            item.Property(i => i.Quantity)
                .HasColumnName("quantity")
                .IsRequired();

            item.Property(i => i.UnitPrice)
                .HasColumnName("unit_price")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.HasIndex(q => q.UserId);
        builder.HasIndex(q => q.ClientId);
    }
}
