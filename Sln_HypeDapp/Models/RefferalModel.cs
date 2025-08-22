using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class RefferalModel
    {
        public int ID { get; set; }
        public int regno { get; set; }
        public int Depth { get; set; }

        public string TotalFree { get; set; }
        public string Totaldirect { get; set; }
        public string TotalPaid { get; set; }
        public string Total { get; set; }

        public float Investment { get; set; }
        public float TotalStake { get; set; }
        public string RecentBuyingdate { get; set; }
        public string ReferralWallet { get; set; }
        public string UserWallet { get; set; }
        public string TotalBuyingToken { get; set; }

        public float Totallvl { get; set; }

        public float WalletIncomeToken { get; set; }
        public float OverallTokenIncome { get; set; }
        public string levelOpenStatus { get; set; }
        public string mobile { get; set; }
        public string name { get; set; }
        public string emailid { get; set; }
        public string TotalStakeToken { get; set; }
        public string TeamStaking { get; set; }
        

        public List<RefferalModel> list { get; set; }
    }
}
