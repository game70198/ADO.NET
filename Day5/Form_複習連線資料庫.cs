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
    public partial class Form_複習連線資料庫 : Form
    {
        public Form_複習連線資料庫()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //目標:昨天的七行你還記得多少?

            //textBox1.Text = Day5.Properties.Settings.Default.AppleConnStrBee;
            SqlConnection conn = new SqlConnection(Day5.Properties.Settings.Default.AppleConnStrBee);
            SqlDataAdapter da  = new SqlDataAdapter("select * from sales.currency", conn);
            DataSet ds         = new DataSet();
            da.Fill(ds, "currency");
            dataGridView1.DataSource = ds.Tables["currency"];
            //-------------
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(Day5.Properties.Settings.Default.AppleConnStrBee);
            SqlDataAdapter da = new SqlDataAdapter("select * from person.address", conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "Currency");
            dataGridView1.DataSource = ds.Tables["Currency"];
            //-------------
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}
