using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day4
{
    public partial class Form1_Combobox : Form
    {
        public Form1_Combobox()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //複習昨天
            //this.comboBox1.Items.Add("排骨飯");
            //MSTI77.皮卡丘

            //今天: AddRange
            //string[] apple = { "雞腿飯1", "排骨飯1" };//陣列 1.string
            //object[] apple = { "雞腿飯2", "排骨飯2" };//陣列 2.object
            //comboBox1.Items.AddRange(new object[2] { "雞腿飯3", "排骨飯3" });//陣列 3.直接打上去

            //今天目標1: Add ->使用者輸入什麼就加什麼
            comboBox1.Items.Add(    textBox1.Text   );
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //目標2: 加入前檢查comebox2 是否已經有相同的內容
            //沒有=>直接加入;有=>跟使用者說明已經有了
            foreach(string apple in comboBox2.Items)
            {
                if (apple == textBox2.Text)
                {
                    MessageBox.Show($"{textBox2.Text}此項目已存在");
                    return;//結束方法
                }
            }
            comboBox2.Items.Add(textBox2.Text);
            MessageBox.Show($"{textBox2.Text}已加入");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bool flag = false; //轉折
            string userinput = textBox3.Text;
            foreach (string item in comboBox3.Items)
            {
                if (item == userinput)
                {
                    flag = true;
                    break;
                }
            }
            // 風格
            string result = flag ? $"{userinput}重複" : $"{userinput}加入成功";
            //風格
            if(!flag)
            {
                comboBox3.Items.Add(userinput);
            }
            //風格       
            MessageBox.Show(result);
        }
    }
}
