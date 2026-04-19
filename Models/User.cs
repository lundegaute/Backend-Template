
namespace Backend.Models;

public class User : BaseObject
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string HashedPassword { get; set; }

    public int RoleId { get; set;}
    public required Role Role { get; set; }


    public required string FirstName { get; set; }
    public required string LastName { get; set; }

}