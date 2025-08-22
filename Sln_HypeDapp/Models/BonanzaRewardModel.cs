using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class BonanzaRewardModel
    {


        // regno loginid name mobile  Level Gift    AchieveDate ReqBusiness ForutyPerreqFrom1Leg QStatus 
        public int Id { get; set; }
        public int regno { get; set; }
        public string loginid { get; set; }
        public string name { get; set; }
        public string mobile { get; set; }
        public string Level { get; set; }
        public string Gift { get; set; }
        public string AchieveDate { get; set; }
        public string ReqBusiness { get; set; }
        public string ForutyPerreqFrom1Leg { get; set; }
        public string QStatus { get; set; }
        
        public string Remark { get; set; }

    }
}
