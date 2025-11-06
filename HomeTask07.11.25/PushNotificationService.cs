using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeTask07._11._25
{
    internal class PushNotificationService
    {
        public static void SendPush(string message)
        {
            Console.WriteLine($"Email gonderildi : {message}");
        }
    }
}
