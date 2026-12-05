using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day6
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnALL_Click(object sender, EventArgs e)
        {
            //使用 class MyDB 獲得資料顯示在畫面上
            MyDB LinkDB = new MyDB();
            string sql = "select * from sales.Currency";
            dataGridView1.DataSource = LinkDB.GetTable(sql);

        }

        private void btnWhere_Click(object sender, EventArgs e)
        {
            // 想要下 where 條件 (剛剛沒有規劃)
            MyDB LinkDB = new MyDB();
            string sql = "select * from sales.Currency where CurrencyCode = @cat ";
            dataGridView1.DataSource = LinkDB.GetTable(sql,textBox1.Text);
        }

        private void btnWhereV2_Click(object sender, EventArgs e)
        {
            // SELECT * FROM Sales.Currency where CurrencyCode = 'JPY'   and Name = 'Yen'
            // SELECT * FROM Sales.Currency where CurrencyCode =    @x   and Name = @y
            //                                                  textbox1.text       textbox2.text
            //  GetTable(sql, "@x" , textbox1.text );
            //  GetTable(sql, "@x" , textbox1.text, "@y" , textbox2.text );

            // GetTable(  string sql指令,  字典 參數和值         )

            MyDB LinkDB = new MyDB();
            string sql = "SELECT * FROM sales.Currency " +
                "Where CurrencyCode = @Currencycode and Name = @name";
            // ->C# Lab1118 P6
            // ->ADO.NET DAY5 FORM
            // ->LINQ DAY1 FORM
            Dictionary<string, string> dict = new Dictionary<string, string>();
            dict.Add("@Currencycode", textBox1.Text);
            dict.Add("@name", textBox2.Text);

            dataGridView1.DataSource = LinkDB.GetTable(sql, dict);
        }

        private void btn北風_Click(object sender, EventArgs e)
        {
            MyDB apple = new MyDB(Day6.Properties.Settings.Default.NorthWind);
            string sql = "select * from Customers";
            dataGridView1.DataSource = apple.GetTable(sql);
        }
    }
}
