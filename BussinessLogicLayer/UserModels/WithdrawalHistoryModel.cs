using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class WithdrawalHistoryModel
    {
        public string RegNo { get; set; }
        public string UTRNo { get; set; }
        public string ACID { get; set; }
        public string FundRequest { get; set; }
        public string WaletAdres { get; set; }
        public string TotalRelease { get; set; }
        public string TransHash { get; set; }
        public string Transhash2 { get; set; }
        public string CategoryImage { get; set; }
        public string Remark { get; set; }
        public string TransDate { get; set; }
        public string debit { get; set; }
        public string netPayable { get; set; }
        public string status { get; set; }
        public string Wallet { get; set; }

        public string LoginID { get; set; }
        public string Name { get; set; }
        public string email { get; set; }
        public string Date { get; set; }
        public string Mobile { get; set; }
        public string emailID { get; set; }
        public string acid { get; set; }
        public string trcode { get; set; }
        public string credit { get; set; }
       
        public string transtype { get; set; }
        public string remark { get; set; }
        public string regno { get; set; }
        public string AdminCharges { get; set; }
        public string SaleCoinRate { get; set; }
        public string USDPay { get; set; }
        public string PayDate { get; set; }
        public string PaymentDate { get; set; }
        public string TotWithdl { get; set; }
        public string Charges { get; set; }
        public string Release { get; set; }
        public string PointValue { get; set; }
        public string TotalTokenValue { get; set; }

         

        public List<WithdrawalHistoryModel> list { get; set; }
        public List<WithdrawalHistoryModel> pendingTaskList { get; set; }
        public List<WithdrawalHistoryModel> tasklistSingleAds { get; set; }
        public List<WithdrawalHistoryModel> tasklistAds { get; set; }


                              


    }
}
