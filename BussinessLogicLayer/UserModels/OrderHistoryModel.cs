using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class OrderHistoryModel
    {
        public string RegNo { get; set; }
        public string ptype { get; set; }
        public string Package { get; set; }
        public string transdate { get; set; }
        public string Getno { get; set; }
        public List<OrderHistoryModel> OrderHistoryModellist { get; set; }
    }
}
