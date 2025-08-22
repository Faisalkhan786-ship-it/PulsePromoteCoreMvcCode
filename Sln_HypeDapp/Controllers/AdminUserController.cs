using BussinessLogicLayer.UserModels;
using Dapper;
using DataAccessLayer.Repository;
using DNTCaptcha.Core;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Spreadsheet;
using Sln_HypeDapp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Sln_HypeDapp.Controllers
{
    public class AdminUserController : Controller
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
        public AdminUserController(IConfiguration config, IHostingEnvironment hostingEnvironment, IAdmin memberRepo, IWebHostEnvironment hostEnvironment)
        {
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _adminRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
        }



        public IActionResult ManageAdminUser(int id)
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            AdminUserModel model = new AdminUserModel();
            model.IsActive = true;
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", id);

                    if (id > 0)
                        model = con.Query<AdminUserModel>("usp_GetAdminUser", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    param = new DynamicParameters();
                    param.Add("@UserId", 0);
                    model.list = con.Query<AdminUserModel>("usp_GetAdminUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            return View(model);
        }

        public IActionResult UserPermission(int UserId)
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            UserPermissionModel model = new UserPermissionModel();
            model.IsActive = true;
            if (UserSession == null)
            {
                return RedirectToAction("Login", "UsaAdmin");
            }
            else
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", 0);
                    param.Add("@IsActive", 1);
                    model.listUser = con.Query<AdminUserModel>("usp_GetAdminUser", param, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.User = new SelectList(model.listUser, "UserID", "UserName");

                    //model.listFormType = con.Query<FormTypeModel>("usp_GetFormType", null, commandType: CommandType.StoredProcedure).ToList();
                    //ViewBag.FormType = new SelectList(model.listFormType, "FormId", "FormType");
                    param = new DynamicParameters();
                    if (UserId == 0)
                        param.Add("@UserID", 0);
                    else
                        param.Add("@UserID", UserId);
                    model.list = con.Query<UserPermissionModel>("usp_GetUserPermission", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult SaveUserPermission(IEnumerable<string> List, int UserId)
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            AdminUserModel obj = new AdminUserModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param;
                    param = new DynamicParameters();
                    param.Add("@UserID", Convert.ToInt32(UserId));
                    int j = con.Query<int>("usp_DeleteUserPermissionById", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                    foreach (var Item in List)
                    {
                        param = new DynamicParameters();
                        param.Add("@UserID", Convert.ToInt32(UserId));
                        param.Add("@ModuleId", Item.ToString());
                        param.Add("@CreatedBy", UserSession);
                        int i = con.Query<int>("usp_SaveUserPermission", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                    }

                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "";
            }
            return RedirectToAction("UserPermission");
        }

        [HttpPost]
        public IActionResult ManageAdminUser(AdminUserModel model)
        {
            string UserSession = HttpContext.Session.GetString("UserID");
            AdminUserModel obj = new AdminUserModel();
            model.Command = "Create";
            if (Convert.ToInt32(model.UserID) > 0)
                model.Command = "Update";
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserID", Convert.ToInt32(model.UserID));
                    param.Add("@UserName", model.UserName);
                    param.Add("@Password", model.Password);
                    param.Add("@Command", model.Command);
                    param.Add("@IsActive", model.IsActive);
                    //param.Add("@CreatedBy", UserSession);
                    TempData["Message"] = con.Query<string>("usp_SaveAdminUser", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "";
            }
            return RedirectToAction("ManageAdminUser");
        }
    }
}
