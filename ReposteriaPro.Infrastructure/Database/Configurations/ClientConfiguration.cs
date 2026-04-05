using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReposteriaPro.Domain.Entities.Clients;

namespace ReposteriaPro.Infrastructure.Database.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<ClientEntity>
{
    public void Configure(EntityTypeBuilder<ClientEntity> builder)
    {
        builder.ToTable("clients");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(c => c.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.CountryCode)
            .HasColumnName("country_code")
            .HasMaxLength(5);

        builder.Property(c => c.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(20);

        builder.Property(c => c.Email)
            .HasColumnName("email")
            .HasMaxLength(200);

        builder.Property(c => c.Notes)
            .HasColumnName("notes")
            .HasMaxLength(2000);

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

        builder.OwnsMany(c => c.ImportantDates, id =>
        {
            id.ToTable("client_important_dates");
            
            id.WithOwner().HasForeignKey("ClientId");
            
            id.Property<Guid>("ClientId")
                .HasColumnName("client_id");

            id.HasKey("Id");

            id.Property(d => d.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            id.Property(d => d.Description)
                .HasColumnName("description")
                .HasMaxLength(200)
                .IsRequired();

            id.Property(d => d.Date)
                .HasColumnName("date")
                .IsRequired();

            id.Property(d => d.AlertEnabled)
                .HasColumnName("alert_enabled")
                .IsRequired();

            id.Property(d => d.AlertDaysBefore)
                .HasColumnName("alert_days_before")
                .IsRequired();
        });

        builder.HasIndex(c => c.UserId);
    }
}
