using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 關鍵字2_1130
{
    internal class Member
    {
        //Property屬性 vs Field(欄位) ->這兩個都不會打出來
        //Y   :加  {get;set;}
        //N   :不加{get;set;}
        public int MemberID { get;  }
        public string MemberName { get; set; }
        private static int 私有的會員編號;

        //(奇怪)(特殊)目標:如果使用者說他超過18歲;超過18以上就當18
        // ==>是否想在使用者輸入資訊的時候 介入處理?
        private int 看不見的年紀;
        public int MemberAge {
            get {  return  看不見的年紀; }
            set { 看不見的年紀 = value >= 18 ? 18 : value; } 
        }
        public Member()
        {
           this.MemberName =  "未提供姓名的使用者";
            //this.看不見的年紀 = 9999;
        }
        public Member(string memberName)
        {
            this.MemberName = memberName;
            私有的會員編號++;
            this.MemberID = 私有的會員編號;
        }

        public string GetMemberName()
        {
            return this.MemberName;
        }
        public int GetMemberID()
        {
            return this.MemberID;
        }
    }

}
