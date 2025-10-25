using System.ComponentModel.DataAnnotations;

namespace Hotel.Core.Entities;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = default!;

    [Range(0.0, 1000000)]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
