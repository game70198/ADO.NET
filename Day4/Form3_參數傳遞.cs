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
    public partial class Form3_參數傳遞 : Form
    {
        public Form3_參數傳遞()
        {
            InitializeComponent();
        }

        private void Apple(string x)
        {
            MessageBox.Show(x);
        }

        private void Bee(string x, TextBox y)
        {
            y.Text = x;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Apple(  textBox1.Text );
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //目標: 請根據下列的呼叫方式創造出對應的函式
            //想要把 兒童節 三個字 顯示在 textBox2 
            Bee("兒童節" , textBox2);
            Console.WriteLine(5566);
        }

        

    }
}
