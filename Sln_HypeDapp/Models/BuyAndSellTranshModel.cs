using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class BuyAndSellTranshModel
    {

        public string Id { get; set; }
        public string regno { get; set; }
        public string BNBAmount { get; set; }
        public string TransHashForSale { get; set; }
        public string TransHashForBuy { get; set; }
        public string TokenAmount { get; set; }
        public string AmountInUSD { get; set; }
        public string WalletAddress { get; set; }
        public string liveRateBNB { get; set; }
        public string liveRateUSD { get; set; }
        public string CreatedDate { get; set; }
        public string TransHashPayToUser { get; set; }
        public string Status { get; set; }
        public string emailid { get; set; }
        public string mobile { get; set; }
        public string TokenRateInUSD { get; set; }
        public string walletid { get; set; }
        public string handlingrate { get; set; }
        public string netPayable { get; set; }


        public List<BuyAndSellTranshModel> list { get; set; }




    }
}
