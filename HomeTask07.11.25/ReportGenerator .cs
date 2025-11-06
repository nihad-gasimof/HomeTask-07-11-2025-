using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeTask07._11._25
{
    internal class ReportGenerator<T>
    {
        public delegate void ReportHandler<T>(T entity);
       public  ReportHandler<T> Handler;
        public void GenerateReport(T data)
        {
            Handler.Invoke(data);
        }
        public static void GenerateSalesReport(List<int> sales)
        {
            double sum = 0;
            sum = sales.Average();
            Console.WriteLine($"Satis ortalamasi {sum}");
        }
        public static void GenerateEmployeeReport(List<string> employees)
        {
            Console.WriteLine("Isciler:");
            foreach (string employee in employees)
            {
                Console.WriteLine(employee.ToString());
            }
            Console.WriteLine($"iscilerin sayi {employees.Count}");
        }
        public static void GenerateErrorReport(List<string> errors)
        {


            Console.WriteLine(" xetalar:");
            foreach (var error in errors)
            {
                Console.WriteLine(error);
            }
        }
    }
}