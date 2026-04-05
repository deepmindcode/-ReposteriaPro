using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ReposteriaPro.Infrastructure.Database;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        // Load environment variables from .env file
        var envFile = Path.Combine(Directory.GetCurrentDirectory(), "..", ".env");
        if (File.Exists(envFile))
        {
            foreach (var line in File.ReadAllLines(envFile))
            {
                if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("#") && line.Contains('='))
                {
                    var parts = line.Split('=', 2);
                    if (parts.Length == 2)
                    {
                        Environment.SetEnvironmentVariable(parts[0].Trim(), parts[1].Trim());
                    }
                }
            }
        }

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        // Get connection string from environment variable
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        string connectionString;

        if (!string.IsNullOrEmpty(databaseUrl))
        {
            // Convert PostgreSQL URI to Npgsql connection string format
            connectionString = ConvertPostgresUrlToConnectionString(databaseUrl);
        }
        else
        {
            // Fallback connection string
            connectionString = "Host=db.cvvsiqkakaonwdmjwpwj.supabase.co;Port=5432;Database=postgres;Username=postgres;Password=9SNPUrkR!YyHSfT;SSL Mode=Require;Trust Server Certificate=true";
        }

        optionsBuilder.UseNpgsql(connectionString);

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string ConvertPostgresUrlToConnectionString(string databaseUrl)
    {
        try
        {
            // Parse PostgreSQL URI: postgresql://user:password@host:port/database
            var uri = new Uri(databaseUrl);
            var userInfo = uri.UserInfo.Split(':');
            var username = userInfo[0];
            var password = userInfo.Length > 1 ? userInfo[1] : "";
            var host = uri.Host;
            var port = uri.Port > 0 ? uri.Port : 5432;
            var database = uri.AbsolutePath.TrimStart('/');

            return $"Host={host};Port={port};Database={database};Username={username};Password={password};SSL Mode=Require;Trust Server Certificate=true";
        }
        catch
        {
            // If parsing fails, return the original string
            return databaseUrl;
        }
    }
}
