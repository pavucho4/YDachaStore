using System.ComponentModel.DataAnnotations;

namespace GardenShop.Models;

public class UpdateCartItemModel
{
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int Quantity { get; set; }
} 