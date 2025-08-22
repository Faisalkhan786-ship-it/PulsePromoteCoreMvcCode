using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class MemberRewardModel
    {
        public string RegNo { get; set; }
        public string RequiredBus { get; set; }
        public string RewardAmount { get; set; }
        public string id { get; set; }
        public string level { get; set; }
        public string Gift { get; set; }
        public string Rstatus { get; set; }
        public string AcvdDate { get; set; }
        public string Statusx { get; set; }

       
 

        public List<MemberRewardModel> MemberRewardList { get; set; }

}   }
