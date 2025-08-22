using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class DepositFundManualModel
    {
        public int requestStatus { get; set; }
        public string RegNo { get; set; }
        public string LoginID { get; set; }
        public string TransDate { get; set; }
        public string CrDr { get; set; }

        public string fname { get; set; }
        public string Remark { get; set; }
        public string trStatus { get; set; }
        public string paymode { get; set; }

        public string Amt { get; set; }
        public string wallettype { get; set; }

    }
}
