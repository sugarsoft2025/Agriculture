namespace Agriculture.Dtos;

public class CropTypeDto : BaseDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
