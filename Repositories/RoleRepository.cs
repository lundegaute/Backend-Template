using Backend.Models;
using Backend.Data;
using Microsoft.EntityFrameworkCore;


namespace Backend.Repositories;

public class RoleRepository
{
    private readonly DataContext _context;

    public RoleRepository ( DataContext context )
    {
        _context = context;
    }


    public async Task<IEnumerable<Role>> GetRolesAsync()
    {
        var roles = await _context.Roles.ToListAsync();

        return roles;
    }

    public async Task<Role?> GetRoleByIdAsync(int id)
    {
        var role = await _context.Roles.FindAsync(id);

        return role;
    }

    public async Task<Role?> GetRoleByNameAsync(string name)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == name);

        return role;
    }
}