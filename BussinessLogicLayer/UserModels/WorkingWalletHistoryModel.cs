using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class WorkingWalletHistoryModel
    {
        
        public string TransId { get; set; }
        public string RegNo { get; set; }
        public string Credit { get; set; }
        public string debit { get; set; }
        public string Transdate { get; set; }
        public string TransType { get; set; }
        public string Remark { get; set; }
        
        public List<WorkingWalletHistoryModel> WorkingWalletHistorylist { get; set; }
    }
}
