using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class FundRequestModel
    {
        public string Rfid { get; set; }
        public string regno { get; set; }
        public string docpath { get; set; }
        public string Bank { get; set; }
        public string Paymentdate { get; set; }
        public string PaymentMode { get; set; }
        public string Commentbox { get; set; }
        public string Ramount { get; set; }
        public string Rfstatus { get; set; }
        public string Requestdate { get; set; }
        public string apprej_date { get; set; }
        public string refrenceNo { get; set; }
        public string LoginID { get; set; }
        public string AdminRemark { get; set; }
        public string Id { get; set; }
        
        public List<FundRequestModel> list { get; set; }
    }
}
