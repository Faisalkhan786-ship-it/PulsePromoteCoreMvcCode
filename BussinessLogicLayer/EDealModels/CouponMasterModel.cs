using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.EDealModels
{
    public class CouponMasterModel
    {
        public int Id { get; set; }
        public DateTime update { get; set; }
        public string CID { get; set; }
        public string VoucherId { get; set; }
        public string CouponId { get; set; }
        public string CategoryName { get; set; }
        public string SID { get; set; }
        public string SubCategoryName { get; set; }
        public string ItemPrice { get; set; }
        public string VoucherType { get; set; }
        public string VoucherValue { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherAmount { get; set; }
        public string VoucherStatus { get; set; }
        public string CoupanStatus { get; set; }
        public string StartDate { get; set; }
        public string ExpireDate { get; set; }
        public string IsActive { get; set; }
        public string CouponType { get; set; }
        public string CreatedDate { get; set; }
        public string Quantity { get; set; }

        
        public bool Status { get; set; }
        public List<CouponMasterModel> couponlist { get; set; }
       

    }
}
