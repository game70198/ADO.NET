using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day4
{
    public partial class Form4_執行順序 : Form
    {
        //機器人說沒有
        //textBox1.Text += "A, ";
        //Console.WriteLine("A");

        // x1 : 跑在建構子前面?!
        // =>建議 把 new 放在 Load 事件裡面再去做
        //AppleBeeCat x1 = new AppleBeeCat("x1 -寫在建構子外面");
        public Form4_執行順序()
        {
            //還沒有new /尚未初始化 ->所以沒有Text屬性
            //textBox1.Text += "B, ";
            Console.WriteLine("B");
            //AppleBeeCat x2 = new AppleBeeCat("x2 -寫在建構子裡面");

            InitializeComponent();
            
           // textBox1.Text += "C, ";//這裡是建構子
            Console.WriteLine("C");
            //AppleBeeCat x3 = new AppleBeeCat("x3 -呼叫InitializeComponent之後");
        }

        private void Form4_執行順序_Load(object sender, EventArgs e)
        {
            textBox1.Text += "D, ";
            Console.WriteLine("D");

            AppleBeeCat x4 = new AppleBeeCat("x4 -寫在Load事件處理程序裡面");
        }
    }
    public class  AppleBeeCat
    {
        public AppleBeeCat(string 訊息)
        {   //因為 textBox1 是 Form4_執行順序 的成員，所以這裡不能使用 textBox1
            //textBox1.Text += "E, ";
            Console.WriteLine(訊息);
        }
    }
}
