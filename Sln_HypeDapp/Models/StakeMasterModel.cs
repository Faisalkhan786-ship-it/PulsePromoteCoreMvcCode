using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class StakeMasterModel
    {
        public int regno { get; set; }
        public int Stakeid { get; set; }
        public string TransHash { get; set; }

        public string id { get; set; }
        public string StakeClubId { get; set; }
        public string StakeName { get; set; }
        public string ClubName { get; set; }
        public float amount { get; set; }
        public float TokenAmount { get; set; }
        public string createdDate { get; set; }
        public string MaturityDate { get; set; }
        public string WalletAddress { get; set; }
        
        
        public string Status { get; set; } 

        public string StakeToken { get; set; } 
        public string StakeUSD { get; set; } 
        public string LockingPeriod { get; set; } 
        public string Createddate { get; set; } 
        public string MonthlyProfit { get; set; } 
        public string DailyProfit { get; set; } 
        public string maturitydate { get; set; } 
        public string AccurateDays { get; set; } 
        public string AccurateProfit { get; set; } 
        public string MatrtyStatus { get; set; }
        public string TokenType { get; set; }
        

        /// <summary>
        /// 
        /// 
        /// </summary>





        public List<StakeMasterModel> stakelist { get; set; }
    }
}
