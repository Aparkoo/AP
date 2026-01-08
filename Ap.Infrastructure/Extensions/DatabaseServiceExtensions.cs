using Ap.Domain.Interfaces;
using Ap.Domain.Interfaces.Education;
using Ap.Infrastructure.Data;
using Ap.Infrastructure.Data.DbContext;
using Ap.Infrastructure.Repositories;
using Ap.Infrastructure.Repositories.Education;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Data;




namespace Ap.Infrastructure.Extensions
{
    public static class DatabaseServiceExtensions
    {
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Get connection string
            var connectionString = ApConnection.GetConnectionString(Ap.Domain.Enum.EnumApConnection.Education2);

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found.");
            }

            // Add DbContext with pooling
            //services.AddDbContextPool<ApplicationDbContext>(options =>
//            {
//                options.UseSqlServer(
//                    connectionString,
//                    sqlServerOptions =>
//                    {
//                        sqlServerOptions.MigrationsAssembly(
//                            typeof(ApplicationDbContext).Assembly.FullName);

//                        // Enable resilience
//                        sqlServerOptions.EnableRetryOnFailure(
//                            maxRetryCount: 5,
//                            maxRetryDelay: TimeSpan.FromSeconds(30),
//                            errorNumbersToAdd: null);

//                        // Enable query splitting
//                        sqlServerOptions.UseQuerySplittingBehavior(
//                            QuerySplittingBehavior.SplitQuery);
//                    });

//                // Enable detailed errors (development only)
//#if DEBUG
//                options.EnableSensitiveDataLogging();
//                options.EnableDetailedErrors();
//                options.LogTo(Console.WriteLine, LogLevel.Information);
//#endif
//            });

            // Add DbConnection for Dapper or other ADO.NET operations
            //services.AddScoped<IDbConnection>(sp =>
            //{
            //    var connection = new SqlConnection(connectionString);
            //    connection.Open();
            //    return connection;
            //});

            // Add Unit of Work
            //services.AddScoped<IUnitOfWork, UnitOfWork>();

            //services.AddScoped<IProductRepository, ProductRepository>();
            //services.AddScoped<ICategoryRepository, CategoryRepository>();

            //services.AddHealthChecks()
            //    .AddDbContextCheck<ApplicationDbContext>(
            //        name: "database",
            //        tags: new[] { "ready" });

            return services;
        }

        //public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        //{
        //    using var scope = app.Services.CreateScope();
        //    var services = scope.ServiceProvider;

        //    try
        //    {
        //        var context = services.GetRequiredService<ApplicationDbContext>();

        //        // Apply pending migrations
        //        await context.Database.MigrateAsync();

        //        // Seed data
        //        //await SeedDataAsync(context);

        //        app.Logger.LogInformation("Database migrated successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        app.Logger.LogError(ex, "An error occurred while migrating the database.");
        //        throw;
        //    }

        //    return app;
        //}

        //private static async Task SeedDataAsync(ApplicationDbContext context)
        //{
        //    // Check if database already has data
        //    if (!context.Categories.Any())
        //    {
        //        await context.Categories.AddRangeAsync(
        //            new Category { Id = 1, Name = "Electronics", Slug = "electronics" },
        //            new Category { Id = 2, Name = "Books", Slug = "books" },
        //            new Category { Id = 3, Name = "Clothing", Slug = "clothing" }
        //        );

        //        await context.SaveChangesAsync();
        //    }
        //}
    }
}