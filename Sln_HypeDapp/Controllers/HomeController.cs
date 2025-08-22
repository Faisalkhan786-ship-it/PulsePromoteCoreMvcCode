using BussinessLogicLayer.UserModels;
using Dapper;
using DataAccessLayer.Repository;
using DNTCaptcha.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sln_HypeDapp.Controllers
{
    public class HomeController : Controller
    {
        DataUtility objDUT = new DataUtility();
        Utility objUT = new Utility();
        private readonly IAccounts _memberRepo;
        private IHostingEnvironment _hostingEnvironment;
        private IConfiguration _config;
        private readonly IWebHostEnvironment webHostEnvironment;
        static string strConnectionString = DataAccess.GetConnection();
        long longSPRegNo = 0;
        private readonly ILogger<HomeController> _logger;
        private readonly IWebHostEnvironment _env;
        DataAccess dtcc = new DataAccess();
        public HomeController(IConfiguration config, IWebHostEnvironment env, IHostingEnvironment hostingEnvironment, IAccounts memberRepo, IWebHostEnvironment hostEnvironment)
        {
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _memberRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
            _env = env;
        }


        public IActionResult Index()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "index.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate, max-age=0";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "-1";
            Response.Cookies.Delete(".AspNetCore.Session");
            HttpContext.Session.Clear();
            return PhysicalFile(path, "text/html");
        }

        [Route("promote")]
        public IActionResult promote()
        {
            return View();
        }

        [Route("campaign")]
        public IActionResult campaign()
        {

            return View();
        }

        [Route("platform")]
        public IActionResult platform()
        {

            return View();
        }

        [Route("earn")]
        public IActionResult earn()
        {

            return View();
        }


        [Route("guide")]
        public IActionResult guide()
        {

            return View();
        }
        [Route("cookies")]
        public IActionResult cookies()
        {

            return View();
        }
        [Route("privacypolicy")]
        public IActionResult privacypolicy()
        {

            return View();
        }

        [Route("blog")]
        public IActionResult blog()
        {

            return View();
        }
        [Route("about")]
        public IActionResult about()
        {

            return View();
        }
        [Route("contact")]
        public IActionResult contact()
        {

            return View();
        }

        [Route("signin")]
        public IActionResult signin()
        {
            HttpContext.Session.Clear();
            return View();
        }

        public IActionResult You()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]

        public IActionResult signin(AccountModel model)
        {

            //if (Utility.checkSqlInjection(model.userid))
            //{
            //TempData["JavaScriptFunction"] = "ShowPopupSucess()";
            //TempData["Message"] = "Please enter correct userid.";
            //}
            //else
            //{

            //    AccountModel obj = new AccountModel();
            //    try
            //    {
            //        obj = _memberRepo.CheckUserLogin(model);

            //            if (obj != null)
            //            {
            //                HttpContext.Session.SetString("Name", obj.Name);
            //                HttpContext.Session.SetString("RLevel", obj.Rlevel);
            //                HttpContext.Session.SetString("MaxReg", obj.regno);
            //                HttpContext.Session.SetString("userlogin", obj.loginid);
            //                //HttpContext.Session.SetString("RefLink", obj.RefLink);
            //                //HttpContext.Session.SetString("uPhoto", obj.uPhoto);
            //                //HttpContext.Session.SetString("LLogin", obj.lastLogin);
            //                HttpContext.Session.SetString("uKid", obj.kid);
            //                //HttpContext.Session.SetString("sa", HttpContext.Session.GetString("MaxReg"));
            //                HttpContext.Session.SetString("RegNo", obj.regno);
            //                return RedirectToAction("Index", "Member");
            //            }
            //            else
            //            {
            //        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
            //        TempData["Message"] = "You Entered Wrong Credentials.";
            //            }



            //    }
            //    catch (Exception ex)
            //    {

            //    TempData["JavaScriptFunction"] = "ShowPopupSucess()";
            //    TempData["Message"] = "Server Error In Login,Pleas Try After Some Time.";
            //    }



            //}signuo

            return RedirectToAction("signin", "Home");
        }

        [HttpPost]
        public Result ValidateUser(AccountModel objRegisterRequest)
        {
            Result obj = new Result();

            //if (Utility.checkSqlInjection(objRegisterRequest.EmailId))
            //{
            //    obj.status = "failed";
            //    return obj;
            //}
            AccountModel model = new AccountModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@loginid", objRegisterRequest.EmailId);
                    param.Add("@Password", objRegisterRequest.Password);
                    model = con.Query<AccountModel>("Nusp_UserLogin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
                if (model != null)
                {

                    HttpContext.Session.SetString("EmailId", objRegisterRequest.EmailId);
                    HttpContext.Session.SetString("Mobile", model.Mobile);
                    HttpContext.Session.SetString("MaxReg", model.Id);
                    HttpContext.Session.SetString("RegNo", model.Id);
                    HttpContext.Session.SetString("Name", model.Name);

                    obj.status = "success";
                }
                else
                {
                    obj.status = "failed";
                    obj.message = "Invalid Credentials";
                }


            }
            catch (Exception ex)
            {
                obj.status = "failed";

                obj.message = ex.Message;

            }
            return obj;


        }


        [HttpPost]
        public Result GetSponserNameBySponserId(RegisterRequest objRegisterRequest)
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
        public Result ValidateUserByOTP(AccountModel objRegisterRequest)
        {
            Result obj = new Result();

            AccountModel model = new AccountModel();

            string completeOTP = "";

            string modStr1 = completeOTP.Insert(0, objRegisterRequest.firstltr);
            string modStr2 = modStr1.Insert(1, objRegisterRequest.secondltr);
            string modStr3 = modStr2.Insert(2, objRegisterRequest.thirdltr);
            string modStr4 = modStr3.Insert(3, objRegisterRequest.fourthltr);
            string modStr5 = modStr4.Insert(4, objRegisterRequest.fiftltr);
            string modStr6 = modStr5.Insert(5, objRegisterRequest.sixtltr);
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@otp", modStr6);

                    model = con.Query<AccountModel>("Nusp_UserLogin_EDeal_ByOTP", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
                if (model != null)
                {

                    HttpContext.Session.SetString("Mobile", model.Mobile);
                    HttpContext.Session.SetString("MaxReg", model.Id);
                    HttpContext.Session.SetString("RegNo", model.Id);
                    obj.status = "success";
                }
                else
                {
                    obj.status = "failed";
                    obj.message = "Invalid Credentials";
                }


            }
            catch (Exception ex)
            {
                obj.status = "failed";

                obj.message = ex.Message;

            }
            return obj;


        }

        [HttpPost]
        public Result ProcessToRecoverPassword(AccountModel objRegisterRequest)
        {
            Result obj = new Result();

            AccountModel model = new AccountModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@loginid", objRegisterRequest.EmailId);

                    model = con.Query<AccountModel>("NUSP_GetUserDetailsByLoginId", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
                if (model != null)
                {
                    TempData["Name"] = model.Name;
                    TempData["Email"] = model.Email;
                    TempData["Password"] = model.password;
                    SendUserPassword(model.Name, model.password, model.Email);
                    obj.status = "success";
                }
                else
                {
                    obj.status = "failed";
                }


            }
            catch (Exception ex)
            {
                obj.status = "failed";

            }



            return obj;


        }


        [HttpPost]
        public Result ProcessSendOtpForUserRegister(AccountModel objRegisterRequest)
        {
            Result obj = new Result();
            AccountModel model = new AccountModel();
            try
            {
                int result = 0;
                obj.status = "success";
                HttpContext.Session.SetString("EmailId", objRegisterRequest.EmailId);
                string otp = SendOtpForUserRegistration(objRegisterRequest.EmailId);
                obj.message = otp;
            }
            catch (Exception ex)
            {
            }
            return obj;
        }

        //public ActionResult Logout()
        //{

        //    HttpContext.Session.Remove("UserID");
        //    HttpContext.Session.Remove("UserName");
        //    HttpContext.Session.Remove("*");
        //    HttpContext.Session.Clear();
        //    return RedirectToAction("Logout", "Home");

        //}
        [Route("signup")]
        public IActionResult signup()
        {
            List<AccountModel> DDlList = new List<AccountModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //  param.Add("@regno", UserSession);
                    //DDlList = con.Query<AccountModel>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                    //ViewBag.CountryList = new SelectList(DDlList, "CountryId", "CountryName");


                    // Retrieve the data from the database
                    DDlList = con.Query<AccountModel>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                    // Create a SelectList with the retrieved data
                    SelectList selectList = new SelectList(DDlList, "CountryId", "CountryName");

                    // Find the default item "Instagram Follow" and set it as the selected item
                    SelectListItem defaultItem = selectList.FirstOrDefault(item => item.Text == "India (+91)");
                    if (defaultItem != null)
                    {
                        defaultItem.Selected = true;
                    }

                    // Store the SelectList in TempData
                    TempData["TaskTypeList"] = selectList;


                    //state
                    DDlList = con.Query<AccountModel>("nusp_state", null, commandType: CommandType.StoredProcedure).ToList();
                    SelectList selectListState = new SelectList(DDlList, "SID", "StateName");
                    TempData["TaskTypeListState"] = selectListState;

                    ////City
                    //DDlList = con.Query<AccountModel>("nusp_all_cities", null, commandType: CommandType.StoredProcedure).ToList();
                    //SelectList selectListcity = new SelectList(DDlList, "city_code", "city_name");
                    //TempData["TaskTypeListcity"] = selectListcity;
                }
            }
            catch (Exception ex)
            {
            }
            return View();
        }

        [HttpPost]
        public Result UserRegistration(AccountModel objRegisterRequest)
        {
            Result obj = new Result();
            try
            {
                if (HttpContext.Session.GetString("OTP") != null)
                {
                    if (objRegisterRequest.otp != HttpContext.Session.GetString("OTP"))
                    {
                        obj.status = "failed";
                        obj.message = "Please enter correct OTP.";
                        return obj;
                    }
                }

                if (Utility.checkSqlInjection(objRegisterRequest.MobileNo))
                {
                    obj.status = "failed";
                    obj.message = "Invalid mobile number format.";
                    return obj;
                }

                if (string.IsNullOrEmpty(objRegisterRequest.Name))
                {
                    obj.status = "failed";
                    obj.message = "Name is required.";
                    return obj;
                }

                if (string.IsNullOrEmpty(objRegisterRequest.CountryId))
                {
                    obj.status = "failed";
                    obj.message = "Country ID is required.";
                    return obj;
                }

                string query = $"NUSP_Userregistration '{objRegisterRequest.MobileNo}'," +
                    $" '{objRegisterRequest.Password}', '{objRegisterRequest.EmailId}'," +
                    $" '{objRegisterRequest.Name}', {Convert.ToInt32(objRegisterRequest.CountryId)}," +
                    $" '{objRegisterRequest.SocialMediaLink}', {Convert.ToInt32(objRegisterRequest.SID)}," +
                    $" '{objRegisterRequest.City}', '{objRegisterRequest.SponserId}'";

                string result1 = Convert.ToString(objDUT.GetScalar(query));

                HttpContext.Session.SetString("OTP", "");

                if (int.TryParse(result1, out int userId) && userId > 0)
                {
                    obj.status = "success";
                    obj.remark = result1;
                    TempData["Registeredreg"] = result1;
                    obj.message = "Registered user successfully.";
                }
                else
                {
                    obj.status = "failed";
                    obj.remark = result1;
                    obj.message = "User already registered.";
                }
            }
            catch (Exception ex)
            {
                obj.status = "failed";
                obj.remark = "0";
                obj.message = ex.Message;
            }
            return obj;
        }

        //    [HttpPost]
        //    public Result UserRegistration(AccountModel objRegisterRequest)
        //    {
        //        Result obj = new Result();
        //        try
        //        {
        //            if (HttpContext.Session.GetString("OTP") != null)
        //            {
        //                if (objRegisterRequest.otp != HttpContext.Session.GetString("OTP"))
        //                {
        //                    obj.status = "failed";
        //                    obj.message = "Please enter correct otp.";
        //                    return obj;
        //                }
        //            }

        //            if (Utility.checkSqlInjection(objRegisterRequest.MobileNo))
        //            {
        //                obj.status = "failed";
        //                return obj;
        //            }


        //            if (String.IsNullOrEmpty(objRegisterRequest.Name))
        //            {
        //                obj.status = "failed";
        //                return obj;
        //            }

        //            if (String.IsNullOrEmpty(objRegisterRequest.CountryId))
        //            {
        //                obj.status = "failed";
        //                return obj;
        //            }
        //            string result1 = Convert.ToString(objDUT.GetScalar("NUSP_Userregistration '"
        //+ objRegisterRequest.MobileNo + "', '"
        //+ objRegisterRequest.Password + "', '"
        //+ objRegisterRequest.EmailId + "', '"
        //+ objRegisterRequest.Name + "', "
        //+ Convert.ToInt32(objRegisterRequest.CountryId) + ", '"
        //+ objRegisterRequest.SocialMediaLink + "', "
        //+ Convert.ToInt32(objRegisterRequest.SID) + ", "
        //+ objRegisterRequest.City + "', '"
        //+ objRegisterRequest.SponserId + "'"));

        //            //string result1 = Convert.ToString(objDUT.GetScalar("NUSP_Userregistration '" + objRegisterRequest.MobileNo + "','" + objRegisterRequest.Password + "','" + objRegisterRequest.EmailId + "','" + objRegisterRequest.Name + "'," + Convert.ToInt32(objRegisterRequest.CountryId) + ",'" + objRegisterRequest.SocialMediaLink + ",'" + Convert.ToInt32(objRegisterRequest.SID) + ",'" + Convert.ToInt32(objRegisterRequest.city_code) + ",'" + objRegisterRequest.SponserId + "'"));
        //            HttpContext.Session.SetString("OTP", "");
        //            if (Convert.ToInt32(result1) > 0)
        //            {
        //                obj.status = "success";
        //                obj.remark = result1;
        //                TempData["Registeredreg"] = result1;
        //                obj.message = "Register user successfully.";
        //            }
        //            else
        //            {
        //                obj.status = "failed";
        //                obj.remark = result1;
        //                obj.message = "User already registered";
        //            }


        //        }
        //        catch (Exception ex)
        //        {
        //            obj.status = "failed";
        //            obj.remark = "0";
        //            obj.message = ex.Message;

        //        }
        //        return obj;
        //    }
        [Route("RecoverPassword")]
        public IActionResult RecoverPassword()
        {

            string UserSession = HttpContext.Session.GetString("MaxRegA");
            SwapWalletStatementModel model = new SwapWalletStatementModel();
            SwapWalletStatementModel paramObj = new SwapWalletStatementModel();

            //if (UserSession == null)
            //{
            //    return RedirectToAction("Register", "Home");
            //}
            //else
            //{
            //    try
            //    {


            //    }
            //    catch (Exception ex)
            //    {
            //    }
            //}



            return View();
        }

        //public IActionResult Welcomeletter()
        //{

        //    //if (TempData["Registeredreg"] != null)
        //    //{
        //        AccountModel model = new AccountModel();
        //        try
        //        {
        //            using (SqlConnection con = new SqlConnection(strConnectionString))
        //            {
        //                if (con.State == ConnectionState.Closed)
        //                    con.Open();
        //                DynamicParameters param = new DynamicParameters();
        //                param.Add("@loginid", Convert.ToInt32(TempData["Registeredreg"]));

        //                model = con.Query<AccountModel>("NUSP_GetUserDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

        //            }
        //            if (model != null)
        //            {
        //                TempData["Name"] = model.Name;
        //                TempData["Email"] = model.Email;
        //                TempData["Password"] = model.password;
        //                SendWelcomeEmailOnRegistration(model.Name, model.password, model.Email);

        //            }


        //        }
        //        catch (Exception ex)
        //        {


        //        }
        //        return View();
        //    //}
        //    //else
        //    //{
        //    //    return RedirectToAction("signin", "Home");
        //    //}
        //}

        public IActionResult Welcomeletter2()
        {

            //if (TempData["Registeredreg"] != null)
            //{
            AccountModel model = new AccountModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@loginid", Convert.ToInt32(TempData["Registeredreg"]));
                    model = con.Query<AccountModel>("NUSP_GetUserDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
                if (model != null)
                {
                    TempData["Name"] = model.Name;
                    TempData["Email"] = model.Email;
                    TempData["Password"] = model.password;
                    SendWelcomeEmailOnRegistration(model.Name, model.password, model.Email);

                }


            }
            catch (Exception ex)
            {


            }
            return View();
            //}
            //else
            //{
            //    return RedirectToAction("signin", "Home");
            //}
        }


        public void SendUserPassword(string name, string password, string emailid)
        {

            string EmailID = emailid.Trim();
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("<div style='text-align: center;  font-family: sans-serif; padding:20px 0'>");
                html.Append("<div id='container2' style='padding-top: 0px; padding-bottom: 1px; background-color: #1d2127; width: 500px; margin: 0 auto;'>");
                html.Append("<img id='lonelyheart' src='http://localhost:17124/Website/assets/img/logo.png' style='display: block; margin: 0 auto 20px auto; width: 148px; margin-top: 40px; padding-top: 25px' />");
                html.Append("</div>");
                html.Append("<div id='container' style='box-sizing: border-box;padding: 60px 20px 30px;border:1px solid #000; background-color: #FFF; width: 500px; margin: 0 auto;'>");
                html.Append("<p> Hi " + name + "</p>");
                html.Append("<p>Welcome to Pulse Promote . Your loginid id " + emailid + " & <br /> Password is :  " + password + "<br /> </p>");
                html.Append("<p style='text-align:center;'><br /><br /><strong>Regards</strong>Team Pulse Promote. <br /><br /></p>");
                html.Append("</div>");
                html.Append("</div>");

                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");

                bool result = dtcc.SendEmailCommon(EmailID, "Recover Password ", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }

        }

        public void SendWelcomeEmailOnRegistration(string name, string password, string emailid)
        {

            string EmailID = emailid.Trim();
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("<div style='text-align: center;  font-family: sans-serif; padding:20px 0'>");
                html.Append("<div id='container2' style='padding-top: 0px; padding-bottom: 1px; background-color: #1d2127; width: 500px; margin: 0 auto;'>");
                html.Append("<img id='lonelyheart' src='http://localhost:17124/Website/assets/img/logo.png' style='display: block; margin: 0 auto 20px auto; width: 148px; margin-top: 40px; padding-top: 25px' />");
                html.Append("</div>");
                html.Append("<div id='container' style='box-sizing: border-box;padding: 60px 20px 30px;border:1px solid #000; background-color: #FFF; width: 500px; margin: 0 auto;'>");
                html.Append("<p> Hi " + name + "</p>");
                html.Append("<p>Welcome to the our family Pulse Promote. Just before you can access your  account , your loginid id " + emailid + " & <br /> Password is :  " + password + "<br /> </p>");
                html.Append("<p style='text-align:center;'><br /><br /><strong>Regards</strong>Team Pulse Promote <br /><br /></p>");
                html.Append("</div>");
                html.Append("</div>");

                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");

                bool result = dtcc.SendEmailCommon(EmailID, "Pulse Promote Joining Email ", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }

        }

        public void clearSession()
        {
            HttpContext.Session.Clear();

        }

        public void FillAllLebels()
        {
            try
            {
                string strMaxReg = HttpContext.Session.GetString("MaxRegA");
                string strSqlMaxRegDetails = "spGetUserInfo " + strMaxReg + "";
                DataTable dtRegDetails = objDUT.GetDataTable(strSqlMaxRegDetails);
                //*************************************************************************
                string name = dtRegDetails.Rows[0]["title"].ToString() + " " + dtRegDetails.Rows[0]["Fname"].ToString() + " " + dtRegDetails.Rows[0]["Lname"].ToString();
                ViewBag.Name = name;
                ViewBag.loginid = dtRegDetails.Rows[0]["loginid"].ToString();
                ViewBag.firstPassword = dtRegDetails.Rows[0]["firstPassword"].ToString();



                // if (dtRegDetails.Rows[0]["mobile"].ToString() != "")
                // {
                // string message = "Dear " + name + ' ' + dtRegDetails.Rows[0]["lName"].ToString() + " Welcome to Hypenext.io Your Login ID is " + dtRegDetails.Rows[0]["loginid"].ToString() + " and password is " + dtRegDetails.Rows[0]["firstpassword"].ToString() + " For more info https://Hypenext.io/";
                // SMSSendsms(dtRegDetails.Rows[0]["mobile"].ToString(), message);
                //  }
                //email
                //sendJoiningEmail(strMaxReg, name, lbluserid.Text, dtRegDetails.Rows[0]["emailid"].ToString(), lblpass.Text);


            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }
        }

        [HttpPost]
        public Result GetCountryCodeByCountryId(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            string CountryCode = "";
            try
            {
                CountryCode = Convert.ToString(objDUT.GetScalar("MUsp_GetCountryCodeByCountryId '" + objRegisterRequest.RAddress.Trim() + "'"));

                if (CountryCode != null)
                {
                    obj.status = "success";
                    obj.message = CountryCode;
                }
                else
                {
                    CountryCode = "0";
                    obj.status = "success";
                    obj.message = CountryCode;
                }


            }

            catch (Exception)
            {
                obj.status = "success";
                obj.message = "0";
                return obj;
            }
            return obj;
        }

        //[HttpPost]
        //public Result GetSponserNameBySponserId(RegisterRequest objRegisterRequest)
        //{

        //    Result obj = new Result();
        //    string SponserName = "";
        //    try
        //    {
        //        if (objRegisterRequest.RAddress != null)
        //        {
        //            SponserName = Convert.ToString(objDUT.GetScalar("MUSP_spGetUserNameByLoginid '" + objRegisterRequest.RAddress.Trim() + "'"));

        //        }
        //        else
        //        {

        //        }


        //        obj.status = "success";
        //        obj.message = SponserName;


        //    }

        //    catch (Exception)
        //    {
        //        obj.status = "success";
        //        obj.message = "SponserId does not exists.";
        //        return obj;
        //    }
        //    return obj;
        //}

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



            public string reqId { get; set; }


        }

        public class Result
        {
            public string status { get; set; }
            public string message { get; set; }
            public string remark { get; set; }

        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult loginbyotp()
        {
            return View();
        }
        public IActionResult checkout()
        {
            return View();
        }
        public IActionResult coupondetails()
        {
            return View();
        }

        public IActionResult Deals()
        {
            return View();
        }
        public IActionResult OTP()
        {

            Result obj = new Result();
            string CountryCode = "";
            try
            {
                string emailaddress = HttpContext.Session.GetString("EmailId");
                // SendOtpForAdminLogin(emailaddress);


                //if (CountryCode != null)
                //{
                //    obj.status = "success";
                //    obj.message = CountryCode;
                //}
                //else
                //{
                //    CountryCode = "0";
                //    obj.status = "success";
                //    obj.message = CountryCode;
                //}


            }

            catch (Exception)
            {

            }


            return View();
        }


        public string SendOtpForUserRegistration(string emailid)
        {
            string OTP = "0";
            Result obj = new Result();
            try
            {
                TempData["OTP"] = RandomString();
                OTP = TempData["OTP"].ToString();

                HttpContext.Session.SetString("OTP", TempData["OTP"].ToString());

                ViewBag.OTP = OTP;


                SendOtpEmailForUserRegistration(OTP, emailid);


            }
            catch { }

            return OTP;
        }


        public void SendOtpEmailForUserRegistration(string otp, string emailid)
        {
            string Name = "Pulse Promote User";
            string EmailID = emailid.Trim();
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("Hello " + Name + "<br/><br/>");
                html.Append("OTP Code For  Registration  Is " + otp + "<br/><br/>");

                html.Append("This OTP will be valid for next 5 minute.  <br/><br/>");
                html.Append("If you have not requested otp for the registration ,please contact immediately support department.");
                html.Append("<br/>");
                html.Append("<br/>");

                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");
                //end body SendEmailCommonForAdminLogin  dtcc.SendEmailCommonForAdminLogin_API
                bool result = dtcc.SendEmailCommon(EmailID, "OTP For Pulse Promote Registration", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }

        }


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
        public IActionResult shoppingcart()
        {
            return View();
        }

        public IActionResult coupons()
        {
            return View();
        }
        [Route("faq")]
        public IActionResult faq()
        {
            return View();
        }
        [Route("privacy")]
        public IActionResult privacy()
        {
            return View();
        }
        [Route("terms")]
        public IActionResult terms()
        {
            return View();
        }
        public IActionResult thanks()
        {
            if (TempData["Registeredreg"] != null)
            {
                AccountModel model = new AccountModel();
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@loginid", Convert.ToInt32(TempData["Registeredreg"]));
                        model = con.Query<AccountModel>("NUSP_GetUserDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                    if (model != null)
                    {
                        TempData["Name"] = model.Name;
                        TempData["Email"] = model.Email;
                        TempData["Password"] = model.password;
                    }
                }
                catch (Exception ex)
                {

                }
                return View();
            }
            else
            {
                return RedirectToAction("signin", "Home");
            }
        }

        public IActionResult DealDetails()
        {
            return View();
        }

        public IActionResult Login()
        {
            return RedirectToAction("signin", "Home");
        }



        [HttpPost]
        public Result ProcessSendOtpForUserinfluencer(AccountModel objRegisterRequest)
        {
            Result obj = new Result();
            AccountModel model = new AccountModel();
            try
            {
                int result = 0;
                obj.status = "success";
                HttpContext.Session.SetString("EmailId", objRegisterRequest.EmailId);
                string otp = SendOtpForUserInfluencer(objRegisterRequest.EmailId);
                obj.message = otp;
            }
            catch (Exception ex)
            {
            }
            return obj;
        }

        public string SendOtpForUserInfluencer(string emailid)
        {
            string OTP = "0";
            Result obj = new Result();
            try
            {
                TempData["OTP"] = RandomString();
                OTP = TempData["OTP"].ToString();
                HttpContext.Session.SetString("OTP", TempData["OTP"].ToString());
                ViewBag.OTP = OTP;
                SendOtpEmailForUserInfluencer(OTP, emailid);
            }
            catch { }

            return OTP;
        }

        public void SendOtpEmailForUserInfluencer(string otp, string emailid)
        {
            string Name = "Pulse Promote User";
            string EmailID = emailid.Trim();
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("Hello " + Name + "<br/><br/>");
                html.Append("OTP Code For  Influencer  Is " + otp + "<br/><br/>");

                html.Append("This OTP will be valid for next 5 minute.  <br/><br/>");
                html.Append("If you have not requested otp for the Influencer ,please contact immediately support department.");
                html.Append("<br/>");
                html.Append("<br/>");

                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");
                //end body SendEmailCommonForAdminLogin  dtcc.SendEmailCommonForAdminLogin_API
                bool result = dtcc.SendEmailCommon(EmailID, "OTP For Pulse Promote Influencer", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }

        }
        
    }
}
