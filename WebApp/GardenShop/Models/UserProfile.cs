using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GardenShop.Models;

public class UserProfile
{
    [Key]
    public string UserId { get; set; } = null!;

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public DateTime? Birthdate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser User { get; set; } = null!;

    // Navigation properties
    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new HashSet<WishlistItem>();
    public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>();

    public UserProfile()
    {
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        Addresses = new List<Address>();
        WishlistItems = new HashSet<WishlistItem>();
        Reviews = new HashSet<Review>();
    }
} 