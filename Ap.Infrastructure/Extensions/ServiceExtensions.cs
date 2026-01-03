using Ap.Domain.Interfaces;
using Ap.Infrastructure.Data;
using Ap.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Ap.Infrastructure.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // اضافه کردن DbContext با pooling
            services.AddDbContextPool<EducationDbContext>(options =>
            {
                options.UseSqlServer(
                    ApConnection.GetConnectionString(Ap.Domain.Enum.EnumApConnection.Education2),
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly(typeof(EducationDbContext).Assembly.FullName);
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);
                        sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                    });

#if DEBUG
                options.EnableDetailedErrors();
                options.EnableSensitiveDataLogging();
#endif
            });

            // ثبت UnitOfWork به صورت Scoped
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ثبت ریپازیتوری عمومی به صورت Scoped
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}