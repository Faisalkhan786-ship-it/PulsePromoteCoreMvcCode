using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class SwapWalletHistoryModel
    {
        public string RegNo { get; set; }
        public string Credit { get; set; }
        public string Debit { get; set; }
        public string Transdate { get; set; }
        public string TransType { get; set; }
        public string acid { get; set; }
        public string Id { get; set; }
        public string UserId { get; set; }
        public string TransDate { get; set; }
        public string Remark { get; set; }
        public List<SwapWalletHistoryModel> SwapWalletHistorylist { get; set; }

    }
}
