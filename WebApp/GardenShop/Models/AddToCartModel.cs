using System.ComponentModel.DataAnnotations;

namespace GardenShop.Models;

public class AddToCartModel
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
    public int Quantity { get; set; } = 1;
} 