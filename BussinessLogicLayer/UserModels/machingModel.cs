using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class machingModel
    {
        public string RegNo { get; set; }
        public string TransDate { get; set; }
        public string credit { get; set; }
        public string remark { get; set; }
        public List<machingModel> machinglist { get; set; }
    }
}
