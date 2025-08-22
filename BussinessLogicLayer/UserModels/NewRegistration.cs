using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
   public class NewRegistration
    {
        public int RefferalID { get; set; }
        public String SponsarName { get; set; }
        public string FullName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string  Password { get; set; }
        public string  ConfirmPassword { get; set; }

    }
}
