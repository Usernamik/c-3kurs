using System.Net;
using System.Net.Mail;
using Application.Common.Interfaces;
using Domain.Apartments;
using Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Email;

public class SmtpEmailSendingService(
    IOptions<EmailSettings> settings,
    ILogger<SmtpEmailSendingService> logger) : IEmailSendingService
{
    public async Task SendApartmentCreatedAsync(Apartment apartment, CancellationToken cancellationToken)
    {
        var current = settings.Value;

        if (!current.Enabled)
        {
            logger.LogInformation(
                "Email notifications are disabled; skipping the message about apartment {ApartmentId}.",
                apartment.Id.Value);

            return;
        }

        using var message = new MailMessage(current.FromAddress, current.ToAddress)
        {
            Subject = $"New apartment: {apartment.Title}",
            Body = $"Apartment '{apartment.Title}' ({apartment.Id.Value}) has been created."
        };

        using var client = new SmtpClient(current.Host, current.Port)
        {
            EnableSsl = current.UseSsl
        };

        if (!string.IsNullOrWhiteSpace(current.UserName))
        {
            client.Credentials = new NetworkCredential(current.UserName, current.Password);
        }

        await client.SendMailAsync(message, cancellationToken);
    }
}
