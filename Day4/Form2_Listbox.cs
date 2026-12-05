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
    public partial class Form2_Listbox : Form
    {
        public Form2_Listbox()
        {
            InitializeComponent();
        }

        private void A1_Click(object sender, EventArgs e)
        {
            //目標1:ListBox 有沒有 Add or AddRange 可以用?
            //C1.Items.Add(B1.Text);
            //this.C1.Items.AddRange(new object[] {"A","B","C"});
            //目標2:把[元件/控制項]的名稱(Name)加入到 ListBox
            //C1.Items.Add(A1.Name);

            //目標3 :想把表單上的控制項"全部"一個一個加入
            //3-1: 為什麼 NAME 不行? 因為controls的集合是control
            //3.2: 要怎麼改? 把var改成control

            //object --->人
            //女生 男生
            foreach (Control item in this.Controls)
            {
                C1.Items.Add(item.Name);
            }

        }
    }
}
