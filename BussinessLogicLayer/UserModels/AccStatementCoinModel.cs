using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class AccStatementCoinModel
    {
        public string RegNo { get; set; }
        public string Payid { get; set; }
        public string credit { get; set; }
        public string debit { get; set; }
        public string TransDate { get; set; }
        public string transType { get; set; }
        public string Remark { get; set; }
        public string AccStatementBalance { get; set; }
        public List<AccStatementCoinModel> AccStatementCoinlist { get; set; }
    }
}
