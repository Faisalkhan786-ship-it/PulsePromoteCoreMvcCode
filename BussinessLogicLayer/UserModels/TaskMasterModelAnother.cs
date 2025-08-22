using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class TaskMasterModelAnother
    {
        public int Id { get; set; }
        public int TaskAmount { get; set; }
        public string Videolink { get; set; }
        public string Pacakageid { get; set; }
        public string tittle { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserQuery { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        public string PackagName { get; set; }
        public string Image { get; set; }
        public string Comment { get; set; }
        public string Date { get; set; }
        public string PackageId { get; set; }

        public string PackageName { get; set; }
        public string Taskurl { get; set; }
        public string Regno { get; set; }
        public string URLOne { get; set; }
        public string URLTwo { get; set; }
        public string TitleOne { get; set; }
        public string TitleTwo { get; set; }
        public string Remark { get; set; }
        public string Pacakagename { get; set; }
        public string UserStatus { get; set; }

        public string Status { get; set; }
        public string TaskOneIncome { get; set; }
        public string TaskTwoIncome { get; set; }
        public string TaskStatus { get; set; }
        public string TaskType { get; set; }
        public string Points { get; set; }
        public string NoOfWords { get; set; }
        public string NoOfComments { get; set; }
        public string totaltask { get; set; }
        public string Todaytask { get; set; }
        public string refrealurl { get; set; }


        public string CreatedDate { get; set; }
        public string Name { get; set; }
        public string pacakagename { get; set; }
        public string BankName { get; set; }
        public string Accountno { get; set; }
        public string ifscCode { get; set; }
        public string PANCardno { get; set; }
        public string UPINo { get; set; }
        public string PanImage { get; set; }
        public string DateUserkyc { get; set; }
        public string PassbookImage { get; set; }
        public string VSubmissionImg { get; set; }
        public string VideoId { get; set; }
        public string VSeconds { get; set; }
        public string AssigneeId { get; set; }
        public string Category { get; set; }
        public string CategoryImage { get; set; }
        public string ArticalImage { get; set; }
        public string BillSleepImage { get; set; }
        // public string PackageId { get; set; }
        public IFormFile ImageBase128 { get; set; }
        public IFormFile ImageBase64 { get; set; }
        public IFormFile ImageBase192 { get; set; }

        public string id { get; set; }
        public int introRegNo { get; set; }
        public string ids { get; set; }
        public string PostTitle { get; set; }
        public string Contentittle { get; set; }
        public string Conetntheading { get; set; }
        public string Posturl { get; set; }
        public string points { get; set; }
        public string Postid { get; set; }
        public string vseconds { get; set; }
        public string TaskTpye { get; set; }
        public string Entrydate { get; set; }
        public bool status { get; set; }
        public string Statu { get; set; }

        //All member Details
        public String LoginID { get; set; }
        public String Password { get; set; }
        public String Dob { get; set; }
        public String Email { get; set; }
        public String Address { get; set; }
        public String countryName { get; set; }
        public String stateName { get; set; }
        public String RegDate { get; set; }
        public String active { get; set; }
        public String KYCStatus { get; set; }
        public String Mobile { get; set; }
        public string Phoneno { get; set; }
        public String EmaiId { get; set; }  
        public String EmailId { get; set; }  
        public String UploadLink { get; set; }  
        public String VSubmissionDate { get; set; }  


        //public List<TaskMasterModel> MemberDetails { get; set; }
        public List<TaskMasterModelAnother> list { get; set; }
        public List<TaskMasterModelAnother> memberDetails { get; set; }
        public List<TaskMasterModelAnother> pendingTaskList { get; set; }
        public List<TaskMasterModelAnother> tasklist { get; set; }
    }
}
