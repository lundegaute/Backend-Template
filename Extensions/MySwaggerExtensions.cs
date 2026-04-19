
namespace Backend.Extensions;

public static class MySwaggerExtensions 
{
    public static IServiceCollection AddMySwaggerExtensions(this IServiceCollection services) 
    {
        services.AddSwaggerGen();
        services.AddEndpointsApiExplorer();

        return services;
    }
}