using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class ContentModel
    {
        public int Id { get; set; }
        public String ContentPacakageName { get; set; }
        public String YTViews { get; set; }
        public String ContentPacakageId { get; set; }
        public String PackageName { get; set; }
        public int PackageId { get; set; }
        public int Status { get; set; }
        public String CreatedDate { get; set; }
        public String ContentHeading1 { get; set; }
        public String ContentHeading2 { get; set; }
        public String ContentHeading3 { get; set; }
        public String ContentHeading4 { get; set; }
        public String ContentHeading5 { get; set; }
        public String ContentHeading6 { get; set; }
        public String ContentHeading7 { get; set; }
        public String ContentHeading8 { get; set; }
        public String ContentHeading9 { get; set; }
        public String ContentHeading10 { get; set; }
        public String ContentHeading11 { get; set; }
        public String ContentHeading12 { get; set; }
        public String ContentHeading13 { get; set; }
        public String ContentHeading14 { get; set; }
        public String ContentHeading15 { get; set; }
        public String Content1 { get; set; }
        public String Content2 { get; set; }
        public String Content3 { get; set; }
        public String Content4 { get; set; }
        public String Content5 { get; set; }
        public String Content6 { get; set; }
        public String Content7 { get; set; }
        public String Content8 { get; set; }
        public String Content9 { get; set; }
        public String Content10 { get; set; }
        public String Content11 { get; set; }
        public String Content12 { get; set; }
        public String Content13 { get; set; }
        public String Content14 { get; set; }
        public String CreateBy { get; set; }
        public String SocialImage { get; set; }

        public string Image { get; set; }
        public IFormFile ImageBase64 { get; set; }
        public List<ContentModel> list { get; set; }
        public List<ContentModel> pendingTaskList { get; set; }
        public List<ContentModel> tasklist { get; set; }
        public List<ContentModel> tasklistAds { get; set; }
        public List<ContentModel> tasklistSingleAds { get; set; }
    }
}
