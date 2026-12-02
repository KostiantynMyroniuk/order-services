using System;
using System.Collections.Generic;
using System.Text;

namespace Notification.Worker.Infrastructure.Email
{
    public interface IMessageSender
    {
        Task SendMessageAsync(string userEmail);
    }
}
