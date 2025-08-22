using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class TaskMasterAdsModel
    {
        public string UserId { get; set; }
        public string TaskDate { get; set; }
        public string CatName { get; set; }
        public string Comment { get; set; }
        public string PagePostId { get; set; }
        public string CategoryImage { get; set; }
        public string Image { get; set; }
        public string PayBillSleep { get; set; }
        public string LoginId { get; set; }
        public string Name { get; set; }
        public string mobile { get; set; }
        public string Taskurl { get; set; }
        public int AssignTask { get; set; }
        public IFormFile ImageBase64 { get; set; }

        public string VideoUrl { get; set; }
        public string VSeconds { get; set; }
        public string viewyoutubestatus { get; set; }
        public string URL1 { get; set; }
        public int CompleteTask { get; set; }

        public string TaskAmount { get; set; }
        public string TaskStatus { get; set; }
        //public string Name { get; set; }
        public string TaskDate2 { get; set; }

        public string kid { get; set; }
        public string PackagName { get; set; }

        public string Remark { get; set; }
        public string Description { get; set; }
        public string Tittle { get; set; }
        public string Date { get; set; }
        public string TotalTokenValue { get; set; }
        public string Points { get; set; }
        public string VideoId { get; set; }
        public string Id { get; set; }
        public string PackageId { get; set; }
        public string AssigneeId { get; set; }
        public string PageID { get; set; }
        public int LikeCount { get; set; }
        public int FollowersCount { get; set; }
        public string PageName { get; set; }
        public String PageLikeDate { get; set; }
        public String URLType { get; set; }
        public String PageId { get; set; }
        public String Username { get; set; }
        public String Useremail { get; set; }
        public String UserQuery { get; set; }
        public String PostTitle { get; set; }
        public String Posturl { get; set; }
        public String Phoneno { get; set; }
        public String EmaiId { get; set; }

        //USer kyc
        public int RegNo { get; set; }
        public string AccountNumber { get; set; }
        public string PanCardNumber { get; set; }
        public string Acountno { get; set; }
        public string Adharno { get; set; }
        public IFormFile ImageBase128 { get; set; }

        public string PanImage { get; set; }
        public string PANCardno { get; set; }
        public string ifscCode { get; set; }
        public string Accountno { get; set; }
        public string PassbookImage { get; set; }
        public string UPINo { get; set; }
        public string AdharImage { get; set; }
        public int UserStatus { get; set; }
        public string Status { get; set; }
        public string BankName { get; set; }
        public string IFSCCode { get; set; }
        public List<TaskModel> listkyc { get; set; }

        public List<TaskModel> list { get; set; }
        public List<TaskModel> pendingTaskList { get; set; }
        public List<TaskModel> tasklist { get; set; }
        public List<TaskModel> querysession { get; set; }

    }
}
