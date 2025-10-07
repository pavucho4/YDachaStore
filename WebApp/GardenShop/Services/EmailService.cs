using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Net.Mail;
using System.Net;
using GardenShop.Models;

namespace WebApp.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(Message message)
    {
        var smtpSettings = _configuration.GetSection("SmtpSettings");
        var client = new SmtpClient(smtpSettings["Host"])
        {
            Port = int.Parse(smtpSettings["Port"]),
            Credentials = new NetworkCredential(smtpSettings["Username"], smtpSettings["Password"]),
            EnableSsl = bool.Parse(smtpSettings["EnableSsl"])
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(smtpSettings["From"]),
            Subject = message.Subject,
            Body = message.Content,
            IsBodyHtml = true
        };

        foreach (var to in message.To)
        {
            mailMessage.To.Add(to);
        }

        await client.SendMailAsync(mailMessage);
    }

    public async Task SendOrderConfirmationAsync(Order order, List<CartItem> cartItems)
    {
        var smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(_configuration["Email:Username"], _configuration["Email:Password"]),
            EnableSsl = true,
        };

        var message = new MailMessage
        {
            From = new MailAddress(_configuration["Email:Username"]),
            Subject = $"Новый заказ #{order.Id}",
            IsBodyHtml = true,
            To = { _configuration["Email:AdminEmail"] }
        };

        // Формируем содержимое письма
        var body = new System.Text.StringBuilder();
        body.AppendLine("<h2>Новый заказ</h2>");
        body.AppendLine($"<p>Номер заказа: {order.Id}</p>");
        body.AppendLine($"<p>Дата: {order.CreatedAt}</p>");
        body.AppendLine("<h3>Состав заказа:</h3>");
        body.AppendLine("<table border='1' style='border-collapse: collapse; width: 100%;'>");
        body.AppendLine("<tr><th>Товар</th><th>Количество</th><th>Цена</th><th>Сумма</th></tr>");

        decimal total = 0;
        foreach (var item in cartItems)
        {
            var itemTotal = item.Product.Price * item.Quantity;
            total += itemTotal;
            body.AppendLine($"<tr>");
            body.AppendLine($"<td>{item.Product.Name}</td>");
            body.AppendLine($"<td>{item.Quantity}</td>");
            body.AppendLine($"<td>{item.Product.Price:C}</td>");
            body.AppendLine($"<td>{itemTotal:C}</td>");
            body.AppendLine($"</tr>");
        }

        body.AppendLine("</table>");
        body.AppendLine($"<h3>Общая сумма: {total:C}</h3>");

        message.Body = body.ToString();

        await smtpClient.SendMailAsync(message);
    }
} 