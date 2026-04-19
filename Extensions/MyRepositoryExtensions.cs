

using Backend.Repositories;

namespace Backend.Extensions;

public static class MyRepositoryExtensions
{
    public static IServiceCollection AddMyRepositoryExtensions (this IServiceCollection services)
    {
        services.AddScoped<RoleRepository>();
        services.AddScoped<UserRepository>();

        return services;
    }
}