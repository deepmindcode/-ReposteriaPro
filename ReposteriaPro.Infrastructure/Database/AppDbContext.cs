using Microsoft.EntityFrameworkCore;
using ReposteriaPro.Domain.Entities.Clients;
using ReposteriaPro.Domain.Entities.Learning;
using ReposteriaPro.Domain.Entities.Orders;
using ReposteriaPro.Domain.Entities.Quotes;
using ReposteriaPro.Domain.Entities.Recipes;
using ReposteriaPro.Domain.Entities.Users;

namespace ReposteriaPro.Infrastructure.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<ClientEntity> Clients { get; set; }
    public DbSet<RecipeEntity> Recipes { get; set; }
    public DbSet<QuoteEntity> Quotes { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<LearningCategoryEntity> LearningCategories { get; set; }
    public DbSet<LearningLinkEntity> LearningLinks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
