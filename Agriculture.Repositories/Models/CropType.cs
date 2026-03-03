namespace Agriculture.Repositories.Models;

public class CropType : Base
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
