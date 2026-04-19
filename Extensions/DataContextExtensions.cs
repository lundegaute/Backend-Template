using Microsoft.EntityFrameworkCore;

using Backend.Data;

namespace Backend.Extensions; 

public static class DataContextExtension
{
    public static IServiceCollection AddMyDataContextExtensions( this IServiceCollection services, WebApplicationBuilder builder )
    {
        var connectionString = builder.Configuration.GetConnectionString("FitnessTrackerConnectionString") ??
            throw new InvalidOperationException("Connection string not found");
        
        services.AddDbContext<DataContext>(options =>
        {
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        });

        return services;
    }
}