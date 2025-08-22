using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class BankKycModel
    {
        public string Regno { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string NameOnAccount { get; set; }
        public string accountNo { get; set; }
        public string coreBank { get; set; }
        public string ifsccode { get; set; }
        public List<BankKycModel> BankKyclist { get; set; }
    }
}
