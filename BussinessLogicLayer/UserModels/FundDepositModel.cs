using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class FundDepositModel
    {
        public string Id { get; set; }
        public string regno { get; set; }
        public string Transhash { get; set; }
        public string TRXAmount { get; set; }
        public string WalletAddress { get; set; }
        public string USDAmount { get; set; }
        public string CreadtedDate { get; set; }
        public string TransType { get; set; }
        public string Status { get; set; }
        public List<FundDepositModel> list { get; set; }

    }
}
