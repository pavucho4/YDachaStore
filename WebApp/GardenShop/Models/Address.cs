using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GardenShop.Models;

public class Address
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; }
    public virtual ApplicationUser User { get; set; }

    [Required]
    [StringLength(100)]
    public string Street { get; set; }

    [Required]
    [StringLength(50)]
    public string City { get; set; }

    [Required]
    [StringLength(50)]
    public string Region { get; set; }

    [Required]
    [StringLength(10)]
    public string PostalCode { get; set; }

    public string? Notes { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public virtual ICollection<Order> Orders { get; set; }

    public Address()
    {
        UserId = string.Empty;
        Street = string.Empty;
        City = string.Empty;
        Region = string.Empty;
        PostalCode = string.Empty;
        User = new ApplicationUser();
        CreatedAt = DateTime.UtcNow;
        Orders = new HashSet<Order>();
    }
} 