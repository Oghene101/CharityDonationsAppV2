using System.Reflection;
using CharityDonationsAppV2.Application.Common.Contracts.Abstractions;
using CharityDonationsAppV2.Presentation.Middleware;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CharityDonationsAppV2.Presentation.Extensions;

public static class ConfigureServices
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddGrpc(options => { options.Interceptors.Add<GrpcExceptionInterceptor>(); });
        services.AddGrpcReflection();
        services.AddGrpcHealthChecks().AddCheck("my cool service", () => HealthCheckResult.Healthy(), ["grpc", "live"]);

        return services;
    }


    public static IEndpointRouteBuilder MapGrpcServices(this IEndpointRouteBuilder endpoints)
    {
        // Get all loaded assemblies (in case services live in multiple feature assemblies)
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();

        // Find all classes implementing IGrpcServiceMarker
        var grpcServiceTypes = assemblies
            .SelectMany(a => SafeGetTypes(a))
            .Where(t =>
                typeof(IGrpcServiceMarker).IsAssignableFrom(t) &&
                t is { IsAbstract: false, IsClass: true })
            .ToList();

        foreach (var serviceType in grpcServiceTypes)
        {
            // Find the generic MapGrpcService<T>() method
            var method = typeof(GrpcEndpointRouteBuilderExtensions)
                .GetMethod(nameof(GrpcEndpointRouteBuilderExtensions.MapGrpcService))
                ?.MakeGenericMethod(serviceType);

            method?.Invoke(null, new object[] { endpoints });

            Console.WriteLine($"Registered gRPC service: {serviceType.FullName}");
        }

        return endpoints;
    }

    private static IEnumerable<Type> SafeGetTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t is not null)!;
        }
    }
}