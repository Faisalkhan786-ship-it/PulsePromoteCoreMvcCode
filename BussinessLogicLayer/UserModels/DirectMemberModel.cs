using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class DirectMemberModel
    {
        public string RegNo { get; set; }
        public string loginid { get; set; }
        public string fname { get; set; }
        public string regdate { get; set; }
        public string TopupDate { get; set; }
        public string kitcode { get; set; }
        public string introside { get; set; }
        public string TeamBusiness { get; set; }
        public List<DirectMemberModel> directmemberlist { get; set; }
    }
}
