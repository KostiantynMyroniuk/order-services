using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Notification.Worker.Infrastructure.Email.Smtp
{
    public class SmtpEmailSender(
        IOptions<SmtpOptions> options,
        ILogger<SmtpEmailSender> logger) : IMessageSender
    {
        public async Task SendMessageAsync(string userEmail)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(options.Value.FromEmail));
            message.To.Add(MailboxAddress.Parse(userEmail));
            message.Subject = "Order Created";
            message.Body = new TextPart("html")
            {
                Text = "<strong>Your order has been created successfully.</strong>"
            };

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(
                    options.Value.Server,
                    options.Value.Port,
                    MailKit.Security.SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(
                    options.Value.FromEmail,
                    options.Value.AppPassword);

                await client.SendAsync(message);

                logger.LogInformation("Email sent to {userEmail} successfully.", userEmail);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
