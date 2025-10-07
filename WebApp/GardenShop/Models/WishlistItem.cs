using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GardenShop.Models;

public class WishlistItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int ProductId { get; set; }

    public DateTime AddedAt { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }

    public WishlistItem()
    {
        AddedAt = DateTime.UtcNow;
    }
} 