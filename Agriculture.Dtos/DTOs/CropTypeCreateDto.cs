using System.ComponentModel.DataAnnotations;

namespace Agriculture.Dtos;

public class CropTypeCreateDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public required string Name { get; set; }

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "CreatedBy is required")]
    public int CreatedBy { get; set; }
}
