using Backend.Services;

namespace Backend.Extensions;

public static class MyServiceExtensions
{
    public static IServiceCollection AddMyServiceExtensions(this IServiceCollection services )
    {
        services.AddScoped<RoleService>();
        services.AddScoped<AuthService>();

        return services;
    }
}