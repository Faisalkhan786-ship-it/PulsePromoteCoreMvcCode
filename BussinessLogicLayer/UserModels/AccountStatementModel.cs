using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class AccountStatementModel
    {
        public string Name { get; set; }
        public string loginid { get; set; }
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Payid { get; set; }
        public string Credit { get; set; }
        public string Debit { get; set; }
        public string TransDate { get; set; }
        public string Remark { get; set; }
        public string payFor { get; set; }
        public string netPayable { get; set; }
        public string handlingcharge { get; set; }
        public string othercharge { get; set; }
        public string Charges { get; set; }
        public string Wallet { get; set; }

        public string status { get; set; }

        public string TransDate2 { get; set; }

        public string TransType { get; set; }

        public string payMode { get; set; }
        public List<AccountStatementModel> list { get; set; }
        public string Walletlist { get; set; }
        public string TransactionType { get; set; }


        public string Amt { get; set; }
        public string DownloadParameter { get; set; }
        public string DownloadFileName { get; set; }



    }
}