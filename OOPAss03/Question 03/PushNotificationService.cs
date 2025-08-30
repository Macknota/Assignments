using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss03.Question_03
{
    internal class PushNotificationService : INotificationService
    {
        public string SendNotification(string recipient, string message)
        {
            return ($"Sending PushNotification to {recipient} : {message}");
        }
    }
}
