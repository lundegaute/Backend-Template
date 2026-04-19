using Microsoft.AspNetCore.Mvc;
using Backend.DataTransfere.Requests;
using Backend.DataTransfere.Dto;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoleController : ControllerBase
{
    private readonly RoleService _roleService;

    public RoleController(RoleService roleService)
    {
        _roleService = roleService;
    }


    [HttpGet]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetRolesAsync()
    {
        var response = await _roleService.GetRolesAsync();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetRoleByIdAsync([FromRoute] int id)
    {
        var response = await _roleService.GetRoleByIdAsync(id);

        return Ok(response);
    }

    
}