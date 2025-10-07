using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GardenShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; } = 0.0m;

    public int CategoryId { get; set; }
    
    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
    public int StockQuantity { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new HashSet<WishlistItem>();
    public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>();

    public Product()
    {
        // Конструктор оставлен пустым, так как все значения инициализируются при объявлении
    }
} 