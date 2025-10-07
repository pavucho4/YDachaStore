using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace GardenShop.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;

    [Required]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string CustomerName { get; set; } = null!;

    [Required]
    [Phone]
    public string CustomerPhone { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string CustomerEmail { get; set; } = null!;

    // Address Information
    [Required]
    public string Street { get; set; } = null!;

    [Required]
    public string City { get; set; } = null!;

    [Required]
    public string Region { get; set; } = null!;

    [Required]
    public string PostalCode { get; set; } = null!;

    public string? Notes { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public Order()
    {
        OrderItems = new HashSet<OrderItem>();
    }
}

public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
} 