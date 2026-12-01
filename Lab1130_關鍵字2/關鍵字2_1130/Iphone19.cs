using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 關鍵字2_1130
{
    internal class Iphone19 : Iphone
    {
        public bool 立體投影; //假設
        public Iphone19()  
       {
            Console.WriteLine("Iphone19建構子 - 子1");
        }
        //Q:設計建構子 顏色 容量 立體投影
        public Iphone19(string 顏色, string 容量)
        {
            Console.WriteLine("phone19建構子 - 子2");
            this.phoneColor = 顏色;
            this.phoneSpace = 容量;
        }
        public Iphone19(string 顏色, string 容量, bool 立體投影) : base(顏色, 容量) 
        {
            Console.WriteLine("phone19建構子 - 子3");
            //this.phoneColor = 顏色;
            //this.phoneSpace = 容量;
            this.立體投影 = 立體投影;
        }
        public new void Call() //如果沒有new只會顯示子
        {
            Console.WriteLine("子:Iphone19的打電話");
        }
        public override void Camera()
        {
            Console.WriteLine("子:Iphone19的照相機");
        }
    }
}
