using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class MemberKycModel
    {
        public string RegNo { get; set; }
        public string Docid { get; set; }
        [Required]
        public string DocPath { get; set; }
        [DisplayName]
        public string DocNo { get; set; }
        public List<MemberKycModel> MemberKyclist { get; set; }
        [Required]
        public List<MemberKycModel> memberdoctype { get; set; }

        public string Id { get; set; }
        public string DocName { get; set; }
    }
}
