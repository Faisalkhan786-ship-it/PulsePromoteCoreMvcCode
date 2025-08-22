using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class TicketReplyModel
    {
        public string id { get; set; }
        public string RegNo { get; set; }
        public string Date { get; set; }
        public string loginid { get; set; }
        public string TicketId { get; set; }
        public string CatName { get; set; }
        public string Subject { get; set; }
        public string Stauts { get; set; }
        public string Message { get; set; }
        public string Query { get; set; }

        public string Name { get; set; }

        public string Datex { get; set; }





        public List<TicketReplyModel> list { get; set; }
    }
}
