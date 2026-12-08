using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class CreateProductDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    public string Brand { get; set; } = string.Empty;

    [Required]
    public string PictureUrl { get; set; } = string.Empty;
    
    [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10.")]
    public int Rating { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least one.")]
    public int QuantityInStock { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage="Price must be greater than 0")]
    public decimal Price { get; set; }
}
