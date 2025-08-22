using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class FundUploadModel
    {
        public string regno { get; set; }
        public string id { get; set; }
        public string Bank { get; set; }
        public string PaymentMode { get; set; }
        public string Commentbox { get; set; }
        public string Ramount { get; set; }
        public string Rf_Status { get; set; }
        public string PaymentDate { get; set; }
        public string docpath { get; set; }
        public string refrenceNo { get; set; }
        public string intresult { get; set; }
        public string PaymentDetails { get; set; }
        public string AdminRemark { get; set; }
        public string PostTitle { get; set; }
        public string PostUrl { get; set; }
        public int PostId { get; set; }
        public string Remark { get; set; }
        public int PackageId { get; set; }
        public string Status { get; set; }
        public DateTime EntryDate { get; set; }
        public string PackageName { get; set; }
        public List<FundUploadModel> FundUploadlist { get; set; }
    }
}
