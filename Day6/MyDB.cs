using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    internal class MyDB
    {
        //屬性
        private SqlConnection conn { get; set; }
        private SqlDataAdapter adapter { get; set; }
        private DataSet ds { get; set; }
        //建構子
        public MyDB()
        {
            conn = new SqlConnection(Day6.Properties.Settings.Default.AdventureWorks);
            adapter = new SqlDataAdapter();
            ds = new DataSet();
        }
        public MyDB(string connString)
        {
            conn = new SqlConnection(connString);
            adapter = new SqlDataAdapter();
            ds = new DataSet();
        }
        //MyDB 要給我 Form2 東西 =>return
        //--->DAY6.Form2

        //Form2 拿給我my我幫你設定=>參數
        //--->DAY 4 Form3+ DAY 4 Form5
        public DataTable GetTable(string sql)
        {
            adapter.SelectCommand = new SqlCommand(sql, conn);
            if (ds.Tables["Currency"] != null) ds.Tables["Currency"].Clear();
            adapter.Fill(ds, "Currency");
            return ds.Tables["Currency"];
        }
        public DataTable GetTable(string sql, string value)
        {
            adapter.SelectCommand = new SqlCommand(sql, conn);
            //使用者的參數名稱,不一定都是貓
            adapter.SelectCommand.Parameters.AddWithValue("@cat", value);
            if (ds.Tables["Currency"] != null) ds.Tables["Currency"].Clear();
            adapter.Fill(ds, "temp");
            return ds.Tables["temp"];

        }
        // GetTable(  string sql指令,  Dictionary 參數和值)
        // ->C# Lab1118 P6
        public DataTable GetTable(string sql, Dictionary<string, string> dict)
        {
            adapter.SelectCommand = new SqlCommand(sql, conn);

            foreach (KeyValuePair<string, string> item in dict)
            {
                adapter.SelectCommand.Parameters.AddWithValue(item.Key, item.Value);
            }
            if (ds.Tables["temp"] != null) ds.Tables["temp"].Clear();
            adapter.Fill(ds, "temp");
            return ds.Tables["temp"];
        }



    }
}
