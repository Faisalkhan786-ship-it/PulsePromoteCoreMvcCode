using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class ViewUserDetailsModel
    {
        public int Id { get; set; }
        public int active { get; set; }
       
        public string LoginID { get; set; }
        public string Password { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Name { get; set; }
        public string WalletBalance { get; set; }
        public string UserIdStatus { get; set; }
        public string TransType { get; set; }



        public string Dob { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string CountryId { get; set; }
        public string CountryName { get; set; }
        public string StateId { get; set; }
        public string StateName { get; set; }
        public string PanNo { get; set; }
        public string AdharNo { get; set; }
        public string RegDate { get; set; }
        public string ModifiedDate { get; set; }
        public string Image { get; set; }

        public string KYCSTatus { get; set; }
        public string credit { get; set; }
        
        public string debit { get; set; }
        public string TransDate { get; set; }
        public string Remark { get; set; }
      
        public List<ViewUserDetailsModel> list { get; set; }



    }
}
