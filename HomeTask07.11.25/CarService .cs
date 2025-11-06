using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeTask07._11._25
{
    internal class CarService
    {
        public delegate void ServiceDelegate() ;
        public ServiceDelegate Service;
        public void PerformService( )
        {
            Service.Invoke();
        }
       public static void CheckOil()
        {
            Console.WriteLine(" Yağ seviyyesi yoxlanildi.");
        }

        public static void CheckBrakes()
        {
            Console.WriteLine(" eylec sistemii yoxlanildi.");
        }

        public static void CheckEngine()
        {
            Console.WriteLine(" mator vezyeti yoxlanildi.");
        }

        public static void CheckLights()
        {
            Console.WriteLine(" isiq sistemi yoxlanildi.");
        }
    }
}
