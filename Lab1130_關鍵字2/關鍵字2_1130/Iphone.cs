using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 關鍵字2_1130
{
    internal class Iphone
    {
        //紀錄 容量 ,顏色; 1-N的建構子

        public string phoneSpace;
        public string phoneColor;
        public Iphone()
        {
            Console.WriteLine("Iphone建構子 - 父1");
            phoneColor = "白";
            phoneSpace = "512";
        }
        public Iphone(string phoneColor, string phoneSpace)
        {
            Console.WriteLine("Iphone建構子 - 父2");
           this.phoneSpace = phoneSpace; //名稱重複時 前面要+this
           this.phoneColor = phoneColor; 
        }
        public  void 鬧鐘() //static拿掉
        {
            Console.WriteLine("父:Iphone的鬧鐘");
        }
        // 方法:打電話 Call,照相機 Camera
        public void Call() 
        {
            Console.WriteLine("父:Iphone的打電話");
        }
        public virtual void Camera()
        {
            Console.WriteLine("父:Iphone的照相機");
        }
    }
}
