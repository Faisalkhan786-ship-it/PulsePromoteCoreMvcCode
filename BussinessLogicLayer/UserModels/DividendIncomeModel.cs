using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
   public  class DividendIncomeModel
    {
        public string RegNo { get; set; }
        public string DueDate { get; set; }
        public string mn_Amount { get; set; }
        public string IncomeType { get; set; }
        public string Paystatus { get; set; }
        public List<DividendIncomeModel> DividendIncomelist { get; set; }

    }
}
