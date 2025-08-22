using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class UserqueryModel
    {
        public int Id { get; set; }
        public string userquery { get; set; }
        public string Name { get; set; }
        public string UserStatus { get; set; }
        public string useremail { get; set; }
        public string userid { get; set; }
        public string username { get; set; }
        public string status { get; set; }
       public List<UserqueryModel> querylist { get; set; }
    }
}
