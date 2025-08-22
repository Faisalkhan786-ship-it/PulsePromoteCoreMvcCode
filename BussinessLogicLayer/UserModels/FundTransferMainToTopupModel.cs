using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class FundTransferMainToTopupModel
    {
        public string regno { get; set; }

        public string fundtye { get; set; }
        public string AvailableBalance { get; set; }
        public string trnsamount { get; set; }
    }
}
