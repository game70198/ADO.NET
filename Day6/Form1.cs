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

namespace Day6
{
    public partial class Form1 : Form
    {
        //風格
        //屬性 or 欄位 or 全域變數
        SqlConnection conn;
        SqlDataAdapter adapter;
        DataSet ds;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new SqlConnection(Day6.Properties.Settings.Default.AdventureWorks);
            adapter = new SqlDataAdapter();
            ds = new DataSet();
        }

        private void btnALL_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM sales.currency";
            adapter.SelectCommand = new SqlCommand(sql, conn);
            if (ds.Tables["Currency"] != null) ds.Tables["Currency"].Clear();
            adapter.Fill(ds, "Currency");
            dataGridView1.DataSource = ds.Tables["Currency"];
        }

        private void btnWhere_Click(object sender, EventArgs e)
        {
            string sql = ("SELECT * FROM sales.Currency where CurrencyCODE = 'JPY' ");
            adapter.SelectCommand = new SqlCommand(sql, conn);
            if (ds.Tables["Currency"] != null) ds.Tables["Currency"].Clear();
            adapter.Fill(ds, "Currency");
            dataGridView1.DataSource = ds.Tables["Currency"];

        }

        private void btnWhereV2_Click(object sender, EventArgs e)
        {
            //@名稱 -> AddWithValue("@名稱",值)
            string sql = ("SELECT * FROM sales.Currency where CurrencyCODE =@cat ");
            adapter.SelectCommand = new SqlCommand(sql, conn);
            adapter.SelectCommand.Parameters.AddWithValue("@cat", textBox1.Text);

            if(ds.Tables["Currency"] != null) ds.Tables["Currency"].Clear();
            adapter.Fill(ds, "Currency");
            dataGridView1.DataSource = ds.Tables["Currency"];
        }

       
    }
}
