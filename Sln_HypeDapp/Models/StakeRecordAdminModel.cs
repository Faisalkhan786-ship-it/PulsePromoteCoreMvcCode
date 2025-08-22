using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class StakeRecordAdminModel
    {
        public int Id { get; set; }
      
        public string WalletAddress { get; set; }
        public string AmountInUSD { get; set; }
        public string AmountInToken { get; set; }
        public string CreatedDate { get; set; }


        public string MaturityDate { get; set; }
        public string MaturityAmount { get; set; }
        public string ReturnPercentage { get; set; }
        
        public string TransHash { get; set; }
       
    }
}
