using Dapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class CommentMasterModel
    {
        public int id { get; set; }
        public string type { get; set; }
        public string Comment { get; set; }
        public string YTblogdescription { get; set; }
        public string status { get; set; }
        public string email { get; set; }
        public string image { get; set; }
        public string Excell { get; set; }
        public string userid { get; set; }
        public string OTPOne { get; set; }
        public string OTPTwo { get; set; }
        public string OTPThree { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public string Mobile3 { get; set; }
        public string StatusType { get; set; }
        public string TaskId { get; set; }
        public string TaskIdComment { get; set; }

        
       public List<CommentMasterModel> List { get; set; }
       public List<CommentMasterModel> List2 { get; set; }

       
    }
}
