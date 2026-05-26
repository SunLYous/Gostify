using Gostify.Infrastructure.PostgreSql.Profile;
using Microsoft.Extensions.DependencyInjection;

namespace Gostify.Infrastructure.PostgreSql.Extensions;

public static partial class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<ValidationRuleEntityProfile>();
        });

        return services;
    }
}