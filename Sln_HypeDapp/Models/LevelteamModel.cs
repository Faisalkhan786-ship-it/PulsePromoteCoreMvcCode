using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class LevelteamModel
    {
        public int ID { get; set; }
        public int regno { get; set; }
        public string WalletId { get; set; }
        public string Topupdate { get; set; }
        public string status { get; set; }
      
        public float kitprice { get; set; }
        public float TotalBuying { get; set; }
    }
}
