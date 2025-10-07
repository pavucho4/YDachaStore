using System.ComponentModel.DataAnnotations;

namespace GardenShop.Models;

public class AddToWishlistModel
{
    [Required]
    public int ProductId { get; set; }
} 