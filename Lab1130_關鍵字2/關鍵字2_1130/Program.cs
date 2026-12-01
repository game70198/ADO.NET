using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 關鍵字2_1130
{
    internal class Program
    {
        static void P3_用Iphone手機討論繼承()
        {
            //Iphone cat = new Iphone();              //你的手機
            //Console.WriteLine(cat.phoneColor);
            //Console.WriteLine(cat.phoneSpace);

            //Iphone dog = new Iphone("湖水藍","1TB");//老師的手機
            //Console.WriteLine(dog.phoneColor);
            //Console.WriteLine(dog.phoneSpace);

            //dog.鬧鐘();
            //dog.Call();
            //dog.Camera();

            Iphone18 fish = new Iphone18();
            Console.WriteLine(fish.phoneColor);
            Console.WriteLine(fish.phoneSpace);
            fish.鬧鐘();
            fish.Call();
            fish.Camera();
        }
        static void P4_用Iphone19手機討論繼承_base()
        {
            // Q: 如果 Iphone19 有建構子 呼叫的順序是什麼 
            // A: 先父在子 ->父先跑一次  子在跑一次
            //Iphone19 apple = new Iphone19();

            //Q:設計建構子 顏色 容量 立體投影
            //Iphone19 bee = new Iphone19("太空銀白", "2T");
            //Console.WriteLine(bee.phoneColor);
            //Console.WriteLine(bee.phoneSpace);

            Iphone19 ACE = new Iphone19("太空黑", "5T", true);
            Console.WriteLine(ACE.phoneColor);
            Console.WriteLine(ACE.phoneSpace);
            Console.WriteLine(ACE.立體投影);

        }
        static void P5_用Iphone19手機討論繼承_方法()
        {
            //Q:如果Iphone19 也有Call方法 和 Camera方法，呼叫方法時會呼叫
            //Iphone(父)還是Iphone19(子)
            //A:子
            Iphone19 x = new Iphone19();
            x.Call();
            x.Camera();

            Iphone y = new Iphone();
            y.Camera();
        }
        static void P6_用Member討論_getset ()
        {
        //    Member x = new Member();
        //    Console.WriteLine(x.MemberName);

        //    Member y = new Member("澤田綱吉");
        //    Console.WriteLine(y.MemberName);

         Member m1 = new Member();
         m1.MemberName = "藍波";
         m1.MemberAge = 19;
         Console.WriteLine(m1.MemberAge);


        }
        static void P7_用Member討論static()
        {
            //有三個會員,先註冊的人為1號 後面的+1
            //會員有一個查詢會員編號的方法
            //呼叫查詢會員編號的方法 主控台就顯示編號
            //1.有規劃MemberID 但如何實作? (每個會員多一號)
            //2.因為要測試 所以需要2-3個會員(new Member)
            //3.增加「查詢會員編號方法」(A會員呼叫到A姓名 B會員呼叫到B姓名)
            Member m1 = new Member("獄寺隼人");
            Console.WriteLine("方法1:" + m1.MemberName);
            Console.WriteLine("方法2:" + m1.GetMemberName());
            Member m2 = new Member("山本武");
            Console.WriteLine("方法2:" + m2.GetMemberName());
            Member m3 = new Member("六道骸");
            Console.WriteLine("方法2:" + m3.GetMemberName());
            
        }
        static void P7_用Member討論static_V2()
        {
            Member m1 = new Member("紅丸");
            //m1 =
            Console.WriteLine("紅丸的會員編號:" + m1.GetMemberID());

            Member m2 = new Member("蒼影");
            Console.WriteLine("蒼影的會員編號:" + m2.GetMemberID());

            Member m3 = new Member("白老");
            Console.WriteLine("白老的會員編號:" + m3.GetMemberID());

        }
        static void Main(string[] args)
        {
            P7_用Member討論static_V2();
        }
    }
}
