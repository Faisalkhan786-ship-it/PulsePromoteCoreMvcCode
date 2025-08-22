using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class AirDropModel
    {
        public string CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string NickName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string TelegramUsername { get; set; }
        public string TwitterUsername { get; set; }
        public string TeleButtonText { get; set; }
        public string TwiterButtonText { get; set; }
        public string TwitterACCss { get; set; }
        public string TeleGCss { get; set; }

        public List<AirDropModel> countryList { get; set; }
    }
}
