using static HomeTask07._11._25.Notifier;

namespace HomeTask07._11._25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //NotificationHandler notification;
            //notification = SmsService.SendSms;
            //notification += EmailService.SendEmail;
            //notification += PushNotificationService.SendPush;
            //Notifier.SendNotification("salam", notification);
            //CarService service = new CarService();
            //Console.WriteLine("Mator yoxlanilsin(he/yox)?");
            //if (Console.ReadLine()=="he")
            //{
            //service.Service += CarService.CheckEngine;
            //}
            //Console.WriteLine("isiq yoxlanilsin(he/yox)?");

            //if (Console.ReadLine() == "he")
            //{
            //    service.Service += CarService.CheckLights;

            //}
            //Console.WriteLine("tormoz yoxlanilsin(he/yox)?");

            //if (Console.ReadLine() == "he")
            //{
            //    service.Service += CarService.CheckBrakes;

            //}
            //Console.WriteLine("yag yoxlanilsin(he/yox)?");

            //if (Console.ReadLine() == "he")
            //{
            //    service.Service += CarService.CheckOil;

            //}
            //service.PerformService();
            ReportGenerator<List<int>> sales = new ReportGenerator<List<int>>();
            sales.Handler += ReportGenerator<int>.GenerateSalesReport;
            List<int> list= new List<int> { 1,2,3,4,5,6,7,2323,23234};
            sales.GenerateReport(list);
            ReportGenerator<List<string>> employe=new ReportGenerator<List<string>>();
            employe.Handler = ReportGenerator<string>.GenerateEmployeeReport;
            List<string> list1 = new List<string>();
            list1.Add("Nihad");
            list1.Add("Murad");
            list1.Add("Rashad");
        employe.GenerateReport(list1);

        }
    }
}
