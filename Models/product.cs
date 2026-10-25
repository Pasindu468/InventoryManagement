using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a product name")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a product code")]
    [StringLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a category")]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0.01, 100000000, ErrorMessage = "Price must be greater than zero")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Reorder level cannot be negative")]
    public int ReorderLevel { get; set; }

    [NotMapped]
    public bool IsLowStock => Quantity <= ReorderLevel;
}