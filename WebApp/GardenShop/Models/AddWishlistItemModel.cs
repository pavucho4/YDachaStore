using System.ComponentModel.DataAnnotations;

namespace GardenShop.Models;

public class AddWishlistItemModel
{
    [Required]
    public int ProductId { get; set; }
} 