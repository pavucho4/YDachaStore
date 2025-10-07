using System.Threading.Tasks;
using System.Collections.Generic;
using GardenShop.Models;

namespace WebApp.Services;

public class Message
{
    public string[] To { get; set; }
    public string Subject { get; set; }
    public string Content { get; set; }

    public Message(string[] to, string subject, string content)
    {
        To = to;
        Subject = subject;
        Content = content;
    }
}

public interface IEmailService
{
    Task SendEmailAsync(Message message);
    Task SendOrderConfirmationAsync(Order order, List<CartItem> cartItems);
} 