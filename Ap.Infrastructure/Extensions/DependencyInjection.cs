using Ap.Domain.Interfaces;
using Ap.Domain.Interfaces.Education;
using Ap.Infrastructure.Data;
using Ap.Infrastructure.Data.ApContext;
using Ap.Infrastructure.Repositories;
using Ap.Infrastructure.Repositories.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Ap.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = ApConnection.GetConnectionString(Ap.Domain.Enum.EnumApConnection.Education2);
            // Database Context with pooling
            services.AddDbContextPool<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);
                        sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                        sqlOptions.CommandTimeout(60);
                    });

                // Enable detailed errors and sensitive data logging in development
                //if (configuration.GetValue<bool>("DatabaseSettings:EnableDetailedErrors"))
                //{
                //options.EnableDetailedErrors();
                //}

                //if (configuration.GetValue<bool>("DatabaseSettings:EnableSensitiveDataLogging"))
                //{
                //options.EnableSensitiveDataLogging();
                //}
            });

            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Generic Repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // Specific Repositories
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();

            // Database Health Check
            //services.AddHealthChecks()
            //    .AddDbContextCheck<ApplicationDbContext>(
            //        name: "database",
            //        tags: new[] { "ready" });

            return services;
        }
    }
}