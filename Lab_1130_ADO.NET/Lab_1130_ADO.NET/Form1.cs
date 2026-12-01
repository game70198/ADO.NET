using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_1130_ADO.NET
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: 這行程式碼會將資料載入 'labdb1103DataSet.Member' 資料表。您可以視需要進行移動或移除。
            //底下只是討論作法
            this.memberTableAdapter.Fill(this.labdb1103DataSet.Member);
            //第一次改變成功: (假設) DataGridView的 資料行名稱 是隨著使用者的操作改變
            this.memberIDDataGridViewTextBoxColumn.HeaderText = "皮皮會員編號";
            this.memberNameDataGridViewTextBoxColumn.HeaderText = "噴火龍";
            //第2-1 次改變成功: 靠中文
            // ->dataGridView1 的資料行 的 標題文字
            dataGridView1.Columns[0].HeaderText = "Apple";
            dataGridView1.Columns[1].HeaderText = "Bee";
            //第 2-2 次改變成功:
            dataGridView1.Columns["memberIDDataGridViewTextBoxColumn"].HeaderText = "Cat";
            dataGridView1.Columns["memberNameDataGridViewTextBoxColumn"].HeaderText = "Dog";

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
