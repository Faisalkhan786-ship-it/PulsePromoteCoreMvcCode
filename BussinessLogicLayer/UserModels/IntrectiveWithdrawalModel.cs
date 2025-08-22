using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class IntrectiveWithdrawalModel
    {
        public int minWid
        {
            get; set;
        }
        public string mobile { get; set; }
        public string cday { get; set; }
        public string Name { get; set; }
        public string emailid { get; set; }
        public string Email { get; set; }
        public string fname { get; set; }
        public string mpan { get; set; }
        public string bank { get; set; }
        public string btcadres { get; set; }
        public string icode { get; set; }
        public string bcode { get; set; }
        public string accno { get; set; }
        public string caption { get; set; }
        public string AccountDetails { get; set; }
        public string coinrate { get; set; }
        //  public string mobile { get; set; }
      
        public string widcounttoday { get; set; }
        public string Walletid { get; set; }
        
        public string PaidKid { get; set; }        
       
        public string totaldirect { get; set; }       
        public string maxWid { get; set; }
        public string widonoffstatus { get; set; }
        public string widpagemsg { get; set; }
        public string PointValue { get; set; }
        public List<IntrectiveWithdrawalModel> list { get; set; }

    }
}
