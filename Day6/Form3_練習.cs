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
    public partial class Form3_練習 : Form
    {
        int[,] pages;
        int CurrentPage;
        SqlConnection conn;
        SqlDataAdapter adapter;
        DataSet ds;
        public Form3_練習()
        {
            InitializeComponent();
        }
        private void Apple(int 頁)
        {
            //三個按鈕要的功能有點像
            int x = pages[頁, 0]; //96
            int y = pages[頁, 1]; //9

            string sql = "SELECT * FROM sales.Currency ORDER BY CurrencyCode Asc " +
                         "OFFSET @x ROWS FETCH NEXT @y ROWS ONLY;";
            adapter.SelectCommand = new SqlCommand(sql, conn);
            adapter.SelectCommand.Parameters.AddWithValue("@x", x);
            adapter.SelectCommand.Parameters.AddWithValue("@y", y);

            ds.Clear();//偷懶了
            adapter.Fill(ds, "aa");
            dgvCurrency.DataSource = ds.Tables["aa"];
        }
        private void Bee()
        {
            //每一頁 從哪裡開始(跳過幾筆),讀幾筆
            //->存到二維陣列去

            //1.一頁要讀取幾筆 必須是變數
            //2.要計算總共有幾頁->105筆 / 一頁要讀取幾筆-> 105/48=2.1875
            //有餘數+1 or 無條件進位
            //3.會有一個二維陣列 ex cat 放[0,48]  [48,48]
            //4.迴圈 有幾頁 就要 安排幾次

            int eachPage = 48; //可以指定
            int total = 105;//不知道怎麼獲得有幾筆 這裡先暫時固定一下
            int temp = (total / eachPage);// 2
            temp += (total % eachPage) != 0 ? 1 : 0; //有餘數+1 

            pages = new int[temp, 2];

            for (int k = 0; k < temp; k++)
            {
                //第一頁 0,48
                //第二頁 48,48
                //第三頁 96,9
                pages[k, 0] = k * eachPage; //公式? 0 ->48 ->96
                pages[k, 1] = (k != temp-1)? eachPage: (total - (k * eachPage));//公式? 不滿 48的時候 要計算一下剩餘多少
            }

            //覺得ok了 所以查看
            //int x = pages[0, 0];//0
            //int y = pages[0, 1];//48
            //MessageBox.Show($"AA: {x},BB: {y}");

        }
        private void Form3_練習_Load(object sender, EventArgs e)
        {
            btn1_Load.Enabled = true;
            btn2_Prev.Enabled = false;
            btn3_NEXT.Enabled = false;
            Bee();

            conn = new SqlConnection(Day6.Properties.Settings.Default.AdventureWorks);
            adapter = new SqlDataAdapter();
            ds = new DataSet();

            CurrentPage = 0; // 風格

        }
      
        private void btn1_Load_Click(object sender, EventArgs e)
        {
            Apple(CurrentPage);//第一頁
            btn1_Load.Enabled = false;
            btn2_Prev.Enabled = false;
            btn3_NEXT.Enabled = true;
        }

        private void btn2_Prev_Click(object sender, EventArgs e)
        {
            CurrentPage -= 1;
            Apple(CurrentPage);
            if (CurrentPage < 0)
            {
               
                btn2_Prev.Enabled = false;
                btn3_NEXT.Enabled = true;
            }
            else
            {

            }

        }
        private void btn3_NEXT_Click(object sender, EventArgs e)
        {
            CurrentPage += 1;
            Apple(CurrentPage);
            if (CurrentPage >2)
            {
                btn1_Load.Enabled = false;
                btn2_Prev.Enabled = true;
                btn3_NEXT.Enabled = false;
            }

        }

    }
}
