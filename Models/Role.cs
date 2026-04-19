

namespace Backend.Models;

public class Role : BaseObject
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

}