using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class ICOModel
    {
        public string Id { get; set; }
        public string MyProperty { get; set; }
        public string RegNo { get; set; }
        public string USDAmount { get; set; }
        public string CreatedDate { get; set; }
        public string WalletAddress { get; set; }
        public string TransHash { get; set; }
        public string TokenAmount { get; set; }
        public string TransHashICO { get; set; }
        public string Status { get; set; }
        public List<ICOModel>  list { get; set; }


        
    }


    public class TokenWidReqAdmin
    {
        public string Id { get; set; }
         
        public string RegNo { get; set; }
        public string USDAmount { get; set; }
        public string CreatedDate { get; set; }
        public string WalletAddress { get; set; }
        public string WidReqDetails { get; set; }
        public string TokenAmount { get; set; }
        public string TransHashICO { get; set; }
        public string Request { get; set; }
        public string tokenDebit { get; set; }
        public List<TokenWidReqAdmin> list { get; set; }



    }
}
