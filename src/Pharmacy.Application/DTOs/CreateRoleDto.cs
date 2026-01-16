using System.ComponentModel.DataAnnotations;

namespace Pharmacy.Application.DTOs;

public class CreateRoleDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
}
