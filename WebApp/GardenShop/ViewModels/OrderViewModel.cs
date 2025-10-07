using System.ComponentModel.DataAnnotations;

namespace GardenShop.ViewModels;

public class OrderViewModel
{
    [Required(ErrorMessage = "Имя обязательно")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон обязателен")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Улица обязательна")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "Город обязателен")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Регион обязателен")]
    public string Region { get; set; } = string.Empty;

    [Required(ErrorMessage = "Почтовый индекс обязателен")]
    public string PostalCode { get; set; } = string.Empty;

    public string? Notes { get; set; }
} 