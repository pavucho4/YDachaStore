using System.ComponentModel.DataAnnotations;

namespace GardenShop.Areas.Api.Models;

public class OrderViewModel
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? Region { get; set; }
    public string? PostalCode { get; set; }
    public string? Notes { get; set; }
} 