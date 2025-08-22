using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class AdminAccountModel
    {
        
        public string Id { get; set; }
        public string UserID { get; set; }
        public string AssociatedToID { get; set; }
        public string Eid { get; set; }
        public string RoleName { get; set; }
        public string UserName { get; set; }
        public string RoleID { get; set; }
        public string IsActive { get; set; }
        public string profilepic { get; set; }
        public string password { get; set; }

        
    }
}
