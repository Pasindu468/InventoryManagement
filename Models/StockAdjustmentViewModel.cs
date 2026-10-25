using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models;

public class StockAdjustmentViewModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
    public int NewQuantity { get; set; }
}