using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class WithdrawalModel
    {
        public int regno { get; set; }
        public int ACID { get; set; }
        public int userid { get; set; }

        public float TotalIncome { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string TotalAmount { get; set; }
        public float TotalTokenIncome { get; set; }
        
        public float TokenAmount { get; set; }
        public float avaialbleToken { get; set; }
        
        public float TokenAmountToWith { get; set; }
        public float TotalTokenAmount { get; set; }
        public float AdminCharge { get; set; }
        public float USDAmount { get; set; }
        public string WaletAdres { get; set; }
        public string status { get; set; }
        public string Date { get; set; }
        public string CreatedDate { get; set; }
        public string TransHash { get; set; }
        public string totalbuyingToken { get; set; }
        public string totalStakingToken { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string FundRequest { get; set; }

        public string Release { get; set; }
        public string PointValue { get; set; }
        public string TotalTokenValue { get; set; }
        public string Charges { get; set; }
        public string LoginID { get; set; }
        public string Accountno { get; set; }
        public string ifscCode { get; set; }
        public string Name { get; set; }
        public string UTRNo { get; set; }
        
        public List<WithdrawalModel> list { get; set; }
    }
}
