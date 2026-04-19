using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Backend.DataTransfere.Requests;
using Backend.DataTransfere.Dto;
using Backend.Configurations;
using Backend.HelperMethods;
using Backend.Repositories;
using Backend.Models;


namespace Backend.Services;

public class AuthService
{
    private readonly JwtSettings _jwtSettings;
    private readonly UserSettings _userSettings;
    private readonly UserRepository _userRepository;
    private readonly RoleRepository _roleRepository;

    public AuthService(
        IOptions<JwtSettings> jwtSettings,
        IOptions<UserSettings> userSettings,
        UserRepository userRepository,
        RoleRepository roleRepository
        )
    {
        _jwtSettings = jwtSettings.Value;
        _userSettings = userSettings.Value;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }


    public async Task<ApiResponse<string>> RegisterUser(RegisterRequest registerRequest)
    {
        if (!Validation.Email(registerRequest.Email))
            return ApiResponse<string>.Failure(["Invalid email format"], ["ValidationError"], 400);
        if (!Validation.PasswordLength(registerRequest.Password, _userSettings.PasswordMinLength))
            return ApiResponse<string>.Failure(["Password is too short"], ["ValidationError"], 400);

        var passwordHasher = new PasswordHasher<User>();
        var hashedPassword = passwordHasher.HashPassword(null!, registerRequest.Password);

        var userRole = await _roleRepository.GetRoleByNameAsync("user");

        if (userRole is null)
            throw new KeyNotFoundException($"Role was not found with name: 'user'");

        var newUser = new User
        {
            Email = registerRequest.Email,
            HashedPassword = hashedPassword,
            FirstName = registerRequest.FirstName,
            LastName = registerRequest.LastName,
            Role = userRole
        };

        await _userRepository.RegisterUserAsync(newUser);

        return ApiResponse<string>.Success("User registered successfully", 200);
    }

    // Register Admin method


    public async Task<ApiResponse<string>> ValidateUser(LoginRequest loginRequest)
    {
        if (loginRequest is null)
            throw new ArgumentException($"Argument can not be null", nameof(loginRequest));

        var user = await _userRepository.GetUserByEmailAsync(loginRequest.Email);
        if (user is null)
            throw new KeyNotFoundException($"Invalid credentials");

        var passwordHasher = new PasswordHasher<User>();

        var isPasswordValid = passwordHasher.VerifyHashedPassword(user, user.HashedPassword, loginRequest.Password);

        if (isPasswordValid == PasswordVerificationResult.Success)
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine(user.Email);

            var token = GenerateToken(user);

            return ApiResponse<string>.Success(token, 200);
        }
        throw new UnauthorizedAccessException("Invalid credentials");
    }


    private string GenerateToken(User user)
    {
        var claims = new[] {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Unique identifier for the token
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // Adds the userID to the token claims
                new Claim(ClaimTypes.Email, user.Email), // Subject of the token, typically the user's email
                new Claim(ClaimTypes.Role, user.Role.Name), // User's role, can be used for authorization
            };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
            claims: claims,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}