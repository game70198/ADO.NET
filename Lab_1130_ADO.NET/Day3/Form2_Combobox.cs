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
    public partial class Form2_Combobox : Form
    {
        public Form2_Combobox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            // 目標: 觀察Designer.cs
            // 1.找到combobox1 機器人是怎麼放東西進去的
            // 2.造樣造句 把combobox2放東西進去

            this.comboBox2.Items.AddRange(new object[] {
            "家庭教師",
            "獵人",
            "我獨自升級",
            "海賊王",
            "當我轉生史萊姆",
            "刀劍神域"});

            //模仿到一半發現有 Add可以用 ->然後就放棄 AddRange 了
            //this.comboBox2.Items.Add("死神");
            //this.comboBox2.Items.Add(7533967);
            //this.comboBox2.Items.Add(true);
        }
    }
}
