using System.ComponentModel.DataAnnotations;

namespace Hotel.Core.DTOs;

public class ProductDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = default!;

    [Range(0.0, 1000000)]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
