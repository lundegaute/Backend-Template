using Backend.DataTransfere.Dto;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services;

public class RoleService
{
    private readonly RoleRepository _roleRepository;

    public RoleService ( RoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }


    public async Task<ApiResponse<List<RoleDto>>> GetRolesAsync()
    {
        var roles = await _roleRepository.GetRolesAsync();

        var roleDtos = roles.Select(role => new RoleDto
        {
            Name = role.Name,
            Description = role.Description
        }).ToList();

        var apiResponse = ApiResponse<List<RoleDto>>.Success(roleDtos, 200);

        return apiResponse;
    }


    public async Task<ApiResponse<RoleDto>> GetRoleByIdAsync(int id)
    {
        if (id <= 0)
            return ApiResponse<RoleDto>.Failure(["Role not found"],["Not Found"], 400);
        
        var role = await _roleRepository.GetRoleByIdAsync(id);

        if ( role is null ) 
            return ApiResponse<RoleDto>.Failure(["Role not found"],["Not Found"], 400);

        var response = new RoleDto
        {
            Name = role.Name,
            Description = role.Description,
        };

        return ApiResponse<RoleDto>.Success(response, 200);
    }
}