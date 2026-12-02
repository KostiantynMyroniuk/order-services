namespace Notification.Worker.Infrastructure.Email.Smtp
{
    public class SmtpOptions
    {
        public const string Section = "Email:Smtp";
        public required string Server { get; set; } = "smtp.gmail.com";
        public required int Port { get; set; } = 587;
        public required string FromEmail { get; set; }
        public required string AppPassword { get; set; }
    }
}
