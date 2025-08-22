using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class SwapWalletStatementModel
    {
        public string RegNo { get; set; }
        public string credit { get; set; }
        public string debit { get; set; }
        public string TransDate { get; set; }
        public string TransDate2 { get; set; }
        public string transType { get; set; }
        public string Remark { get; set; }
        public string status { get; set; }
        public decimal TopupWalletBalnce { get; set; }
        
        public List<SwapWalletStatementModel> SwapWalletStatementlist { get; set; }
    }
}
