using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class SupportModel
    {
        public string RegNo { get; set; }
        public string LoginId { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public string CategoryId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string HdnLoginId { get; set; }
        public string TicketId { get; set; }
        public string id { get; set; }
        public string EntryDate { get; set; }
        public string Status { get; set; }
        public string CatName { get; set; }
        public string Date { get; set; }
        public string question { get; set; }
        public string answer { get; set; }
        public string Query { get; set; }


        public List<SupportModel> list { get; set; }
        public List<SupportModel> questionList { get; set; }
        public List<SupportModel> answerlist { get; set; }
    }
}
