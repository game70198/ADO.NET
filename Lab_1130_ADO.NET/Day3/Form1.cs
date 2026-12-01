using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1APPLE_Click(object sender, EventArgs e)
        {
            //HTML 時代:alert
            //主控台時代:Console.WriteLine()
            //window form 應用程式:MessageBox.Show()
            //MessageBox.Show("測試訊息OK");

            //目標:使用者在 textbox 輸入;show 輸入的值
            MessageBox.Show(    textBox1.Text   );
        }

        private void button2bee_Click(object sender, EventArgs e)
        {
            //目標: 如果使用者輸入小於兩個字 就顯示錯誤

            if (textBox1.Text.Length < 2)
            {
                label2.Text = "姓名字數過短";
            }
            else
            {
                label2.Text = "姓名字數OK";
            }
        }
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
