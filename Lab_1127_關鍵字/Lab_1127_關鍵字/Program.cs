using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1127_關鍵字
{
    internal class Program
    {   
        static void P1_學生討論class關鍵字()
        {
            //新學生 -> 根據(各式各樣)類別 創造(各式各樣)物件
            Student 小智 = new Student();
            小智.國文 = 100;
            小智.英文 = 100;

            //新學生: 比較符合現實情況
            Student s1 = new Student();
            s1.姓名 = "小霞";

            //新學生
            Student s2 = new Student("小剛");

        }
        static void P2_用奧米加獸講_partial()
        {
            奧米加獸 x = new 奧米加獸();

            x.型態 = "慈悲型態";
            x.招式 = "暴龍之劍";

            Console.WriteLine(x.招式);
            Console.WriteLine(x.型態);
        }
        static void Main(string[] args)
        {
          
        }
    }
}
