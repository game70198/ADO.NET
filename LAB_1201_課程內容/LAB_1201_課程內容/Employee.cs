using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LAB_1201_課程內容
{
    internal class Employee
    {   // 屬性 or 欄位 or 全域變數
        public string EmployeeName {  get; set; }
        // 屬性 or 欄位 or 全域變數
        public static string CompanyName;//固定公司名 static
        // 屬性 or 欄位 or 全域變數
        private bool isLoginCalled = false;
        public void Login()
        {
            Console.WriteLine($"{ this.EmployeeName} 員工<登入>系統OK");
            isLoginCalled = true;
        }
        public void ClockIn()
        {
            // 判斷 登入系統
            if (isLoginCalled)
            {
                Console.WriteLine($"{this.EmployeeName} 員工<打卡>OK");
            }
            else
            {
                Console.WriteLine($"請先呼叫 Login 然後才可以ClockIn");
            }
            
        }


    }
}
