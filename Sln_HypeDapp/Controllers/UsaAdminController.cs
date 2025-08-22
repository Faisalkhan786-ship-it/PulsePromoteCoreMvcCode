using BussinessLogicLayer.EDealModels;
using BussinessLogicLayer.UserModels;
using CoreDApp.Models;
using Dapper;
using DataAccessLayer.Repository;
using FXTCoreDApp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using System.Reflection;
using System.Globalization;
using OfficeOpenXml;
using System.Web;

namespace Sln_HypeDapp.Controllers
{
    public class UsaAdminController : Controller
    {
        DataUtility objDUT = new DataUtility();
        Utility objUT = new Utility();
        private readonly IAdmin _adminRepo;
        private IHostingEnvironment _hostingEnvironment;
        private IConfiguration _config;
        private readonly IWebHostEnvironment webHostEnvironment;
        static string strConnectionString = DataAccess.GetConnection();
        int i, j;
        int result1;
        int payid, randomnoforrec = 0;
        long lngRegNo, ulngRegNo;
        double avalablebalance = 0;
        public UsaAdminController(IConfiguration config, IHostingEnvironment hostingEnvironment, IAdmin memberRepo, IWebHostEnvironment hostEnvironment)
        {
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _adminRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
        }


        #region pulse 
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult login(AdminAccountModel model)
        {
            var User = _adminRepo.ValidateUserSpecial(model);
            if (User != null)
            {

                //  HttpContext.Session.SetString("RoleID", User.RoleID);
                HttpContext.Session.SetString("UserID", User.Id);
                HttpContext.Session.SetString("UserID_Ad_", User.Id);
                HttpContext.Session.SetString("username", User.UserName);
                return RedirectToAction("Index", "UsaAdmin");

            }
            else
            {
                TempData["Message"] = "Invalid Username or password!!";
                return View();
            }

        }


