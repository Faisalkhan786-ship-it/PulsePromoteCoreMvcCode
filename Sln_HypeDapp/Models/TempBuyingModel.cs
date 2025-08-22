using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class TempBuyingModel
    {
        public string Id { get; set; }
        public string regno { get; set; }
        public string StakeClubId { get; set; }
        public string BNBAmount { get; set; }
        public string Tokenamount { get; set; }
        public string USDAmount { get; set; }
        public string WalletAddress { get; set; }
        public string TransHash { get; set; }
        
        public string CreatedDate { get; set; }
        public string IsActive { get; set; }

    }
}
