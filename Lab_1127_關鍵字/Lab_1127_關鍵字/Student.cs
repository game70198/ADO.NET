using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1127_關鍵字
{
    internal class Student
    {
        /*資料型態: 字串, 數字, 陣列, 清單, 浮點數, 布林值...*/
        /*學號,姓名,國文,英文,數學*/

        private string 學號;
        public string 姓名;
        public double 國文;
        public double 英文;
        public double 數學;

        // public string 配偶;(?)

        /*constructor (建構子|建構函式*/
        //1.public
        //2.建構函式 的名稱 跟類別名稱一樣
        //3.不可以寫回傳值 也不可以寫void
        public Student() 
        {
            Console.WriteLine("建構 A");
        }
        public Student(string apple)
        {
            Console.WriteLine("建構 B");
        }
    }
}
