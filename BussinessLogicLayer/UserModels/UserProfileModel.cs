using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class UserProfileModel
    {

        public int kid { get; set; }

        public string regno { get; set; }

        public string UserName { get; set; }

        public string FName { get; set; }
        public string Cid { get; set; }
        public string AvailableBalance { get; set; }
        public string topUpBalance { get; set; }

            

        public string Payid { get; set; }


        public string address { get; set; }

        public string mobile { get; set; }

        public string phone { get; set; }

        public string emailID { get; set; }
 
        public string updateby { get; set; }

        public string bitcoin_address { get; set; }
        public string coreBank { get; set; }
        public string SendOTP { get; set; }
        public string accountNo { get; set; }
        public string NameOnAccount { get; set; }
        public string IFSCCode { get; set; }
        public string Payoutsetting { get; set; }
        public string intResult { get; set; }

        public string OTP { get; set; }
        public List<UserProfileModel> Editprofilelist { get; set; }
        public List<CountryModel> CountryList { get; set; }
    }

    public class CountryModel
    {
        public int Cid { get; set; }
        public string CountryName { get; set; }
    }
}
