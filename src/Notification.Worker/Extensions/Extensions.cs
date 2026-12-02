using MassTransit;
using Notification.Worker.Infrastructure.Email;
using Notification.Worker.Infrastructure.Email.Smtp;

namespace Notification.Worker.Extensions
{
    public static class Extensions
    {
        public static void AddServices(this IHostApplicationBuilder builder)
        {
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumers(typeof(Extensions).Assembly);

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(builder.Configuration.GetConnectionString("RabbitMq"));
                    
                    cfg.ConfigureEndpoints(context);
                });
            });

            builder.Services.AddScoped<IMessageSender, SmtpEmailSender>();

            builder.Services.AddOptions<SmtpOptions>()
                .BindConfiguration(SmtpOptions.Section)
                .ValidateOnStart();
        }
    }
}
