using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAss03.Question_03
{
    internal class SmsNotificationService : INotificationService
    {
        public string SendNotification(string recipient, string message)
        {
            return ($"Sending Sms to {recipient} : {message}");
        }
    }
}
