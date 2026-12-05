using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day4
{
    public partial class Form5_第一次連線資料庫 : Form
    {
        public Form5_第一次連線資料庫()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {   
            // 1.sql指令
            string sql = "select * from sales.currency";

            // 2.連線字串
            string connstr = @"Data Source=.\SQLexpress01;Initial Catalog=AdventureWorks;Integrated Security=True;Encrypt=False";

            // *新* 3.連線物件
            SqlConnection conn = new SqlConnection(connstr);

            // *新* 4.外星人/走路工/資料配接器
            SqlDataAdapter pika = new SqlDataAdapter(sql, conn);

            // *新* 5.資料存放地
            DataSet ds = new DataSet();

            // *新* 6.走路工 出門 + 帶資料回來
            pika.Fill(ds, "CatDog");

            // *新* 7.帶到畫面上
            dataGridView1.DataSource = ds.Tables["CatDog"];

           
            //this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            
            //enum -> 列舉 ->條列/舉出
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // 改變標題文字 -> Day2 Form1
            //dataGridView1.Columns[0].HeaderText = "幣別縮寫";
            //dataGridView1.Columns[1].HeaderText = "全    名";
            //dataGridView1.Columns[2].HeaderText = "修改時間";

            // 改變標題文字 v2
            string[] apple = { "幣別縮寫", "全    名", "修改時間" };
            Bee(apple,dataGridView1);
        }
        private void Bee(string[] cat, DataGridView dog)
        {
           for (int i = 0; i < cat.Length; i++)
            {
                dog.Columns[i].HeaderText = cat[i];
            }
        }
    }
}
