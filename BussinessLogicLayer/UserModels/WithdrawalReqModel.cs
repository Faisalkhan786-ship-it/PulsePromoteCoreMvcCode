using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class WithdrawalReqModel
    {
        public string regno { get; set; }
        public string LoginID { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string BitCoin { get; set; }
        public string acid { get; set; }
        public string IsSaved { get; set; }
        public string TokenAmount { get; set; }
        public string trcode { get; set; }
        public string credit { get; set; }
        public string debit { get; set; }
        public string transtype { get; set; }
        public string remark { get; set; }
        public string TransDate { get; set; }
        public string handlingcharge { get; set; }
        public string netPayable { get; set; }
        public string ddlTeam { get; set; }
        public string txtuserid { get; set; }

        public List<WithdrawalReqModel> list { get; set; }

    }
}
