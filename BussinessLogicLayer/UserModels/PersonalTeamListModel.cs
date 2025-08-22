using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class PersonalTeamListModel
    {
        public string regno { get; set; }
        public string uLvl { get; set; }
        public string Sponsor { get; set; }
        public string loginid { get; set; }
        public string Name { get; set; }
        public string regdate { get; set; }
        public string Mobile { get; set; }
        public string TopupDate { get; set; }
        public string TopupValue { get; set; }
        public string TeamBusiness { get; set; }
        public string Id { get; set; }
       
        public string name { get; set; }
        public string Regdate { get; set; }
        public string mobile { get; set; }
        public string TotdayTaskAttempt { get; set; }
    

        public List<PersonalTeamListModel> directmemberlist { get; set; }
    }
}
