using Gostify.Domain.Repository;
using Gostify.Infrastructure.PostgreSql.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Gostify.Infrastructure.PostgreSql.Extensions;

public static partial class ServiceCollectionExtensions
{
    public static IServiceCollection AddPostgreSql(
        this IServiceCollection services,
        HostBuilderContext context)
    {
        var connectionString = context.Configuration.GetConnectionString("PostgreSql");

        services.AddDbContextFactory<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IValidationRulesRepository, ValidationRulesRepository>();

        return services;
    }
}