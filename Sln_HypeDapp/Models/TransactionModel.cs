using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class TransactionModel
    {
        public int ID { get; set; }
        public int regno { get; set; }
        public string txthash { get; set; }
        public string transDate { get; set; }
        public string fAddress { get; set; }
        public string Amount { get; set; }
        
        public string TokenAmount { get; set; }
        public string TransType { get; set; }

        public string TotalBuyFXT { get; set; }
        public string TotalBuyUSD { get; set; }

        public string TotalSellFXT { get; set; }
        public string TotalSelUSD { get; set; }

        public string TotalReferaalFXT { get; set; }
        public string TotalRefferalUSD { get; set; }

        public string TotalStakinglFXT { get; set; }
        public string TotalStakingUSD { get; set; }
        public string StakingProfitIncome { get; set; }
        public string TeamStakingDailyIncome { get; set; }
        public string PoolIncome { get; set; }

        public string Withdrawal { get; set; }

    }
}
