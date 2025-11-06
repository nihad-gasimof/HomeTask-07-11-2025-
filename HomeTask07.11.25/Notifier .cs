using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeTask07._11._25
{
    internal class Notifier
    {
        public delegate void NotificationHandler(string message);

        public static void SendNotification(string message,NotificationHandler notification)
        {
            notification(message);
        }
    }
}