        public IActionResult Index()
        {
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    ViewBag.RegNo = userid;
                    return View();
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public class CategoryMasterModelEDeal
        {
            public int CID { get; set; }

            public string Image { get; set; }
            public string CategoryLogo { get; set; }
            public string CategoryStatus { get; set; }
            public string CategoryName { get; set; }
            public string CreatedDate { get; set; }
            public string IsActive { get; set; }
            public bool Status { get; set; }
            public IFormFile ImageBase64 { get; set; }

            public List<CategoryMasterModelEDeal> categorieslist { get; set; }
        }
        public IActionResult CategoryMaster(int? CategoryId)
        {
            CategoryMasterModelEDeal model = new CategoryMasterModelEDeal();
            List<CategoryMasterModelEDeal> list = new List<CategoryMasterModelEDeal>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (CategoryId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@CategoryId", CategoryId);
                                model = con.Query<CategoryMasterModelEDeal>("NUSP_GetCategoryByCID", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                            if (model.IsActive == "1")
                            {
                                model.Status = true;
                            }
                            else
                            {
                                model.Status = false;
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<CategoryMasterModelEDeal>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                    model.categorieslist = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult CategoryMaster(CategoryMasterModelEDeal model, IFormFile files)
        {
            CategoryMasterModelEDeal response = new CategoryMasterModelEDeal();
            List<CategoryMasterModelEDeal> list = new List<CategoryMasterModelEDeal>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        string uniqueFileName = "icon.png";

                        if (model.ImageBase64 != null)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                model.ImageBase64.CopyTo(fileStream);
                            }
                        }
                        model.Image = uniqueFileName;
                        if (model.Status == true)
                        {
                            model.IsActive = "1";
                        }
                        else
                        {
                            model.IsActive = "0";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@CID", model.CID);
                            param.Add("@CategoryName", model.CategoryName);
                            param.Add("@Image", model.Image);
                            param.Add("@IsActive", model.IsActive);
                            result = con.Query<int>("Nusp_SaveAndUpdateCategories", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.CID == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Category saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save category .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "SubCategory updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update category .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<CategoryMasterModelEDeal>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                    }
                    catch (Exception ex)
                    {


                    }



                    response.categorieslist = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpGet]
        public JsonResult DeleteCategory(string CategoryId)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@CategoryId", Convert.ToInt32(CategoryId));
                    res = con.Query<int>("NUSP_DeleteCategoryByCID", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }


        public class SubCategoryMasterModelEDeal
        {
            public int CID { get; set; }
            public int SID { get; set; }

            public string Image { get; set; }
            public string SubCategoryLogo { get; set; }
            public string SubCategoryStatus { get; set; }
            public string SubCategoryName { get; set; }
            public string CategoryName { get; set; }

            public string CreatedDate { get; set; }
            public string IsActive { get; set; }
            public bool Status { get; set; }
            public IFormFile ImageBase64 { get; set; }

            public List<SubCategoryMasterModelEDeal> subcategorieslist { get; set; }
        }
        public IActionResult SubCategoryMaster(int? SubCategoryId)
        {

            SubCategoryMasterModelEDeal model = new SubCategoryMasterModelEDeal();
            List<SubCategoryMasterModelEDeal> list = new List<SubCategoryMasterModelEDeal>();
            List<CategoryMasterModelEDeal> Categorylist = new List<CategoryMasterModelEDeal>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            Categorylist = con.Query<CategoryMasterModelEDeal>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        ViewBag.CategoriesList = new SelectList(Categorylist, "CID", "CategoryName");

                        if (SubCategoryId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@SubCategoryId", SubCategoryId);
                                model = con.Query<SubCategoryMasterModelEDeal>("NUSP_GetSubCategoryBySID", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                            if (model.IsActive == "1")
                            {
                                model.Status = true;
                            }
                            else
                            {
                                model.Status = false;
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<SubCategoryMasterModelEDeal>("NUSP_GetSubCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.subcategorieslist = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult SubCategoryMaster(SubCategoryMasterModelEDeal model, IFormFile files)
        {
            SubCategoryMasterModelEDeal response = new SubCategoryMasterModelEDeal();
            List<SubCategoryMasterModelEDeal> list = new List<SubCategoryMasterModelEDeal>();

            List<CategoryMasterModelEDeal> Categorylist = new List<CategoryMasterModelEDeal>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        string uniqueFileName = "icon.png";

                        if (model.ImageBase64 != null)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "SubCategoriesImages");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                model.ImageBase64.CopyTo(fileStream);
                            }
                        }
                        model.Image = uniqueFileName;
                        if (model.Status == true)
                        {
                            model.IsActive = "1";
                        }
                        else
                        {
                            model.IsActive = "0";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@SID", model.SID);
                            param.Add("@CID", model.CID);
                            param.Add("@SubCategoryName", model.SubCategoryName);
                            param.Add("@Image", model.Image);
                            param.Add("@IsActive", model.IsActive);
                            result = con.Query<int>("Nusp_SaveAndUpdateSubCategories", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.SID == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "SubCategory saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save SubCategory .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "SubCategory updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update SubCategory .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<SubCategoryMasterModelEDeal>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            Categorylist = con.Query<CategoryMasterModelEDeal>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        ViewBag.CategoriesList = new SelectList(Categorylist, "CID", "CategoryName");

                    }
                    catch (Exception ex)
                    {


                    }



                    response.subcategorieslist = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpGet]
        public JsonResult DeleteSubCategory(string SubCategoryId)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@SubCategoryId", Convert.ToInt32(SubCategoryId));
                    res = con.Query<int>("NUSP_DeleteSubCategoryBySID", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }



        public class TaskMasterModel
        {
            public int Id { get; set; }
            public int ShopId { get; set; }
            public int YTviews { get; set; }
            public int YTlikes { get; set; }
            public int YTshares { get; set; }
            public int YTcomments { get; set; }
            public int YTsubscriber { get; set; }
            public int YTwatchtime { get; set; }
            public int fbfollowers { get; set; }
            public int fbPageLikes { get; set; }
            public int fbPostLikes { get; set; }
            public int fbPostComm { get; set; }
            public int totalAmazonReviews { get; set; }
            public int fbPostShare { get; set; }
            public int totalInstafollowers { get; set; }
            public int totalInstaPostlike { get; set; }
            public int totalInstaPageComments { get; set; }
            public int totalInstaPostshare { get; set; }
            public int totalInstareel { get; set; }

            public int QueryId { get; set; }
            public int TotalAmount { get; set; }
            public int GST { get; set; }
            public int Discount { get; set; }
            public int TotalwithGST { get; set; }
            public int Pacakageid { get; set; }
            public string Pacakagename { get; set; }
            public string Updateuserstatus { get; set; }
            public int Price { get; set; }
            public int Quantity { get; set; }
            public int TaskAmount { get; set; }
            public int PacakageId { get; set; }
            public string StartDate { get; set; }
            public string CreateDate { get; set; }
            public string Messagae { get; set; }
            public string userDiscussion { get; set; }
            public string EndDate { get; set; }
            public string Videolink { get; set; }
            public string tittle { get; set; }
            public string PaymentStatus { get; set; }
            public string Excell { get; set; }
            public string UserName { get; set; }
            public string UserEmail { get; set; }
            public string UserQuery { get; set; }
            public string Description { get; set; }
            public string ShopName { get; set; }
            public string ShopUrl { get; set; }
            public string shopRank { get; set; }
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
            public string UserStatus { get; set; }
            public string Questionlink { get; set; }

            public string Status { get; set; }
            public string pendingstatus { get; set; }
            public string TaskOneIncome { get; set; }
            public string TaskTwoIncome { get; set; }
            public string TaskStatus { get; set; }
            public string TaskType { get; set; }
            public string Points { get; set; }
            public string NoOfComments { get; set; }
            public string totaltask { get; set; }
            public string Todaytask { get; set; }
            public string YTFbInstaTwiAcesstoke { get; set; }
            public string NewUserEmail { get; set; }
            public string MacAdress { get; set; }
            public string IpAdress { get; set; }
            public string refrealurl { get; set; }


            public string CreatedDate { get; set; }
            public string Amount { get; set; }
            public string UTR { get; set; }
            public string payslip { get; set; }
            public string Name { get; set; }
            public string MobileNo { get; set; }
            public string Service { get; set; }
            public string Department { get; set; }
            public string Organization { get; set; }
            public string ContactNo { get; set; }
            public string ServiceType { get; set; }
            public string Emailid { get; set; }
            public string URL1 { get; set; }
            public string PacakageName { get; set; }
            public string URL2 { get; set; }
            public string URL3 { get; set; }
            public string EmailId { get; set; }
            public string Url { get; set; }
            public string pacakagename { get; set; }
            public string BankName { get; set; }
            public string Accountno { get; set; }
            public string ifscCode { get; set; }
            public string PANCardno { get; set; }
            public string UPINo { get; set; }
            public string PanImage { get; set; }
            public string DateUserkyc { get; set; }
            public string PassbookImage { get; set; }
            public string CategoryImage { get; set; }
            // public string PackageId { get; set; }
            public IFormFile ImageBase128 { get; set; }
            public IFormFile ImageBase64 { get; set; }

            public string id { get; set; }
            public int introRegNo { get; set; }
            public string ids { get; set; }
            public string PostTitle { get; set; }
            public string Posturl { get; set; }
            public string Services { get; set; }
            public string DiscusionStatus { get; set; }
            public string Admindiscussion { get; set; }
            public string Message { get; set; }
            public string Servicecharge { get; set; }
            public string points { get; set; }
            public string Postid { get; set; }
            public string PagePostId { get; set; }
            public string vseconds { get; set; }
            public string TaskTpye { get; set; }
            public string Entrydate { get; set; }
            public bool status { get; set; }
            public string Statu { get; set; }

            //All member Details
            public String LoginID { get; set; }
            public String City { get; set; }
            public String SocialMediaLink { get; set; }
            public String ModifiedDate { get; set; }
            public String Userurl { get; set; }
            public String PayBillSleep { get; set; }
            public String Password { get; set; }
            public String Dob { get; set; }
            public String Email { get; set; }
            public String FirstName { get; set; }
            public String WebsiteName { get; set; }
            public String Address { get; set; }
            public String countryName { get; set; }
            public String stateName { get; set; }
            public String RegDate { get; set; }
            public String active { get; set; }
            public String KYCStatus { get; set; }
            public String Mobile { get; set; }
            public string Phoneno { get; set; }
            public String EmaiId { get; set; }
            public String CategoryId { get; set; }
            public int CategoryIds { get; set; }
            public String CategoryName { get; set; }
            public String CategoryUrl { get; set; }
            public String IsActive { get; set; }
            public int? categoryRank { get; set; }



            //public List<TaskMasterModel> MemberDetails { get; set; }
            public List<TaskMasterModel> list { get; set; }
            public List<TaskMasterModel> list1 { get; set; }
            public List<TaskMasterModel> memberDetails { get; set; }
        }

        //pause url task master
        public IActionResult TaskMasterpauseAnother(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    return RedirectToAction("TaskMasterAnother", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //pause url task master
        public IActionResult TaskMasterpause(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {


                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return RedirectToAction("TaskMaster", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //pause url task master facebook
        public IActionResult TaskMasterpausefacebook(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {


                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return RedirectToAction("TaskMasterFB", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //pause url youtube list 
        public IActionResult TaskMasterReturnUrlAll()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list1 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminurlpauseAll", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list1.Count > 0)
                            {
                                model.list = list1;
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //pause url youtube list 
        public IActionResult TaskMasterReturnUrl()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list1 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminurlpause", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list1.Count > 0)
                            {
                                model.list = list1;
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //return pause url new pages
        public IActionResult TaskMasterUrlReturnController(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlAgainTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return RedirectToAction("TaskMasterReturnUrl", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //return pause all url new pages 
        public IActionResult TaskMasterUrlReturnControllerAll(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlAgainTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return RedirectToAction("TaskMasterReturnUrlAll", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        //return pause url new pages facebook
        public IActionResult TaskMasterUrlReturnControllerfacebook(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlAgainTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return RedirectToAction("TaskMasterReturnUrlFacebook", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskByIdAnother(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //export to excell youtube like share View Comments
        public async Task<IActionResult> ExporttoexcelTaskMasterYoutube(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", PackageId);
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcellyoutube", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "PostTitle";
                    worksheet.Cell(1, 2).Value = "Posturl";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "vseconds";
                    worksheet.Cell(1, 5).Value = "Entrydate";
                    worksheet.Cell(1, 6).Value = "PackageName";
                    worksheet.Cell(1, 7).Value = "Today Task";
                    worksheet.Cell(1, 8).Value = "Total Task";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].PostTitle;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Posturl;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].vseconds;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 6).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 8).Value = list2[i].totaltask;
                        //worksheet.Style.Font.FontName = "Arial Unicode MS";
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //export to excell youtube like share View Comments and All
        public async Task<IActionResult> ExporttoexcelTaskMaster()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        //string pacakageId = TempData["pacakageid"].ToString();
                        string pacakageId = TempData["pacakageid"]?.ToString() ?? "Youtube_View";
                        if (pacakageId == "Youtube_View")
                        {
                            pacakageId = null;
                        }
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        if (pacakageId != null)
                        {
                            param.Add("@PackageId", pacakageId);
                        }
                        else
                        {
                            param.Add("@PackageId", "Youtube_View");
                        }
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcell", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "PostTitle";
                    worksheet.Cell(1, 2).Value = "Posturl";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "vseconds";
                    worksheet.Cell(1, 5).Value = "Entrydate";
                    worksheet.Cell(1, 6).Value = "PackageName";
                    worksheet.Cell(1, 7).Value = "Today Task";
                    worksheet.Cell(1, 8).Value = "Total Task";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].PostTitle;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Posturl;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].vseconds;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 6).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 8).Value = list2[i].totaltask;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "GetallTaskListAdmin.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }


        //export to excell Facebook like share View Comments and All
        public async Task<IActionResult> ExporttoexcelTaskMasterFacebook(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", PackageId);
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcellFacebook", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "PostTitle";
                    worksheet.Cell(1, 2).Value = "Posturl";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "vseconds";
                    worksheet.Cell(1, 5).Value = "Entrydate";
                    worksheet.Cell(1, 6).Value = "PackageName";
                    worksheet.Cell(1, 7).Value = "Today Task";
                    worksheet.Cell(1, 8).Value = "Total Task";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].PostTitle;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Posturl;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].vseconds;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 6).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 8).Value = list2[i].totaltask;
                        //worksheet.Style.Font.FontName = "Arial Unicode MS";
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //export to excell Facebook All task list and like,share Comments,Follow
        public async Task<IActionResult> ExporttoexcelTaskMasterFacebookAll()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        string pacakageId = TempData["fbpacakageid"]?.ToString() ?? "Facebook";
                        if (pacakageId == "Facebook")
                        {
                            pacakageId = null;
                        }
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        if (pacakageId != null)
                        {
                            param.Add("@PackageId", pacakageId);
                        }
                        else
                        {
                            param.Add("@PackageId", "Facebook");
                        }
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcellFacebook", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "PostTitle";
                    worksheet.Cell(1, 2).Value = "Posturl";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "vseconds";
                    worksheet.Cell(1, 5).Value = "Entrydate";
                    worksheet.Cell(1, 6).Value = "PackageName";
                    worksheet.Cell(1, 7).Value = "Today Task";
                    worksheet.Cell(1, 8).Value = "Total Task";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].PostTitle;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Posturl;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].vseconds;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 6).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 8).Value = list2[i].totaltask;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "GetallTaskListAdmin.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }
        //youtube taskmaster
        public IActionResult TaskMYoutubeShareTaskMasteraster(int? Id)
        {

            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewYoutube", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Delete youtube all task master
        [HttpPost]
        public JsonResult Deleteyoutubealltaskmaster(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                // Remove the first occurrence of "true" from SofOrderList if present
                if (SofOrderList.Length > 0)
                {
                    int index = Array.IndexOf(SofOrderList, "true");
                    if (index != -1)
                    {
                        SofOrderList = SofOrderList.Where((val, idx) => idx != index).ToArray();
                    }
                }
                // Process each remaining element in the SofOrderList array
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }



        //pasue url facebook
        public IActionResult TaskMasterReturnUrlFacebook()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list1 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminurlpausefacebook", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list1.Count > 0)
                            {
                                model.list = list1;
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //youtube taskmaster
        public IActionResult TaskMaster(int? Id)
        {

            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewYoutube", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult TaskMaster(TaskMasterModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != null)
            {
                try
                {

                    if (model.status == true)
                    {
                        model.Status = "1";
                    }
                    else
                    {
                        model.Status = "0";
                    }
                    string command = "";
                    if (model.ids == null)
                    {

                        command = "Insert";
                    }
                    else
                    {
                        command = "Update";
                    }
                    int result = 0;
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", model.ids);
                        param.Add("@TaskTpye", model.PackageName);
                        param.Add("@PostTitle", model.PostTitle);
                        param.Add("@Posturl", model.Posturl);
                        param.Add("@Postid", model.Postid);
                        param.Add("@vseconds", model.vseconds);
                        param.Add("@commandTpye", command);
                        param.Add("@Points", model.Points);
                        param.Add("@Status", Convert.ToInt32(model.Status));
                        param.Add("@Remark", model.Remark);
                        result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                }
                return RedirectToAction("TaskMaster", "UsaAdmin");
                //return View(response);
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult TaskMasterDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            if (selectedValue != null)
            {
                TempData["pacakageid"] = selectedValue;
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_TaskView", model);
        }

        //Click Comment Open Page get 
        public IActionResult CommentMaster(string id, string TaskId, string TaskIds)
        {
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel model = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            ViewBag.id = id;
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (TaskId != null)
                    {
                        model.TaskId = TaskId;
                    }
                    if (id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(id));
                            model = con.Query<CommentMasterModel>("NspGetCommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            TaskId = model.TaskId;
                        }
                    }
                    if (TaskId != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskId));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskIds));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult CommentMaster(CommentMasterModel model, IFormFile file)
        {
            // Set EPPlus license context to NonCommercial
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel obj = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (model.Comment == null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskId = model.id });
                        }
                        if (model.id != 0)
                        {
                            int res = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", Convert.ToInt32(model.id));

                                param.Add("@Comment", model.Comment);

                                res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                                //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                                return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                            }
                            if (res == 1)
                            {
                                TempData["msg"] = "Record Updated Successfully";
                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        else
                        {
                            using (var stream = new MemoryStream())
                            {
                                file.CopyToAsync(stream); // File copy operation using async/await
                                using (var package = new ExcelPackage(stream))
                                {
                                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                    if (worksheet != null)
                                    {
                                        var rowCount = worksheet.Dimension.Rows;
                                        using (SqlConnection con = new SqlConnection(strConnectionString))
                                        {
                                            if (con.State == ConnectionState.Closed)
                                                con.OpenAsync(); // Opening connection asynchronously

                                            for (int row = 2; row <= rowCount; row++)
                                            {
                                                int res = 0;
                                                DynamicParameters param = new DynamicParameters();
                                                param.Add("@TaskId", model.TaskId);
                                                param.Add("@Comment", worksheet.Cells[row, 1].Value?.ToString());
                                                res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call

                                                if (res == 2)
                                                {
                                                    TempData["msg"] = "Record Added Successfully";
                                                }
                                                else
                                                {
                                                    TempData["msge"] = "Server Error";
                                                }
                                            }
                                        }
                                        return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    if (model.id != 0)
                    {
                        int res = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(model.id));

                            param.Add("@Comment", model.Comment);

                            res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                            return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                        }
                        if (res == 1)
                        {
                            TempData["msg"] = "Record Updated Successfully";
                        }
                        else
                        {
                            TempData["msge"] = "Server Error";
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.OpenAsync(); // Opening connection asynchronously
                            int res = 0;
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@TaskId", model.TaskId);
                            param.Add("@Comment", model.Comment);
                            res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            if (res == 2)
                            {
                                TempData["msg"] = "Record Added Successfully";

                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskId = model.TaskId });
                    }
                }
            }
            return RedirectToAction("CommentMaster", "UsaAdmin");
        }

        //Click Comment Open Page Delete 
        public IActionResult DeleteTaskMaster(int id, int Taskid)
        {
            CommentMasterModel model = new CommentMasterModel();
            try
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        int res = con.Query<int>("NspDeleteCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["msg"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskId = Taskid }); // Redirection outside the loop
            //return RedirectToAction("taskCommentMaster", "UsaAdmin");
        }



        [HttpGet]
        public JsonResult DeleteTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }



        [HttpPost]
        public JsonResult ApproveShareYoutubeTaskById(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }

        [HttpPost]
        public JsonResult ApproveTaskById(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }


        [HttpPost]
        public JsonResult DeleteVideoSubmission(string[] SofOrderList)
        {

            string result = "";
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        int res = con.Query<int>("nusp_deletevideosub", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        if (res >= 0)
                        {
                            TempData["Counts"] = "Delete Sucessfully.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);

        }
        [HttpPost]
        public JsonResult RejectTasksharelistById(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);

        }

        [HttpPost]
        public JsonResult RejectTaskById(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }
        public IActionResult CouponMaster(int? CouponId)
        {

            CouponMasterModel model = new CouponMasterModel();
            List<CouponMasterModel> list = new List<CouponMasterModel>();
            List<CouponMasterModel> Categorylist = new List<CouponMasterModel>();
            List<CouponMasterModel> SubCategorylist = new List<CouponMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            Categorylist = con.Query<CouponMasterModel>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            SubCategorylist = con.Query<CouponMasterModel>("NUSP_GetSubCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        ViewBag.CategoriesList = new SelectList(Categorylist, "CID", "CategoryName");
                        ViewBag.SubCategoriesList = new SelectList(SubCategorylist, "SID", "SubCategoryName");

                        if (CouponId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", CouponId);
                                model = con.Query<CouponMasterModel>("NUSP_GetCoupanListById", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                            }
                            if (model.IsActive == "1")
                            {
                                model.Status = true;
                            }
                            else
                            {
                                model.Status = false;
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<CouponMasterModel>("Nusp_GetCouponListAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.couponlist = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        //unaprove all task list 

        public IActionResult UnApprovedTaskList(int? Id)
        {

            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {


                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            // param.Add("@package", 6);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //unaprove all youtube Comment
        public IActionResult UnApprovedTaskListComments(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 6);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //unaprove all Google ReView
        public IActionResult UnApprovedTaskListGoogleReView(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 19);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //unaprove all youtube Comment
        public IActionResult UnApprovedTaskListShare(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 5);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //unaprove all Google ReView
        public IActionResult UnApprovedTaskListAffiliateregister(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 53);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult hideshowtextbox(int Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                list = con.Query<TaskModel>("gethideshowtextbox", null, commandType: CommandType.StoredProcedure).ToList();
                model.list = list;
                if (list.Count > 0)
                {                    
                }


            }
            return View(model);
        }

        //[HttpPost]
        //public IActionResult hideshowtextbox(TaskModel model)
        //{
        //    List<TaskModel> list = new List<TaskModel>();
        //    return View(model);
        //}

        //unaprove all Google ReView
        public IActionResult UnApprovedTaskListAffiliate(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 21);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //approve all task list
        public IActionResult ApprovedTaskList(int? Id)
        {

            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                            list2 = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminTotalCount", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list2.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list youtube like
        public IActionResult ApprovedTaskListYoutubelike(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 7);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubelike", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list youtube view
        public IActionResult ApprovedTaskListYoutubeView(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 1);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeView", param, null, commandType: CommandType.StoredProcedure).ToList();
                            list2 = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeViewTotalCount", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list2.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list Affiliate   
        public IActionResult ApprovedTaskListAffiliate(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 1);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminAffiliate", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list youtube Share
        public IActionResult ApprovedTaskListYoutubeShare(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 5);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeShare", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list youtube Comment
        public IActionResult ApprovedTaskListYoutubeComment(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 6);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeComment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //aprove task list youtube subcribe
        public IActionResult ApprovedTaskListYoutubesubcribe(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 17);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminsubcribe", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list GoogleReview
        public IActionResult ApprovedTaskListGoogleReview(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 19);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminGoogleReviews", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult CouponMaster(CouponMasterModel model)
        {
            //CouponMasterModel model = new CouponMasterModel();
            CouponMasterModel response = new CouponMasterModel();
            List<CouponMasterModel> list = new List<CouponMasterModel>();
            List<CouponMasterModel> Categorylist = new List<CouponMasterModel>();
            List<CouponMasterModel> SubCategorylist = new List<CouponMasterModel>();

            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (model.Status == true)
                        {
                            model.IsActive = "1";
                        }
                        else
                        {
                            model.IsActive = "0";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", model.Id);
                            param.Add("@CID", model.CID);
                            param.Add("@SID", model.SID);
                            param.Add("@ItemPrice", model.ItemPrice);
                            param.Add("@CouponType", model.VoucherType);
                            param.Add("@VoucherValue", model.VoucherValue);
                            param.Add("@StartDate", model.StartDate);
                            param.Add("@ExpireDate", model.ExpireDate);
                            param.Add("@IsActive", model.IsActive);
                            param.Add("@Quantity", model.Quantity);
                            result = con.Query<int>("NUSP_SaveAndUpdateCoupons", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result > 0)
                            {
                                //int qnty = Convert.ToInt32(model.Quantity);
                                //if (qnty > 0)
                                //{
                                //    for (int i = 0; i < Convert.ToInt32(model.Quantity); i++)
                                //    {
                                //        using (SqlConnection con = new SqlConnection(strConnectionString))
                                //        {
                                //            if (con.State == ConnectionState.Closed)
                                //                con.Open();
                                //            DynamicParameters param = new DynamicParameters();
                                //            param.Add("@CouponId", result);
                                //            param.Add("@VoucherNo", RandomString());

                                //            int result2 = con.Query<int>("Nusp_SaveCouponDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                                //        }
                                //    }
                                //}

                                TempData["CategoryMessage"] = "Coupon saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Coupon .";
                            }
                        }
                        else
                        {
                            if (result > 0)
                            {
                                TempData["CategoryMessage"] = "Coupon updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Coupon .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<CouponMasterModel>("Nusp_GetCouponListAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            Categorylist = con.Query<CouponMasterModel>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            SubCategorylist = con.Query<CouponMasterModel>("NUSP_GetSubCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        ViewBag.CategoriesList = new SelectList(Categorylist, "CID", "CategoryName");
                        ViewBag.SubCategoriesList = new SelectList(SubCategorylist, "SID", "SubCategoryName");

                    }
                    catch (Exception ex)
                    {


                    }



                    response.couponlist = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        [HttpPost]
        public IActionResult BindSubCategoryByCid(CouponMasterModel model)
        {
            List<CouponMasterModel> teamlist = new List<CouponMasterModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@CID", model.CID);
                teamlist = con.Query<CouponMasterModel>("NUSP_GetSubCategoryListByCID", param, commandType: CommandType.StoredProcedure).ToList();
            }

            return Json(new { data = teamlist });
        }



        public IActionResult GenerateVoucher(string CouponId)
        {

            CouponMasterModel model = new CouponMasterModel();
            List<CouponMasterModel> list = new List<CouponMasterModel>();
            List<CouponMasterModel> Categorylist = new List<CouponMasterModel>();
            List<CouponMasterModel> SubCategorylist = new List<CouponMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            Categorylist = con.Query<CouponMasterModel>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            SubCategorylist = con.Query<CouponMasterModel>("NUSP_GetSubCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        ViewBag.CategoriesList = new SelectList(Categorylist, "CID", "CategoryName");
                        ViewBag.SubCategoriesList = new SelectList(SubCategorylist, "SID", "SubCategoryName");

                        if (CouponId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", CouponId);
                                model = con.Query<CouponMasterModel>("NUSP_GetCoupanListById", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                            }
                            if (model.IsActive == "1")
                            {
                                model.Status = true;
                            }
                            else
                            {
                                model.Status = false;
                            }
                        }

                    }
                    catch (Exception)
                    {


                    }
                    model.couponlist = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult GenerateVoucher(CouponMasterModel objReq)
        {
            //CouponMasterModel model = new CouponMasterModel();
            CouponMasterModel model = new CouponMasterModel();
            List<CouponMasterModel> list = new List<CouponMasterModel>();
            List<CouponMasterModel> Categorylist = new List<CouponMasterModel>();
            List<CouponMasterModel> SubCategorylist = new List<CouponMasterModel>();

            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        int result = 0;
                        //using (SqlConnection con = new SqlConnection(strConnectionString))
                        //{
                        //    if (con.State == ConnectionState.Closed)
                        //        con.Open();
                        //    DynamicParameters param = new DynamicParameters();
                        //    param.Add("@CouponId", objReq.Id);
                        //    param.Add("@VoucherNo", objReq.VoucherNo);

                        //    result = con.Query<int>("NUSP_SaveVoucherDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        //}
                        for (int i = 0; i < Convert.ToInt32(objReq.Quantity); i++)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@CouponId", objReq.Id);
                                param.Add("@VoucherNo", RandomString());

                                result = con.Query<int>("Nusp_SaveCouponDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }


                        if (result == 1)
                        {
                            TempData["CategoryMessage"] = "Voucher details saved successfully.";
                        }

                        else
                        {
                            TempData["CategoryMessage"] = "Server error in save voucher details .";
                        }



                        model.VoucherNo = model.VoucherNo;



                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            Categorylist = con.Query<CouponMasterModel>("NUSP_GetCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            SubCategorylist = con.Query<CouponMasterModel>("NUSP_GetSubCategoryList", null, commandType: CommandType.StoredProcedure).ToList();
                        }

                        ViewBag.CategoriesList = new SelectList(Categorylist, "CID", "CategoryName");
                        ViewBag.SubCategoriesList = new SelectList(SubCategorylist, "SID", "SubCategoryName");
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", objReq.Id);
                            model = con.Query<CouponMasterModel>("NUSP_GetCoupanListById", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                        }

                        if (model.IsActive == "1")
                        {
                            model.Status = true;
                        }
                        else
                        {
                            model.Status = false;
                        }
                    }
                    catch (Exception ex)
                    {


                    }



                    model.couponlist = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult VoucherList(string VoucherId)
        {

            CouponMasterModel model = new CouponMasterModel();
            List<CouponMasterModel> list = new List<CouponMasterModel>();
            List<CouponMasterModel> Categorylist = new List<CouponMasterModel>();
            List<CouponMasterModel> SubCategorylist = new List<CouponMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {


                        if (VoucherId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@VoucherType", VoucherId);
                                list = con.Query<CouponMasterModel>("NUSP_GetVoucherListForAdmin", null, commandType: CommandType.StoredProcedure).ToList();

                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list = con.Query<CouponMasterModel>("NUSP_GetVoucherListForAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                            }

                        }

                    }
                    catch (Exception)
                    {


                    }
                    model.couponlist = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult AllUsersDetails()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<ViewUserDetailsModel> objList = new List<ViewUserDetailsModel>();
            ViewUserDetailsModel obj = new ViewUserDetailsModel();
            try
            {
                if (userid != "")
                {
                    if (userid != null)
                    {

                        return View(obj);


                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }

                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            catch (Exception ex)
            {

                return View(obj);
            }
        }
        [HttpPost]
        public IActionResult AllUsersDetails(ViewUserDetailsModel model)
        {
            string userid = HttpContext.Session.GetString("UserID_Ad_");
            List<ViewUserDetailsModel> objList = new List<ViewUserDetailsModel>();
            ViewUserDetailsModel obj = new ViewUserDetailsModel();

            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        if (model.Name != null)
                        {
                            param.Add("@Name", model.Name.Trim());
                        }

                        if (model.Email != null)
                        {
                            param.Add("@email", model.Email.Trim());
                        }

                        if (model.Mobile != null)
                        {
                            param.Add("@Mobile", model.Mobile.Trim());
                        }


                        objList = con.Query<ViewUserDetailsModel>("NSP_GetAllUserData", param, commandType: CommandType.StoredProcedure).ToList();
                    }



                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

                obj.list = objList;
                return View(obj);
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }

        }
        public IActionResult TranscationHistory()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<ViewUserDetailsModel> objList = new List<ViewUserDetailsModel>();
            ViewUserDetailsModel obj = new ViewUserDetailsModel();
            if (userid != "")
            {
                if (userid != null)
                {

                    try
                    {
                        BindDDL();


                    }
                    catch (Exception)
                    {
                    }

                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        [HttpPost]
        public IActionResult TranscationHistory(ViewUserDetailsModel model)
        {
            BindDDL();

            string UserSession = HttpContext.Session.GetString("UserID_Ad_");
            ViewUserDetailsModel paramObj = new ViewUserDetailsModel();
            List<ViewUserDetailsModel> list = new List<ViewUserDetailsModel>();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            else
            {
                try
                {
                    if (model.LoginID == null)
                    {
                        model.LoginID = string.Empty;

                    }
                    if (model.TransType == null)
                    {
                        model.TransType = string.Empty;

                    }




                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserID", model.LoginID);

                        param.Add("@transtype", model.TransType);
                        list = con.Query<ViewUserDetailsModel>("Nsp_GetAccStatementAccType", param, commandType: CommandType.StoredProcedure).ToList();
                    }
                    model.list = list;
                    model.TransType = model.TransType;

                }
                catch (Exception)
                {
                }
            }
            return View(model);
        }

        public void BindDDL()
        {

            List<ViewUserDetailsModel> ddlObj = new List<ViewUserDetailsModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();

                ddlObj = con.Query<ViewUserDetailsModel>("Nusp_GetTransType", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.TransactionList = new SelectList(ddlObj, "TransType", "TransType");
            }

        }
        #endregion




        public IActionResult SLogin()
        {
            DataAccess dta = new DataAccess();
            try
            {
                // dta.updateBnbRate();
            }
            catch (Exception ex)
            {

                //throw;
            }


            return View();
        }


        [HttpPost]
        public IActionResult ReleasePayOut()
        {


            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();

                con.Query<WithdrawalModel>("usp_transferStakeIncometoall_Manual", null, commandType: CommandType.StoredProcedure).ToList();

            }
            return RedirectToAction("Login", "UsaAdmin");



        }






        //   OTP Password is 43424 for Admin Login.Please do not share with any one.Please visit https://meta3pro.com/

        // what's available
        public static string possibleChars = "1234567890";
        // optimized (?) what's available
        public static char[] possibleCharsArray = possibleChars.ToCharArray();
        // optimized (precalculated) count
        public static int possibleCharsAvailable = possibleChars.Length;
        // shared randomization thingy
        public static Random random = new Random();
        private string RandomString()
        {
            int num = 6;
            var result = new char[num];
            while (num-- > 0)
            {
                result[num] = possibleChars[random.Next(possibleChars.Length)];
            }
            return new string(result);

        }
        public void SMSSendsms(string mob, string msg)
        {
            try
            {

                string baseurl = "http://mobicomm.dove-sms.com//submitsms.jsp?user=Vrishalm&key=a2742b1716XX&mobile=" + mob + "&message=" + msg + "&senderid=INFOSM&accusage=2";
                WebRequest request = HttpWebRequest.Create(baseurl);
                // Get the response back  
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                Stream s = (Stream)response.GetResponseStream();
                StreamReader readStream = new StreamReader(s);
                string dataString = readStream.ReadToEnd();
                response.Close();
                s.Close();
                readStream.Close();
            }
            catch (Exception ex)
            {
                // lblMsg.Text = ex.Message;
            }

        }

        protected void SendJoiningEmail(string loginid, string Pass)
        {
            int mailsend = 0;
            try
            {
                string Enloginid = loginid;
                StringBuilder sb = new StringBuilder();
                string activationCode = Guid.NewGuid().ToString();
                SecureUrl url = new SecureUrl("https:///" + "&mailid=" + Enloginid + "");
                sb.Append("<div class='container' style='padding-top: 85px;margin-bottom: 90px;'>");
                sb.Append("<div class='row'>");
                sb.Append("<div class='col-md-3'></div>");
                sb.Append("<div class='col-md-6'>");
                sb.Append("<div class='image' style='text-align: center;margin-bottom: 33px;background: #066030;padding: 15px;'>");
                sb.Append("<img src='https:///assets/img/logo.png' alt='Mudra' style='width: 230px;' />");
                sb.Append("</div>");
                sb.Append("");
                sb.Append("<p>Hi," + "</p>");
                sb.Append("");
                sb.Append("<br />");
                sb.Append(Pass);
                sb.Append("");
                sb.Append("<pre>");
                sb.Append("<span class='a'>");
                sb.Append("Regards <br />");
                sb.Append("Meta3Pro<br />");
                sb.Append("Team <br />");
                sb.Append("</span>");
                sb.Append("");
                sb.Append("</pre>");
                sb.Append("</div>");
                sb.Append("</div>");
                sb.Append("<div class='col-md-3'></div>");
                sb.Append("</div>");
                sb.Append("</div>");
                if (loginid != string.Empty)
                {
                    //-tested by aj
                    string emid = Convert.ToString(loginid);
                    MailMessage Email = new MailMessage();
                    Email.To.Add(emid);
                    Email.From = new MailAddress("noreply@estoredeal.com");
                    Email.Subject = "OTP For Admin Login estoredeal.com";
                    Email.Body = sb.ToString();
                    Email.IsBodyHtml = true;
                    // MailAddress copy = new MailAddress("fggfgf.fgfgfg@gmail.com");
                    // Email.CC.Add(copy);
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "webmail.meta3pro.com";
                    smtp.Port = 25;
                    smtp.EnableSsl = false;
                    smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                    //smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new System.Net.NetworkCredential("noreply@estoredeal.com", "Nop@12356789#22");
                    smtp.Send(Email);
                    mailsend = 1;
                    //---tested by 
                }

                else
                {

                }
            }
            catch (Exception ex)
            {
                mailsend = 0;
                //  Response.Write(ex.Message);
            }
            finally
            {

            }
            //return mailsend;
        }
        public Result processToREQUpgradationAll(string[] SofOrderList)
        {
            RegisterRequest objRegisterRequest = new RegisterRequest();
            Result obj = new Result();
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@acid", Convert.ToInt32(id));
                        param.Add("@UTRNo", "");
                        int result1 = con.Query<int>("NSP_UpdatewithRequestStatus_IncomeWallet", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                    //int result1 = Convert.ToInt32(objDUT.GetScalar("NSP_UpdatewithRequestStatus_IncomeWallet " + Convert.ToInt32(id) + ",'" + objRegisterRequest.address + "'"));
                }
                if (result1 != 1)
                {
                    obj.status = "failed";
                    obj.message = "server error to approve request ";
                }
                else
                {
                    obj.status = "success";

                }
                return obj;


            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your ETH wallet !";
                return obj;
            }

        }
        public Result processToREQUpgradation(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("NSP_UpdatewithRequestStatus_IncomeWallet " + Convert.ToInt32(objRegisterRequest.reqId) + ",'" + objRegisterRequest.address + "'"));

                if (result1 != 1)
                {
                    obj.status = "failed";
                    obj.message = "server error to approve request ";

                }
                else
                {
                    obj.status = "success";

                }
                return obj;


            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your ETH wallet !";
                return obj;
            }

        }
        public IActionResult WithdrawalRequest()
        {
            WithdrawalModel model = new WithdrawalModel();
            string userid = HttpContext.Session.GetString("UserID");
            List<WithdrawalModel> objList = new List<WithdrawalModel>();
            WithdrawalModel obj = new WithdrawalModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        objList = con.Query<WithdrawalModel>("Nusp_GetWithRequestForAdmin_IncomeWallet", null, commandType: CommandType.StoredProcedure).ToList();

                    }
                    ViewBag.WorkingIncomeBalance = objList.Sum(m => Convert.ToDecimal(m.TotalTokenValue));
                    //using (SqlConnection con = new SqlConnection(strConnectionString))
                    //{
                    //    if (con.State == ConnectionState.Closed)
                    //        con.Open();
                    //    DynamicParameters param = new DynamicParameters();


                    //    obj = con.Query<WithdrawalModel>("usp_GetTotalPendingRequest", null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    //    ViewBag.TotalAmount = obj.TotalAmount;
                    //}
                    return View(objList);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult WithdrawalHistory()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<WithdrawalModel> objList = new List<WithdrawalModel>();
            WithdrawalModel obj = new WithdrawalModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        //DynamicParameters param = new DynamicParameters();
                        //param.Add("@Userid", userid);
                        objList = con.Query<WithdrawalModel>("Nusp_GetWithApprovedForAdmin_IncomeWallet", null, commandType: CommandType.StoredProcedure).ToList();
                    }


                    return View(objList);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        [HttpPost]
        public IActionResult WithdrawalHistory(WithdrawalModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<WithdrawalModel> objList = new List<WithdrawalModel>();
            WithdrawalModel obj = new WithdrawalModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@fromDate", model.StartDate);
                        param.Add("@toDate", model.EndDate);
                        objList = con.Query<WithdrawalModel>("getseracwitdrawalhistory", param, commandType: CommandType.StoredProcedure).ToList();
                        TempData["startdate"] = model.StartDate;
                        TempData["enddate"] = model.EndDate;
                    }
                    return View(objList);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //export to excell Exporttoexcel witdrawal history
        public async Task<IActionResult> Exporttoexcelwitdrawalhistory()
        {
            try
            {
                WithdrawalModel model = new WithdrawalModel();
                List<WithdrawalModel> list2 = new List<WithdrawalModel>();
                string date = TempData["enddate"]?.ToString();
                if (date != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        try
                        {
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@fromDate", TempData["startdate"]);
                            param.Add("@toDate", TempData["enddate"]);
                            list2 = (await con.QueryAsync<WithdrawalModel>("getseracwitdrawalhistory", param, commandType: CommandType.StoredProcedure)).ToList();
                            if (list2 != null && list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }

                        catch (Exception ex)
                        {
                        }
                    }
                }
                else
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        try
                        {
                            list2 = con.Query<WithdrawalModel>("Nusp_IncomeWalletAllExporttoexcell", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2 != null && list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }

                        catch (Exception ex)
                        {
                        }
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("getseracwitdrawalhistory");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "LoginID";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 3).Value = "Email";
                    worksheet.Cell(1, 4).Value = "Mobile";
                    worksheet.Cell(1, 5).Value = "WithdrawalMoney";
                    worksheet.Cell(1, 6).Value = "AccountNo";
                    worksheet.Cell(1, 7).Value = "IfscCode";
                    worksheet.Cell(1, 8).Value = "Date";
                    worksheet.Cell(1, 9).Value = "Totalpts";
                    worksheet.Cell(1, 10).Value = "Chargespts(15%)";
                    worksheet.Cell(1, 11).Value = "ReleasePoints";
                    worksheet.Cell(1, 12).Value = "PointValue";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].LoginID;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 3).Value = list2[i].email;
                        worksheet.Cell(i + 2, 4).Value = list2[i].mobile;
                        worksheet.Cell(i + 2, 5).Value = list2[i].TotalTokenValue;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Accountno;
                        worksheet.Cell(i + 2, 7).Value = list2[i].ifscCode;
                        worksheet.Cell(i + 2, 8).Value = list2[i].Date;
                        worksheet.Cell(i + 2, 9).Value = list2[i].FundRequest;
                        worksheet.Cell(i + 2, 10).Value = list2[i].Charges;
                        worksheet.Cell(i + 2, 11).Value = list2[i].Release;
                        worksheet.Cell(i + 2, 12).Value = list2[i].PointValue;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "witdrawalhistory.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        public IActionResult soldtokenhistory()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<TransactionModel> idealist = new List<TransactionModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        param.Add("@transtype", "Sell Token");

                        idealist = con.Query<TransactionModel>("NSP_GetAccStatementAdmin", param, commandType: CommandType.StoredProcedure).ToList();
                    }
                    return View(idealist);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }

        }
        public IActionResult withdrawaltokenhistory()
        {



            string userid = HttpContext.Session.GetString("UserID");
            List<TransactionModel> idealist = new List<TransactionModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        param.Add("@transtype", "Buy Token");

                        idealist = con.Query<TransactionModel>("NSP_GetAccStatementAdmin", param, commandType: CommandType.StoredProcedure).ToList();
                    }
                    return View(idealist);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public ActionResult Logout()
        {

            HttpContext.Session.Remove("UserID");
            HttpContext.Session.Remove("UserName");
            HttpContext.Session.Remove("*");
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "UsaAdmin");

        }

        public Result processREQUpgradation(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                //int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateSellRequestStatus " + objRegisterRequest.UID + "," + Convert.ToInt32(objRegisterRequest.reqId) + ",'ox'"));
                int result1 = 1; // PaytoUser(Convert.ToInt32(objRegisterRequest.UID), objRegisterRequest.address, Convert.ToDecimal(objRegisterRequest.TokenAmount)).Result;
                if (result1 != 1)
                {
                    obj.status = "failed";
                    obj.message = "server error to approve request ";

                }
                else
                {
                    obj.status = "success";

                }
                return obj;


            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your ETH wallet !";
                return obj;
            }

        }
        [HttpPost]
        public Result processSellREQUpgradation(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                int result1 = PaytoUserBNB(Convert.ToInt32(objRegisterRequest.UID), objRegisterRequest.address, Convert.ToDecimal(objRegisterRequest.BNBAmount), Convert.ToInt32(objRegisterRequest.reqId)).Result;
                if (result1 == 1)
                {
                    obj.status = "success";
                    obj.message = "Request Approved Suceessfully. ";

                }
                else
                {
                    obj.status = "success";

                }
                return obj;


            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your BNB wallet !";
                return obj;
            }

        }

        [HttpPost]
        public Result processREQSellGenearlUpgradation(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateSellRequestStatus " + objRegisterRequest.UID + "," + Convert.ToInt32(objRegisterRequest.reqId) + ",'ox'"));


                obj.status = "success";


                return obj;


            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your ETH wallet !";
                return obj;
            }

        }

        public IActionResult ViewUserDetails()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<ViewUserDetailsModel> objList = new List<ViewUserDetailsModel>();
            ViewUserDetailsModel obj = new ViewUserDetailsModel();
            if (userid != "")
            {
                if (userid != null)
                {



                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult ViewUserDetails(ViewUserDetailsModel _mod)
        {
            string userid = HttpContext.Session.GetString("UserID");

            try
            {

                List<ViewUserDetailsModel> objList = new List<ViewUserDetailsModel>();
                ViewUserDetailsModel obj = new ViewUserDetailsModel();

                if (userid != "")
                {
                    if (userid != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();



                            if (_mod.Email != null)
                            {
                                param.Add("@email", _mod.Email.Trim());

                            }

                            objList = con.Query<ViewUserDetailsModel>("NSP_GetAllUserData", param, commandType: CommandType.StoredProcedure).ToList();
                        }



                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }

                    obj.list = objList;
                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            catch (Exception ex)
            {

                return RedirectToAction("ViewUserDetails", "UsaAdmin");  //throw;
            }
        }

        [HttpPost]
        public IActionResult CheckUserWalletForViewForAdmin(AccountDetailsModel _model)
        {
            string message = "";
            AccountDetailsModel objmodel = new AccountDetailsModel();
            using (SqlConnection oCon = new SqlConnection(strConnectionString))
            {
                if (oCon.State == ConnectionState.Closed)
                    oCon.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", _model.regno);

                objmodel = SqlMapper.Query<AccountDetailsModel>(oCon, "Nusp_UserLogin_BYAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

            };
            if (objmodel != null)
            {


                HttpContext.Session.SetString("Mobile", objmodel.Mobile);
                HttpContext.Session.SetString("MaxReg", objmodel.Id);
                HttpContext.Session.SetString("RegNo", objmodel.Id);
                message = "1";


            }

            else
            {
                message = "0";
            }
            return Json(new { data = message });
        }

        public IActionResult StakeRecordHistory()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<StakeRecordAdminModel> objList = new List<StakeRecordAdminModel>();
            StakeRecordAdminModel obj = new StakeRecordAdminModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        objList = con.Query<StakeRecordAdminModel>("usp_GetStakeRecordList", null, commandType: CommandType.StoredProcedure).ToList();

                    }


                    return View(objList);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult UnApprovedSellRequests()
        {
            string userid = HttpContext.Session.GetString("UserID");

            List<BuyAndSellTranshModel> listforcheckSell = new List<BuyAndSellTranshModel>();
            BuyAndSellTranshModel obj = new BuyAndSellTranshModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        listforcheckSell = con.Query<BuyAndSellTranshModel>("usp_GetuserSellRequestsForAdmin ", null, commandType: CommandType.StoredProcedure).ToList();

                        decimal sumOfBNB = listforcheckSell.Sum(x => Convert.ToDecimal(x.AmountInUSD));
                        ViewBag.sumOfBNB = sumOfBNB;
                        obj.list = listforcheckSell;
                    }


                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult ApprovedSellRequests()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<BuyAndSellTranshModel> listforcheckSell = new List<BuyAndSellTranshModel>();
            BuyAndSellTranshModel obj = new BuyAndSellTranshModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        listforcheckSell = con.Query<BuyAndSellTranshModel>("usp_GetuserSellApprovedRequestsForAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                        obj.list = listforcheckSell;
                    }


                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult ManageTokenRate()
        {
            string userid = HttpContext.Session.GetString("UserID");
            //List<BuyAndSellTranshModel> listforcheckSell = new List<BuyAndSellTranshModel>();
            ManageUserProfileModel obj = new ManageUserProfileModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        obj = con.Query<ManageUserProfileModel>("usp_GetTokenLiveRate ", null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        ViewBag.TokenRateInUSD = obj.TokenRateInUSD;
                    }

                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult UnApprovedFundRequests()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<FundRequestModel> reqList = new List<FundRequestModel>();
            FundRequestModel model = new FundRequestModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        reqList = con.Query<FundRequestModel>("NSP_GetUnApprovedfundRequest", null, commandType: CommandType.StoredProcedure).ToList();
                    }
                    model.list = reqList;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult FundRequestHistory(string status)
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<FundRequestModel> reqList = new List<FundRequestModel>();
            FundRequestModel model = new FundRequestModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    if (status == null || status == "")
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();

                            reqList = con.Query<FundRequestModel>("NSP_GetFundRequestHistory", null, commandType: CommandType.StoredProcedure).ToList();
                        }
                    }
                    else
                    {

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();

                            param.Add("@st", Convert.ToInt32(status));
                            reqList = con.Query<FundRequestModel>("NSP_GetFundRequestHistory", param, commandType: CommandType.StoredProcedure).ToList();
                        }
                    }

                    model.list = reqList;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public Result processToUpdateTokenRate(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateTokenRate " + objRegisterRequest.TokenRateInUSD + ""));

                if (result1 == 1)
                {
                    obj.status = "success";



                }
                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "";
                return obj;
            }

        }

        [HttpPost]
        public Result processToBlockROI(RegisterRequest objRegisterRequest)
        {
            int action = 1;
            Result obj = new Result();

            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("USP_ROI_ON_OFF '" + objRegisterRequest.address.Trim() + "'," + objRegisterRequest.actionType + ""));

                obj.status = "success";

                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "";
                return obj;
            }

        }

        [HttpPost]
        public Result processToBlocUserId(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();

            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("USP_UserLogin_ON_OFF '" + objRegisterRequest.address.Trim() + "'," + objRegisterRequest.actionType + ""));


                obj.status = "success";

                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "";
                return obj;
            }

        }

        public IActionResult TopupUser()
        {
            string userid = HttpContext.Session.GetString("UserID");
            //List<BuyAndSellTranshModel> listforcheckSell = new List<BuyAndSellTranshModel>();
            ManageUserProfileModel obj = new ManageUserProfileModel();
            if (userid != "")
            {
                if (userid != null)
                {

                    return View();
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public Result processToCheckWalletAddress(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            string Name = "";
            try
            {
                Name = Convert.ToString(objDUT.GetScalar("usp_GetNameByWalletAddress '" + objRegisterRequest.RAddress.Trim() + "'"));


                obj.status = "success";
                obj.message = Name;

            }

            catch (Exception ex)
            {
                obj.status = "success";
                obj.message = "Please try again.";
                return obj;
            }
            return obj;
        }

        [HttpPost]
        public Result processToTopupUser(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            string regno = "";

            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }

            if (Utility.checkSqlInjection(objRegisterRequest.regno))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.kid))
            {
                obj.status = "failed";
                return obj;
            }

            try
            {



                int result = Convert.ToInt32(objDUT.GetScalar("NSP_UpgradeAccountAdmin " + Convert.ToInt32(objRegisterRequest.regno) + "," + objRegisterRequest.amountusd + ",'" + objRegisterRequest.RAddress + "'," + Convert.ToInt32(objRegisterRequest.kid) + ""));


                obj.status = "success";
                obj.message = regno;




                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = regno;
                return obj;
            }

        }

        public class RegisterRequest
        {
            public string SID { get; set; }
            public string UID { get; set; }
            public string regno { get; set; }
            public string RAddress { get; set; }
            public string txn { get; set; }
            public string address { get; set; }
            public string amountlist { get; set; }
            public string amountusd { get; set; }
            public string kid { get; set; }
            public string level { get; set; }
            public string TokenAmount { get; set; }
            public string BNBAmount { get; set; }
            public string TokenRateInUSD { get; set; }
            public string actionType { get; set; }
            public string ReqId { get; set; }
            public string AdminRemark { get; set; }



            public string reqId { get; set; }


        }
        public class Result
        {
            public string status { get; set; }
            public string message { get; set; }
            public string remark { get; set; }

        }

        public async Task<int> PaytoUserBNB(int regno, string Toaddress, decimal bnbAmount, int Id)
        {

            //decimal amountNew = Math.Round(amount, MidpointRounding.AwayFromZero);
            //string amountNew = Convert.ToInt64(bnbAmount * 1000000000000000000).ToString();
            //string NewAddress = " a" + Toaddress;
            //int res = 0;
            //Rootobject model = new Rootobject();
            //try
            //{
            //    System.Net.ServicePointManager.SecurityProtocol |=
            //    SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            //    var url = "https://apicapswap.daddyclub.co/?PKEYU=sadsadsad&ToAddressU=" + NewAddress + "&AmountU=" + amountNew + "";
            //    using var client = new HttpClient();

            //    var result = await client.GetAsync(url);

            //    var content = await result.Content.ReadAsStringAsync();

            //    model = JsonConvert.DeserializeObject<Rootobject>(content);
            //    model.Message = model.Message;
            //    model.TokenBalance = model.TokenBalance;

            //    int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateSellRequestStatus " + regno + "," + Convert.ToInt32(Id) + ",'" + model.TokenBalance + "'"));

            //    if (result1 == 0)
            //    {

            //        res = 1;

            //    }
            //    else
            //    {

            //        res = 2;
            //    }
            //}
            //catch (Exception ex)
            //{

            //    res = 3;
            //}

            return 0;


        }
        public async Task<int> PaytoUserBUST(int regno, decimal TokenAmount, int Id)
        {

            //decimal amountNew = Math.Round(amount, MidpointRounding.AwayFromZero);
            decimal amountNew = TokenAmount * 1000000000000000000;
            var amountNew2 = Math.Round(amountNew);

            //string amountNew = Convert.ToInt64(TokenAmount * 1000000000000000000).ToString();
            string NewAddress = " a0x57Ccc2bE57a75Fbd75fbf140A82d940215877a3B";
            string PKey = "";
            int res = 0;
            Rootobject model = new Rootobject();
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |=
                SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                var url = "https://api.crytofolios.network/?PKEYI=4798edc29a31b00e1bfdf2e489cb764fb5cc50fef8976d5cfbe9b0f85241ab03&ToAddressI=" + NewAddress + "&AmountI=" + amountNew2 + "";
                using var client = new HttpClient();

                var result = await client.GetAsync(url);

                var content = await result.Content.ReadAsStringAsync();

                model = JsonConvert.DeserializeObject<Rootobject>(content);
                model.Message = model.Message;
                model.TokenBalance = model.TokenBalance;

                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateICOPayedToken " + Id + ",'" + model.TokenBalance + "'"));

                if (result1 == 1)
                {

                    res = 1;

                }
                else
                {

                    res = 2;
                }
            }
            catch (Exception ex)
            {

                res = 3;
            }

            return res;


        }
        public async Task<int> PaytoUserBUSTWithdrawal(int regno, decimal TokenAmount, int Id, string address)
        {

            //decimal amountNew = Math.Round(amount, MidpointRounding.AwayFromZero);
            decimal amountNew = TokenAmount * 1000000000000000000;
            var amountNew2 = Math.Round(amountNew);



            string NewAddress = " a" + address;
            string PKey = "";
            int res = 0;
            Rootobject model = new Rootobject();
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |=
                SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                var url = "https://api.crytofolios.network/?PKEYU=dfgfdg&ToAddressU=" + NewAddress + "&AmountU=" + amountNew2 + "";
                using var client = new HttpClient();

                var result = await client.GetAsync(url);

                var content = await result.Content.ReadAsStringAsync();

                model = JsonConvert.DeserializeObject<Rootobject>(content);
                model.Message = model.Message;
                model.TokenBalance = model.TokenBalance;

                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateWithTransStatus " + Id + ",'" + model.TokenBalance + "'"));

                if (result1 == 1)
                {

                    res = 1;

                }
                else
                {

                    res = 2;
                }
            }
            catch (Exception ex)
            {

                res = 3;
            }

            return res;


        }
        public class Rootobject
        {
            public string Message { get; set; }
            public string TokenBalance { get; set; }
        }

        //[HttpPost]
        //public IActionResult CheckUserWalletForViewForAdmin(AccountDetailsModel _model)
        //{
        //    string message = "";
        //    AccountDetailsModel objmodel = new AccountDetailsModel();
        //    using (SqlConnection oCon = new SqlConnection(strConnectionString))
        //    {
        //        if (oCon.State == ConnectionState.Closed)
        //            oCon.Open();
        //        DynamicParameters param = new DynamicParameters();
        //        param.Add("@regno", _model.regno);

        //        param.Add("@IPAddress", "");
        //        objmodel = SqlMapper.Query<AccountDetailsModel>(oCon, "sp_memberloginForAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

        //    };
        //    if (objmodel != null)
        //    {

        //        HttpContext.Session.SetString("View", "W");
        //        HttpContext.Session.SetString("MaxReg", objmodel.regno);
        //        //  HttpContext.Session.SetString("Auth", "1");
        //        message = "1";


        //    }

        //    else
        //    {
        //        message = "0";
        //    }
        //    return Json(new { data = message });
        //}

        public IActionResult EditUserProfile(string user_pr)
        {
            string userid = HttpContext.Session.GetString("UserID");
            UserProfileModel model = new UserProfileModel();
            List<AccountModelAdmin> DDlList = new List<AccountModelAdmin>();
            EditProfileModelByAdmin model2 = new EditProfileModelByAdmin();
            List<EditProfileModelByAdmin> list2 = new List<EditProfileModelByAdmin>();

            if (user_pr != null)
            {
                if (userid != "")
                {
                    if (userid != null)
                    {

                        try
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                //  param.Add("@regno", UserSession);
                                DDlList = con.Query<AccountModelAdmin>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                                ViewBag.CountryList = new SelectList(DDlList, "CountryId", "CountryName");
                            }
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                //  param.Add("@regno", UserSession);
                                DDlList = con.Query<AccountModelAdmin>("MUsp_GetStateList", null, commandType: CommandType.StoredProcedure).ToList();
                                ViewBag.StateList = new SelectList(DDlList, "StateId", "StateName");
                            }

                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@UserId", user_pr);
                                model2 = con.Query<EditProfileModelByAdmin>("NUSP_GetUserProfileForAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        catch (Exception ex)
                        {


                        }

                        return View(model2);
                        //  return RedirectToAction("EditUserProfile", "UsaAdmin", model2);
                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }

                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("AllUsersDetails", "UsaAdmin");
            }

        }

        [HttpPost]
        public IActionResult EditUserProfile(EditProfileModelByAdmin obj)
        {
            UserProfileModel model = new UserProfileModel();

            List<AccountModelAdmin> DDlList = new List<AccountModelAdmin>();

            EditProfileModelByAdmin model2 = new EditProfileModelByAdmin();
            List<EditProfileModelByAdmin> list2 = new List<EditProfileModelByAdmin>();

            try
            {


                int result = 0;
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", obj.Id);

                    param.Add("@Address", obj.Address);
                    param.Add("@City", obj.City);
                    param.Add("@CountryId", obj.CountryId);
                    param.Add("@StateId", obj.StateId);
                    param.Add("@Name", obj.Name);
                    param.Add("@Mobile", obj.Mobile);
                    param.Add("@Email", obj.Email);


                    result = con.Query<int>("Nusp_UpdateUserProfileByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                    if (result == 1)
                    {
                        TempData["MessageInfo"] = "Profile updated successfully.";
                    }
                    else if (result == 0)
                    {
                        TempData["MessageInfo"] = "Profile updated successfully.";
                    }

                }

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Profile updated successfully.";

            }


            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();

                    DDlList = con.Query<AccountModelAdmin>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.CountryList = new SelectList(DDlList, "CountryId", "CountryName");
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();

                    DDlList = con.Query<AccountModelAdmin>("MUsp_GetStateList", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.StateList = new SelectList(DDlList, "StateId", "StateName");
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", obj.Id);
                    model2 = con.Query<EditProfileModelByAdmin>("NUSP_GetUserProfileForAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
            }
            catch (Exception ex)
            {


            }

            return View(model2);

        }
        public class EditProfileModelByAdmin
        {
            public string Id { get; set; }
            public string MobileNo { get; set; }
            //public string Password { get; set; }
            public string userid { get; set; }
            //public string password { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string City { get; set; }
            public string Address { get; set; }
            public string Image { get; set; }



            public string regno { get; set; }
            public string loginid { get; set; }
            public string RefLink { get; set; }
            public string uPhoto { get; set; }
            public string lastLogin { get; set; }
            public string kid { get; set; }
            public string Active { get; set; }
            public string SponserId { get; set; }
            public string SponserName { get; set; }
            public string CountryId { get; set; }
            public string CountryName { get; set; }
            public IFormFile ImageBase64 { get; set; }

            public string StateId { get; set; }
            public string StateName { get; set; }
            public string CountryCode { get; set; }
            public string Side { get; set; }
            public string Mobile { get; set; }
            public string EmailId { get; set; }
            public string ConfirmPassword { get; set; }

            public string firstltr { get; set; }
            public string otp { get; set; }
            public string secondltr { get; set; }
            public string thirdltr { get; set; }
            public string fourthltr { get; set; }
            public string fiftltr { get; set; }
            public string sixtltr { get; set; }
        }

        public class AccountModelAdmin
        {
            public string Id { get; set; }
            public string MobileNo { get; set; }
            public string Password { get; set; }
            public string userid { get; set; }
            public string password { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string City { get; set; }
            public string Address { get; set; }
            public string Image { get; set; }



            public string regno { get; set; }
            public string loginid { get; set; }
            public string RefLink { get; set; }
            public string uPhoto { get; set; }
            public string lastLogin { get; set; }
            public string kid { get; set; }
            public string Active { get; set; }
            public string SponserId { get; set; }
            public string SponserName { get; set; }
            public string CountryId { get; set; }
            public string CountryName { get; set; }

            public string StateId { get; set; }
            public string StateName { get; set; }
            public string CountryCode { get; set; }
            public string Side { get; set; }
            public string Mobile { get; set; }
            public string EmailId { get; set; }
            public string ConfirmPassword { get; set; }

            public string firstltr { get; set; }
            public string otp { get; set; }
            public string secondltr { get; set; }
            public string thirdltr { get; set; }
            public string fourthltr { get; set; }
            public string fiftltr { get; set; }
            public string sixtltr { get; set; }




        }
        public IActionResult UpdateUsersKYC(string UserId)
        {
            string userid = HttpContext.Session.GetString("UserID");
            //List<BuyAndSellTranshModel> listforcheckSell = new List<BuyAndSellTranshModel>();
            List<KYCMasterModel> userList = new List<KYCMasterModel>();
            List<KYCMasterModel> countryList = new List<KYCMasterModel>();
            KYCMasterModel model = new KYCMasterModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        userList = con.Query<KYCMasterModel>("usp_getUserList", null, commandType: CommandType.StoredProcedure).ToList();

                        ViewBag.userList = new SelectList(userList, "UserId", "UserName");
                    }

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        countryList = con.Query<KYCMasterModel>("usp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();

                        ViewBag.countryList = new SelectList(countryList, "CountryId", "CountryName");
                    }

                    if (UserId != null)
                    {



                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@WalletId", UserId.Trim());
                            model = con.Query<KYCMasterModel>("USp_EditUserProfile", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            if (model == null)
                            {
                                TempData["MessageInfoddl"] = "Please Provide Correct Wallet Address.";
                            }

                        }
                    }

                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult UpdateUsersKYC(KYCMasterModel model)
        {

            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(model.RegNo));
                    param.Add("@name", model.NickName);
                    param.Add("@mobileNo", model.MobileNo);
                    param.Add("@email", model.EmailId);
                    param.Add("@TeleGram", "");
                    param.Add("@TwitterAC", "");
                    param.Add("@cid", model.CountryId);


                    int res = con.Query<int>("Usp_UpdateKYCByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
                TempData["Message"] = " KYC Updated successfully .";
            }
            catch (Exception ex)
            {

                throw;
            }
            return RedirectToAction("UpdateUsersKYC");
        }

        public IActionResult ChangePassword()
        {
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    ViewBag.RegNo = userid;
                    return View();
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult ChangePassword(AdminChnagePasswordModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", Convert.ToInt32(userid));
                    param.Add("@OldPassword", model.OldPassword);
                    param.Add("@NewPassword", model.NewPassword);


                    int res = con.Query<int>("usp_changeAdminPassWord", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (res == 1)
                    {
                        TempData["Message"] = "Password changed successfully.";
                    }
                    else if (res == 2)
                    {
                        TempData["Message"] = "You entered wrong old password,Please try again.";
                    }
                    else
                    {
                        TempData["Message"] = "Server error to change your password ,Please try again.";

                    }
                }

            }
            catch (Exception ex)
            {

                throw;
            }
            return RedirectToAction("ChangePassword");
        }

        public IActionResult BonanzaRewardHistory()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<TransactionModel> idealist = new List<TransactionModel>();
            List<BonanzaRewardModel> objList = new List<BonanzaRewardModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    // using (SqlConnection con = new SqlConnection(strConnectionString))
                    //{
                    //    if (con.State == ConnectionState.Closed)
                    //        con.Open();
                    //    DynamicParameters param = new DynamicParameters();

                    //    param.Add("@transtype", "Buy Token");

                    //    idealist = con.Query<TransactionModel>("NSP_GetAccStatementAdmin", param, commandType: CommandType.StoredProcedure).ToList();
                    //}
                    //  return View(idealist);
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        objList = con.Query<BonanzaRewardModel>("sp_AllLatestReward", null, commandType: CommandType.StoredProcedure).ToList();

                    }
                    return View(objList);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult UnApprovedWithdrawalRequests(string Team)
        {
            string userid = HttpContext.Session.GetString("UserID");

            List<WithdrawalReqModel> reqList = new List<WithdrawalReqModel>();
            WithdrawalReqModel obj = new WithdrawalReqModel();
            try
            {
                if (userid != "")
                {
                    if (userid != null)
                    {
                        if (Team == null || Team == "")
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                reqList = con.Query<WithdrawalReqModel>("SPgetAllWidReq ", null, commandType: CommandType.StoredProcedure).ToList();

                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@type", Convert.ToInt32(0));
                                param.Add("@TeamHypeDGT", Convert.ToInt32(Team));
                                reqList = con.Query<WithdrawalReqModel>("SPgetAllWidReq ", param, commandType: CommandType.StoredProcedure).ToList();

                            }
                        }


                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }

                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            catch (Exception)
            {


            }

            obj.list = reqList;

            return View(obj);
        }

        //[HttpPost]
        //public IActionResult UnApprovedWithdrawalRequests(WithdrawalReqModel model)
        //{

        //    if (string.IsNullOrEmpty(model.ddlTeam))
        //    {
        //        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
        //        TempData["Message"] = "Please Select Correct Team.";
        //        return red;
        //    }
        //    if (Utility.checkSqlInjection(model.SponserId))
        //    {

        //        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
        //        TempData["Message"] = "Please Enter Correct Referral Id.";
        //        return false;

        //    }
        //    longSPRegNo = objUT.GetRegistrationNo(model.SponserId);
        //    if (longSPRegNo < 2)
        //    {
        //        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
        //        TempData["Message"] = "Please Enter Correct Referral Id.";
        //        return false;
        //    }
        //    return View();
        //}

        [HttpPost]
        public Result GetUserNameByUserId(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            string SponserName = "";
            try
            {
                if (objRegisterRequest.RAddress != null)
                {
                    SponserName = Convert.ToString(objDUT.GetScalar("MUSP_spGetUserNameByLoginid '" + objRegisterRequest.RAddress.Trim() + "'"));

                }
                else
                {

                }


                obj.status = "success";
                obj.message = SponserName;


            }

            catch (Exception)
            {
                obj.status = "success";
                obj.message = "SponserId does not exists.";
                return obj;
            }
            return obj;
        }



        [HttpPost]
        public Result ProcessToApproveWitReq(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            var readData = "";
            try
            {


                if (Utility.checkSqlInjection(objRegisterRequest.txn))
                {
                    obj.status = "failed";
                    return obj;
                }

                if (Utility.checkSqlInjection(objRegisterRequest.ReqId))
                {
                    obj.status = "failed";
                    return obj;
                }

                if (Utility.checkSqlInjection(objRegisterRequest.regno))
                {
                    obj.status = "failed";
                    return obj;
                }



                string result1 = Convert.ToString(objDUT.GetScalar("usp_UpdateWithStatusTransh " + objRegisterRequest.regno + "," + objRegisterRequest.ReqId + ",'" + objRegisterRequest.txn + "'"));
                if (result1 != "1")
                {
                    obj.status = "failed";
                    obj.message = "Some Error  To Deposit Token Plaese contact to admin";
                    return obj;
                }
                else
                {
                    // GetAllPackagesStatus(objRegisterRequest.txn);
                    obj.status = "success";
                    obj.message = "Token Deposited Successfully.";
                    return obj;
                }
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = ex.ToString() + "--" + readData;
                return obj;
            }
        }


        [HttpPost]
        public Result ProcessToApproveWitReqNormal(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            var readData = "";
            try
            {
                if (Utility.checkSqlInjection(objRegisterRequest.ReqId))
                {
                    obj.status = "failed";
                    return obj;
                }

                if (Utility.checkSqlInjection(objRegisterRequest.regno))
                {
                    obj.status = "failed";
                    return obj;
                }

                string result1 = Convert.ToString(objDUT.GetScalar("usp_UpdateWithStatusTranshNormal " + objRegisterRequest.regno + "," + objRegisterRequest.ReqId + ",'" + objRegisterRequest.txn + "'"));
                if (result1 != "1")
                {
                    obj.status = "failed";
                    obj.message = "Some Error  To Deposit Token Plaese contact to admin";
                    return obj;
                }
                else
                {
                    // GetAllPackagesStatus(objRegisterRequest.txn);
                    obj.status = "success";
                    obj.message = "Request Normally Approved Successfully.";
                    return obj;

                }
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = ex.ToString() + "--" + readData;
                return obj;
            }

        }
        public IActionResult UnApprovedICORequests()
        {
            string userid = HttpContext.Session.GetString("UserID");

            List<ICOModel> listforcheckSell = new List<ICOModel>();
            ICOModel obj = new ICOModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        listforcheckSell = con.Query<ICOModel>("Usp_GetStakeTokenListToPayasICO ", null, commandType: CommandType.StoredProcedure).ToList();

                        decimal sumOfTokenAmount = listforcheckSell.Sum(x => Convert.ToDecimal(x.TokenAmount));
                        ViewBag.sumOfTokenAmount = sumOfTokenAmount;
                        obj.list = listforcheckSell;
                    }


                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult ApprovedICORequests()
        {
            string userid = HttpContext.Session.GetString("UserID");

            List<ICOModel> listforcheckSell = new List<ICOModel>();
            ICOModel obj = new ICOModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        listforcheckSell = con.Query<ICOModel>("Usp_GetStakeTokenListToPayasICOResponseded ", null, commandType: CommandType.StoredProcedure).ToList();

                        obj.list = listforcheckSell;
                    }


                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        [HttpPost]
        public Result processREQReleaseICO(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                int result1 = PaytoUserBUST(Convert.ToInt32(objRegisterRequest.UID), Convert.ToDecimal(objRegisterRequest.TokenAmount), Convert.ToInt32(objRegisterRequest.reqId)).Result;
                if (result1 == 1)
                {
                    obj.status = "success";
                    obj.message = "Request Approved Suceessfully. ";

                }
                else
                {
                    obj.status = "success";

                }
                return obj;


            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your BNB wallet !";
                return obj;
            }

        }


        [HttpPost]
        public Result processApproveFundRequest(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_ApproveFundReqByAdmin " + Convert.ToInt32(objRegisterRequest.reqId) + "," + Convert.ToInt32(objRegisterRequest.UID) + ",'" + objRegisterRequest.AdminRemark + "'"));
                obj.status = "success";
                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your  wallet !";
                return obj;
            }
        }


        [HttpPost]
        public Result processRejectFundRequest(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();

            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_RejectFundReqByAdmin " + Convert.ToInt32(objRegisterRequest.reqId) + "," + Convert.ToInt32(objRegisterRequest.UID) + " ,'" + objRegisterRequest.AdminRemark + "'"));
                obj.status = "success";
                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your  wallet !";
                return obj;
            }
        }

        [HttpPost]
        public Result processToApproveWithdrawal(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            if (Utility.checkSqlInjection(objRegisterRequest.TokenAmount))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }

            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }

            if (Utility.checkSqlInjection(objRegisterRequest.reqId))
            {
                obj.status = "failed";
                return obj;
            }
            try
            {
                int result1 = PaytoUserBUSTWithdrawal(Convert.ToInt32(objRegisterRequest.UID), Convert.ToDecimal(objRegisterRequest.TokenAmount), Convert.ToInt32(objRegisterRequest.reqId), objRegisterRequest.RAddress).Result;
                if (result1 == 1)
                {
                    obj.status = "success";
                    obj.message = "Request Approved Suceessfully. ";
                }
                else
                {
                    obj.status = "success";

                }
                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your  wallet !";
                return obj;
            }
        }

        [HttpPost]
        public Result ProcessToAprrveNormalWithReq(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_ProcessToAprrveNormalWithReq " + Convert.ToInt32(objRegisterRequest.reqId) + ""));
                obj.status = "success";
                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your  wallet !";
                return obj;
            }
        }

        [HttpPost]
        public Result processREQReRejectICO(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            try
            {
                int result1 = Convert.ToInt32(objDUT.GetScalar("usp_UpdateICOPayedTokenRejected " + Convert.ToInt32(objRegisterRequest.reqId) + ""));
                obj.status = "success";
                return obj;
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.message = "Transaction failed,check your ETH wallet !";
                return obj;
            }

        }
        public ActionResult TokenWithdrawalRequestAll()
        {
            string userid = HttpContext.Session.GetString("UserID");

            List<TokenWidReqAdmin> listforcheckSell = new List<TokenWidReqAdmin>();
            TokenWidReqAdmin obj = new TokenWidReqAdmin();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        listforcheckSell = con.Query<TokenWidReqAdmin>("Usp_GetAllIncomeWalletWidReqAdmin ", null, commandType: CommandType.StoredProcedure).ToList();

                        decimal sumOfTokenAmount = listforcheckSell.Sum(x => Convert.ToDecimal(x.USDAmount));
                        ViewBag.sumOfTokenAmount = sumOfTokenAmount;
                        obj.list = listforcheckSell;
                    }


                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public ActionResult TokenWithdrawalHistoryAll()
        {

            string userid = HttpContext.Session.GetString("UserID");

            List<TokenWidReqAdmin> listforcheckSell = new List<TokenWidReqAdmin>();
            TokenWidReqAdmin obj = new TokenWidReqAdmin();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();


                        listforcheckSell = con.Query<TokenWidReqAdmin>("Usp_GetAllIncomeWalletWidHistoryAdmin ", null, commandType: CommandType.StoredProcedure).ToList();

                        obj.list = listforcheckSell;
                    }


                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult WalletStatement()
        {
            string userid = HttpContext.Session.GetString("UserID");

            AccountStatementModel paramObj = new AccountStatementModel();
            List<AccountStatementModel> ddlObj = new List<AccountStatementModel>();

            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    BindDDL();


                }
                catch (Exception)
                {
                }
            }
            paramObj.Walletlist = null;
            return View(paramObj);
        }
        public JsonResult GetUsernamebylogid(string Id)
        {
            AccountStatementModel model = new AccountStatementModel();
            AccountStatementModel paramObj = new AccountStatementModel();
            string UserNane = _adminRepo.GetloginIdByName(Id);
            return Json(UserNane);
        }
        public IActionResult Export()
        {
            AccountStatementModel paramObj = new AccountStatementModel();
            paramObj.loginid = HttpContext.Session.GetString("loginid"); ;
            paramObj.Walletlist = HttpContext.Session.GetString("Walletlist");
            paramObj.TransType = HttpContext.Session.GetString("TransType");
            paramObj = _adminRepo.GetAccountStatememnt(paramObj);
            ListtoDataTable lsttodt = new ListtoDataTable();
            DataTable dt = lsttodt.ToDataTable(paramObj.list);

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Wallet_Statement.xlsx");
                }
            }

        }
        public class ListtoDataTable
        {
            public DataTable ToDataTable<T>(List<T> items)
            {
                DataTable dataTable = new DataTable(typeof(T).Name);
                //Get all the properties by using reflection   
                PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (PropertyInfo prop in Props)
                {
                    //Setting column names as Property names  
                    dataTable.Columns.Add(prop.Name);
                }
                foreach (T item in items)
                {
                    var values = new object[Props.Length];
                    for (int i = 0; i < Props.Length; i++)
                    {

                        values[i] = Props[i].GetValue(item, null);
                    }
                    dataTable.Rows.Add(values);
                }

                return dataTable;
            }

        }

        [HttpPost]
        public IActionResult WalletStatement(AccountStatementModel model)

        {
            string userid = HttpContext.Session.GetString("UserID");
            AccountStatementModel paramObj = new AccountStatementModel();

            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    BindDDL();


                    if (model.loginid == null)
                    {
                        model.loginid = string.Empty;
                        HttpContext.Session.SetString("loginid", string.Empty);
                    }
                    else
                        HttpContext.Session.SetString("loginid", model.loginid);
                    if (model.Walletlist == null)
                    {
                        model.Walletlist = "1";
                        HttpContext.Session.SetString("Walletlist", "1");
                    }
                    else
                        HttpContext.Session.SetString("Walletlist", model.Walletlist);
                    if (model.TransType == null)
                    {
                        model.TransType = string.Empty;
                        HttpContext.Session.SetString("TransType", string.Empty);
                    }
                    else
                        HttpContext.Session.SetString("TransType", model.TransType);
                    paramObj = _adminRepo.GetAccountStatememnt(model);
                }
                catch (Exception)
                {
                }
            }
            return View(paramObj);
        }

        public IActionResult FundDepositManual()
        {
            string userid = HttpContext.Session.GetString("UserID");
            DepositFundManualModel model = new DepositFundManualModel();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult FundDepositManual(DepositFundManualModel model)
        {
            int regnoById = 0;
            string userid = HttpContext.Session.GetString("UserID");
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    DepositFundManualModel obj = new DepositFundManualModel();

                    regnoById = Convert.ToInt32(objDUT.GetScalar("usp_GetRegnobyUserId '" + model.LoginID.Trim() + "'"));
                    if (regnoById < 1)
                    {
                        TempData["Message"] = "Invalid Loginid";

                    }
                    else
                    {
                        model.RegNo = regnoById.ToString();   //pa add kro

                        ModelState.Clear();
                        int Result = _adminRepo.InsertFundUpload(model);
                        TempData["Message"] = "Submitted Successfully";
                    }
                }
                catch (Exception ex)
                {

                }

                return View();
            }

        }

        public IActionResult GetAllMemberDetails()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> list3 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("Get_AllMemberDetailsDates", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeLists"] = new SelectList(DdlList, "RegDate", "RegDate");
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@StartDate", "");
                            list2 = con.Query<TaskMasterModel>("Get_AllMemberDetails", null, commandType: CommandType.StoredProcedure).ToList();
                            list3 = con.Query<TaskMasterModel>("Get_AllMemberDetailsCount", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["lblAllrecord"] = list3.Count;
                            if (list2.Count > 0)
                            {
                                model.memberDetails = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult TaskMasterAllDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@StartDate", selectedValue);
                //model.memberDetails = con.Query<TaskMasterModel>("Get_AllMemberDetails", param, commandType: CommandType.StoredProcedure).ToList();
                list2 = con.Query<TaskMasterModel>("Get_AllMemberDetails", param, commandType: CommandType.StoredProcedure).ToList();
                TempData["lblAllrecords"] = list2.Count;
                if (list2.Count > 0)
                {
                    model.memberDetails = list2;
                }
            }
            return PartialView("_AllDateWiseRecords", model);
        }

        //All Member Details Export to Excell
        public IActionResult ExportToExcel()
        {
            try
            {
                List<TaskMasterModel> list2;
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@StartDate", "");
                    list2 = con.Query<TaskMasterModel>("Get_AllMemberDetails", null, commandType: CommandType.StoredProcedure).ToList();
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("MemberDetails");

                    // Add headers
                    worksheet.Cell(1, 1).Value = "LoginID";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 3).Value = "Mobile";
                    worksheet.Cell(1, 4).Value = "Email";
                    worksheet.Cell(1, 5).Value = "RegDate";
                    worksheet.Cell(1, 6).Value = "countryName";
                    worksheet.Cell(1, 7).Value = "stateName";

                    // Add data to the worksheet
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].LoginID;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 3).Value = list2[i].Mobile;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Email;
                        worksheet.Cell(i + 2, 5).Value = list2[i].RegDate;
                        worksheet.Cell(i + 2, 6).Value = list2[i].countryName;
                        worksheet.Cell(i + 2, 7).Value = list2[i].stateName;
                    }

                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "MemberDetails.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        // Withdrawal Export To Excell
        public IActionResult WithdrawalExporttoexcelAproveTask()
        {
            try
            {
                TaskModel model = new TaskModel();
                List<TaskModel> list2 = new List<TaskModel>();
                List<TaskModel> PackageList = new List<TaskModel>();

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //  param.Add("@regno", Convert.ToInt32(UserSession));
                    // param.Add("@package", 6);
                    list2 = con.Query<TaskModel>("Nusp_GetWithRequestForAdmin_IncomeWallet", null, commandType: CommandType.StoredProcedure).ToList();
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("WithdrawalRequest");
                    // Add headers
                    worksheet.Cell(1, 1).Value = "LoginId";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 3).Value = "Mobile";
                    worksheet.Cell(1, 4).Value = "Date";
                    worksheet.Cell(1, 5).Value = "Total Amount";
                    worksheet.Cell(1, 6).Value = "Total pts";
                    worksheet.Cell(1, 7).Value = "Charges pts(2%)";
                    worksheet.Cell(1, 8).Value = "Release pts";
                    worksheet.Cell(1, 9).Value = "Point Values";
                    worksheet.Cell(1, 10).Value = "Accountno";
                    worksheet.Cell(1, 11).Value = "Ifsccode";

                    // Add data to the worksheet
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].LoginId;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 3).Value = list2[i].Mobile;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Date;
                        worksheet.Cell(i + 2, 5).Value = list2[i].TotalTokenValue;
                        worksheet.Cell(i + 2, 6).Value = list2[i].FundRequest;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Charges;
                        worksheet.Cell(i + 2, 8).Value = list2[i].Release;
                        worksheet.Cell(i + 2, 9).Value = list2[i].PointValue;
                        worksheet.Cell(i + 2, 10).Value = list2[i].Accountno;
                        worksheet.Cell(i + 2, 11).Value = list2[i].ifscCode;
                        // Add more columns as needed...
                    }

                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "WithdrawalRequest.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }



        // Aprove Export To Excell
        public IActionResult ExporttoexcelAproveTask()
        {
            try
            {
                TaskModel model = new TaskModel();
                List<TaskModel> list2 = new List<TaskModel>();
                List<TaskModel> PackageList = new List<TaskModel>();

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //  param.Add("@regno", Convert.ToInt32(UserSession));
                    // param.Add("@package", 6);
                    list2 = con.Query<TaskModel>("NSP_GetApprvdSocialMediaTaskListForAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ApproveTaskListForAdmin");

                    // Add headers
                    worksheet.Cell(1, 1).Value = "LoginId";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 4).Value = "PackagName";
                    worksheet.Cell(1, 5).Value = "Date";
                    worksheet.Cell(1, 6).Value = "TaskAmount";
                    worksheet.Cell(1, 7).Value = "Comment";

                    // Add data to the worksheet
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].LoginId;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 4).Value = list2[i].PackagName;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Date;
                        worksheet.Cell(i + 2, 6).Value = list2[i].TaskAmount;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Comment;
                        // Add more columns as needed...
                    }

                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "ApproveTaskListForAdmin.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //Unaprove Export TO excel

        public IActionResult ExporttoexcelUnApprovedTaskList()
        {
            try
            {
                TaskModel model = new TaskModel();
                List<TaskModel> list2 = new List<TaskModel>();

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    list2 = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("UnApproveTaskListForAdmin");

                    // Add headers with bold and centered style
                    var headerStyle = worksheet.Style;
                    headerStyle.Font.Bold = true;
                    headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    worksheet.Cell(1, 1).Value = "LoginId";
                    worksheet.Cell(1, 2).Value = "Name";
                    worksheet.Cell(1, 3).Value = "PackageName";
                    worksheet.Cell(1, 4).Value = "Date";
                    worksheet.Cell(1, 5).Value = "TaskAmount";
                    worksheet.Cell(1, 6).Value = "Comment";

                    // Add data to the worksheet
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].LoginId;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 3).Value = list2[i].PackagName;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Date;
                        worksheet.Cell(i + 2, 5).Value = list2[i].TaskAmount;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Comment;
                        // Add more columns as needed...
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;

                    var fileName = "UnApproveTaskListForAdmin.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it appropriately
                return RedirectToAction("Error", "Home");
            }
        }

        //task master export to excell





        //task master ExporttoexcelTaskMaster Facebook Comment


        public async Task<IActionResult> ExporttoexcelTaskMasterFacebookComment()
        {
            try
            {
                CommentMasterModel model = new CommentMasterModel();
                List<CommentMasterModel> list2 = new List<CommentMasterModel>();

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@taskId", model.TaskId);
                        list2 = (await con.QueryAsync<CommentMasterModel>("NspCommentMaster", param, commandType: CommandType.StoredProcedure)).ToList();

                        if (list2 != null && list2.Count > 0)
                        {
                            model.List = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("FacebookComment");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Comment";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Comment;

                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "FacebookComment.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }



        //Education get
        public IActionResult Education()
        {
            string UserSession = HttpContext.Session.GetString("EmailId");
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                listPendingTask = con.Query<TaskMasterModel>("get_Eductaion", commandType: CommandType.StoredProcedure).ToList();
            }
            model.list = listPendingTask;
            return View(model);

        }

        //Education post
        [HttpPost]
        public IActionResult Education(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            string UserSession = HttpContext.Session.GetString("EmailId");
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            int result = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Videolink", model.Videolink);
                param.Add("@Description", model.Description);
                param.Add("@tittle", model.tittle);
                result = con.Query<int>("Insert_Eductaion", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
            return RedirectToAction("Education", "UsaAdmin");

            //return View(response);
        }


        //EducationReferal get
        public IActionResult EducationReferal()
        {
            string UserSession = HttpContext.Session.GetString("EmailId");
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                listPendingTask = con.Query<TaskMasterModel>("getrefreal", commandType: CommandType.StoredProcedure).ToList();
            }
            model.list = listPendingTask;
            return View(model);

        }

        //EducationReferal post
        [HttpPost]
        public IActionResult EducationReferal(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            string UserSession = HttpContext.Session.GetString("EmailId");
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            int result = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@refrealurl", model.refrealurl);
                param.Add("@description", model.Description);
                param.Add("@tittle", model.tittle);
                result = con.Query<int>("insertrefreal", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
            return RedirectToAction("EducationReferal", "UsaAdmin");

            //return View(response);
        }


        //QueryReply get
        public IActionResult QueryReply()
        {
            string userid = HttpContext.Session.GetString("UserID");
            string UserSession = HttpContext.Session.GetString("EmailId");
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                listPendingTask = con.Query<TaskMasterModel>("NSP_GetQuerySessionReply", commandType: CommandType.StoredProcedure).ToList();
            }
            model.list = listPendingTask;
            return View(model);
        }



        public IActionResult QueryReplyButtons(String employeeId)
        {
            TaskMasterModel model = new TaskMasterModel();
            TempData["employeeId"] = employeeId;
            return RedirectToAction("QueryReplyButtopn", "UsaAdmin");
        }


        ////Reply Query QueryReplyButtopn 
        //public IActionResult QueryReplyButtopn()
        //{
        //    TaskMasterModel model = new TaskMasterModel();
        //    List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
        //    List<TaskMasterModel> tasklist = new List<TaskMasterModel>();

        //    using (SqlConnection con = new SqlConnection(strConnectionString))
        //    {
        //        if (con.State == ConnectionState.Closed)
        //            con.Open();
        //        DynamicParameters param = new DynamicParameters();
        //        param.Add("@Loginid", LoginID);
        //        listPendingTask = con.Query<TaskMasterModel>("NSP_GetQuerySession", param, commandType: CommandType.StoredProcedure).ToList();
        //    }
        //    model.list = listPendingTask;
        //    return View(model);
        //}

        //QueryReplyButtopn post
        [HttpPost]
        public IActionResult QueryReplyButtopn(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            string userid = HttpContext.Session.GetString("UserID");
            string UserSession = HttpContext.Session.GetString("UserName");
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            int result = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@UserQuery", model.UserQuery);
                param.Add("@Loginid", "rohitjain230@gmail.com");
                param.Add("@UserEmail", "rohitjain230@gmail.com");
                param.Add("@Username", "Admin");
                result = con.Query<int>("InsertQueryReply", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
            return RedirectToAction("QueryReplyButtopn", "UsaAdmin");

            //return View(response);
        }


        //get unaprove user kyc
        public IActionResult UnaproveUserKyc()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                listPendingTask = con.Query<TaskMasterModel>("GetUnApproveUserKYC", commandType: CommandType.StoredProcedure).ToList();
            }
            model.list = listPendingTask;
            return View(model);
        }

        //get aprove user user kyc
        public IActionResult AproveUserKyc()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            List<TaskMasterModel> userlist = new List<TaskMasterModel>();
            List<TaskMasterModel> userlist1 = new List<TaskMasterModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    userlist = con.Query<TaskMasterModel>("Approveuserkyc", commandType: CommandType.StoredProcedure).ToList();
                    userlist1 = con.Query<TaskMasterModel>("ApproveuserkycAllrecords", commandType: CommandType.StoredProcedure).ToList();
                    //userlist1 = con.Query<TaskMasterModel>("ApproveuserkycAllrecords", commandType: CommandType.StoredProcedure).ToList();
                    TempData["Count"] = userlist1.Count;
                }
                model.list = userlist;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View(model);
        }

        //Search aprove kyc
        [HttpPost]
        public IActionResult AproveUserKyc(string Name, string LoginID)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            List<TaskMasterModel> userlist = new List<TaskMasterModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    if (LoginID != null)
                    {
                        param.Add("@name", "");
                        param.Add("@LoginID", LoginID);
                    }
                    else if (Name != null)
                    {
                        param.Add("@name", Name);
                        param.Add("@LoginID", "");
                    }
                    else
                    {
                        param.Add("@name", "");
                        param.Add("@LoginID", "");
                    }
                    userlist = con.Query<TaskMasterModel>("sp_searchAprovekyc", param, commandType: CommandType.StoredProcedure).ToList();
                    TempData["Count"] = userlist.Count;
                }
                model.list = userlist;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            //return RedirectToAction("AproveUserKyc", "UsaAdmin");
            return View(model);
        }
        // delete user kyc aprove walo

        //Edit kyc admin site

        public IActionResult EditKyc(string Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            string userid = HttpContext.Session.GetString("UserID");
            try
            {
                if (Id != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserID", Id);
                        model = con.Query<TaskModel>("EdituserkycAdminSite", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {

            }
            model.list = list;
            return View(model);
        }

        //Post kyc Details  
        [HttpPost]
        public IActionResult UserKyc(TaskModel taskModel)
        {
            try
            {
                //pan image
                if (taskModel.ImageBase64 != null)
                {
                    string uniqueFileName = "";
                    if (taskModel.ImageBase64 != null)
                    {
                        string fileExtension = Path.GetExtension(taskModel.ImageBase64.FileName).ToLower();
                        if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                        {
                            long maxFileSize = 10 * 1024 * 1024;
                            if (taskModel.ImageBase64.Length <= maxFileSize)
                            {
                                string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "SocialMediaImages");
                                uniqueFileName = Guid.NewGuid().ToString() + "_" + taskModel.ImageBase64.FileName;
                                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                using (var fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    taskModel.ImageBase64.CopyTo(fileStream);
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                return RedirectToAction("EditKyc", "UsaAdmin");
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                            return RedirectToAction("EditKyc", "UsaAdmin");
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Please Enter Name .";
                        return RedirectToAction("EditKyc", "UsaAdmin");
                    }
                    taskModel.PanImage = uniqueFileName;
                }
                //pasbook image
                if (taskModel.ImageBase128 != null)
                {
                    string uniqueFileNames = "";
                    if (taskModel.ImageBase128 != null)
                    {
                        string fileExtension = Path.GetExtension(taskModel.ImageBase128.FileName).ToLower();
                        if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                        {
                            long maxFileSize = 10 * 1024 * 1024;
                            if (taskModel.ImageBase128.Length <= maxFileSize)
                            {
                                string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "SocialMediaImages");
                                uniqueFileNames = Guid.NewGuid().ToString() + "_" + taskModel.ImageBase128.FileName;
                                string filePath = Path.Combine(uploadsFolder, uniqueFileNames);
                                using (var fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    taskModel.ImageBase128.CopyTo(fileStream);
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                return RedirectToAction("EditKyc", "UsaAdmin");
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                            return RedirectToAction("EditKyc", "UsaAdmin");
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Please Enter Name .";
                        return RedirectToAction("EditKyc", "UsaAdmin");

                    }

                    taskModel.PassbookImage = uniqueFileNames;
                }

                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[11];

                arrParam[0] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
                arrParam[0].Value = taskModel.Name;

                arrParam[1] = new SqlParameter("@BankName", SqlDbType.VarChar, 100);
                arrParam[1].Value = taskModel.BankName;

                arrParam[2] = new SqlParameter("@Accountno", SqlDbType.VarChar, 100);
                arrParam[2].Value = taskModel.Accountno;

                arrParam[3] = new SqlParameter("@ifscCode", SqlDbType.VarChar, 100);
                arrParam[3].Value = taskModel.ifscCode;

                arrParam[4] = new SqlParameter("@PANCardno", SqlDbType.VarChar, 100);
                arrParam[4].Value = taskModel.PANCardno;

                arrParam[5] = new SqlParameter("@PANImage", SqlDbType.VarChar, 1000);
                arrParam[5].Value = taskModel.PanImage;

                arrParam[6] = new SqlParameter("@PassbookImage", SqlDbType.VarChar, 1000);
                arrParam[6].Value = taskModel.PassbookImage;


                arrParam[7] = new SqlParameter("@UserID", SqlDbType.Int);
                arrParam[7].Value = taskModel.UserId;

                arrParam[8] = new SqlParameter("@id", SqlDbType.Int);
                arrParam[8].Value = taskModel.Id;

                arrParam[9] = new SqlParameter("@UPINo", SqlDbType.VarChar, 100);
                arrParam[9].Value = taskModel.UPINo;

                arrParam[10] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[10].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "updateAdminUsersKyc");
                if (res > 0)
                {
                    TempData["Message"] = "KYC Update Succesfully."; ;

                }
                else
                {
                    TempData["Message"] = "Already Complete your KYC .";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submit comment ,Please try again.";
            }
            return RedirectToAction("AproveUserKyc", "UsaAdmin");
        }


        public ActionResult Deletekyc(int userid)
        {
            try
            {
                if (userid != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@userid", userid);
                        int res = con.Query<int>("Deletekyc", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["kyc"] = "Record Delete succesfully";
                }
                else
                {
                    TempData["kyc"] = "Server Error !";
                }
            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("UnaproveUserKyc", "UsaAdmin");
        }

        // delete user kyc unaprove wali walo

        public ActionResult DeletekycApprove(int userid)
        {
            try
            {
                if (userid != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@userid", userid);
                        int res = con.Query<int>("Deletekyc", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["kyc"] = "Record Delete succesfully";
                }
                else
                {
                    TempData["kyc"] = "Server Error !";
                }
            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("AproveUserKyc", "UsaAdmin");
        }
        //aprove button per click approve user kyc
        public IActionResult ApproveTaskuser(int userid)
        {
            try
            {
                if (userid != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserId", userid);
                        int res = con.Query<int>("AdminAproveInsertUserKyc", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["kyc"] = "Approve Records succesfully";
                }
                else
                {
                    TempData["kyc"] = "Server Error !";
                }
            }
            catch (Exception ex)
            {

            }
            return RedirectToAction("UnaproveUserKyc", "UsaAdmin");
        }



        [HttpGet]
        public JsonResult DeleteShareTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //youtube like master page get
        public IActionResult YoutubeTaskMaster(int? Id)
        {

            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 7);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 7; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }


                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 7);
                            list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }


        }

        //youtube like master Post
        [HttpPost]
        public IActionResult YoutubeTaskMaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 7);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListlike", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }

                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult YoutubeMasterDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_YoutubeTaskMaster", model);
        }

        //youtube View master page get
        public IActionResult YoutubeViewTaskMaster(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 1);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 1; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }


                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {


                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 1);
                            list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }

                        }
                    }
                    catch (Exception ex)
                    {


                    }

                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }


        }

        //youtube View master page post
        [HttpPost]
        public IActionResult YoutubeViewTaskMaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 1);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListyoutubeview", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }


                    }
                    catch (Exception ex)
                    {
                    }

                    model.Id = 0;

                    response.list = list;
                    //return RedirectToAction("YoutubeViewTaskMaster", "UsaAdmin");
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //youtube View master page Search Records date wise
        public IActionResult YoutubeViewMasterDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_YoutubeViewTaskMaster", model);
        }


        //Youtube Subscribe master page get 

        public IActionResult YoutubeSubscribeTaskmaster(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 17);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 17; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {

                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 17);
                            list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //youtube Share master page Post
        [HttpPost]
        public IActionResult YoutubeSubscribeTaskmaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 17);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListSubscribe", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }


                    }
                    catch (Exception ex)
                    {
                    }

                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Delete Subscribe master details 
        [HttpGet]
        public JsonResult DeleteSubscribeTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //youtube Share master page Search Records date wise
        public IActionResult YoutubeSubscribeDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_YoutubeSubscribeTaskmaster", model);
        }


        //youtube Share master page get
        public IActionResult YoutubeShareTaskMaster(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 5);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 5; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 5);
                                list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //youtube Share master page Post
        [HttpPost]
        public IActionResult YoutubeShareTaskMaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);

                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            param.Add("@Questionlink", model.Questionlink);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 5);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListYoutubeShare", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }
                    }
                    catch (Exception ex)
                    {
                    }

                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //youtube Share master page Search Records date wise
        public IActionResult YoutubeShareDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_YoutubeShareTaskMaster", model);
        }




        //Change sopnser Get
        public IActionResult ChangeSponsor()
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            {
                if (UserSession == null)
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
                else
                {
                    return View();
                }
            }

        }

        //Change sopnser post
        [HttpPost]
        public IActionResult ChangeSponsor(ChangeRespomserModel paramObj, string BtnClick)
        {
            int regnoBysponcerid = 0;
            int regnoById = 0;
            int newID = 0;
            string UserSession = HttpContext.Session.GetString("UserID");

            ChangeRespomserModel model = new ChangeRespomserModel();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (BtnClick == "btnreset")
                    {
                        return RedirectToAction("ChangeSponsor", "UsaAdmin");
                    }

                    if (BtnClick == "btnchangeSponsor")
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            if (paramObj.loginId2 == null)
                            {
                                TempData["Errorms"] = "Enter userid";
                                return View(model);
                            }
                            else
                            {
                                regnoById = Convert.ToInt32(objDUT.GetScalar("usp_GetRegnobyUserId '" + paramObj.loginId2.Trim() + "'"));
                            }
                            if (regnoById != 0)
                            {
                                if (paramObj.Sponsorid == "")
                                {
                                    TempData["Errormsg"] = "Enter Sponsor Id";
                                    return View(model);
                                }
                                else
                                {
                                    regnoBysponcerid = Convert.ToInt32(objDUT.GetScalar("usp_GetRegnobyUserId '" + paramObj.Sponsorid.Trim() + "'"));
                                }
                                if (regnoBysponcerid != 0)
                                {
                                    DynamicParameters param = new DynamicParameters();
                                    param.Add("@regno", regnoById);
                                    param.Add("@NewSpnsorID", regnoBysponcerid);
                                    newID = con.Query<int>("SpChangeSponsorID", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                                    if (newID == 0)
                                    {
                                        TempData["mesg3"] = " Sponsor ID Changed Successfully";
                                    }
                                    else
                                    {
                                        TempData["msgReject3"] = "ID Not found /  Server Error ";
                                    }
                                }
                                else
                                {
                                    TempData["msgReject3"] = "New Sponsorid Not found /  Server Error ";
                                }
                            }
                            else
                            {
                                TempData["msgReject3"] = "ID Not found /  Server Error ";
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            return View(model);
        }
        public class ChangeRespomserModel
        {
            public string loginId2 { get; set; }
            public string Sponsorid { get; set; }
        }


        // YoutubeComment TaskMaster master page get
        public IActionResult YoutubeCommentTaskMaster(int? Id)
        {

            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            //DynamicParameters param = new DynamicParameters();
                            //param.Add("@PackageId", 6);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewyoutubecommetnblog", commandType: CommandType.StoredProcedure).ToList();
                            //DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            //int selectedValue = 6; // Change this to the actual PackageId you want to select by default
                            //TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }
                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {

                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            //DynamicParameters param = new DynamicParameters();
                            //param.Add("@PackageId", 6);
                            list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListCommentblog", commandType: CommandType.StoredProcedure).ToList();
                            //list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        // YoutubeComment TaskMaster master page post

        [HttpPost]
        public IActionResult YoutubeCommentTaskMaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            //DynamicParameters param = new DynamicParameters();
                            //param.Add("@PackageId", 6);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListCommentblog", commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetCommentaskageList", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }


                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //date filter 
        public IActionResult CommentTaskDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_YoutubeCommentTaskMaster", model);
        }

        //delete Comment task master
        [HttpGet]


        public JsonResult CommentDeleteTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //task master ExporttoexcelTaskMaster youtube Comment


        public async Task<IActionResult> ExporttoexcelTaskMasterYotubeComment(CommentMasterModel model)
        {
            try
            {
                List<CommentMasterModel> list2;

                using (var con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        await con.OpenAsync();

                    var param = new DynamicParameters();
                    param.Add("@taskId", model.TaskId);
                    list2 = (await con.QueryAsync<CommentMasterModel>("NspCommentMaster", param, commandType: CommandType.StoredProcedure)).AsList();

                    if (list2.Count > 0)
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("YoutubeComment");

                            // Add headers
                            worksheet.Cell(1, 1).Value = "Comment";

                            // Add comment data
                            for (int i = 0; i < list2.Count; i++)
                            {
                                worksheet.Cell(i + 2, 1).Value = list2[i].Comment;
                            }

                            // Apply styling to all cells
                            worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            worksheet.Columns().AdjustToContents();

                            // Save workbook to memory stream
                            using (var stream = new MemoryStream())
                            {
                                workbook.SaveAs(stream);
                                stream.Position = 0;
                                var fileName = "YoutubeComment.xlsx";
                                // Return Excel file
                                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                            }
                        }
                    }
                    else
                    {
                        // Handle case where no data is found
                        return NotFound();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"An error occurred: {ex.Message}");

                // Redirect to error page
                return RedirectToAction("Error", "Home");
            }
        }

        //Click Comment Open Page get 
        public IActionResult taskCommentMaster(string id, string TaskId, string TaskIds)
        {
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel model = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            ViewBag.id = id;
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (TaskId != null)
                    {
                        model.TaskId = TaskId;
                    }
                    if (id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(id));
                            model = con.Query<CommentMasterModel>("NspGetCommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            TaskId = model.TaskId;
                        }
                    }
                    if (TaskId != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskId));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskIds));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        //Click Comment Open Page get 
        [HttpPost]
        public IActionResult taskCommentMaster(CommentMasterModel model, IFormFile file)
        {
            // Set EPPlus license context to NonCommercial
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel obj = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (model.Comment == null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskId = model.id });
                        }
                        if (model.id != 0)
                        {
                            int res = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", Convert.ToInt32(model.id));

                                param.Add("@Comment", model.Comment);
                                param.Add("@YTblogdescription", model.YTblogdescription);

                                res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                                //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                                return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                            }
                            if (res == 1)
                            {
                                TempData["msg"] = "Record Updated Successfully";
                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        else
                        {
                            using (var stream = new MemoryStream())
                            {
                                file.CopyToAsync(stream); // File copy operation using async/await
                                using (var package = new ExcelPackage(stream))
                                {
                                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                    if (worksheet != null)
                                    {
                                        var rowCount = worksheet.Dimension.Rows;
                                        using (SqlConnection con = new SqlConnection(strConnectionString))
                                        {
                                            if (con.State == ConnectionState.Closed)
                                                con.OpenAsync(); // Opening connection asynchronously
                                            for (int row = 2; row <= rowCount; row++)
                                            {
                                                try
                                                {
                                                    int res = 0;
                                                    DynamicParameters param = new DynamicParameters();
                                                    string cellValue = worksheet.Cells[row, 1].Value?.ToString();
                                                    string cellValue2 = worksheet.Cells[row, 2].Value?.ToString();
                                                    param.Add("@TaskId", model.TaskId);
                                                    param.Add("@Comment", cellValue);
                                                    param.Add("@YTblogdescription", cellValue2);
                                                    res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call

                                                    if (res == 2)
                                                    {
                                                        TempData["msg"] = "Record Added Successfully";
                                                    }
                                                    else
                                                    {
                                                        TempData["msge"] = "Server Error";
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    // Log the exception and provide a user-friendly message
                                                    TempData["msge"] = "An error occurred while processing the records.";
                                                    // You might want to log ex.Message or ex.ToString() to a logging framework here.
                                                }
                                            }
                                        }
                                        return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    if (model.id != 0)
                    {
                        int res = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(model.id));

                            param.Add("@Comment", model.Comment);
                            param.Add("@YTblogdescription", model.YTblogdescription);

                            res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                            return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                        }
                        if (res == 1)
                        {
                            TempData["msg"] = "Record Updated Successfully";
                        }
                        else
                        {
                            TempData["msge"] = "Server Error";
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.OpenAsync(); // Opening connection asynchronously
                            int res = 0;
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@TaskId", model.TaskId);
                            param.Add("@Comment", model.Comment);
                            param.Add("@YTblogdescription", model.YTblogdescription);
                            res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call
                            if (res == 2)
                            {
                                TempData["msg"] = "Record Added Successfully";

                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                    }
                }
            }
            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin");
        }

        public IActionResult btnrefresh(int Taskid)
        {
            return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskId = Taskid });
        }

        public IActionResult btnrefreshfbcom(int Taskid)
        {
            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskId = Taskid });
        }

        public IActionResult btnrefreshrev(int Taskid)
        {
            return RedirectToAction("CommentMaster", "UsaAdmin", new { TaskId = Taskid });
        }
        //Click Comment Open Page Delete 
        public IActionResult CommentDeleteTaskMaster(int id, int Taskid)
        {
            CommentMasterModel model = new CommentMasterModel();
            try
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        int res = con.Query<int>("NspDeleteCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["msg"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskId = Taskid }); // Redirection outside the loop
            //return RedirectToAction("taskCommentMaster", "UsaAdmin");
        }

        public IActionResult Rejesttasklist()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> userlist = new List<TaskMasterModel>();
            try
            {

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    userlist = con.Query<TaskMasterModel>("NUSP_RejectTaskByAdminlist", commandType: CommandType.StoredProcedure).ToList();
                }
                model.list = userlist;
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View(model);

        }

        public IActionResult userqueryA()
        {
            UserqueryModel model = new UserqueryModel();
            List<UserqueryModel> queryA = new List<UserqueryModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@useremail", "user@123");
                queryA = con.Query<UserqueryModel>("getuserquery", param, null, commandType: CommandType.StoredProcedure).ToList();
                model.querylist = queryA;
            }
            return View(model);
        }

        public IActionResult AdminReply(string id)
        {
            UserqueryModel model = new UserqueryModel();
            List<UserqueryModel> userreply = new List<UserqueryModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != null)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@userid", "1");
                    userreply = con.Query<UserqueryModel>("getuserqueryreply", param, null, commandType: CommandType.StoredProcedure).ToList();
                    model.querylist = userreply;
                }
                return View(model);
            }
            return RedirectToAction("AdminReply", "UsaAdmin");
        }

        public IActionResult Support()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<SupportAdminModel> objList = new List<SupportAdminModel>();
            SupportAdminModel obj = new SupportAdminModel();
            if (userid != "")
            {
                if (userid != null)
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        objList = con.Query<SupportAdminModel>("sp_getSupportDetail", null, commandType: CommandType.StoredProcedure).ToList();

                    }
                    obj.list = objList;

                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult TicketReply(string to, string msgId)
        {
            HttpContext.Session.SetString("idm", msgId);
            HttpContext.Session.SetString("reg", to);
            string userid = HttpContext.Session.GetString("UserID");
            List<TicketReplyModel> objList = new List<TicketReplyModel>();
            TicketReplyModel obj = new TicketReplyModel();
            TicketReplyModel model = new TicketReplyModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@TicketId", Convert.ToInt32(msgId));
                        model = con.Query<TicketReplyModel>("Nusp_GetTicketDetailsByTicketId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        ViewBag.TicketId = model.TicketId;
                        ViewBag.CatName = model.CatName;
                        ViewBag.Subject = model.Subject;
                        ViewBag.Message = model.Message;
                        ViewBag.id = model.id;


                    }
                    //
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(to));
                        objList = con.Query<TicketReplyModel>("spGetTicketHistorybyid", param, commandType: CommandType.StoredProcedure).ToList();

                    }
                    obj.list = objList;

                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult TicketReply(TicketReplyModel res)
        {

            string userid = HttpContext.Session.GetString("UserID");
            List<TicketReplyModel> objList = new List<TicketReplyModel>();
            TicketReplyModel obj = new TicketReplyModel();
            TicketReplyModel model = new TicketReplyModel();
            string imagename = "ImagePath";

            if (userid != "" && userid != null)
            {

                DataTable dt = objDUT.GetDataTable("sp_updateSupportDetail " + Convert.ToInt32(HttpContext.Session.GetString("idm")) + ",'" + res.Message + "','" + imagename + "'," + Convert.ToInt32(res.Stauts) + "");
                TempData["Message"] = "Reply Submitted Successfully.";

                return Redirect("/UsaAdmin/TicketReply?to=" + HttpContext.Session.GetString("reg") + "&msgId=" + HttpContext.Session.GetString("idm") + "");


            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        public IActionResult SupportHistory()
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<SupportAdminModel> objList = new List<SupportAdminModel>();
            SupportAdminModel obj = new SupportAdminModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@tickettype", 1);
                        objList = con.Query<SupportAdminModel>("sp_getSupportDetail", param, commandType: CommandType.StoredProcedure).ToList();
                    }
                    obj.list = objList;
                    return View(obj);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Facbook page followers master page
        public IActionResult FBFollowersTaskmastere(int? ID)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listfbfollower = new List<TaskMasterModel>();
            List<TaskMasterModel> pacakagelis = new List<TaskMasterModel>();
            List<TaskMasterModel> ddllist = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 8);
                        ddllist = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();
                        int selectvalue = 8;
                        TempData["TaskTypeList"] = new SelectList(ddllist, "PackageId", "PackageName", selectvalue);
                    }
                    if (ID != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", ID);
                            model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }
                    else
                    {
                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Close();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 8);
                        listfbfollower = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                        if (listfbfollower.Count > 0)
                        {
                            model.list = listfbfollower;
                        }
                    }
                }
            }
            return View(model);
        }

        //Facebook Followers master page Post
        [HttpPost]
        public IActionResult FBFollowersTaskmastere(TaskMasterModel model)
        {
            {
                TaskMasterModel response = new TaskMasterModel();
                List<TaskMasterModel> list = new List<TaskMasterModel>();

                List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
                List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
                string userid = HttpContext.Session.GetString("UserID");
                int result1 = 0;
                if (userid != "")
                {
                    if (userid != null)
                    {
                        try
                        {
                            if (model.status == true)
                            {
                                model.Status = "1";
                            }
                            else
                            {
                                model.Status = "0";
                            }
                            string command = "";

                            if (model.ids == null)
                            {

                                command = "Insert";
                            }
                            else
                            {
                                command = "Update";
                            }
                            int result = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", model.ids);
                                param.Add("@TaskTpye", model.PackageName);
                                param.Add("@PostTitle", model.PostTitle);
                                param.Add("@Posturl", model.Posturl);
                                param.Add("@Postid", model.Postid);
                                param.Add("@vseconds", model.vseconds);
                                param.Add("@commandTpye", command);
                                param.Add("@Points", model.Points);
                                param.Add("@Status", Convert.ToInt32(model.Status));
                                param.Add("@Remark", model.Remark);
                                param.Add("@totalTask", model.totaltask);
                                param.Add("@Todaytask", model.Todaytask);
                                result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                            if (model.Id == 0)
                            {
                                if (result == 1)
                                {
                                    TempData["CategoryMessage"] = "Task saved successfully.";
                                }
                                else if (result == 0)
                                {
                                    TempData["CategoryMessage"] = "Server error in save Task .";
                                }
                            }
                            else
                            {
                                if (result == 1)
                                {
                                    TempData["CategoryMessage"] = "Task updated successfully.";
                                }
                                else if (result == 0)
                                {
                                    TempData["CategoryMessage"] = "Server error in update Task .";
                                }
                            }
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 8);
                                list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();

                                DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListfbpageFollow", null, commandType: CommandType.StoredProcedure).ToList();
                                TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                        model.Id = 0;

                        response.list = list;
                        return View(response);
                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
        }

        //Delete Facebook Followers master details 
        [HttpGet]
        public JsonResult DeleteFacebookFolowersTaskmasterTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }


        //Fb master followes page Search Records date wise
        public IActionResult SelectFacebookFollowerTaskmaster(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_FBFollowersTaskmastere", model);
        }


        //Facbook page post like master page
        public IActionResult FBPagepostlikeTaskmastere(int? ID)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listfbfollower = new List<TaskMasterModel>();
            List<TaskMasterModel> pacakagelis = new List<TaskMasterModel>();
            List<TaskMasterModel> ddllist = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 9);
                        ddllist = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();
                        int selectvalue = 9;
                        TempData["TaskTypeList"] = new SelectList(ddllist, "PackageId", "PackageName", selectvalue);
                    }
                    if (ID != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", ID);
                            model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }
                    else
                    {
                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Close();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 9);
                        listfbfollower = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                        if (listfbfollower.Count > 0)
                        {
                            model.list = listfbfollower;
                        }
                    }
                }
            }
            return View(model);
        }

        //Facebook page post like master page Post
        [HttpPost]
        public IActionResult FBPagepostlikeTaskmastere(TaskMasterModel model)
        {
            {
                TaskMasterModel response = new TaskMasterModel();
                List<TaskMasterModel> list = new List<TaskMasterModel>();

                List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
                List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
                string userid = HttpContext.Session.GetString("UserID");
                int result1 = 0;
                if (userid != "")
                {
                    if (userid != null)
                    {
                        try
                        {
                            if (model.status == true)
                            {
                                model.Status = "1";
                            }
                            else
                            {
                                model.Status = "0";
                            }
                            string command = "";

                            if (model.ids == null)
                            {

                                command = "Insert";
                            }
                            else
                            {
                                command = "Update";
                            }
                            int result = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", model.ids);
                                param.Add("@TaskTpye", model.PackageName);
                                param.Add("@PostTitle", model.PostTitle);
                                param.Add("@Posturl", model.Posturl);
                                param.Add("@Postid", model.Postid);
                                param.Add("@vseconds", model.vseconds);
                                param.Add("@commandTpye", command);
                                param.Add("@Points", model.Points);
                                param.Add("@Status", Convert.ToInt32(model.Status));
                                param.Add("@CategoryImage", model.PagePostId);
                                param.Add("@totalTask", model.totaltask);
                                param.Add("@Todaytask", model.Todaytask);
                                param.Add("@Remark", model.Remark);
                                param.Add("@YTFbInstaTwiAcesstoke", model.YTFbInstaTwiAcesstoke);

                                result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                            if (model.Id == 0)
                            {
                                if (result == 1)
                                {
                                    TempData["CategoryMessage"] = "Task saved successfully.";
                                }
                                else if (result == 0)
                                {
                                    TempData["CategoryMessage"] = "Server error in save Task .";
                                }
                            }
                            else
                            {
                                if (result == 1)
                                {
                                    TempData["CategoryMessage"] = "Task updated successfully.";
                                }
                                else if (result == 0)
                                {
                                    TempData["CategoryMessage"] = "Server error in update Task .";
                                }
                            }
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 9);
                                list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();

                                DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListfbpageFollow", null, commandType: CommandType.StoredProcedure).ToList();
                                TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                        model.Id = 0;

                        response.list = list;
                        return View(response);
                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
        }

        //Delete Facebook page post like master details 
        [HttpGet]
        public JsonResult DeleteFacebookPagepostlikeTaskmasterTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }


        //Fb master page post like page Search Records date wise
        public IActionResult SelectPagepostlikeTaskmaster(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_FBPagepostlikeTaskmastere", model);
        }




        //facbook share task master page get
        public IActionResult FacebooksahreTaskmaster(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listfbshare = new List<TaskMasterModel>();
            List<TaskMasterModel> pacakagelist = new List<TaskMasterModel>();
            List<TaskMasterModel> ddllist = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 10);
                        ddllist = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();
                        int selectedValue = 10;
                        TempData["TaskTypeList"] = new SelectList(ddllist, "PackageId", "PackageName", selectedValue);
                    }

                    if (Id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", Id);
                            model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 10);
                            listfbshare = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                            if (listfbshare.Count > 0)
                            {
                                model.list = listfbshare;
                            }
                        }
                    }
                }
            }
            return View(model);
        }


        //Facebook Share master page Post
        [HttpPost]
        public IActionResult FacebooksahreTaskmaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 10);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();

                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListfbpageshare", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Delete Facebook Share master details 
        [HttpGet]
        public JsonResult DeleteFacebooksahreTaskmasterTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //Fb master page Search Records date wise
        public IActionResult SelectFacebooksahreTaskmaster(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_YoutubeSubscribeTaskmaster", model);
        }


        //Facbook page Like master page
        public IActionResult FBLikesTaskmastere(int? ID)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listfbfollower = new List<TaskMasterModel>();
            List<TaskMasterModel> pacakagelis = new List<TaskMasterModel>();
            List<TaskMasterModel> ddllist = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 2);
                        ddllist = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();
                        int selectvalue = 2;
                        TempData["TaskTypeList"] = new SelectList(ddllist, "PackageId", "PackageName", selectvalue);
                    }
                    if (ID != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", ID);
                            model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }
                    else
                    {

                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Close();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 2);
                        listfbfollower = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                        if (listfbfollower.Count > 0)
                        {
                            model.list = listfbfollower;
                        }
                    }
                }
            }
            return View(model);
        }

        //Facebook Like master page Post
        [HttpPost]
        public IActionResult FBLikesTaskmastere(TaskMasterModel model)
        {
            {
                TaskMasterModel response = new TaskMasterModel();
                List<TaskMasterModel> list = new List<TaskMasterModel>();

                List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
                List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
                string userid = HttpContext.Session.GetString("UserID");
                int result1 = 0;
                if (userid != "")
                {
                    if (userid != null)
                    {
                        try
                        {
                            if (model.status == true)
                            {
                                model.Status = "1";
                            }
                            else
                            {
                                model.Status = "0";
                            }
                            string command = "";

                            if (model.ids == null)
                            {

                                command = "Insert";
                            }
                            else
                            {
                                command = "Update";
                            }
                            int result = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", model.ids);
                                param.Add("@TaskTpye", model.PackageName);
                                param.Add("@PostTitle", model.PostTitle);
                                param.Add("@Posturl", model.Posturl);
                                param.Add("@Postid", model.Postid);
                                param.Add("@vseconds", model.vseconds);
                                param.Add("@commandTpye", command);
                                param.Add("@Points", model.Points);
                                param.Add("@Status", Convert.ToInt32(model.Status));
                                param.Add("@totalTask", model.totaltask);
                                param.Add("@Todaytask", model.Todaytask);
                                param.Add("@Remark", model.Remark);
                                param.Add("@YTFbInstaTwiAcesstoke", model.YTFbInstaTwiAcesstoke);

                                result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                            if (model.Id == 0)
                            {
                                if (result == 1)
                                {
                                    TempData["CategoryMessage"] = "Task saved successfully.";
                                }
                                else if (result == 0)
                                {
                                    TempData["CategoryMessage"] = "Server error in save Task .";
                                }
                            }
                            else
                            {
                                if (result == 1)
                                {
                                    TempData["CategoryMessage"] = "Task updated successfully.";
                                }
                                else if (result == 0)
                                {
                                    TempData["CategoryMessage"] = "Server error in update Task .";
                                }
                            }
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 2);
                                list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();

                                DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListfblike", null, commandType: CommandType.StoredProcedure).ToList();
                                TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                        model.Id = 0;

                        response.list = list;
                        return View(response);
                    }
                    else
                    {
                        return RedirectToAction("Login", "UsaAdmin");
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
        }

        //Delete Facebook Like master details 
        [HttpGet]
        public JsonResult DeleteFacebookLikesTaskmasterTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }


        //Fb master Likes page Search Records date wise
        public IActionResult SelectFacebookLikesTaskmaster(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_FBLikesTaskmastere", model);
        }


        //aprove task list Facebook page like
        public IActionResult ApprovedTaskListFBlike(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 2);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminFacebook", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list Facebook page follow
        public IActionResult ApprovedTaskListFBfollowpage(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 8);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminFacebook", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //aprove task list Facebook page share
        public IActionResult ApprovedTaskListFBSharepage(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 8);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminFacebook", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //unaprove task list Facebook page share
        public IActionResult UnApprovedFBPagepostshare(int? Id)
        {

            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {


                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 10);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminFacebook", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }



        //------------------------------ facebook master page all records

        //task all master details facebook get
        public IActionResult TaskMasterFB(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFacebook", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminFacebook", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }                  
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //task all master details facebook post
        [HttpPost]
        public IActionResult TaskMasterFB(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminFacebook", null, commandType: CommandType.StoredProcedure).ToList();
                            DynamicParameters param = new DynamicParameters();  
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFacebook", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //task all master details facebook Search records
        public IActionResult TaskMasterDetailsFacebook(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            if (selectedValue != null)
            {
                TempData["fbpacakageid"] = selectedValue;
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_TaskMasterFB", model);
        }

        //task all master details facebook delete action
        [HttpGet]
        public JsonResult DeleteTaskByIdFacebook(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //Facebook TaskMaster master page get Action-------------------------------------------------------------------

        // Facebook TaskMaster master page get
        public IActionResult FacebookCommentTaskMaster(int? Id)
        {

            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //param.Add("@PackageId", 18);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareComment", null, commandType: CommandType.StoredProcedure).ToList();

                            //int selectedValue = 18; // Change this to the actual PackageId you want to select by default
                            //TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }
                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            //DynamicParameters param = new DynamicParameters();
                            //param.Add("@PackageId", 18);
                            list2 = con.Query<TaskMasterModel>("NSP_GetallFacebookListAdmin", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        // Facebook TaskMaster master page post

        [HttpPost]
        public IActionResult FacebookCommentTaskMaster(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            param.Add("@Remark", model.Remark);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModel>("NSP_GetallFacebookListAdmin", null, commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareComment", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }


                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //date filter 
        public IActionResult CommentTaskDetailsFacebook(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_FacebookCommentTaskMaster", model);
        }

        //Facebook delete Comment task master
        [HttpGet]

        public JsonResult CommentDeleteTaskByIdFacebook(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //Facebook Click Comment Open Page get 
        public IActionResult taskCommentMasterFacebook(string id, string TaskId, string TaskIds)
        {
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel model = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            ViewBag.id = id;
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (TaskId != null)
                    {
                        model.TaskId = TaskId;
                    }
                    if (id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(id));
                            model = con.Query<CommentMasterModel>("NspGetCommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            TaskId = model.TaskId;
                        }
                    }
                    if (TaskId != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskId));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskIds));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        //Click Comment Open Page get 
        [HttpPost]
        public IActionResult taskCommentMasterFacebook(CommentMasterModel model, IFormFile file)
        {
            // Set EPPlus license context to NonCommercial
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel obj = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (model.Comment == null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskId = model.id });
                        }
                        if (model.id != 0)
                        {
                            int res = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", Convert.ToInt32(model.id));

                                param.Add("@Comment", model.Comment);
                                param.Add("@YTblogdescription", model.YTblogdescription);

                                res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                                //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                                return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskIds = model.TaskId });
                            }
                            if (res == 1)
                            {
                                TempData["msg"] = "Record Updated Successfully";
                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        else
                        {
                            using (var stream = new MemoryStream())
                            {
                                file.CopyToAsync(stream); // File copy operation using async/await
                                using (var package = new ExcelPackage(stream))
                                {
                                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                    if (worksheet != null)
                                    {
                                        var rowCount = worksheet.Dimension.Rows;
                                        using (SqlConnection con = new SqlConnection(strConnectionString))
                                        {
                                            if (con.State == ConnectionState.Closed)
                                                con.OpenAsync(); // Opening connection asynchronously
                                            for (int row = 2; row <= rowCount; row++)
                                            {
                                                try
                                                {
                                                    int res = 0;
                                                    DynamicParameters param = new DynamicParameters();
                                                    string cellValue = worksheet.Cells[row, 1].Value?.ToString();
                                                    string cellValue2 = worksheet.Cells[row, 2].Value?.ToString();
                                                    param.Add("@TaskId", model.TaskId);
                                                    param.Add("@Comment", cellValue);
                                                    param.Add("@YTblogdescription", cellValue2);
                                                    res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call

                                                    if (res == 2)
                                                    {
                                                        TempData["msg"] = "Record Added Successfully";
                                                    }
                                                    else
                                                    {
                                                        TempData["msge"] = "Server Error";
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    // Log the exception and provide a user-friendly message
                                                    TempData["msge"] = "An error occurred while processing the records.";
                                                    // You might want to log ex.Message or ex.ToString() to a logging framework here.
                                                }
                                            }
                                        }
                                        return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    if (model.id != 0)
                    {
                        int res = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(model.id));

                            param.Add("@Comment", model.Comment);
                            param.Add("@YTblogdescription", model.YTblogdescription);

                            res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskIds = model.TaskId });
                        }
                        if (res == 1)
                        {
                            TempData["msg"] = "Record Updated Successfully";
                        }
                        else
                        {
                            TempData["msge"] = "Server Error";
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.OpenAsync(); // Opening connection asynchronously
                            int res = 0;
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@TaskId", model.TaskId);
                            param.Add("@Comment", model.Comment);
                            param.Add("@YTblogdescription", model.YTblogdescription);
                            res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call
                            if (res == 2)
                            {
                                TempData["msg"] = "Record Added Successfully";

                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                    }
                }
            }
            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin");
        }


        //Facebook Click Comment Open Page Delete 
        public IActionResult CommentDeleteTaskMasterFacebook(int id, int Taskid)
        {
            CommentMasterModel model = new CommentMasterModel();
            try
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        int res = con.Query<int>("NspDeleteCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["msg"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return RedirectToAction("taskCommentMasterFacebook", "UsaAdmin", new { TaskId = Taskid });
        }


        public IActionResult Activate(int Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            string userid = HttpContext.Session.GetString("UserID");
            if (Id != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", Id);
                    int result = con.Query<int>("nsp_ActivateUser", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            return RedirectToAction("AllUsersDetails", "UsaAdmin");
        }
        //button activate user
        public IActionResult Deactivate(int Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            string userid = HttpContext.Session.GetString("UserID");
            if (Id != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", Id);
                    int result = con.Query<int>("nsp_deActiveUser", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            return RedirectToAction("AllUsersDetails", "UsaAdmin");
        }
        //All User Deactivate
        public IActionResult AllDeactivateUser(int Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listAll = new List<TaskMasterModel>();
            string Userid = HttpContext.Session.GetString("UserID");
            if (Userid != null)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", Id);
                    int result = con.Query<int>("nsp_ActivateUser", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    listAll = con.Query<TaskMasterModel>("nsp_deactivateuserlist", null, commandType: CommandType.StoredProcedure).ToList();
                    model.list = listAll;
                }
            }
            return View(model);
        }


        //aprove task list Facebook page like
        public IActionResult ApprovedTaskListFBpostlike(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 9);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminFacebook", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //pause url Instagram list 
        public IActionResult Taskmasterpauseurlinstagram()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list1 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminurlpauseInstagram", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list1.Count > 0)
                            {
                                model.list = list1;
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //pause url task master Instagram
        public IActionResult TaskMasterpauseInsta(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {


                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    return RedirectToAction("TaskMasterInsta", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //return pause all url new pages Instagram
        public IActionResult TaskMasterUrlReturnControllerAllinstgram(int? id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {

                        if (id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", id);
                                int result = con.Query<int>("NSP_UpdateTaskUrlAgainTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return RedirectToAction("Taskmasterpauseurlinstagram", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //delete pause url instgram
        [HttpGet]
        public JsonResult DeleteTaskByIdInstagram(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);
        }

        //All taskmaster 
        public IActionResult TaskMasterAnother(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListNew", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminAnother", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  post
        [HttpPost]
        public IActionResult TaskMasterAnother(TaskMasterModelAnother model)
        {
            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        //pan image
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                                {
                                    long maxFileSize = 10 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterAnother", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterAnother", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterAnother", "UsaAdmin");
                            }
                            model.CategoryImage = uniqueFileName;
                        }

                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@CategoryImage", model.CategoryImage);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminAnother", null, commandType: CommandType.StoredProcedure).ToList();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListanother", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //taskmaster all dropdown record
        public IActionResult TaskMasterDetailsAnother(string selectedValue)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_TaskMasterAnother", model);
        }

        //unaprove category list

        public IActionResult UnaproveCategorylist()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list1 = new List<TaskModel>();
            string UserId = HttpContext.Session.GetString("UserID");
            if (UserId != "")
            {
                if (UserId != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 23);
                            list1 = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, commandType: CommandType.StoredProcedure).ToList();
                            model.list = list1;
                            TempData["Count"] = list1.Count;
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Video Submisson 
        public IActionResult VideoSubmission()
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            string UserId = HttpContext.Session.GetString("UserID");
            if (UserId != "")
            {
                if (UserId != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list1 = con.Query<TaskMasterModelAnother>("nusp_videosubmissionAdmin", commandType: CommandType.StoredProcedure).ToList();
                            model.list = list1;
                            TempData["Count"] = list1.Count;
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            //return View();
        }

        [HttpPost]
        public JsonResult DeleteyoutubeSubmission(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("nusp_deletevideosub", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }

        //Get Video sumission
        public IActionResult DeleteVideoSub(int userid)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            string UserId = HttpContext.Session.GetString("UserID");
            if (userid != 0)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@Id", userid);
                        int res = con.Query<int>("nusp_deletevideosub", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        if (res >= 0)
                        {
                            TempData["Counts"] = "Delete Sucessfully.";
                        }

                    }
                }
                catch (Exception ex)
                {

                }
            }
            return RedirectToAction("VideoSubmission", "UsaAdmin");
        }

        //dropdown searching instagram task master
        public IActionResult TaskMasterDetailsInstgram(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_TaskMasterInsta", model);
        }


        //task all master details instagram get
        public IActionResult TaskMasterInsta(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewInstgram", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list2 = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminInstgram", commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //task all master details instagram post
        [HttpPost]
        public IActionResult TaskMasterInsta(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminInstgram", null, commandType: CommandType.StoredProcedure).ToList();
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewInstgram", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //delete records task master instagram
        [HttpGet]
        public JsonResult DeleteTaskByIdInstgram(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //task master instagram page follow ( GET )
        public IActionResult TaskmasterInstagramPagefollow(int? Id)
        {
            string UserID = HttpContext.Session.GetString("UserID");
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            if (UserID != "")
            {
                if (UserID != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();

                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 4);

                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewInstgramAll", param, commandType: CommandType.StoredProcedure).ToList();
                            SelectList selectList = new SelectList(DdlList, "PackageId", "PackageName");

                            SelectListItem defaultItem = selectList.FirstOrDefault(item => item.Text == "Instagram Follow");
                            if (defaultItem != null)
                            {
                                defaultItem.Selected = true;
                            }

                            TempData["TaskTypeList"] = selectList;
                        }


                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 4);
                            list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminInstgramAll", param, commandType: CommandType.StoredProcedure).ToList();
                            model.list = list;
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");

            }

        }

        //task master instagram page follow ( POST )
        [HttpPost]
        public IActionResult TaskmasterInstagramPagefollow(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection((strConnectionString)))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 4);
                            list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminInstgramAll", param, commandType: CommandType.StoredProcedure).ToList();
                            //model.list = list;
                            //list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminInstgram", null, commandType: CommandType.StoredProcedure).ToList();
                            //DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewInstgram", null, commandType: CommandType.StoredProcedure).ToList();
                            param.Add("@PackageId", 4);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewInstgramAll", param, commandType: CommandType.StoredProcedure).ToList();

                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        //unaprove all Facebook task list 
        public IActionResult UnApprovedTaskListFacebook(int? Id)
        {

            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            // param.Add("@package", 6);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminFacebookAll", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //task master instagram page ( DELETE )
        public IActionResult Deletetaskmasterinstapagefollow(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //get Task Master yutube Ads Content
        public IActionResult TaskMasterAdsContent(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListNewAdsContent", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                //DynamicParameters param = new DynamicParameters();
                                //param.Add("@PackageId", 27);
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminAdsContent", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All youtube taskmaster  post
        [HttpPost]
        public IActionResult TaskMasterAdsContent(TaskMasterModelAnother model)
        {

            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();

            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        //pan image
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                                {
                                    long maxFileSize = 10 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "AdsContentImage");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterAdsContent", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterAdsContent", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterAdsContent", "UsaAdmin");
                            }
                            model.CategoryImage = uniqueFileName;
                        }
                        //string formattedRemark = "";
                        //formattedRemark += model.Remark.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)[0];
                        //formattedRemark += "<b>" + "<strong>" + string.Join("<b>", model.Remark.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None).Skip(1)) + "</strong>";
                        //string encodedFormattedRemark = HttpUtility.HtmlEncode(formattedRemark);
                        //string formattedRemark = HttpUtility.HtmlEncode(model.Remark);
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            //param.Add("@Remark", encodedFormattedRemark); // Assuming 'param' is a parameter used in database insertion
                            param.Add("@Remark", model.Remark); // Assuming 'param' is a parameter used in database insertion
                            param.Add("@CategoryImage", model.CategoryImage);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return RedirectToAction("TaskMasterAdsContent", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskMasterAdsContent(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //get Task Master Dashboard Ads Content
        public IActionResult TaskMasterDashboard(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListDashboardNewAdsContent", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                //DynamicParameters param = new DynamicParameters();
                                //param.Add("@PackageId", 27);
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListDashbaordAdminAdsContent", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }



        //All Dashboard taskmaster  post

        [HttpPost]
        public IActionResult TaskMasterDashboard(TaskMasterModelAnother model)
        {

            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();

            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        //pan image
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                                {
                                    long maxFileSize = 10 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "AdsContentImage");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterDashboard", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterDashboard", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterDashboard", "UsaAdmin");
                            }
                            model.CategoryImage = uniqueFileName;
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            //param.Add("@Remark", encodedFormattedRemark); // Assuming 'param' is a parameter used in database insertion
                            param.Add("@Remark", model.Remark); // Assuming 'param' is a parameter used in database insertion
                            param.Add("@CategoryImage", model.CategoryImage);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return RedirectToAction("TaskMasterDashboard", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskMasterDashboardAdsContent(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //get Task Master Facebook Ads Content
        public IActionResult TaskMasterFBAdsContents(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListFBNewAdsContent", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListFBAdminAdsContent", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }




        //All fb taskmaster  post
        [HttpPost]
        public IActionResult TaskMasterFBAdsContents(TaskMasterModelAnother model)
        {

            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();

            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        //pan image
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                                {
                                    long maxFileSize = 10 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "AdsContentImage");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterFBAdsContents", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterFBAdsContents", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterFBAdsContents", "UsaAdmin");
                            }
                            model.CategoryImage = uniqueFileName;
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@CategoryImage", model.CategoryImage);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return RedirectToAction("TaskMasterFBAdsContents", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //All taskmaster Upload Video
        public IActionResult TaskMasterUploadVideo(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListNewVideo", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminUploadVideo", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster Upload Video  post
        [HttpPost]
        public IActionResult TaskMasterUploadVideo(TaskMasterModelAnother model)
        {
            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        //pan image
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                                {
                                    long maxFileSize = 10 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterUploadContent", "Member");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterUploadContent", "Member");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterUploadContent", "Member");
                            }
                            model.CategoryImage = uniqueFileName;
                        }

                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@CategoryImage", model.CategoryImage);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminUploadVideo", null, commandType: CommandType.StoredProcedure).ToList();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListNewVideo", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskByIdAnotherVideo(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //unaprove all User Video
        public IActionResult UnApprovedTaskListUserVideo(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 42);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Approve Task all User Video
        [HttpPost]
        public JsonResult ApproveTaskByIdUserVideo(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }

        //Reject Task all User Video
        [HttpPost]
        public JsonResult RejectTaskByIdUserVideo(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }



        //unaprove all User Content
        public IActionResult UnApprovedTaskListUserContent(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 43);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Approve Task all User Content
        [HttpPost]
        public JsonResult ApproveTaskByIdUserContent(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }

        //Reject Task all User Content
        [HttpPost]
        public JsonResult RejectTaskByIdContentUser(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }

        //unaprove all Facebook Comments task list 
        public IActionResult UnApprovedFacebookComments()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 18);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminFacebook", param, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Aproved Facebook Comments list
        [HttpPost]
        public JsonResult ApproveTaskByIdCommentsFB(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }

        //Unaproved Facebook Comments list
        [HttpPost]
        public JsonResult RejectTaskByIdCommentsFB(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }

        //Refersh button Comment fb
        public IActionResult Unaprovecommentrefersh()
        {
            return RedirectToAction("UnApprovedFacebookComments");
        }


        //Aproved Facebook share list
        [HttpPost]
        public JsonResult ApproveTaskByIdfbshare(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }
        //get edit password
        public IActionResult Editpassword(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            //if (userid != "")
            //{
            if (Id != null)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id ", Id);
                    model = con.Query<TaskMasterModelAnother>("sp_EditAdminLogin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                list = con.Query<TaskMasterModelAnother>("sp_getAdminLogin", null, commandType: CommandType.StoredProcedure).ToList();
            }
            if (list.Count > 0)
                model.list = list;
            //}
            //else
            //{
            //    return RedirectToAction("UsaAdmin", "Login");
            //}
            return View(model);
        }

        //post add and update password
        [HttpPost]
        public IActionResult Editpassword(TaskMasterModelAnother model)
        {
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();
            TaskMasterModelAnother models = new TaskMasterModelAnother();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != null)
            {
                String Command = "";
                if (model.Id == 0)
                {
                    Command = "Insert";
                }
                else
                {
                    Command = "Update";
                }
                SqlParameter[] arrParam = new SqlParameter[4];
                arrParam[0] = new SqlParameter("@UserName", SqlDbType.VarChar, 100);
                arrParam[0].Value = model.Name;

                arrParam[1] = new SqlParameter("@Password", SqlDbType.VarChar, 100);
                arrParam[1].Value = model.Password;

                arrParam[2] = new SqlParameter("@commandType", SqlDbType.VarChar, 100);
                arrParam[2].Value = Command;

                arrParam[3] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[3].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "InsertAdminLogin");
                if (res > 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        list = con.Query<TaskMasterModelAnother>("sp_getAdminLogin", null, commandType: CommandType.StoredProcedure).ToList();
                    }
                    if (list.Count > 0)
                        model.list = list;
                    ViewBag.msg = "Generate Succefully password";

                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            return View(model);
        }
        //Unaproved Facebook Share list
        [HttpPost]
        public JsonResult RejectTaskByIdfbshare(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }



        //All taskmaster Upload Video
        public IActionResult TaskMasterUploadContent(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListNewContent", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminUploadContent", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster Upload Video  post
        [HttpPost]
        public IActionResult TaskMasterUploadContent(TaskMasterModelAnother model)
        {
            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        //pan image
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                                {
                                    long maxFileSize = 10 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterUploadContent", "Member");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterUploadContent", "Member");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterUploadContent", "Member");
                            }
                            model.CategoryImage = uniqueFileName;
                        }

                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", "UploadCintent");
                            param.Add("@Posturl", "UploadCintent");
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@CategoryImage", model.CategoryImage);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminUploadContent", null, commandType: CommandType.StoredProcedure).ToList();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageListNewContent", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskByIdAnotherContent(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //task master insta
        public IActionResult TaskmasterCommentInsta(string id, string TaskId, string TaskIds)
        {
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel model = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            ViewBag.id = id;
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (TaskId != null)
                    {
                        model.TaskId = TaskId;
                    }
                    if (id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(id));
                            model = con.Query<CommentMasterModel>("NspGetCommentMasterdetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            TaskId = model.TaskId;
                        }
                    }
                    if (TaskId != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskId));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskIds));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                }
                catch (Exception ex)
                {

                }
            }
            return View(model);
        }

        [HttpPost]

        //Click Comment Open Page get 
        [HttpPost]
        public IActionResult TaskmasterCommentInsta(CommentMasterModel model, IFormFile file)
        {
            // Set EPPlus license context to NonCommercial
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel obj = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (model.Comment == null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskId = model.id });
                        }
                        if (model.id != 0)
                        {
                            int res = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", Convert.ToInt32(model.id));

                                param.Add("@Comment", model.Comment);

                                res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                                //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                                return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskIds = model.TaskId });
                            }
                            if (res == 1)
                            {
                                TempData["msg"] = "Record Updated Successfully";
                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        else
                        {
                            using (var stream = new MemoryStream())
                            {
                                file.CopyToAsync(stream); // File copy operation using async/await
                                using (var package = new ExcelPackage(stream))
                                {
                                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                    if (worksheet != null)
                                    {
                                        var rowCount = worksheet.Dimension.Rows;
                                        using (SqlConnection con = new SqlConnection(strConnectionString))
                                        {
                                            if (con.State == ConnectionState.Closed)
                                                con.OpenAsync(); // Opening connection asynchronously

                                            for (int row = 2; row <= rowCount; row++)
                                            {
                                                int res = 0;
                                                DynamicParameters param = new DynamicParameters();
                                                param.Add("@TaskId", model.TaskId);
                                                param.Add("@Comment", worksheet.Cells[row, 1].Value?.ToString());
                                                res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call

                                                if (res == 2)
                                                {
                                                    TempData["msg"] = "Record Added Successfully";
                                                }
                                                else
                                                {
                                                    TempData["msge"] = "Server Error";
                                                }
                                            }
                                        }
                                        return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    if (model.id != 0)
                    {
                        int res = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(model.id));

                            param.Add("@Comment", model.Comment);

                            res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                            return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskIds = model.TaskId });
                        }
                        if (res == 1)
                        {
                            TempData["msg"] = "Record Updated Successfully";
                        }
                        else
                        {
                            TempData["msge"] = "Server Error";
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.OpenAsync(); // Opening connection asynchronously
                            int res = 0;
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@TaskId", model.TaskId);
                            param.Add("@Comment", model.Comment);
                            res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call
                            if (res == 2)
                            {
                                TempData["msg"] = "Record Added Successfully";

                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                    }
                }
            }
            return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin");
        }

        //refresh button task master insta page
        public IActionResult btnrefreshInsta(int Taskid)
        {
            return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskId = Taskid });
        }

        //delete task for insta
        [HttpGet]
        public IActionResult DeleteTaskMasterInsta(int id, int Taskid)
        {
            CommentMasterModel model = new CommentMasterModel();
            try
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        int res = con.Query<int>("NspDeleteCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["msg"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("TaskmasterCommentInsta", "UsaAdmin", new { TaskId = Taskid }); // Redirection outside the loop
            //return RedirectToAction("taskCommentMaster", "UsaAdmin");          
        }

        //unApproved list Instagram
        public IActionResult UnApprovedTaskListInsta()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminInstagramAll", commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            return RedirectToAction("Login", "UsaAdmin");
        }

        //Aprove button instagram post Commeten

        [HttpPost]
        public JsonResult ApproveTaskByIdInsta(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }

            }
            catch (Exception ex)
            {


            }
            return Json(result);
        }

        //reject task insta 
        [HttpPost]
        public JsonResult RejectTaskByIdInsta(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            foreach (var id in SofOrderList)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("id", Convert.ToInt32(id));
                    res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            return Json(result);
        }

        //list influiencer
        public IActionResult getinfluiencer()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskModel>("sp_Admingetiinfluiencer", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //task master telegram get 
        public IActionResult taskmastertelegram(int? Id)
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list1 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> list2 = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> PackageList = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageteleemailquestionanswer", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModelAnother>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminteleemailquestionanswer", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //task master telegram Post 
        [HttpPost]
        public IActionResult taskmastertelegram(TaskMasterModelAnother model)
        {
            TaskMasterModelAnother response = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> list = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> Categorylist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string userid = HttpContext.Session.GetString("UserID");
            int result1 = 0;
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", model.PostTitle);
                            param.Add("@Posturl", model.Posturl);
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", model.vseconds);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@CategoryImage", model.CategoryImage);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);
                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list = con.Query<TaskMasterModelAnother>("NSP_GetallTaskListAdminteleemailquestionanswer", null, commandType: CommandType.StoredProcedure).ToList();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<TaskMasterModelAnother>("nusp_GetTaskPackageteleemailquestionanswer", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster telgram,email ,answer,question Delete
        [HttpGet]
        public JsonResult DeleteTaskByIdtelgramemailquestion(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        public IActionResult TaskMasterDetailstelegram(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            if (selectedValue != null)
            {
                TempData["pacakageid"] = selectedValue;
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", selectedValue);
                model.list = con.Query<TaskMasterModel>("NSP_GetallTaskListAdminYoutubeView", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_taskmastertelegram", model);
        }

        public IActionResult UserQuestion(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 47);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 47; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }
                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 47);
                                list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult UserQuestion(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", "tittle");
                            param.Add("@Posturl", "WWW.Posturl");
                            param.Add("@Postid", model.Postid);
                            param.Add("@vseconds", 3);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", model.Remark);
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 47);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetQuestionList", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }


                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public JsonResult QuestionDeleteTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //export to excell youtube like share View Comments
        public async Task<IActionResult> ExporttoexcelTaskMasterUserQuestion(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", PackageId);
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcellyoutube", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "UserQuestion";
                    worksheet.Cell(1, 2).Value = "Websit_Link";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "Entrydate";
                    worksheet.Cell(1, 5).Value = "PackageName";
                    worksheet.Cell(1, 6).Value = "Today Task";
                    worksheet.Cell(1, 7).Value = "Total Task";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Remark;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Postid;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 5).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 7).Value = list2[i].totaltask;
                        //worksheet.Style.Font.FontName = "Arial Unicode MS";
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallQuestionTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //-----------------------------------------list


        //Click Question Open Page get 
        public IActionResult taskQuestionMaster(string id, string TaskId, string TaskIds)
        {
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel model = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            ViewBag.id = id;
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (TaskId != null)
                    {
                        model.TaskId = TaskId;
                    }
                    if (id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(id));
                            model = con.Query<CommentMasterModel>("NspGetCommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            TaskId = model.TaskId;
                        }
                    }
                    if (TaskId != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskId));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskIds));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }


        //Click Question Open Page post 
        [HttpPost]
        public IActionResult taskQuestionMaster(CommentMasterModel model, IFormFile file)
        {
            // Set EPPlus license context to NonCommercial
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel obj = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (model.Comment == null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = model.id });
                        }
                        if (model.id != 0)
                        {
                            int res = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", Convert.ToInt32(model.id));

                                param.Add("@Comment", model.Comment);

                                res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                                //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                                return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                            }
                            if (res == 1)
                            {
                                TempData["msg"] = "Record Updated Successfully";
                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        else
                        {
                            using (var stream = new MemoryStream())
                            {
                                file.CopyToAsync(stream); // File copy operation using async/await
                                using (var package = new ExcelPackage(stream))
                                {
                                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                    if (worksheet != null)
                                    {
                                        var rowCount = worksheet.Dimension.Rows;
                                        using (SqlConnection con = new SqlConnection(strConnectionString))
                                        {
                                            if (con.State == ConnectionState.Closed)
                                                con.OpenAsync(); // Opening connection asynchronously

                                            for (int row = 2; row <= rowCount; row++)
                                            {
                                                int res = 0;
                                                DynamicParameters param = new DynamicParameters();
                                                param.Add("@TaskId", model.TaskId);
                                                param.Add("@Comment", worksheet.Cells[row, 1].Value?.ToString());
                                                res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call

                                                if (res == 2)
                                                {
                                                    TempData["msg"] = "Record Added Successfully";
                                                }
                                                else
                                                {
                                                    TempData["msge"] = "Server Error";
                                                }
                                            }
                                        }
                                        return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    if (model.id != 0)
                    {
                        int res = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(model.id));

                            param.Add("@Comment", model.Comment);

                            res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                            return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                        }
                        if (res == 1)
                        {
                            TempData["msg"] = "Record Updated Successfully";
                        }
                        else
                        {
                            TempData["msge"] = "Server Error";
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.OpenAsync(); // Opening connection asynchronously
                            int res = 0;
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@TaskId", model.TaskId);
                            param.Add("@Comment", model.Comment);
                            res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call
                            if (res == 2)
                            {
                                TempData["msg"] = "Record Added Successfully";

                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                    }
                }
            }
            return RedirectToAction("taskQuestionMaster", "UsaAdmin");
        }

        //delete question list
        public IActionResult QuestionDeleteTaskMaster(int id, int Taskid)
        {
            CommentMasterModel model = new CommentMasterModel();
            try
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        int res = con.Query<int>("NspDeleteCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["msg"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = Taskid }); // Redirection outside the loop         
        }
        public IActionResult btnrefreshQuestion(int Taskid)
        {
            return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = Taskid });
        }


        //export to excell youtube like share View Comments
        public async Task<IActionResult> ExporttoexcelTaskMasterquestionlist(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                //List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                List<CommentMasterModel> list2 = new List<CommentMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@taskId", Convert.ToInt32(PackageId));
                        list2 = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();

                        //list2 = (await con.QueryAsync<TaskMasterModel>("NspCommentMaster", param, commandType: CommandType.StoredProcedure)).ToList();
                        //if (list2 != null && list2.Count > 0)
                        //{
                        //    model.list = list2;
                        //}
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "User Question";
                    worksheet.Cell(1, 2).Value = "Status";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Comment;
                        worksheet.Cell(i + 2, 2).Value = list2[i].status;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallQuestionTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }


        //---------------------------------User Anser
        public IActionResult UserAnswer(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 48);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 48; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }
                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 48);
                                list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult UserAnswer(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (model.status == true)
                        {
                            model.Status = "1";
                        }
                        else
                        {
                            model.Status = "0";
                        }
                        string command = "";

                        if (model.ids == null)
                        {

                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.ids);
                            param.Add("@TaskTpye", model.PackageName);
                            param.Add("@PostTitle", "tittle");
                            param.Add("@Posturl", "WWW.Posturl");
                            param.Add("@Postid", "Answer");
                            param.Add("@vseconds", 3);
                            param.Add("@commandTpye", command);
                            param.Add("@Points", model.Points);
                            param.Add("@Status", Convert.ToInt32(model.Status));
                            param.Add("@Remark", "Answer");
                            param.Add("@totalTask", model.totaltask);
                            param.Add("@Todaytask", model.Todaytask);

                            result = con.Query<int>("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Task updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 48);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();


                            //DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", UserSession);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetAnswerList", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");

                        }


                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;

                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public JsonResult UserAnswerDeleteTaskById(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //export to excell youtube like share View Comments
        public async Task<IActionResult> ExporttoexcelTaskMasterUserAnswer(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", PackageId);
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcellyoutube", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "UserAnswer";
                    worksheet.Cell(1, 2).Value = "Websit_Link";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "Entrydate";
                    worksheet.Cell(1, 5).Value = "PackageName";
                    worksheet.Cell(1, 6).Value = "Today Task";
                    worksheet.Cell(1, 7).Value = "Total Task";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Remark;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Postid;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 5).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 7).Value = list2[i].totaltask;
                        //worksheet.Style.Font.FontName = "Arial Unicode MS";
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallQuestionTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }



        //Answer List-----------------------

        //Click Answer Open Page get 
        public IActionResult taskAnswernMaster(string id, string TaskId, string TaskIds)
        {
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel model = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            ViewBag.id = id;
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (TaskId != null)
                    {
                        model.TaskId = TaskId;
                    }
                    if (id != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(id));
                            model = con.Query<CommentMasterModel>("NspGetCommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            TaskId = model.TaskId;
                        }
                    }
                    if (TaskId != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskId));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@taskId", Convert.ToInt32(TaskIds));
                            objlist = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();
                            model.List = objlist;
                        }
                    }

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }


        //Click Answer Open Page post 
        [HttpPost]
        public IActionResult taskAnswernMaster(CommentMasterModel model, IFormFile file)
        {
            // Set EPPlus license context to NonCommercial
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string userid = HttpContext.Session.GetString("UserID");
            CommentMasterModel obj = new CommentMasterModel();
            List<CommentMasterModel> objlist = new List<CommentMasterModel>();
            if (userid == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (model.Comment == null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskId = model.id });
                        }
                        if (model.id != 0)
                        {
                            int res = 0;
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@id", Convert.ToInt32(model.id));

                                param.Add("@Comment", model.Comment);

                                res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                                //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                                return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                            }
                            if (res == 1)
                            {
                                TempData["msg"] = "Record Updated Successfully";
                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        else
                        {
                            using (var stream = new MemoryStream())
                            {
                                file.CopyToAsync(stream); // File copy operation using async/await
                                using (var package = new ExcelPackage(stream))
                                {
                                    ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                    if (worksheet != null)
                                    {
                                        var rowCount = worksheet.Dimension.Rows;
                                        using (SqlConnection con = new SqlConnection(strConnectionString))
                                        {
                                            if (con.State == ConnectionState.Closed)
                                                con.OpenAsync(); // Opening connection asynchronously

                                            for (int row = 2; row <= rowCount; row++)
                                            {
                                                int res = 0;
                                                DynamicParameters param = new DynamicParameters();
                                                param.Add("@TaskId", model.TaskId);
                                                param.Add("@Comment", worksheet.Cells[row, 1].Value?.ToString());
                                                res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call

                                                if (res == 2)
                                                {
                                                    TempData["msg"] = "Record Added Successfully";
                                                }
                                                else
                                                {
                                                    TempData["msge"] = "Server Error";
                                                }
                                            }
                                        }
                                        return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                else
                {
                    if (model.id != 0)
                    {
                        int res = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt32(model.id));

                            param.Add("@Comment", model.Comment);

                            res = con.Query<int>("NspUPDATECommentMasterdetails ", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                            //return RedirectToAction("taskCommentMaster", "UsaAdmin", new { TaskIds = model.id });
                            return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskIds = model.TaskId });
                        }
                        if (res == 1)
                        {
                            TempData["msg"] = "Record Updated Successfully";
                        }
                        else
                        {
                            TempData["msge"] = "Server Error";
                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.OpenAsync(); // Opening connection asynchronously
                            int res = 0;
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@TaskId", model.TaskId);
                            param.Add("@Comment", model.Comment);
                            res = con.Query<int>("NspAddCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault(); // Asynchronous database call
                            if (res == 2)
                            {
                                TempData["msg"] = "Record Added Successfully";

                            }
                            else
                            {
                                TempData["msge"] = "Server Error";
                            }
                        }
                        return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskId = model.TaskId }); // Redirection outside the loop
                    }
                }
            }
            return RedirectToAction("taskAnswernMaster", "UsaAdmin");
        }

        //delete question list
        public IActionResult AnswerDeleteTaskMaster(int id, int Taskid)
        {
            CommentMasterModel model = new CommentMasterModel();
            try
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        int res = con.Query<int>("NspDeleteCommentMasterdetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["msg"] = "Record Deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("taskQuestionMaster", "UsaAdmin", new { TaskId = Taskid }); // Redirection outside the loop         
        }
        public IActionResult btnrefreshAnswer(int Taskid)
        {
            return RedirectToAction("taskAnswernMaster", "UsaAdmin", new { TaskId = Taskid });
        }


        //export to excell youtube like share View Comments
        public async Task<IActionResult> ExporttoexcelTaskMasteranswerlist(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                //List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                List<CommentMasterModel> list2 = new List<CommentMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@taskId", Convert.ToInt32(PackageId));
                        list2 = con.Query<CommentMasterModel>("NspCommentMaster ", param, commandType: CommandType.StoredProcedure).ToList();

                        //list2 = (await con.QueryAsync<TaskMasterModel>("NspCommentMaster", param, commandType: CommandType.StoredProcedure)).ToList();
                        //if (list2 != null && list2.Count > 0)
                        //{
                        //    model.list = list2;
                        //}
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "User Answer";
                    worksheet.Cell(1, 2).Value = "Status";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Comment;
                        worksheet.Cell(i + 2, 2).Value = list2[i].status;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallQuestionTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }



        //Unaproved List Email-------------------------------------
        public IActionResult UnApprovedUserEmail()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 46);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        [HttpPost]

        //Email Aproved Buttoon Click
        public JsonResult ApproveUserEmailById(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);

        }

        //Email Unproved Button Click
        [HttpPost]

        //Email reject list
        public JsonResult RejectUserEmailById(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }

        //Email Approved List
        public IActionResult ApprovedUserEmailList()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 46);
                            list = con.Query<TaskMasterModel>("NUSP_GetApproveTaskList", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        [HttpPost]
        public IActionResult ApprovedUserEmailList(TaskMasterModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<TaskMasterModel> objList = new List<TaskMasterModel>();
            TaskMasterModel obj = new TaskMasterModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@fromDate", model.StartDate);
                        param.Add("@toDate", model.EndDate);
                        objList = con.Query<TaskMasterModel>("getseracAprovedEmail", param, commandType: CommandType.StoredProcedure).ToList();
                        TempData["startdate"] = model.StartDate;
                        TempData["enddate"] = model.EndDate;
                    }
                    model.list = objList;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //export to excell Exporttoexcel witdrawal history
        public async Task<IActionResult> Exporttoexcelaprovedemail()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list = new List<TaskMasterModel>();
                string date = TempData["enddate"]?.ToString();
                if (date != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        try
                        {
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@fromDate", TempData["startdate"]);
                            param.Add("@toDate", TempData["enddate"]);
                            list = (await con.QueryAsync<TaskMasterModel>("getseracAprovedEmail", param, commandType: CommandType.StoredProcedure)).ToList();
                            if (list != null && list.Count > 0)
                            {
                                model.list = list;
                            }
                        }

                        catch (Exception ex)
                        {
                        }
                    }
                }
                else
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        try
                        {
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 46);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeShare", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                            //list = con.Query<TaskMasterModel>("Nusp_IncomeWalletAllExporttoexcell", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list != null && list.Count > 0)
                            {
                                model.list = list;
                            }
                        }

                        catch (Exception ex)
                        {
                        }
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("getseracAprovedEmail");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Name";
                    worksheet.Cell(1, 2).Value = "Date";
                    worksheet.Cell(1, 3).Value = "User_Email";
                    worksheet.Cell(1, 4).Value = "Password";
                    worksheet.Cell(1, 5).Value = "Security_Key";
                    for (int i = 0; i < list.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list[i].Name;
                        worksheet.Cell(i + 2, 2).Value = list[i].Date;
                        worksheet.Cell(i + 2, 3).Value = list[i].NewUserEmail;
                        worksheet.Cell(i + 2, 4).Value = list[i].MacAdress;
                        worksheet.Cell(i + 2, 5).Value = list[i].IpAdress;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "AproveUserEmail.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }


        //Unaproved User Answer--------------------------------------------------
        public IActionResult UnApprovedUserAnswer(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 48);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminuserquestion", param, null, commandType: CommandType.StoredProcedure).ToList();
                            //list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
        [HttpPost]
        public JsonResult ApproveUserAnswerById(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }
        [HttpPost]
        public JsonResult RejectUserAnswerById(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }

        //Approve user Answer list
        public IActionResult ApprovedUserAnswerList()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 48);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeShare", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //UnApproved User Question----------------------------------------------
        public IActionResult UnApprovedUserQuestion()
        {
            TaskModel model = new TaskModel();

            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Pacakgeid", 47);
                            list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminYoyutubelikesharecomment", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public JsonResult ApproveUserQuestionById(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_ApproveTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);

        }
        [HttpPost]
        public JsonResult RejectUserQuestionById(string[] SofOrderList)
        {
            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt32(id));
                        res = con.Query<int>("NUSP_RejectTaskByAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json(result);
        }
        //Approve user Question list
        public IActionResult ApprovedUserQuestionList()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 47);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeShare", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {


                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult ApprovedUserQuestionList(TaskMasterModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            List<TaskMasterModel> objList = new List<TaskMasterModel>();
            TaskMasterModel obj = new TaskMasterModel();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@fromDate", model.StartDate);
                        param.Add("@toDate", model.EndDate);
                        objList = con.Query<TaskMasterModel>("getseracAproveduserquestion" +
                            "", param, commandType: CommandType.StoredProcedure).ToList();
                        TempData["startdate"] = model.StartDate;
                        TempData["enddate"] = model.EndDate;
                    }
                    model.list = objList;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //export to excell Exporttoexcel Approved User Question List
        public async Task<IActionResult> ExporttoexcelUserQuestionList()
        {
            try
            {
                List<TaskMasterModel> list = new List<TaskMasterModel>();
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                string date = TempData["enddate"]?.ToString();
                if (date != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        try
                        {
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@fromDate", TempData["startdate"]);
                            param.Add("@toDate", TempData["enddate"]);
                            list = (await con.QueryAsync<TaskMasterModel>("getseracAproveduserquestion", param, commandType: CommandType.StoredProcedure)).ToList();
                            if (list != null && list.Count > 0)
                            {
                                model.list = list2;
                            }
                        }

                        catch (Exception ex)
                        {
                        }
                    }
                }
                else
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        try
                        {
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Pacakgeid", 47);
                            list = con.Query<TaskMasterModel>("NSP_GetApprvdSocialMediaTaskListForAdminYoutubeShare", param, null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                            list2 = con.Query<TaskMasterModel>("Nusp_IncomeWalletAllExporttoexcell", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2 != null && list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }

                        catch (Exception ex)
                        {
                        }
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("getseracAproveduserquestion");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "LoginID";
                    worksheet.Cell(1, 2).Value = "PackagName";
                    worksheet.Cell(1, 3).Value = "Name";
                    worksheet.Cell(1, 4).Value = "Profile Link";
                    worksheet.Cell(1, 5).Value = "Date";
                    for (int i = 0; i < list.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list[i].LoginID;
                        worksheet.Cell(i + 2, 2).Value = list[i].PackagName;
                        worksheet.Cell(i + 2, 3).Value = list[i].Name;
                        worksheet.Cell(i + 2, 4).Value = list[i].IpAdress;
                        worksheet.Cell(i + 2, 5).Value = list[i].Date;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "AprovedUserQuestion.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        public IActionResult UserAnswers(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 48);
                            DdlList = con.Query<TaskMasterModel>("nusp_GetTaskPackageListNewFBShareLikeCommentPostlike", param, null, commandType: CommandType.StoredProcedure).ToList();

                            int selectedValue = 48; // Change this to the actual PackageId you want to select by default
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageId", "PackageName", selectedValue);
                        }
                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@PackageId", 48);
                                list2 = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        [HttpPost]
        public IActionResult UserAnswers(TaskMasterModel model, IFormFile file)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();

            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (file == null || file.Length <= 0)
                        {
                            return RedirectToAction("UserAnswers", "UsaAdmin", new { TaskId = model.id });
                        }

                        if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction("UserAnswers", "UsaAdmin", new { TaskId = model.id });
                        }

                        model.Status = model.status ? "1" : "0";
                        string command = model.ids == null ? "Insert" : "Update";

                        int result = 0;
                        using (var stream = new MemoryStream())
                        {
                            file.CopyTo(stream); // File copy operation using async/await
                            using (var package = new ExcelPackage(stream))
                            {
                                ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                                if (worksheet != null)
                                {
                                    var rowCount = worksheet.Dimension.Rows;
                                    using (SqlConnection con = new SqlConnection(strConnectionString))
                                    {
                                        if (con.State == ConnectionState.Closed)
                                            con.Open();
                                        for (int row = 2; row <= rowCount; row++)
                                        {
                                            DynamicParameters param = new DynamicParameters();
                                            param.Add("@id", model.ids);
                                            param.Add("@TaskTpye", model.PackageName);
                                            param.Add("@PostTitle", "title");
                                            param.Add("@Posturl", "WWW.Posturl");
                                            param.Add("@Postid", "Answer");
                                            param.Add("@vseconds", 3);
                                            param.Add("@commandTpye", command);
                                            param.Add("@Points", model.Points);
                                            param.Add("@Status", Convert.ToInt32(model.Status));
                                            param.Add("@Remark", "Answer");
                                            param.Add("@totalTask", model.totaltask);
                                            param.Add("@Todaytask", model.Todaytask);
                                            param.Add("@Questionlink", worksheet.Cells[row, 1].Value?.ToString());

                                            // Execute your query here (assumed query execution code)
                                            result += con.Execute("NSP_InsertUpdateTask", param, commandType: CommandType.StoredProcedure);
                                        }
                                    }
                                }
                            }
                        }

                        TempData["CategoryMessage"] = result == 1 ? (model.Id == 0 ? "Task saved successfully." : "Task updated successfully.") : "Server error in save/update Task.";

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();

                            DynamicParameters param = new DynamicParameters();
                            param.Add("@PackageId", 48);
                            list = con.Query<TaskMasterModel>("NSP_GetallYoutubeListAdmin", param, commandType: CommandType.StoredProcedure).ToList();

                            DdlList = con.Query<TaskMasterModel>("nusp_GetAnswerList", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Name");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception (e.g., log the error)
                    }

                    model.Id = 0;
                    response.list = list;
                    return View(response);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }



        public JsonResult UserAnswerDeleteTaskByIds(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }

        //export to excell youtube like share View Comments
        public async Task<IActionResult> ExporttoexcelTaskMasterUserAnswers(string PackageId)
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        if (con.State == ConnectionState.Closed)
                            await con.OpenAsync();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", PackageId);
                        list2 = (await con.QueryAsync<TaskMasterModel>("NSP_GetallTaskListAdminExcellyoutube", param, commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetallTaskListAdmin");

                    // Clear existing rows if any
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "UserAnswer";
                    worksheet.Cell(1, 2).Value = "Questionlink";
                    worksheet.Cell(1, 3).Value = "points";
                    worksheet.Cell(1, 4).Value = "Entrydate";
                    worksheet.Cell(1, 5).Value = "PackageName";
                    worksheet.Cell(1, 6).Value = "Today Task";
                    worksheet.Cell(1, 7).Value = "Total Task";

                    // Add data
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Remark;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Questionlink;
                        worksheet.Cell(i + 2, 3).Value = list2[i].points;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Entrydate;
                        worksheet.Cell(i + 2, 5).Value = list2[i].PackageName;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Todaytask;
                        worksheet.Cell(i + 2, 7).Value = list2[i].totaltask;
                        //worksheet.Style.Font.FontName = "Arial Unicode MS";
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();
                    worksheet.Style.Font.FontName = "Arial Unicode MS";

                    // Save the workbook to a memory stream with UTF-8 encoding
                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;

                        var fileName = "GetallQuestionTaskListAdmin.xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }


        //Aproved Facebook share list
        [HttpPost]
        public JsonResult DeleteVideouserAnswer(string[] SofOrderList)
        {

            string result = "";
            int res = 0;
            try
            {
                foreach (var id in SofOrderList)
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        if (id != "true")
                        {
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", Convert.ToInt32(id));
                            res = con.Query<int>("NSP_DeleteTaskByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }
                }
            }
            catch (Exception ex)
            {


            }

            return Json(result);
        }

        //ManageUserProfileModel COURSE----------------------------------------------------
        public IActionResult MasterCourseType(int id)
        {

            PackageCourseModel model = new PackageCourseModel();
            List<PackageCourseModel> List = new List<PackageCourseModel>();

            string UserSession = HttpContext.Session.GetString("UserID");
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (id != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", id);
                        List = con.Query<PackageCourseModel>("Nsp_GetCourseTypeMasterList", param, commandType: CommandType.StoredProcedure).ToList();
                        model.list = List;
                        if (model.list.Count > 0 && id > 0)
                        {
                            model.Title = model.list[0].Title.ToString();
                            model.Description = model.list[0].Description.ToString();
                            model.IsActive = model.list[0].IsActive;
                            model.Id = model.list[0].Id.ToString();

                        }
                    }
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@id", 0);
                    List = con.Query<PackageCourseModel>("Nsp_GetCourseTypeMasterList", param, commandType: CommandType.StoredProcedure).ToList();
                    model.list = List;

                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult MasterCourseType(PackageCourseModel model)
        {
            int result = 0;
            if (model.Id == null)
            {
                model.Id = "0";
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Convert.ToInt32(model.Id));
                param.Add("@Title", model.Title);
                param.Add("@Description", model.Description);
                param.Add("@IsActive", model.IsActive);
                result = con.Query<int>("Nsp_InsertCourseTypeMaster", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                if (result == 1)
                {
                    TempData["Message"] = "Data Inserted Sucessfully !!";
                }
                else if (result == 2)
                {
                    TempData["Message"] = "Data Updated Sucessfully !!";
                }
                else
                {
                    TempData["Message"] = "Some Error. Please Try Again";
                }
            }
            return RedirectToAction("MasterCourseType", "UsaAdmin");
        }

        public IActionResult ManageCourse(string Id)
        {

            string UserSession = HttpContext.Session.GetString("UserID");
            PackageCourseModel model = new PackageCourseModel();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    CourseTypeDDL();
                    LinkTypeDDL();
                    PackgeDDL();
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        if (Id != null)
                        {
                            param.Add("@Id", Id);
                            model = con.Query<PackageCourseModel>("usp_GetCourseDetail", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                        }
                        using (SqlConnection conn = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters paramm = new DynamicParameters();
                            paramm.Add("@Id", 0);
                            model.list = con.Query<PackageCourseModel>("usp_GetCourseDetail", paramm, commandType: CommandType.StoredProcedure).ToList();

                        }

                    }
                }
                catch (Exception)
                {

                    throw;
                }


            }
            model.IsActive = true;
            return View(model);
        }
        [HttpPost]
        public IActionResult ManageCourse(PackageCourseModel model, IFormFile FormFile)
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            PackageCourseModel obj = new PackageCourseModel();
            if (FormFile != null)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/GoldBullCourse");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                //get file extension
                FileInfo fileInfo = new FileInfo(FormFile.FileName);
                string fileName = FormFile.FileName;
                string fileNameWithPath = Path.Combine(path, fileName);
                using (var stream = new FileStream(fileNameWithPath, FileMode.Create))
                {
                    FormFile.CopyTo(stream);
                }
                model.ImagePath = "/GoldBullCourse/" + fileName;
            }
            else
            {
                model.ImagePath = "/GoldBullCourse/NoImage.png";
            }


            model.Command = "Create";
            if (Convert.ToInt32(model.Id) > 0)
                model.Command = "Update";
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", model.Id);
                    param.Add("@KitCode", model.KitCode);
                    param.Add("@TypeId", model.CourseTypeId);
                    param.Add("@LinkTypeId", model.LinkTypeId);
                    param.Add("@CourseName", model.CourseName);
                    param.Add("@CourseLink", model.VideoLink);
                    param.Add("@LinkDuration", model.LinkDuration);
                    param.Add("@Displayorder", model.Displayorder);
                    param.Add("@Description", model.Description);
                    param.Add("@ImagePath", model.ImagePath);
                    param.Add("@FromDate", model.FromDate);
                    param.Add("@ToDate", model.ToDate);
                    param.Add("@FromTime", model.FromTime);
                    param.Add("@ToTime", model.ToTime);
                    param.Add("@IsActive", model.IsActive);
                    param.Add("@UserName", UserSession);
                    param.Add("@IsFree", model.IsFree);
                    param.Add("@Command", model.Command);
                    TempData["Message"] = con.Query<string>("usp_CreateCourseDetail", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "";
            }
            return RedirectToAction("ManageCourse");
        }
        public void CourseTypeDDL()
        {
            PackageCourseModel model = new PackageCourseModel();
            List<CourseType> DDlList = new List<CourseType>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                //  param.Add("@regno", UserSession);
                DDlList = con.Query<CourseType>("usp_GetCourseType", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.CourseList = new SelectList(DDlList, "CourseTypeId", "CourseTitle");
            }
        }
        public void LinkTypeDDL()
        {
            PackageCourseModel model = new PackageCourseModel();
            List<LinkType> DDlList = new List<LinkType>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                //  param.Add("@regno", UserSession);
                DDlList = con.Query<LinkType>("usp_GetLinkType", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.LinkType = new SelectList(DDlList, "LinkTypeId", "LinkTitle");
            }
        }

        public void PackgeDDL()
        {
            List<AccountUpgradeModel> DDlList = new List<AccountUpgradeModel>();
            AccountUpgradeModel model = new AccountUpgradeModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                model.PackageList = con.Query<PackageModel>("USP_BindKit", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.Package = new SelectList(model.PackageList, "KitCode", "KitCode");
            }
        }

        public IActionResult ManageZoomLink(string ID)
        {

            string UserSession = HttpContext.Session.GetString("UserID");
            ManageZoomLinkModel model = new ManageZoomLinkModel();
            List<ManageZoomLinkModel> Lists = new List<ManageZoomLinkModel>();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                try
                {
                    if (ID != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", Convert.ToInt64(ID));
                            model = con.Query<ManageZoomLinkModel>("Sp_EditDetailsManageZoom", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                        }
                    }

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        Lists = con.Query<ManageZoomLinkModel>("Sp_GetDetailsManageZoom", null, commandType: CommandType.StoredProcedure).ToList();
                    }
                    model.list = Lists;
                }
                catch (Exception)
                { }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult ManageZoomLink(ManageZoomLinkModel model)
        {
            string type = "";
            string UserSession = HttpContext.Session.GetString("UserID");
            ManageZoomLinkModel obj = new ManageZoomLinkModel();
            List<ManageZoomLinkModel> Lists = new List<ManageZoomLinkModel>();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {

                if (model.Mtype == "1")
                {
                    type = "CourseSession";
                }
                else if (model.Mtype == "2")
                {
                    type = "WeeklySession";
                }
                else if (model.Mtype == "3")
                {
                    type = "Webinar";
                }
                if (ModelState != null)
                {
                    if (model.ID != null)
                    {
                        SqlParameter[] arrParam = new SqlParameter[11];
                        arrParam[0] = new SqlParameter("@id", SqlDbType.Int);
                        arrParam[0].Value = model.ID;
                        arrParam[1] = new SqlParameter("@Mtype", SqlDbType.Int);
                        arrParam[1].Value = model.Mtype;
                        arrParam[2] = new SqlParameter("@ZoomDate", SqlDbType.VarChar, 20);
                        arrParam[2].Value = model.ZoomDate;
                        arrParam[3] = new SqlParameter("@timex", SqlDbType.VarChar, 20);
                        arrParam[3].Value = model.Timex;
                        arrParam[4] = new SqlParameter("@Subject", SqlDbType.VarChar, 100);
                        arrParam[4].Value = model.Subject;
                        arrParam[5] = new SqlParameter("@ZoomLink", SqlDbType.VarChar, 100);
                        arrParam[5].Value = model.ZoomLink;
                        arrParam[6] = new SqlParameter("@MeetingId", SqlDbType.VarChar, 100);
                        arrParam[6].Value = model.MeetingId;
                        arrParam[7] = new SqlParameter("@MeetingPwd", SqlDbType.VarChar, 100);
                        arrParam[7].Value = model.MeetingPwd;
                        arrParam[8] = new SqlParameter("@Description", SqlDbType.VarChar, 100);
                        arrParam[8].Value = model.Description;
                        arrParam[9] = new SqlParameter("@ZoomVideoSessionLink", SqlDbType.VarChar, 100);
                        arrParam[9].Value = type;  //ddl select text
                        arrParam[10] = new SqlParameter("@intResult", SqlDbType.Int);
                        arrParam[10].Direction = ParameterDirection.Output;
                        //************ Save Details in Database
                        int intResult = objDUT.ExecuteSqlSP(arrParam, "Sp_UpdateManageZoom");
                        if (intResult > 0)
                        {
                            TempData["JavaScriptFunction"] = "ShowModel";
                            TempData["Message"] = "Zoom Link Updated  Successfully.";
                            return RedirectToAction("ManageZoomLink", "UsaAdmin");
                        }
                        else if (intResult == 2)
                        {
                            TempData["JavaScriptFunction"] = "ShowModel";
                            TempData["Message"] = " Server Error.";
                            return View();
                        }

                    }
                    else
                    {
                        SqlParameter[] arrParam = new SqlParameter[10];

                        arrParam[0] = new SqlParameter("@ZoomDate", SqlDbType.VarChar, 20);
                        arrParam[0].Value = model.ZoomDate;
                        arrParam[1] = new SqlParameter("@timex", SqlDbType.VarChar, 20);
                        arrParam[1].Value = model.Timex;
                        arrParam[2] = new SqlParameter("@Subject", SqlDbType.VarChar, 100);
                        arrParam[2].Value = model.Subject;
                        arrParam[3] = new SqlParameter("@Mtype", SqlDbType.Int);
                        arrParam[3].Value = model.Mtype;
                        arrParam[4] = new SqlParameter("@ZoomLink", SqlDbType.VarChar, 100);
                        arrParam[4].Value = model.ZoomLink;
                        arrParam[5] = new SqlParameter("@MeetingId", SqlDbType.VarChar, 100);
                        arrParam[5].Value = model.MeetingId;
                        arrParam[6] = new SqlParameter("@MeetingPwd", SqlDbType.VarChar, 100);
                        arrParam[6].Value = model.MeetingPwd;
                        arrParam[7] = new SqlParameter("@Description", SqlDbType.VarChar, 100);
                        arrParam[7].Value = model.Description;
                        arrParam[8] = new SqlParameter("@ZoomVideoSessionLink", SqlDbType.VarChar, 100);
                        arrParam[8].Value = type;
                        arrParam[9] = new SqlParameter("@intResult", SqlDbType.Int);
                        arrParam[9].Direction = ParameterDirection.Output;
                        //************ Save Details in Database
                        int intResult = objDUT.ExecuteSqlSP(arrParam, "Sp_ManageZoom");
                        if (intResult > 0)
                        {
                            TempData["JavaScriptFunction"] = "ShowModel";
                            TempData["Message"] = "Zoom Link Enter Successfully.";
                            return RedirectToAction("ManageZoomLink", "UsaAdmin");
                        }
                        else if (intResult == 2)
                        {
                            TempData["JavaScriptFunction"] = "ShowModel";
                            TempData["Message"] = " Server Error.";
                            return View();
                        }
                    }
                }
                else
                {
                    TempData["JavaScriptFunction"] = "ShowModel";
                    TempData["Message"] = "please fill all mandatory fields";
                    return RedirectToAction("ManageZoomLink", "UsaAdmin");
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    Lists = con.Query<ManageZoomLinkModel>("Sp_GetDetailsManageZoom", null, commandType: CommandType.StoredProcedure).ToList();

                }

                model.list = Lists;
            }
            return View(model);
        }

        public IActionResult ManageZoomLinkDelete(string ID)
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            ManageZoomLinkModel model = new ManageZoomLinkModel();
            List<ManageZoomLinkModel> Lists = new List<ManageZoomLinkModel>();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                if (ID != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@id", Convert.ToInt64(ID));
                        model = con.Query<ManageZoomLinkModel>("Sp_DeleteDetailsManageZoom", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }
                    TempData["JavaScriptFunction"] = "ShowModel";
                    TempData["Message"] = "Zoom Link Deleted Successfully.";
                    return RedirectToAction("ManageZoomLink", "UsaAdmin");
                }
            }
            return View();
        }


        //task master payout pages      
        public IActionResult AddpayoutYoutube(int? Id)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            //if (userid != "")
            //{
            //    if (userid != null)
            //    {
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DdlList = con.Query<TaskMasterModel>("Nusp_GetAddpayoutYTFBIns", commandType: CommandType.StoredProcedure).ToList();
                    TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "PackageName");
                }
                if (Id != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@Id", Id);
                        model = con.Query<TaskMasterModel>("NSP_GetTasDetailsByTaskId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                }
                else
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        list2 = con.Query<TaskMasterModel>("Get_AddpayoutYTFBIns", commandType: CommandType.StoredProcedure).ToList();
                        if (list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return View(model);
            //    }
            //    else
            //    {
            //        return RedirectToAction("Login", "UsaAdmin");
            //    }
            //}
            //else
            //{
            //    return RedirectToAction("Login", "UsaAdmin");
            //}
        }

        [HttpPost]
        public IActionResult AddpayoutYoutube(TaskMasterModel model)
        {
            TaskMasterModel response = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> Categorylist = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            //if (userid != "")
            //{
            //    if (userid != null)
            //    {
            try
            {
                if (model.status == true)
                {
                    model.Status = "1";
                }
                else
                {
                    model.Status = "0";
                }
                string command = "";

                if (model.Id == 0)
                {

                    command = "Insert";
                }
                else
                {
                    command = "Update";
                }
                int result = 0;
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //param.Add("@Id", model.Id);
                    param.Add("@Services", model.Services);
                    param.Add("@Servicecharge", model.Servicecharge);
                    param.Add("@PackageId", model.PackageName);
                    param.Add("@status", Convert.ToInt32(model.Status));
                    param.Add("@commandTpye", command);
                    result = con.Query<int>("insert_AddpayoutYTFBIns", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    list = con.Query<TaskMasterModel>("Get_AddpayoutYTFBIns", commandType: CommandType.StoredProcedure).ToList();

                    DdlList = con.Query<TaskMasterModel>("Nusp_GetAddpayoutYTFBIns", null, commandType: CommandType.StoredProcedure).ToList();
                    TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "PackageName");
                }
            }
            catch (Exception ex)
            {
            }
            model.Id = 0;
            response.list = list;
            return View(response);
            //    }
            //    else
            //    {
            //        return RedirectToAction("Login", "UsaAdmin");
            //    }

            //}
            //else
            //{
            //    return RedirectToAction("Login", "UsaAdmin");
            //}
        }
        public IActionResult ChecOutUserDetails()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                list = con.Query<TaskMasterModel>("SP_GetUserCheckoutsaveinfo", commandType: CommandType.StoredProcedure).ToList();
                model.list = list;
            }
            return View(model);
        }


        //user Contact List
        public IActionResult UserDetails()
        {
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCount = new List<TaskMasterModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DdlList = con.Query<TaskMasterModel>("Nusp_GetContacDetails", null, commandType: CommandType.StoredProcedure).ToList();
                TempData["TaskTypeList"] = new SelectList(DdlList, "PacakageId", "Name");
            }
            string a = Convert.ToString(TempData["service"]?.ToString() ?? "");

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PacakageId", TempData["service"]?.ToString() ?? "");
                UserEnquiryCount = con.Query<TaskMasterModel>("sp_ContactDetails", param, commandType: CommandType.StoredProcedure).ToList();
                TempData["Count"] = UserEnquiryCount.Count;
                model.list = list;
            }
            return View(model);
        }

        //select drop down 
        public IActionResult TaskMasterUsersDetails(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();
            if (selectedValue != null)
            {
                TempData["pacakageid"] = selectedValue;
            }
            if (selectedValue == "1")
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PacakageId", selectedValue);
                    model.list = con.Query<TaskMasterModel>("sp_ContactDetails", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            else
            {
                //Contact Details pacakageid=2
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PacakageId", selectedValue);
                    model.list1 = con.Query<TaskMasterModel>("sp_QueryDetails", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            return PartialView("_UserDetails", model);
        }

        //delete Query details
        [HttpGet]
        public JsonResult DeleteTaskByIdQuey(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByQuery", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }

        //delete Contact details
        [HttpGet]
        public JsonResult DeleteTaskByContact(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskByContact", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }

        //Aproved Contact details
        [HttpGet]
        public JsonResult ApprovedContact(string Id, string PacakageId)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("sp_ApprovedContact", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                // यहाँ लॉग करें
            }
            if (res == 0)
            {
                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }


        //Aproved Query details
        [HttpGet]
        public JsonResult ApprovedQuery(string Id, String PacakageId)
        {
            string result = "";
            int res = 3;
            try
            {
                TempData["service"] = PacakageId;
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("sp_Approvedquery", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }


        //get Task Master yutube Ads Content-----------------------------------------------
        public IActionResult TaskMasterContent(int? Id)
        {
            ContentModel model = new ContentModel();
            List<ContentModel> list1 = new List<ContentModel>();
            List<ContentModel> list2 = new List<ContentModel>();
            List<ContentModel> PackageList = new List<ContentModel>();
            string userid = HttpContext.Session.GetString("UserID");
            List<ContentModel> DdlList = new List<ContentModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<ContentModel>("Nusp_GetContentCategory", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageName", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<ContentModel>("Editcontentadminlist", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list2 = con.Query<ContentModel>("getcontentadminlist", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //All youtube taskmaster  post
        [HttpPost]
        public IActionResult TaskMasterContent(ContentModel model, IFormFile files)
        {

            ContentModel response = new ContentModel();
            List<ContentModel> list = new List<ContentModel>();

            List<ContentModel> Categorylist = new List<ContentModel>();
            List<ContentModel> DdlList = new List<ContentModel>();
            string userid = HttpContext.Session.GetString("UserID");
            string UserName = HttpContext.Session.GetString("UserName");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        string command = "";

                        if (model.Id == 0)
                        {
                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx" || fileExtension == ".pdf")
                                {
                                    long maxFileSize = 20 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterContent", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterContent", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterContent", "UsaAdmin");
                            }
                            model.Image = uniqueFileName;
                        }
                        int result = 0;
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.Id);
                            param.Add("@ContentPacakageName", model.PackageName);
                            param.Add("@ContentPacakageId", model.PackageId);
                            param.Add("@Status", model.Status);
                            param.Add("@ContentHeading1", model.ContentHeading1);
                            param.Add("@ContentHeading2", model.ContentHeading2);
                            param.Add("@ContentHeading3", model.ContentHeading3);
                            param.Add("@ContentHeading4", model.ContentHeading4);
                            param.Add("@ContentHeading5", model.ContentHeading5);
                            param.Add("@ContentHeading6", model.ContentHeading6);
                            param.Add("@ContentHeading7", model.ContentHeading7);
                            param.Add("@ContentHeading8", model.ContentHeading8);
                            param.Add("@ContentHeading9", model.ContentHeading9);
                            param.Add("@ContentHeading10", model.ContentHeading10);
                            param.Add("@ContentHeading11", model.ContentHeading11);
                            param.Add("@ContentHeading12", model.ContentHeading12);
                            param.Add("@ContentHeading13", model.ContentHeading13);
                            param.Add("@ContentHeading14", model.ContentHeading14);
                            param.Add("@ContentHeading15", model.ContentHeading15);
                            param.Add("@Content1", model.Content1);
                            param.Add("@Content2", model.Content2);
                            param.Add("@Content3", model.Content3);
                            param.Add("@Content4", model.Content4);
                            param.Add("@Content5", model.Content5);
                            param.Add("@Content6", model.Content6);
                            param.Add("@Content7", model.Content7);
                            param.Add("@Content8", model.Content8);
                            param.Add("@Content9", model.Content9);
                            param.Add("@Content10", model.Content10);
                            param.Add("@Content11", model.Content11);
                            param.Add("@Content12", model.Content12);
                            param.Add("@Content13", model.Content13);
                            param.Add("@Content14", model.Content14);
                            param.Add("@CreateBy", UserName);
                            param.Add("@commandTpye", command);
                            param.Add("@SocialImage", model.Image);
                            result = con.Query<int>("Insert_ContentCategry", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Content saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Content updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Content updated successfully.";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return RedirectToAction("TaskMasterContent", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskMasterContent(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskCategrylist", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }


        //get Task Master Facebook Ads Content-------------------------------
        public IActionResult TaskMasterContentFb(int? Id)
        {
            ContentModel model = new ContentModel();
            List<ContentModel> list1 = new List<ContentModel>();
            List<ContentModel> list2 = new List<ContentModel>();
            List<ContentModel> PackageList = new List<ContentModel>();
            string userid = HttpContext.Session.GetString("UserID");
            List<ContentModel> DdlList = new List<ContentModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<ContentModel>("Nusp_GetContentCategoryFb", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageName", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<ContentModel>("Editcontentadminlist", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list2 = con.Query<ContentModel>("getcontentadminlistFb", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All youtube taskmaster  post
        [HttpPost]
        public IActionResult TaskMasterContentFb(ContentModel model, IFormFile files)
        {
            ContentModel response = new ContentModel();
            List<ContentModel> list = new List<ContentModel>();

            List<ContentModel> Categorylist = new List<ContentModel>();
            List<ContentModel> DdlList = new List<ContentModel>();
            string userid = HttpContext.Session.GetString("UserID");
            string UserName = HttpContext.Session.GetString("UserName");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        string command = "";

                        if (model.Id == 0)
                        {
                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx" || fileExtension == ".pdf")
                                {
                                    long maxFileSize = 20 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterContentFb", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterContentFb", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterContentFb", "UsaAdmin");
                            }
                            model.Image = uniqueFileName;
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.Id);
                            param.Add("@ContentPacakageName", model.PackageName);
                            param.Add("@ContentPacakageId", model.PackageId);
                            param.Add("@Status", model.Status);
                            param.Add("@ContentHeading1", model.ContentHeading1);
                            param.Add("@ContentHeading2", model.ContentHeading2);
                            param.Add("@ContentHeading3", model.ContentHeading3);
                            param.Add("@ContentHeading4", model.ContentHeading4);
                            param.Add("@ContentHeading5", model.ContentHeading5);
                            param.Add("@ContentHeading6", model.ContentHeading6);
                            param.Add("@ContentHeading7", model.ContentHeading7);
                            param.Add("@ContentHeading8", model.ContentHeading8);
                            param.Add("@ContentHeading9", model.ContentHeading9);
                            param.Add("@ContentHeading10", model.ContentHeading10);
                            param.Add("@ContentHeading11", model.ContentHeading11);
                            param.Add("@ContentHeading12", model.ContentHeading12);
                            param.Add("@ContentHeading13", model.ContentHeading13);
                            param.Add("@ContentHeading14", model.ContentHeading14);
                            param.Add("@ContentHeading15", model.ContentHeading15);
                            param.Add("@Content1", model.Content1);
                            param.Add("@Content2", model.Content2);
                            param.Add("@Content3", model.Content3);
                            param.Add("@Content4", model.Content4);
                            param.Add("@Content5", model.Content5);
                            param.Add("@Content6", model.Content6);
                            param.Add("@Content7", model.Content7);
                            param.Add("@Content8", model.Content8);
                            param.Add("@Content9", model.Content9);
                            param.Add("@Content10", model.Content10);
                            param.Add("@Content11", model.Content11);
                            param.Add("@Content12", model.Content12);
                            param.Add("@Content13", model.Content13);
                            param.Add("@Content14", model.Content14);
                            param.Add("@CreateBy", UserName);
                            param.Add("@commandTpye", command);
                            param.Add("@SocialImage", model.Image);
                            result = con.Query<int>("Insert_ContentCategry", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Content saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Content updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return RedirectToAction("TaskMasterContentFb", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskMasterContentFB(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskCategrylist", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }



        //get Task Master Instagram Ads Content-----------------------------------------
        public IActionResult TaskMasterContentInsta(int? Id)
        {
            ContentModel model = new ContentModel();
            List<ContentModel> list1 = new List<ContentModel>();
            List<ContentModel> list2 = new List<ContentModel>();
            List<ContentModel> PackageList = new List<ContentModel>();
            string userid = HttpContext.Session.GetString("UserID");
            List<ContentModel> DdlList = new List<ContentModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            DdlList = con.Query<ContentModel>("Nusp_GetContentCategoryInsta", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "PackageName", "PackageName");
                        }

                        if (Id != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@Id", Id);
                                model = con.Query<ContentModel>("Editcontentadminlist", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                        }

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            list2 = con.Query<ContentModel>("getcontentadminlistInsta", null, commandType: CommandType.StoredProcedure).ToList();
                            if (list2.Count > 0)
                            {
                                model.list = list2;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All Instagram taskmaster  post
        [HttpPost]
        public IActionResult TaskMasterContentInsta(ContentModel model, IFormFile files)
        {
            ContentModel response = new ContentModel();
            List<ContentModel> list = new List<ContentModel>();

            List<ContentModel> Categorylist = new List<ContentModel>();
            List<ContentModel> DdlList = new List<ContentModel>();
            string userid = HttpContext.Session.GetString("UserID");
            string UserName = HttpContext.Session.GetString("UserName");
            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        string command = "";

                        if (model.Id == 0)
                        {
                            command = "Insert";
                        }
                        else
                        {
                            command = "Update";
                        }
                        int result = 0;
                        if (model.ImageBase64 != null)
                        {
                            string uniqueFileName = "";
                            if (model.ImageBase64 != null)
                            {
                                string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx" || fileExtension == ".pdf")
                                {
                                    long maxFileSize = 20 * 1024 * 1024;
                                    if (model.ImageBase64.Length <= maxFileSize)
                                    {
                                        string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                                        uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase64.FileName;
                                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                                        {
                                            model.ImageBase64.CopyTo(fileStream);
                                        }
                                    }
                                    else
                                    {
                                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                        return RedirectToAction("TaskMasterContentInsta", "UsaAdmin");
                                    }
                                }
                                else
                                {
                                    TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("TaskMasterContentInsta", "UsaAdmin");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Please Enter Name .";
                                return RedirectToAction("TaskMasterContentInsta", "UsaAdmin");
                            }
                            model.Image = uniqueFileName;
                        }
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@id", model.Id);
                            param.Add("@ContentPacakageName", model.PackageName);
                            param.Add("@ContentPacakageId", model.PackageId);
                            param.Add("@Status", model.Status);
                            param.Add("@ContentHeading1", model.ContentHeading1);
                            param.Add("@ContentHeading2", model.ContentHeading2);
                            param.Add("@ContentHeading3", model.ContentHeading3);
                            param.Add("@ContentHeading4", model.ContentHeading4);
                            param.Add("@ContentHeading5", model.ContentHeading5);
                            param.Add("@ContentHeading6", model.ContentHeading6);
                            param.Add("@ContentHeading7", model.ContentHeading7);
                            param.Add("@ContentHeading8", model.ContentHeading8);
                            param.Add("@ContentHeading9", model.ContentHeading9);
                            param.Add("@ContentHeading10", model.ContentHeading10);
                            param.Add("@ContentHeading11", model.ContentHeading11);
                            param.Add("@ContentHeading12", model.ContentHeading12);
                            param.Add("@ContentHeading13", model.ContentHeading13);
                            param.Add("@ContentHeading14", model.ContentHeading14);
                            param.Add("@ContentHeading15", model.ContentHeading15);
                            param.Add("@Content1", model.Content1);
                            param.Add("@Content2", model.Content2);
                            param.Add("@Content3", model.Content3);
                            param.Add("@Content4", model.Content4);
                            param.Add("@Content5", model.Content5);
                            param.Add("@Content6", model.Content6);
                            param.Add("@Content7", model.Content7);
                            param.Add("@Content8", model.Content8);
                            param.Add("@Content9", model.Content9);
                            param.Add("@Content10", model.Content10);
                            param.Add("@Content11", model.Content11);
                            param.Add("@Content12", model.Content12);
                            param.Add("@Content13", model.Content13);
                            param.Add("@Content14", model.Content14);
                            param.Add("@CreateBy", UserName);
                            param.Add("@commandTpye", command);
                            param.Add("@SocialImage", model.Image);
                            result = con.Query<int>("Insert_ContentCategry", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                        if (model.Id == 0)
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Content saved successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in save Task .";
                            }
                        }
                        else
                        {
                            if (result == 1)
                            {
                                TempData["CategoryMessage"] = "Content updated successfully.";
                            }
                            else if (result == 0)
                            {
                                TempData["CategoryMessage"] = "Server error in update Task .";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                    model.Id = 0;
                    response.list = list;
                    return RedirectToAction("TaskMasterContentInsta", "UsaAdmin");
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //All Instagram taskmaster  Delete
        [HttpGet]
        public JsonResult DeleteTaskMasterContentInsta(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DeleteTaskCategrylist", param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {

                result = "2";
            }
            return Json(result);

        }


        //Working
        //Get Users Contact --------------------------------------------------------
        public IActionResult UserContactDetails()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCount = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryPending = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCompleted = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        list = con.Query<TaskMasterModel>("GetUserContactDetails", commandType: CommandType.StoredProcedure).ToList();
                        UserEnquiryCount = con.Query<TaskMasterModel>("GetUserContactDetails", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Count"] = UserEnquiryCount.Count;

                        UserEnquiryPending = con.Query<TaskMasterModel>("GetPendingContactDetails", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Pending"] = UserEnquiryPending.Count;

                        UserEnquiryCompleted = con.Query<TaskMasterModel>("GetPendingCompleteDetails", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Completed"] = UserEnquiryCompleted.Count;
                        model.list = list;
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult UserContactDetails(string userDiscussion, string id)
        {
            if (string.IsNullOrEmpty(userDiscussion))
            {
                return RedirectToAction("UserContactDetails", "UsaAdmin");
            }

            int res;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Convert.ToInt32(id));
                param.Add("@userDiscussion", userDiscussion);

                res = con.Query<int>("Get_UserContactuserDiscussion", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }

            return RedirectToAction("UserContactDetails", "UsaAdmin");
        }

        //Apprved Records User Contact
        [HttpGet]
        public JsonResult TaskByApprovedContact(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetUpdateContactDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //Delete Records User Contac tQuery
        [HttpGet]
        public JsonResult TaskByDeleteUsersContact(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("DeleteContactDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //user Contact Export To Excell
        public async Task<IActionResult> ExporttoexcelTaskMasterContact()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        list2 = (await con.QueryAsync<TaskMasterModel>("GetUserContactDetails", commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetUserContactDetails");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Name";
                    worksheet.Cell(1, 2).Value = "Email";
                    worksheet.Cell(1, 3).Value = "MobileNo";
                    worksheet.Cell(1, 4).Value = "Department";
                    worksheet.Cell(1, 5).Value = "Messagae";
                    worksheet.Cell(1, 6).Value = "Date";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Email;
                        worksheet.Cell(i + 2, 3).Value = list2[i].MobileNo;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Department;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Messagae;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Date;
                    }
                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "UserContactDetails.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }


        //Get Records User  Query---------------------------------------------
        public IActionResult UserContactQuery()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCount = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryPending = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCompleted = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        list = con.Query<TaskMasterModel>("Get_UserQuery", commandType: CommandType.StoredProcedure).ToList();
                        UserEnquiryCount = con.Query<TaskMasterModel>("Get_UserQuery", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Count"] = UserEnquiryCount.Count;
                        model.list = list;

                        UserEnquiryPending = con.Query<TaskMasterModel>("Get_PendingUserQuery", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Pending"] = UserEnquiryPending.Count;

                        UserEnquiryCompleted = con.Query<TaskMasterModel>("Get_CompletedUserQuery", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Completed"] = UserEnquiryCompleted.Count;
                        model.list = list;
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult UserContactQuery(string userDiscussion, string id)
        {
            if (string.IsNullOrEmpty(userDiscussion))
            {
                return RedirectToAction("UserContactQuery", "UsaAdmin");
            }

            int res;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Convert.ToInt32(id));
                param.Add("@userDiscussion", userDiscussion);

                res = con.Query<int>("Get_UserQueryuserDiscussion", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }

            return RedirectToAction("UserContactQuery", "UsaAdmin");
        }


        //Apprved Records UserContactQuery
        [HttpGet]
        public JsonResult TaskByApprovedQuery(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetUpdateUserQuery", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //Delete Records UserContactQuery
        [HttpGet]
        public JsonResult TaskByDeleteQuery(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetDeleteUserQuery", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //user query Export To Excell
        public async Task<IActionResult> ExporttoexcelTaskMasterQuery()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        list2 = (await con.QueryAsync<TaskMasterModel>("Get_UserQuery", commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Get_UserQuery");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Name";
                    worksheet.Cell(1, 2).Value = "WebsiteName";
                    worksheet.Cell(1, 3).Value = "Email";
                    worksheet.Cell(1, 4).Value = "MobileNo";
                    worksheet.Cell(1, 5).Value = "Messagae";
                    worksheet.Cell(1, 6).Value = "Date";
                    worksheet.Cell(1, 7).Value = "Services";
                    worksheet.Cell(1, 8).Value = "Organization";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 2).Value = list2[i].WebsiteName;
                        worksheet.Cell(i + 2, 3).Value = list2[i].Email;
                        worksheet.Cell(i + 2, 4).Value = list2[i].MobileNo;
                        worksheet.Cell(i + 2, 5).Value = list2[i].Messagae;
                        worksheet.Cell(i + 2, 6).Value = list2[i].CreateDate;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Services;
                        worksheet.Cell(i + 2, 8).Value = list2[i].Organization;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "UserQuery.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //buy user service details-----------------------------------
        public IActionResult UserEnquiry()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCount = new List<TaskMasterModel>();
            List<TaskMasterModel> pending = new List<TaskMasterModel>();
            List<TaskMasterModel> Completed = new List<TaskMasterModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                list = con.Query<TaskMasterModel>("GetUserEnquiry", commandType: CommandType.StoredProcedure).ToList();
                UserEnquiryCount = con.Query<TaskMasterModel>("GetUserEnquiry", commandType: CommandType.StoredProcedure).ToList();
                TempData["Count"] = UserEnquiryCount.Count;

                pending = con.Query<TaskMasterModel>("GetUserpendingCount", commandType: CommandType.StoredProcedure).ToList();
                TempData["pending"] = pending.Count;

                Completed = con.Query<TaskMasterModel>("GetUserCompletdCount", commandType: CommandType.StoredProcedure).ToList();
                TempData["Completed"] = Completed.Count;

                model.list = list;
            }
            return View(model);
        }

        //Apprved Records service details
        [HttpGet]
        public JsonResult TaskByApprovedbuyuserdetails(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetUserupdateStatus", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }


        //user Contact Export To Excell
        public async Task<IActionResult> ExporttoexcelTaskservicedetails()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        list2 = (await con.QueryAsync<TaskMasterModel>("GetUserEnquiry", commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("GetUserEnquiry");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Name";
                    worksheet.Cell(1, 2).Value = "MobileNo";
                    worksheet.Cell(1, 3).Value = "Emailid";
                    worksheet.Cell(1, 4).Value = "Address";
                    worksheet.Cell(1, 5).Value = "URL1";
                    worksheet.Cell(1, 6).Value = "URL2";
                    worksheet.Cell(1, 7).Value = "Service";
                    worksheet.Cell(1, 8).Value = "ServiceType";
                    worksheet.Cell(1, 9).Value = "TotalAmount";
                    worksheet.Cell(1, 10).Value = "Price";
                    worksheet.Cell(1, 11).Value = "Quantity";
                    worksheet.Cell(1, 12).Value = "CreatedDate";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 2).Value = list2[i].MobileNo;
                        worksheet.Cell(i + 2, 3).Value = list2[i].Emailid;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Address;
                        worksheet.Cell(i + 2, 5).Value = list2[i].URL1;
                        worksheet.Cell(i + 2, 6).Value = list2[i].URL2;
                        worksheet.Cell(i + 2, 7).Value = list2[i].Service;
                        worksheet.Cell(i + 2, 8).Value = list2[i].ServiceType;
                        worksheet.Cell(i + 2, 9).Value = list2[i].TotalAmount;
                        worksheet.Cell(i + 2, 10).Value = list2[i].Price;
                        worksheet.Cell(i + 2, 11).Value = list2[i].Quantity;
                        worksheet.Cell(i + 2, 12).Value = list2[i].CreatedDate;
                    }
                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "UserServicesDetails.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //Mannual payment-----------------------------------
        public IActionResult UserMannualPayment()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCount = new List<TaskMasterModel>();
            List<TaskMasterModel> pending = new List<TaskMasterModel>();
            List<TaskMasterModel> Completed = new List<TaskMasterModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                list = con.Query<TaskMasterModel>("sp_getManulapaymentAdmin", commandType: CommandType.StoredProcedure).ToList();
                //UserEnquiryCount = con.Query<TaskMasterModel>("GetUserEnquiry", commandType: CommandType.StoredProcedure).ToList();
                //TempData["Count"] = UserEnquiryCount.Count;

                //pending = con.Query<TaskMasterModel>("GetUserpendingCount", commandType: CommandType.StoredProcedure).ToList();
                //TempData["pending"] = pending.Count;

                //Completed = con.Query<TaskMasterModel>("GetUserCompletdCount", commandType: CommandType.StoredProcedure).ToList();
                //TempData["Completed"] = Completed.Count;

                model.list = list;
            }
            return View(model);
        }



        //Apprved Records User Contact
        [HttpGet]
        public JsonResult TaskByApprovedMannual(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetUpdateManulapaymentAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //Apprved Records User Contact
        [HttpGet]
        public JsonResult TaskByApprovedMannualDelete(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("DeleteManulapaymentAdmin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        public IActionResult ChceckusersDeatils()
        {
            string userid = HttpContext.Session.GetString("UserID");
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            if (userid != "")
            {
                if (userid != null)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        list = con.Query<TaskMasterModel>("sp_getchecksocialmediaDetails", commandType: CommandType.StoredProcedure).ToList();
                        if (list.Count > 0)
                            model.list = list;
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            return View(model);
        }

        public IActionResult ManageUserOrder()
        {
            return View();
        }


        //get method shop category 
        public IActionResult shopcategory(int? CategoryId)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        if (CategoryId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@CategoryId", CategoryId);
                                model = con.Query<TaskMasterModel>("sp_EditshopCategory", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("sp_getshopCategory", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("sp_getshopCategory", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //post method shop category 

        [HttpPost]
        public IActionResult shopcategory(TaskMasterModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != null)
            {
                try
                {
                    string command = model.CategoryId == "0" || model.CategoryId == null ? "Insert" : "Update";
                    int result = 0;

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@CategoryId", model.CategoryId, DbType.String); // Ensure `int` type
                        param.Add("@CategoryName", model.CategoryName, DbType.String); // Ensure `nvarchar` type
                        param.Add("@CategoryUrl", model.CategoryUrl, DbType.String);
                        param.Add("@categoryRank", model.categoryRank, DbType.Int32); // Ensure `int` type
                        param.Add("@commandTpye", command, DbType.String); // Ensure `nvarchar` type

                        result = con.Query<int>("NSP_InsertUpdateshopCategory", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }

                    if (result == 1)
                    {
                        TempData["CategoryMessage"] = "Data saved successfully!";
                    }
                    else
                    {
                        TempData["CategoryMessage"] = "An error occurred. Please try again.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["CategoryMessage"] = "Error: " + ex.Message;
                }

                return RedirectToAction("shopcategory", "UsaAdmin");
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }


        //Activate task
        [HttpGet]
        public JsonResult Activateshopcategory(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_ActivateshopCategory", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }

        //Deactivate task
        [HttpGet]
        public JsonResult DActivateshopcategory(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DActivateshopCategory", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }

        //get method shop shopping 
        public IActionResult shopping(int? ShopId)
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list1 = new List<TaskMasterModel>();
            List<TaskMasterModel> list2 = new List<TaskMasterModel>();
            List<TaskMasterModel> PackageList = new List<TaskMasterModel>();
            List<TaskMasterModel> DdlList = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DdlList = con.Query<TaskMasterModel>("Nusp_shoppingcategory", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["TaskTypeList"] = new SelectList(DdlList, "CategoryId", "CategoryName");
                        }

                        if (ShopId != null)
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                DynamicParameters param = new DynamicParameters();
                                param.Add("@ShopId", ShopId);
                                model = con.Query<TaskMasterModel>("sp_Editshopping", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            }

                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("sp_getshopping", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }
                        }
                        else
                        {
                            using (SqlConnection con = new SqlConnection(strConnectionString))
                            {
                                if (con.State == ConnectionState.Closed)
                                    con.Open();
                                list2 = con.Query<TaskMasterModel>("sp_getshopping", null, commandType: CommandType.StoredProcedure).ToList();
                                if (list2.Count > 0)
                                {
                                    model.list = list2;
                                }
                            }

                        }
                    }
                    catch (Exception ex)
                    {


                    }
                    //return RedirectToAction("UsaAdmin");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //post method shop shopping 

        [HttpPost]
        public IActionResult shopping(TaskMasterModel model)
        {
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != null)
            {
                try
                {
                    string command = model.ShopId == 0 ? "Insert" : "Update";
                    int result = 0;

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@ShopId", model.ShopId, DbType.Int32);
                        param.Add("@ShopName", model.ShopName, DbType.String);
                        param.Add("@ShopUrl", model.ShopUrl, DbType.String);
                        param.Add("@CategoryId", model.CategoryId, DbType.String);                                                                                   // Ensure INT type
                        param.Add("@commandTpye", command, DbType.String);

                        result = con.Query<int>("NSP_InsertUpdateshopping", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }

                    TempData["CategoryMessage"] = result == 1 ? "Data saved successfully!" : "An error occurred. Please try again.";
                }
                catch (Exception ex)
                {
                    TempData["CategoryMessage"] = "Error: " + ex.Message;
                }

                return RedirectToAction("shopping", "UsaAdmin");
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        //Activateshop task
        [HttpGet]
        public JsonResult Activateshop(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_Activateshop", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);

        }

        //DActivate shop
        [HttpGet]
        public JsonResult DActivateshop(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("NSP_DActivateshop", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {


            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //get servicess page 
        public IActionResult services()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCount = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryPending = new List<TaskMasterModel>();
            List<TaskMasterModel> UserEnquiryCompleted = new List<TaskMasterModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (userid != "")
            {
                if (userid != null)
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        list = con.Query<TaskMasterModel>("Get_sp_digitalmarketingdiploma", commandType: CommandType.StoredProcedure).ToList();
                        UserEnquiryCount = con.Query<TaskMasterModel>("Get_sp_digitalmarketingdiploma", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Count"] = UserEnquiryCount.Count;
                        model.list = list;

                        UserEnquiryPending = con.Query<TaskMasterModel>("Get_Pendingdigitalmarketing", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Pending"] = UserEnquiryPending.Count;

                        UserEnquiryCompleted = con.Query<TaskMasterModel>("Get_Completeddigitalmarketingdiploma", commandType: CommandType.StoredProcedure).ToList();
                        TempData["Completed"] = UserEnquiryCompleted.Count;
                        model.list = list;
                    }
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            return View(model);
        }

        //user query Export To Excell
        public async Task<IActionResult> ExporttoexcelTaskservices()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        list2 = (await con.QueryAsync<TaskMasterModel>("Get_sp_digitalmarketingdiploma", commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Get_sp_digitalmarketingdiploma");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Name";
                    worksheet.Cell(1, 2).Value = "EmailId";
                    worksheet.Cell(1, 3).Value = "MobileNo";
                    worksheet.Cell(1, 4).Value = "Message";
                    worksheet.Cell(1, 5).Value = "Date";
                    worksheet.Cell(1, 6).Value = "Services";
                    worksheet.Cell(1, 7).Value = "DiscusionStatus";
                    worksheet.Cell(1, 8).Value = "Admindiscussion";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].Name;
                        worksheet.Cell(i + 2, 2).Value = list2[i].EmailId;
                        worksheet.Cell(i + 2, 3).Value = list2[i].Phoneno;

                        if (list2[i].Message != "")
                        {
                            worksheet.Cell(i + 2, 4).Value = list2[i].Message;
                        }
                        else
                        {
                            worksheet.Cell(i + 2, 4).Value = "Not Message";
                        }

                        worksheet.Cell(i + 2, 5).Value = list2[i].CreatedDate;
                        worksheet.Cell(i + 2, 6).Value = list2[i].Services;
                        worksheet.Cell(i + 2, 7).Value = list2[i].DiscusionStatus;
                        worksheet.Cell(i + 2, 8).Value = list2[i].Admindiscussion;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "Services.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //delete records services page
        [HttpGet]
        public JsonResult TaskByDeleteServices(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetDeleteservices", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }


        //Apprved Records User  servicess
        [HttpGet]
        public JsonResult TaskByApprovedservices(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetUpdateUserservices", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }


        //update user discussion in sevicess page
        [HttpPost]
        public IActionResult services(string Admindiscussion, string id, TaskMasterModel model)
        {
            //if (string.IsNullOrEmpty(Admindiscussion) ||Convert.ToString(  model.Admindiscussion))
            //{
            //    return RedirectToAction("services", "UsaAdmin");
            //}

            int res;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Convert.ToInt32(id));
                param.Add("@Admindiscussion", Admindiscussion);
                res = con.Query<int>("Get_userServicesDiscussion", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
            return RedirectToAction("services", "UsaAdmin");
        }


        //bank sheet export to excell
        public IActionResult WithdrawalExporttoexcelAproveTaskbank()
        {
            try
            {
                TaskModel model = new TaskModel();
                List<TaskModel> list2 = new List<TaskModel>();

                // Fetch data from the database
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    // Fetch the withdrawal request data
                    list2 = con.Query<TaskModel>("Nusp_GetWithRequestForAdmin_IncomeWallet",
                                                  null,
                                                  commandType: CommandType.StoredProcedure)
                                                  .ToList();
                }

                // Create an Excel workbook
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("WithdrawalRequest");

                    // Define the color codes for the headers
                    var firstHeaderColor = XLColor.FromHtml("#BDD7EE");  // Light blue (#BDD7EE)
                    var secondHeaderColor = XLColor.FromHtml("#DDEBF6");  // Light grey (#DDEBF6)

                    // Add headers (Ensure no duplicates)
                    worksheet.Cell(1, 1).Value = "Beneficiary Name";
                    worksheet.Cell(1, 2).Value = "Beneficiary Account Number";
                    worksheet.Cell(1, 3).Value = "IFSC";
                    worksheet.Cell(1, 4).Value = "Transaction Type";
                    worksheet.Cell(1, 5).Value = "Debit Account Number";
                    worksheet.Cell(1, 6).Value = "Transaction Date";
                    worksheet.Cell(1, 7).Value = "Amount";
                    worksheet.Cell(1, 8).Value = "Currency";
                    worksheet.Cell(1, 9).Value = "Beneficiary Email ID";
                    worksheet.Cell(1, 10).Value = "Remarks";
                    worksheet.Cell(1, 11).Value = "Custom Header – 1";
                    worksheet.Cell(1, 12).Value = "Custom Header – 2";
                    worksheet.Cell(1, 13).Value = "Custom Header – 3";
                    worksheet.Cell(1, 14).Value = "Custom Header – 4";
                    worksheet.Cell(1, 15).Value = "Custom Header – 5";

                    // Apply background color to the first row (light blue)
                    worksheet.Range("A1:O1").Style.Fill.BackgroundColor = firstHeaderColor;

                    // Increase the height of the first row (header) to make it taller
                    worksheet.Row(1).Height = 120; // Increased height for better spacing (from 100)

                    // Set font style for the first row (Calibri, font size 8 for Row 1)
                    worksheet.Range("A1:O1").Style.Font.FontName = "Calibri";
                    worksheet.Range("A1:O1").Style.Font.FontSize = 8;

                    // Center align the header text in both rows
                    worksheet.Range("A1:O1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Range("A1:O1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range("A1:O1").Style.Alignment.WrapText = true;  // Ensure text wraps

                    // Add headers to the second row with multi-line text
                    worksheet.Cell(2, 1).Value = "Enter beneficiary name.\r\nMANDATORY";
                    worksheet.Cell(2, 2).Value = "Enter beneficiary account \r\nnumber.\r\nThis can be IDFC FIRST Bank\r\naccount or other Bank account.\r\nMANDATORY";
                    worksheet.Cell(2, 3).Value = "Enter beneficiary bank\r\nIFSC code.Required only\r\nfor Inter Bank (NEFT/RTGS)\r\npayment.";
                    worksheet.Cell(2, 4).Value = "Enter payment type:\r\nIFT-Within Bank\r\npayment\r\nNEFT-inter-\r\nBank(NEFT)payment\r\nRTGS-inter-\r\nBank (RTGS) payment\r\nMANDATORY";
                    worksheet.Cell(2, 5).Value = "Enter debit account\r\nnumber.This should be Should\r\nIDFC FIRST Bank\r\naccount only.User\r\nshould have access to\r\ndo transactions on\r\nthis account";
                    worksheet.Cell(2, 6).Value = "Enter transaction\r\nvalue date.Should\r\n be today's date or\r\nfuture date.\r\nMANDATORY\r\nDD/MM/YYYY\r\nformat";
                    worksheet.Cell(2, 7).Value = "Enter payment\r\namount.\r\nMANDATORY";
                    worksheet.Cell(2, 8).Value = "Enter transaction\r\ncurrency. Should\r\nbe INR only.\r\nMANDATORY";
                    worksheet.Cell(2, 9).Value = "Enter beneficiary email Id\r\nOPTIONAL";
                    worksheet.Cell(2, 10).Value = "Enter remarks\r\nOPTIONAL";
                    worksheet.Cell(2, 11).Value = "Credit Advice:\r\n Enter Custom Info - 1.\r\nNote: Header label is editable\r\nin Row 1.\r\nOPTIONAL";
                    worksheet.Cell(2, 12).Value = "Credit Advice:\r\n Enter Custom Info - 2.\r\nNote: Header label is editable\r\nin Row 1.\r\nOPTIONAL";
                    worksheet.Cell(2, 13).Value = "Credit Advice:\r\n Enter Custom Info - 3.\r\nNote: Header label is editable\r\nin Row 1.\r\nOPTIONAL";
                    worksheet.Cell(2, 14).Value = "Credit Advice:\r\n Enter Custom Info - 4.\r\nNote: Header label is editable\r\nin Row 1.\r\nOPTIONAL";
                    worksheet.Cell(2, 15).Value = "Credit Advice:\r\n Enter Custom Info - 5.\r\nNote: Header label is editable\r\nin Row 1.\r\nOPTIONAL";

                    // Apply background color to the second row (light grey)
                    worksheet.Range("A2:O2").Style.Fill.BackgroundColor = secondHeaderColor;

                    // Increase the height for the second header row (explanation row) to prevent cut-off
                    worksheet.Row(2).Height = 160; // Increased height for more space (from 140)

                    // Set font style for the second row (Calibri, font size 8 for Row 2)
                    worksheet.Range("A2:O2").Style.Font.FontName = "Calibri";
                    worksheet.Range("A2:O2").Style.Font.FontSize = 8;

                    // Set the font to italic
                    worksheet.Range("A2:O2").Style.Font.Italic = true;

                    // Center align the second row text (for explanation)
                    worksheet.Range("A2:O2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Range("A2:O2").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    // Enable text wrapping for the second row
                    worksheet.Range("A2:O2").Style.Alignment.WrapText = true;

                    // Add data to the worksheet starting from row 3 (row 1 and 2 are headers)
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 3, 1).Value = list2[i].Name;
                        worksheet.Cell(i + 3, 1).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 2).Value = list2[i].Accountno;
                        worksheet.Cell(i + 3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(i + 3, 2).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 3).Value = list2[i].ifscCode;
                        worksheet.Cell(i + 3, 3).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 4).Value = "NEFT";  // Hardcoded value as "NEFT" for transaction type
                        worksheet.Cell(i + 3, 4).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 5).Value = "10174732634"; // Debit account number (hardcoded)
                        worksheet.Cell(i + 3, 5).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 6).Value = list2[i].Date; // Transaction Date formatted
                        worksheet.Cell(i + 3, 6).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 7).Value = list2[i].TotalTokenValue;
                        worksheet.Cell(i + 3, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        worksheet.Cell(i + 3, 7).Style.Font.SetFontSize(10);

                        worksheet.Cell(i + 3, 8).Value = "INR";  // Assuming the currency is INR
                        worksheet.Cell(i + 3, 8).Style.Font.SetFontSize(10);
                    }

                    // Apply some formatting: borders and auto-sizing columns
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    // Auto-adjust row heights based on content
                    worksheet.Rows().AdjustToContents(); // Auto-adjust row height

                    // Save the file to a memory stream
                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;

                    // Provide the file download to the user
                    var fileName = "BLKPAY.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                // Log the exception and redirect to an error page
                return RedirectToAction("Error", "Home");
            }
        }


        //-------------buy user servicess youtube , facebook , instagram ,amazon review , google review
        public IActionResult DashboardServices()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> list = new List<TaskMasterModel>();
            List<TaskMasterModel> userEnquiryCount = new List<TaskMasterModel>();
            List<TaskMasterModel> userEnquiryPending = new List<TaskMasterModel>();
            List<TaskMasterModel> userEnquiryCompleted = new List<TaskMasterModel>();
            List<TaskMasterModel> ddlList = new List<TaskMasterModel>();

            string userId = HttpContext.Session.GetString("UserID");
            if (!string.IsNullOrEmpty(userId))
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    con.Open();

                    // Get the dropdown list options
                    ddlList = con.Query<TaskMasterModel>("Nusp_buydasbord", null, commandType: CommandType.StoredProcedure).ToList();
                    TempData["TaskTypeList"] = new SelectList(ddlList, "Pacakageid", "Pacakagename");

                    // Get all user details
                    list = con.Query<TaskMasterModel>("GetUserAlldetailsDashboardAdmin", commandType: CommandType.StoredProcedure).ToList();
                    userEnquiryCount = list;  // Assuming this is all users
                    TempData["Count"] = userEnquiryCount.Count;

                    // Get pending services
                    userEnquiryPending = con.Query<TaskMasterModel>("Get_Pendingdigitalservices", commandType: CommandType.StoredProcedure).ToList();
                    TempData["Pending"] = userEnquiryPending.Count;

                    // Get completed services
                    userEnquiryCompleted = con.Query<TaskMasterModel>("Get_Completedservices", commandType: CommandType.StoredProcedure).ToList();
                    TempData["Completed"] = userEnquiryCompleted.Count;

                    model.list = list;
                }
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }

            return View(model);
        }

        //after drop down click
        public IActionResult DashboardBuyServices(string selectedValue)
        {
            TaskMasterModel model = new TaskMasterModel();

            if (!string.IsNullOrEmpty(selectedValue))
            {
                TempData["packageid"] = selectedValue;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PacakageStatus", selectedValue);

                    model.list = con.Query<TaskMasterModel>("GetUserDetalbuyDashboardAdmin", param, commandType: CommandType.StoredProcedure).ToList();
                }

                ViewBag.packageName = selectedValue;
                return PartialView("_DashboardServices", model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while fetching data: " + ex.Message;
                return PartialView("Error");
            }
        }


        //update buy services social media
        [HttpPost]
        public IActionResult DashboardServices(string Updateuserstatus, string id, TaskMasterModel model)
        {
            //if (string.IsNullOrEmpty(Admindiscussion) ||Convert.ToString(  model.Admindiscussion))
            //{
            //    return RedirectToAction("services", "UsaAdmin");
            //}

            int res;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Convert.ToInt32(id));
                param.Add("@Updateuserstatus", Updateuserstatus);
                res = con.Query<int>("Get_userServicesDiscussionservicess", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
            return RedirectToAction("DashboardServices", "UsaAdmin");
        }


        //delete records services social media page
        [HttpGet]
        public JsonResult TaskByDeletebuysocialServices(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetDeletesocialservices", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //Apprved Records User  servicess
        [HttpGet]
        public JsonResult TaskByApprovedscialmediaservices(string Id)
        {
            string result = "";
            int res = 3;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Convert.ToInt32(Id));
                    res = con.Query<int>("GetUpdateUsersocialservices", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            if (res == 0)
            {

                result = "1";
            }
            else
            {
                result = "2";
            }
            return Json(result);
        }

        //user query Export To Excell
        public async Task<IActionResult> ExporttoexcelTasksocialservices()
        {
            try
            {
                TaskMasterModel model = new TaskMasterModel();
                List<TaskMasterModel> list2 = new List<TaskMasterModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    try
                    {
                        list2 = (await con.QueryAsync<TaskMasterModel>("GetUserAlldetailsDashboardAdmin", commandType: CommandType.StoredProcedure)).ToList();
                        if (list2 != null && list2.Count > 0)
                        {
                            model.list = list2;
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Get_sp_digitalmarketingdiploma");
                    for (int row = worksheet.RowsUsed().Count(); row > 0; row--)
                    {
                        worksheet.Row(row).Delete();
                    }

                    // Add headers
                    worksheet.Cell(1, 1).Value = "Email ID";
                    worksheet.Cell(1, 2).Value = "Phone No";
                    worksheet.Cell(1, 3).Value = "PacaKage Name";
                    worksheet.Cell(1, 4).Value = "Date";
                    for (int i = 0; i < list2.Count; i++)
                    {
                        worksheet.Cell(i + 2, 1).Value = list2[i].LoginID;
                        worksheet.Cell(i + 2, 2).Value = list2[i].Phoneno;
                        worksheet.Cell(i + 2, 3).Value = list2[i].PacakageName;
                        worksheet.Cell(i + 2, 4).Value = list2[i].Date;
                    }

                    // Apply styling to all cells
                    worksheet.Cells().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Columns().AdjustToContents();

                    var stream = new MemoryStream();
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    var fileName = "SocialServices.xlsx";
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        //unaprove all youtube Comment
        public IActionResult UnApprovedTaskApplist(int? Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> PackageList = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");

            if (userid != "")
            {
                if (userid != null)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            //  param.Add("@regno", Convert.ToInt32(UserSession));
                            //param.Add("@Pacakgeid", 54);
                            list = con.Query<TaskModel>("get_app", null, commandType: CommandType.StoredProcedure).ToList();
                            TempData["Count"] = list.Count;
                        }
                    }
                    catch (Exception)
                    {

                    }
                    model.list = list;
                    return View(model);
                }
                else
                {
                    return RedirectToAction("Login", "UsaAdmin");
                }

            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }

        public IActionResult UnApprovedTaskListAffiliateregisterApp(int? Id)
        {
            // Model initialization
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("UserID");
            if (!string.IsNullOrEmpty(userid)) 
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@Pacakgeid", 54); 
                        list = con.Query<TaskModel>("NUSP_GetUnApproveTaskListForAdminApp", param, commandType: CommandType.StoredProcedure).ToList();
                        TempData["Count"] = list.Count;
                    }
                }
                catch (Exception ex)
                {                  
                    TempData["ErrorMessage"] = $"An error occurred while fetching the task list: {ex.Message}";
                }

                model.list = list;
                return View(model);
            }
            else
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
        }
    }
}

