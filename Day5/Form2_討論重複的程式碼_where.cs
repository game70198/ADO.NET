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

namespace Day5
{
    public partial class Form2_討論重複的程式碼_where : Form
    {
        //風格
        //屬性 or 欄位 or 全域變數
        SqlConnection conn;
        SqlDataAdapter da;
        DataSet ds;
        public Form2_討論重複的程式碼_where()
        {
            InitializeComponent();
        }
        //風格
        private void 帶資料回來放到畫面上 (string sql)
        {
            //小智
            da.SelectCommand = new SqlCommand(sql, conn);

            //小霞
            SqlCommand cmd = new SqlCommand(sql, conn);
            da.SelectCommand = cmd;
            //打掃ds ->如果有才打掃 沒有的話就不用
            if (ds.Tables["Currency"] != null && ds.Tables["Currency"].Rows.Count > 0)
            {
                ds.Tables["Currency"].Clear();
            }

            da.Fill(ds, "Currency");
            dataGridView1.DataSource = ds.Tables["Currency"];

            // 根據所有資料內容自動調整欄寬
            dataGridView1.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.AllCells;

        }
        //昨天的約定
        private void Form2_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(Day5.Properties.Settings.Default.AppleConnStrBee);
            //沒辦法在這裡放SQL,因為每個按鈕要做的事情不一樣
            da = new SqlDataAdapter();
            ds = new DataSet();
        }
        private void btnFill_Click(object sender, EventArgs e)
        {
            帶資料回來放到畫面上("SELECT * FROM sales.currency");
            //da.SelectCommand = new SqlCommand("SELECT * FROM sales.currency", conn);
            //// 打掃ds ->如果有才打掃 沒有的話就不用
            //if (ds.Tables["Cat"] != null)
            //{
            //    ds.Tables["Cat"].Clear();
            //}

            //da.Fill(ds, "Cat");
            //dataGridView1.DataSource = ds.Tables["Cat"];


        }

        private void btntest2_Click(object sender, EventArgs e)
        {

            帶資料回來放到畫面上("SELECT * FROM sales.Currency where CurrencyCODE = 'JPY'");
            //da.SelectCommand = new SqlCommand("SELECT * FROM sales.Currency where CurrencyCODE = 'JPY'", conn);
            //// 打掃ds->如果有資料列 才打掃 沒有的話就不用掃
            //if (ds.Tables["Currency"] != null
            //    && ds.Tables["Currency"].Rows.Count > 0)
            //{
            //    ds.Tables["Currency"].Clear();
            //}


            //da.Fill(ds, "Currency");
            //dataGridView1.DataSource = ds.Tables["Currency"];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //不要串字串!!!! 不可以
            帶資料回來放到畫面上("SELECT * FROM sales.Currency where CurrencyCODE ='"
                + textBox1.Text + "'");
        }
    }
}
