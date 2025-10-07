using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GardenShop.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(50)]
    public string? FirstName { get; set; }

    [Required]
    [StringLength(50)]
    public string? LastName { get; set; }

    public DateTime? BirthDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public virtual ICollection<Order>? Orders { get; set; }
    public virtual ICollection<CartItem>? CartItems { get; set; }
    public virtual ICollection<WishlistItem>? WishlistItems { get; set; }
    public virtual ICollection<Review>? Reviews { get; set; }
    public virtual ICollection<Address>? Addresses { get; set; }
    public virtual UserProfile? Profile { get; set; }

    public ApplicationUser()
    {
        Orders = new HashSet<Order>();
        Addresses = new HashSet<Address>();
        WishlistItems = new HashSet<WishlistItem>();
    }
} 