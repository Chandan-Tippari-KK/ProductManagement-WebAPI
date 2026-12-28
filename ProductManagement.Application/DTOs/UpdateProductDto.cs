using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class UpdateProductDto
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "Product name must contain between 3 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500,
        ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }
}
