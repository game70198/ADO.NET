using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1201_課程內容
{
    internal class Program
    {
        static void P8_用員工複習關鍵字()
        {
            Employee X1 = new Employee();
            X1.EmployeeName = "亞古獸";
            X1.Login();
            X1.ClockIn();

            Employee X2 = new Employee();
            X2.EmployeeName = "加布獸";
            //X2.Login();
            X2.ClockIn();

        }
        static void Main(string[] args)
        {
            P8_用員工複習關鍵字();
        }
    }
}
