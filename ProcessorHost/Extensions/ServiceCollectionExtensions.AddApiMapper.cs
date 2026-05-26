using Gostify.Common.Utils.Guard;
using ProcessorHost.Profile;

namespace ProcessorHost.Extensions;

public static partial class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiMapper(this IServiceCollection services)
    {
        Guard.NotNull(services, nameof(services));

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<ValidateRequestProfile>();
        });

        return services;
    }
}