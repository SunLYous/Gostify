using Gostify.Common.Utils.Guard;
using Gostify.Domain.Service;
using Gostify.Domain.Service.ObjectTypeClassifier;
using Microsoft.Extensions.DependencyInjection;

namespace Gostify.Domain.Extensions;

public static partial class ServiceCollectionExtensions
{
    public static IServiceCollection AddDumbDomainServices(this IServiceCollection services)
    {
        Guard.NotNull(services, nameof(services));

        services.AddScoped<ITokenTypeClassifier, DumbTokenTypeClassifier>();
        services.AddScoped<IGostifyService, GostifyService>();

        return services;
    }
}