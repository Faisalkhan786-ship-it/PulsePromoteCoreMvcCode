using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class ChangePasswordModel
    {
        public string RegNo { get; set; }

        
        public string CurrentPassword { get; set; }

       
        public string NewPassword { get; set; }
       
        public string ConfirmPassword { get; set; }
       
        public string Status { get; set; }
        public string Remark { get; set; }
        public string CategoryImage { get; set; }
        public List<ChangePasswordModel> tasklistAds { get; set; }
        public List<ChangePasswordModel> tasklistSingleAds { get; set; }
    }
}

