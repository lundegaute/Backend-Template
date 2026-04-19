using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;


public static class Seed
{
    public async static Task SeedFitnessTracker(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DataContext>();
        
        await context.Database.MigrateAsync();

        if ( await context.Roles.AnyAsync() )
            return;

        var roleAdmin = new Role { Name = "admin", Description = "Access to everything" };
        var userRole = new Role { Name = "user", Description = "Limited access" };

        await context.AddRangeAsync([roleAdmin, userRole]);
        await context.SaveChangesAsync();

    }
}