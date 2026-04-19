using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Backend.Models;
using System.Security.Claims;

namespace Backend.Data;

public class DataContext: DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public DataContext(DbContextOptions<DataContext> options, IHttpContextAccessor httpContextAccessor ) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private string currentUser => 
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email) ?? "System";

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }


    // Whenever i save changes to the database, BaseObject createdAt and UpdatedAt will be updated
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {

        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseObject && (
                e.State == EntityState.Added ||
                e.State == EntityState.Modified
            ));
        
        foreach( var entry in entries )
        {
            ((BaseObject)entry.Entity).UpdatedAt = DateTime.UtcNow;
            ((BaseObject)entry.Entity).UpdatedBy = currentUser;

            if ( entry.State == EntityState.Added )
            {
                ((BaseObject)entry.Entity).CreatedAt = DateTime.UtcNow;
                ((BaseObject)entry.Entity).CreatedBy = currentUser;

            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}