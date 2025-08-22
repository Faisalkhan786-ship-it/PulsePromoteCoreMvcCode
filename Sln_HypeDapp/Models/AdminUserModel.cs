using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sln_HypeDapp.Models
{
    public class AdminUserModel
    {
        public int UserID { get; set; }
        public string AssociatedToID { get; set; }
        public string EID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string RoleID { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string CreatedByID { get; set; }
        public string CreatedOn { get; set; }
        public string ModByID { get; set; }
        public string ModOn { get; set; }
        public string UserStatus { get; set; }
        public string LastLogOn { get; set; }
        public string contactno { get; set; }
        public string Emailid { get; set; }
        public string profilepic { get; set; }
        public string dob { get; set; }
        public string altcontactno { get; set; }
        public string address { get; set; }

        public string Name { get; set; }
        public string Command { get; set; }

        public int TwoFaAuthorization { get; set; }

        public string AuthenticationKey { get; set; }

        public List<AdminUserModel> list { get; set; }

    }
}
