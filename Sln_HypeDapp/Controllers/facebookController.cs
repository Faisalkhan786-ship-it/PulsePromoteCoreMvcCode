using DataAccessLayer.Repository;
using Google.Apis.YouTube.v3;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using BussinessLogicLayer.UserModels;
using Dapper;
using Google.Apis.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using static Sln_HypeDapp.Controllers.InstagramController;
using Newtonsoft.Json.Linq;

namespace Sln_HypeDapp.Controllers
{
    public class facebookController : Controller
    {
        private readonly IAccounts _memberRepo;
        private IHostingEnvironment _hostingEnvironment;
        private IConfiguration _config;
        private readonly IWebHostEnvironment webHostEnvironment;
        static string strConnectionString = DataAccess.GetConnection();
        static string strConnectionString2 = DataAccess.GetConnection2();
        static string strConnectionString3 = DataAccess.GetConnection3();
        DataUtility objDUT = new DataUtility();
        int i, j;
        Utility objUT = new Utility();
        int result1;
        int payid, randomnoforrec = 0;
        long lngRegNo, ulngRegNo;
        double avalablebalance = 0;
        Utility oUtility = new Utility();
        double Amount;
        int autowitdstatus = 0;
        SqlCommand cmd;
        long lngIntroRegNo;
        DataAccess dtcc = new DataAccess();
        private readonly YouTubeService _youTubeService;
        private readonly IWebHostEnvironment _env;

        public facebookController(IConfiguration config, IWebHostEnvironment env, IHostingEnvironment hostingEnvironment, IAccounts memberRepo, IWebHostEnvironment hostEnvironment, YouTubeService youTubeService)
        {
            _env = env;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _memberRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }


        //-----------------------------------------------------Facebook Page ke Follows ke Actions

        //fb Follows page load
        [Route("facebook/page-follow")]
        public IActionResult facebookpagefollow()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open(); 

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "FbPageFollow");
                tasklistAdsCon = con.Query<ContentModel>("Get_ContentCategry", param, commandType: CommandType.StoredProcedure).ToList();

                if (tasklistAdsCon.Count > 0)
                {
                    ContentModel content = tasklistAdsCon[0];
                    string SocialImage = content.SocialImage;
                    ViewBag.SocialImage = SocialImage;

                    string Content1 = content.Content1;
                    ViewBag.Content1 = Content1;
                    string Content2 = content.Content2;
                    ViewBag.Content2 = Content2;
                    string Content3 = content.Content3;
                    ViewBag.Content3 = Content3;
                    string Content4 = content.Content4;
                    ViewBag.Content4 = Content4;
                    string Content5 = content.Content5;
                    ViewBag.Content5 = Content5;
                    string Content6 = content.Content6;
                    ViewBag.Content6 = Content6;
                    string Content7 = content.Content7;
                    ViewBag.Content7 = Content7;
                    string Content8 = content.Content8;
                    ViewBag.Content8 = Content8;
                    string Content9 = content.Content9;
                    ViewBag.Content9 = Content9;
                    string Content10 = content.Content10;
                    ViewBag.Content10 = Content10;
                    string Content11 = content.Content11;
                    ViewBag.Content11 = Content11;
                    string Content12 = content.Content12;
                    ViewBag.Content12 = Content12;

                    string ContentHeading1 = content.ContentHeading1;
                    ViewBag.ContentHeading1 = ContentHeading1;
                    string ContentHeading2 = content.ContentHeading2;
                    ViewBag.ContentHeading2 = ContentHeading2;
                    string ContentHeading3 = content.ContentHeading3;
                    ViewBag.ContentHeading3 = ContentHeading3;
                    string ContentHeading4 = content.ContentHeading4;
                    ViewBag.ContentHeading4 = ContentHeading4;
                    string ContentHeading5 = content.ContentHeading5;
                    ViewBag.ContentHeading5 = ContentHeading5;
                    string ContentHeading6 = content.ContentHeading6;
                    ViewBag.ContentHeading6 = ContentHeading6;
                    string ContentHeading7 = content.ContentHeading7;
                    ViewBag.ContentHeading7 = ContentHeading7;
                    string ContentHeading8 = content.ContentHeading8;
                    ViewBag.ContentHeading8 = ContentHeading8;
                    string ContentHeading9 = content.ContentHeading9;
                    ViewBag.ContentHeading9 = ContentHeading9;
                    string ContentHeading10 = content.ContentHeading10;
                    ViewBag.ContentHeading10 = ContentHeading10;
                    string ContentHeading11 = content.ContentHeading11;
                    ViewBag.ContentHeading11 = ContentHeading11;
                    string ContentHeading12 = content.ContentHeading12;
                    ViewBag.ContentHeading12 = ContentHeading12;
                    string ContentHeading13 = content.ContentHeading13;
                    ViewBag.ContentHeading13 = ContentHeading13;
                    string ContentHeading14 = content.ContentHeading14;
                    ViewBag.ContentHeading14 = ContentHeading14;
                }
                else
                {
                    ViewBag.hideshowbutton = 0;
                }
            }
            //Facebook page Follows Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 37);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Facebook page Follows Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 37);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }


            //pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 8);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 8);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            //}
            return View(model);

        }

        //facebook page Follows count apis
        public string CallGetRateApiFacebookPageFollow(string videoid)
        {
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();
            string LikeCount = "0";
            if (videoid == "EmiliaAfet")
            {
                //string pageId = "kyamazakhaiyar";
                //string pageId = "faisalkhan7037959312";
                string accessToken = "EAAJVeger5bYBO46ZBTPBR6x76ZCfYfDlaFY7ahB4DcQoGdG9uk9ZBKNmC3xbV748BBFnEWlrVxjkRwXZAc5U3Wqp6iLhgmVrbfBAmHMxzC6FTouoPJ0zQxZBfr3TW3vKNqWxYvAlxdWQNgHShWpPTkVJdz6Oyh3bA3knoacEQSq1WkO98TMI8tFMZD";
                // Facebook Graph API URL to fetch followers count
                string apiUrl = $"https://graph.facebook.com/v12.0/{videoid}?fields=followers_count&access_token={accessToken}";
                HttpClient _httpClient = new HttpClient();
                try
                {
                    WebClient client = new WebClient();
                    HttpResponseMessage response = _httpClient.GetAsync(apiUrl).Result;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    string json = response.Content.ReadAsStringAsync().Result;
                    dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                    long followersCount = data.followers_count;
                    LikeCount = Convert.ToString(followersCount);
                }
                catch (Exception ex)
                {
                    LikeCount = "0";
                }
            }
            else
            {
                string accessToken = "EAAUn0Ew12i8BOZBvOyKjDLJGtIzLWeFT8MRuWGRMm9ld16sHFZBK1t22bs2Xj7Nsk5O3DpZAgMGKY4EvZCfitxzD8KkxIfUk6B3JShl8RQ7Sz7ggObeZBf8VMFcb88skQdvkVO7AsE5RkoYWbAqyQr9P91GqV7kvGaYXRXiVHVxz0yxcYaRpYx6UZD";
                // Facebook Graph API URL to fetch followers count
                string apiUrl = $"https://graph.facebook.com/v12.0/{videoid}?fields=followers_count&access_token={accessToken}";
                HttpClient _httpClient = new HttpClient();
                try
                {
                    WebClient client = new WebClient();
                    HttpResponseMessage response = _httpClient.GetAsync(apiUrl).Result;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    string json = response.Content.ReadAsStringAsync().Result;
                    dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                    long followersCount = data.followers_count;
                    LikeCount = Convert.ToString(followersCount);
                }
                catch (Exception ex)
                {
                    LikeCount = "0";
                }
            }
            return LikeCount;
        }

        //update facebook page Follows 
        [HttpPost]
        public async Task<Result> UpdateLikePointsFacebookPageFollow(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                try
                {
                    //string mac = GetClientMAC(GetIPAddress());
                    //string clientIpAddress = GetIPAddress();
                    string OldLikeCount = "0";
                    string NewLikeCount = "0";
                    if (HttpContext.Session.GetString("likeCount") != null)
                    {
                        OldLikeCount = HttpContext.Session.GetString("likeCount");
                        NewLikeCount = CallGetRateApiFacebookPageFollow(objRegisterRequest.videoid);
                        //if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
                        //{
                        //string localIp = abc();
                        string UserSession = HttpContext.Session.GetString("RegNo");
                        SqlParameter[] arrParam = new SqlParameter[9];

                        arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                        arrParam[0].Value = Convert.ToInt32(UserSession);

                        arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                        arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                        arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                        arrParam[2].Value = HttpContext.Session.GetString("VideoURL");

                        arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 1000);
                        arrParam[3].Value = 1;

                        arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 1000);
                        arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                        arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 1000);
                        arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");
                        arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                        arrParam[6].Value = "";
                        arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                        arrParam[7].Value = "";

                        arrParam[8] = new SqlParameter("@intResult", SqlDbType.Int);
                        arrParam[8].Direction = ParameterDirection.Output;

                        int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                        if (res > 0)
                        {
                            TempData["Message"] = "Your points for video like generated successfully.";

                        }
                        else
                        {
                            TempData["Message"] = "Server error in generate points for video like ,Please contact to admin..";
                        }
                        //}
                        //else
                        //{
                        //    TempData["Message"] = "Please complete video like process.";
                        //}
                    }
                    else
                    {
                        TempData["Message"] = "Please complete video like process.";
                    }

                    HttpContext.Session.SetString("ActionType", "");

                    HttpContext.Session.SetString("VideoURL", "");

                    HttpContext.Session.SetString("VideoId", "");

                    HttpContext.Session.SetString("PackageId", "");

                    HttpContext.Session.SetString("TaskId", "");

                    HttpContext.Session.SetString("AssigneeId", "");
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Please try again.";

                }
            }
            catch (Exception)
            {
                TempData["Message"] = "Please try again.";
            }
            return obj;
        }

        //return records
        [HttpPost]
        public async Task<Result> FacebookPageFollowInitiaizationpage(RegisterRequest objRegisterRequest)
        {

            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                try
                {
                    string likeCount = CallGetRateApiFacebookPageFollow(objRegisterRequest.videoid);
                    HttpContext.Session.SetString("likeCount", likeCount);
                    obj.status = "success";
                    obj.message = likeCount;
                }
                catch (Exception ex)
                {
                    obj.status = "success";
                    obj.message = "0";
                }
            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "0";

            }
            return obj;
        }


        //----------------------------------------------------------Facebook Page Likes ke  ke Actions
        //fb  page like 
        [Route("facebook/page-like")]
        public IActionResult facebookpagelike()
        {
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "FbPageLike");
                tasklistAdsCon = con.Query<ContentModel>("Get_ContentCategry", param, commandType: CommandType.StoredProcedure).ToList();

                if (tasklistAdsCon.Count > 0)
                {
                    ContentModel content = tasklistAdsCon[0];
                    string SocialImage = content.SocialImage;
                    ViewBag.SocialImage = SocialImage;


                    string Content1 = content.Content1;
                    ViewBag.Content1 = Content1;
                    string Content2 = content.Content2;
                    ViewBag.Content2 = Content2;
                    string Content3 = content.Content3;
                    ViewBag.Content3 = Content3;
                    string Content4 = content.Content4;
                    ViewBag.Content4 = Content4;
                    string Content5 = content.Content5;
                    ViewBag.Content5 = Content5;
                    string Content6 = content.Content6;
                    ViewBag.Content6 = Content6;
                    string Content7 = content.Content7;
                    ViewBag.Content7 = Content7;
                    string Content8 = content.Content8;
                    ViewBag.Content8 = Content8;
                    string Content9 = content.Content9;
                    ViewBag.Content9 = Content9;
                    string Content10 = content.Content10;
                    ViewBag.Content10 = Content10;
                    string Content11 = content.Content11;
                    ViewBag.Content11 = Content11;
                    string Content12 = content.Content12;
                    ViewBag.Content12 = Content12;

                    string ContentHeading1 = content.ContentHeading1;
                    ViewBag.ContentHeading1 = ContentHeading1;
                    string ContentHeading2 = content.ContentHeading2;
                    ViewBag.ContentHeading2 = ContentHeading2;
                    string ContentHeading3 = content.ContentHeading3;
                    ViewBag.ContentHeading3 = ContentHeading3;
                    string ContentHeading4 = content.ContentHeading4;
                    ViewBag.ContentHeading4 = ContentHeading4;
                    string ContentHeading5 = content.ContentHeading5;
                    ViewBag.ContentHeading5 = ContentHeading5;
                    string ContentHeading6 = content.ContentHeading6;
                    ViewBag.ContentHeading6 = ContentHeading6;
                    string ContentHeading7 = content.ContentHeading7;
                    ViewBag.ContentHeading7 = ContentHeading7;
                    string ContentHeading8 = content.ContentHeading8;
                    ViewBag.ContentHeading8 = ContentHeading8;
                    string ContentHeading9 = content.ContentHeading9;
                    ViewBag.ContentHeading9 = ContentHeading9;
                    string ContentHeading10 = content.ContentHeading10;
                    ViewBag.ContentHeading10 = ContentHeading10;
                    string ContentHeading11 = content.ContentHeading11;
                    ViewBag.ContentHeading11 = ContentHeading11;
                    string ContentHeading12 = content.ContentHeading12;
                    ViewBag.ContentHeading12 = ContentHeading12;
                    string ContentHeading13 = content.ContentHeading13;
                    ViewBag.ContentHeading13 = ContentHeading13;
                    string ContentHeading14 = content.ContentHeading14;
                    ViewBag.ContentHeading14 = ContentHeading14;
                }
                else
                {
                    ViewBag.hideshowbutton = 0;
                }
            }
            //Facebook page like Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 38);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Facebook page like Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 38);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 2);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 2);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            //}

            return View(model);

        }

        //facebook page like count apis
        public string CallGetRateApiFacebookpage(string videoid, string FbPagelikeAccessToke)
        {
            string LikeCount = "0";
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();
            try
            {
                //string accessToken = "EAAJVeger5bYBO46ZBTPBR6x76ZCfYfDlaFY7ahB4DcQoGdG9uk9ZBKNmC3xbV748BBFnEWlrVxjkRwXZAc5U3Wqp6iLhgmVrbfBAmHMxzC6FTouoPJ0zQxZBfr3TW3vKNqWxYvAlxdWQNgHShWpPTkVJdz6Oyh3bA3knoacEQSq1WkO98TMI8tFMZD";
                string apiUrl = $"https://graph.facebook.com/v12.0/{videoid}?fields=fan_count&access_token={FbPagelikeAccessToke}";
                HttpClient _httpClient = new HttpClient();
                WebClient client = new WebClient();
                HttpResponseMessage response = _httpClient.GetAsync(apiUrl).Result;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string json = response.Content.ReadAsStringAsync().Result;
                dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                long likeCounts = data.fan_count;
                LikeCount = Convert.ToString(likeCounts);
            }
            catch (Exception ex)
            {
                LikeCount = "0";
            }
            return LikeCount;
        }

        //update facebook page like count and apis call 
        [HttpPost]
        public async Task<Result> UpdateLikePointsFacebookpage(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                try
                {
                    string OldLikeCount = "0";
                    string NewLikeCount = "0";
                    string mac = GetClientMAC(GetIPAddress());
                    string clientIpAddress = GetIPAddress();
                    if (HttpContext.Session.GetString("likeCount") != null)
                    {
                        OldLikeCount = HttpContext.Session.GetString("likeCount");
                        //NewLikeCount = CallGetRateApiFacebookpage(objRegisterRequest.videoid);
                        //if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
                        //{
                        //string localIp = abc();
                        string UserSession = HttpContext.Session.GetString("RegNo");
                        SqlParameter[] arrParam = new SqlParameter[9];

                        arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                        arrParam[0].Value = Convert.ToInt32(UserSession);

                        arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                        arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                        arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                        arrParam[2].Value = HttpContext.Session.GetString("VideoURL");

                        arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 1000);
                        arrParam[3].Value = 1;

                        arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 1000);
                        arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                        arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 1000);
                        arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");
                        arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                        arrParam[6].Value = clientIpAddress;
                        arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                        arrParam[7].Value = mac;

                        arrParam[8] = new SqlParameter("@intResult", SqlDbType.Int);
                        arrParam[8].Direction = ParameterDirection.Output;

                        int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                        if (res > 0)
                        {
                            TempData["Message"] = "Your points for Pgae like generated successfully.";

                        }
                        else
                        {
                            TempData["Message"] = "Server error in generate points for Pgae like ,Please contact to admin..";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Please complete Pgae like process.";
                    }
                    //}
                    //else
                    //{
                    //    TempData["Message"] = "Please complete Pgae like process.";
                    //}

                    HttpContext.Session.SetString("ActionType", "");

                    HttpContext.Session.SetString("VideoURL", "");

                    HttpContext.Session.SetString("VideoId", "");

                    HttpContext.Session.SetString("PackageId", "");

                    HttpContext.Session.SetString("TaskId", "");

                    HttpContext.Session.SetString("AssigneeId", "");
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Please try again.";

                }
            }
            catch (Exception)
            {
                TempData["Message"] = "Please try again.";
            }
            return obj;
        }


        //returen records  
        [HttpPost]
        public async Task<Result> FacebookPageLikeInitiaizationpage(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            HttpContext.Session.SetString("YTFbInstaTwiAcesstoke", objRegisterRequest.YTFbInstaTwiAcesstoke);
            try
            {
                try
                {
                    string likeCount = CallGetRateApiFacebookpage(objRegisterRequest.videoid, objRegisterRequest.YTFbInstaTwiAcesstoke);
                    HttpContext.Session.SetString("likeCount", likeCount);
                    obj.status = "success";
                    obj.message = likeCount;
                }
                catch (Exception ex)
                {
                    obj.status = "success";
                    obj.message = "0";
                }
            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "0";

            }
            return obj;
        }


        //---------------------------------------------------------Facebook Post Share ke Actions
        //fb share facebookpagefollow
        [Route("facebook/post-share")]
        public IActionResult facebookpostshare()
        {
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "FbPostShare");
                tasklistAdsCon = con.Query<ContentModel>("Get_ContentCategry", param, commandType: CommandType.StoredProcedure).ToList();

                if (tasklistAdsCon.Count > 0)
                {
                    ContentModel content = tasklistAdsCon[0];

                    string SocialImage = content.SocialImage;
                    ViewBag.SocialImage = SocialImage;

                    string Content1 = content.Content1;
                    ViewBag.Content1 = Content1;
                    string Content2 = content.Content2;
                    ViewBag.Content2 = Content2;
                    string Content3 = content.Content3;
                    ViewBag.Content3 = Content3;
                    string Content4 = content.Content4;
                    ViewBag.Content4 = Content4;
                    string Content5 = content.Content5;
                    ViewBag.Content5 = Content5;
                    string Content6 = content.Content6;
                    ViewBag.Content6 = Content6;
                    string Content7 = content.Content7;
                    ViewBag.Content7 = Content7;
                    string Content8 = content.Content8;
                    ViewBag.Content8 = Content8;
                    string Content9 = content.Content9;
                    ViewBag.Content9 = Content9;
                    string Content10 = content.Content10;
                    ViewBag.Content10 = Content10;
                    string Content11 = content.Content11;
                    ViewBag.Content11 = Content11;
                    string Content12 = content.Content12;
                    ViewBag.Content12 = Content12;

                    string ContentHeading1 = content.ContentHeading1;
                    ViewBag.ContentHeading1 = ContentHeading1;
                    string ContentHeading2 = content.ContentHeading2;
                    ViewBag.ContentHeading2 = ContentHeading2;
                    string ContentHeading3 = content.ContentHeading3;
                    ViewBag.ContentHeading3 = ContentHeading3;
                    string ContentHeading4 = content.ContentHeading4;
                    ViewBag.ContentHeading4 = ContentHeading4;
                    string ContentHeading5 = content.ContentHeading5;
                    ViewBag.ContentHeading5 = ContentHeading5;
                    string ContentHeading6 = content.ContentHeading6;
                    ViewBag.ContentHeading6 = ContentHeading6;
                    string ContentHeading7 = content.ContentHeading7;
                    ViewBag.ContentHeading7 = ContentHeading7;
                    string ContentHeading8 = content.ContentHeading8;
                    ViewBag.ContentHeading8 = ContentHeading8;
                    string ContentHeading9 = content.ContentHeading9;
                    ViewBag.ContentHeading9 = ContentHeading9;
                    string ContentHeading10 = content.ContentHeading10;
                    ViewBag.ContentHeading10 = ContentHeading10;
                    string ContentHeading11 = content.ContentHeading11;
                    ViewBag.ContentHeading11 = ContentHeading11;
                    string ContentHeading12 = content.ContentHeading12;
                    ViewBag.ContentHeading12 = ContentHeading12;
                    string ContentHeading13 = content.ContentHeading13;
                    ViewBag.ContentHeading13 = ContentHeading13;
                    string ContentHeading14 = content.ContentHeading14;
                    ViewBag.ContentHeading14 = ContentHeading14;
                }
                else
                {
                    ViewBag.hideshowbutton = 0;
                }
            }
            //Facebook post share Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 40);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Facebook post share Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 40);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 10);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 10);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            //}
            return View(model);
        }

        private static readonly string apiKey = "AIzaSyCIy0kM4MJGeTtmCd0Sqish5mwRdE5sRkU"; // Replace with your Google API key
        //update fb link
        [HttpPost]
        public async Task<Result> SaveFaceboojkSharedLink(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            HttpContext.Session.SetString("latitude", objRegisterRequest.latitude);
            HttpContext.Session.SetString("longitude", objRegisterRequest.longitude);
            try
            {
                string cityName = null;

                // Construct URL for Google Geocoding API
                string url = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={objRegisterRequest.latitude},{objRegisterRequest.longitude}&key={apiKey}";
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResult = await response.Content.ReadAsStringAsync();
                        JObject jsonObject = JObject.Parse(jsonResult);

                        // Extracting the city from the JSON response
                        var results = jsonObject["results"];
                        if (results != null && results.HasValues)
                        {
                            foreach (var result in results)
                            {
                                var addressComponents = result["address_components"];
                                foreach (var component in addressComponents)
                                {
                                    var types = component["types"];
                                    if (types != null && types.HasValues && types[0].ToString() == "locality")
                                    {
                                        cityName = component["long_name"].ToString();
                                        break;
                                    }
                                }
                                if (cityName != null) break;
                            }
                        }
                    }
                }
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[7];

                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt32(UserSession);

                arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                arrParam[2].Value = HttpContext.Session.GetString("VideoURL");

                arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 1000);
                arrParam[3].Value = 1;

                arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 1000);
                arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 1000);
                arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");


                arrParam[6] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[6].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                if (res > 0)
                {
                    TempData["Message"] = "You have submited your shared link please wait for approval."; ;
                    obj.status = "success";
                    obj.message = "You have submited your shared link please wait for approval.";
                }
                else
                {
                    obj.status = "success";
                    TempData["Message"] = "Server error in submit shared link ,Please try again.";
                    obj.message = "Server error in submit shared link ,Please try again.";
                }

            }
            catch (Exception ex)
            {
                obj.status = "success";
                TempData["Message"] = "Server error in submit shared link ,Please try again.";
                obj.message = "Server error in submit shared link ,Please try again.";
            }
            HttpContext.Session.SetString("ActionType", "");

            HttpContext.Session.SetString("VideoURL", "");

            HttpContext.Session.SetString("VideoId", "");

            HttpContext.Session.SetString("PackageId", "");

            HttpContext.Session.SetString("TaskId", "");

            HttpContext.Session.SetString("AssigneeId", "");
            return obj;
        }


        //------------------------------------------------Facebook Page ke post Likes ke Actions

        //fb page post likes page load

        [Route("facebook/post-like")]
        public IActionResult facebookpostlike()
        {
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "FbPostLikes");
                tasklistAdsCon = con.Query<ContentModel>("Get_ContentCategry", param, commandType: CommandType.StoredProcedure).ToList();

                if (tasklistAdsCon.Count > 0)
                {
                    ContentModel content = tasklistAdsCon[0];
                    string SocialImage = content.SocialImage;
                    ViewBag.SocialImage = SocialImage;

                    string Content1 = content.Content1;
                    ViewBag.Content1 = Content1;
                    string Content2 = content.Content2;
                    ViewBag.Content2 = Content2;
                    string Content3 = content.Content3;
                    ViewBag.Content3 = Content3;
                    string Content4 = content.Content4;
                    ViewBag.Content4 = Content4;
                    string Content5 = content.Content5;
                    ViewBag.Content5 = Content5;
                    string Content6 = content.Content6;
                    ViewBag.Content6 = Content6;
                    string Content7 = content.Content7;
                    ViewBag.Content7 = Content7;
                    string Content8 = content.Content8;
                    ViewBag.Content8 = Content8;
                    string Content9 = content.Content9;
                    ViewBag.Content9 = Content9;
                    string Content10 = content.Content10;
                    ViewBag.Content10 = Content10;
                    string Content11 = content.Content11;
                    ViewBag.Content11 = Content11;
                    string Content12 = content.Content12;
                    ViewBag.Content12 = Content12;

                    string ContentHeading1 = content.ContentHeading1;
                    ViewBag.ContentHeading1 = ContentHeading1;
                    string ContentHeading2 = content.ContentHeading2;
                    ViewBag.ContentHeading2 = ContentHeading2;
                    string ContentHeading3 = content.ContentHeading3;
                    ViewBag.ContentHeading3 = ContentHeading3;
                    string ContentHeading4 = content.ContentHeading4;
                    ViewBag.ContentHeading4 = ContentHeading4;
                    string ContentHeading5 = content.ContentHeading5;
                    ViewBag.ContentHeading5 = ContentHeading5;
                    string ContentHeading6 = content.ContentHeading6;
                    ViewBag.ContentHeading6 = ContentHeading6;
                    string ContentHeading7 = content.ContentHeading7;
                    ViewBag.ContentHeading7 = ContentHeading7;
                    string ContentHeading8 = content.ContentHeading8;
                    ViewBag.ContentHeading8 = ContentHeading8;
                    string ContentHeading9 = content.ContentHeading9;
                    ViewBag.ContentHeading9 = ContentHeading9;
                    string ContentHeading10 = content.ContentHeading10;
                    ViewBag.ContentHeading10 = ContentHeading10;
                    string ContentHeading11 = content.ContentHeading11;
                    ViewBag.ContentHeading11 = ContentHeading11;
                    string ContentHeading12 = content.ContentHeading12;
                    ViewBag.ContentHeading12 = ContentHeading12;
                    string ContentHeading13 = content.ContentHeading13;
                    ViewBag.ContentHeading13 = ContentHeading13;
                    string ContentHeading14 = content.ContentHeading14;
                    ViewBag.ContentHeading14 = ContentHeading14;
                }
                else
                {
                    ViewBag.hideshowbutton = 0;
                }
            }
            //Facebook post like Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 39);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Facebook post like Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 39);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 9);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 9);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            //}
            return View(model);


        }

        private static readonly HttpClient httpClient = new HttpClient();

        public string CallGetRateApiFacebookPagePostLikes(string PagePostId, string YTFbInstaTwiAcesstoke)
        {
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();
            string LikeCount = "0";
            try
            {
                string likesApiUrl = $"https://graph.facebook.com/v13.0/{PagePostId}/likes?summary=true&access_token={YTFbInstaTwiAcesstoke}";
                HttpResponseMessage response = httpClient.GetAsync(likesApiUrl).Result;
                using (response)
                {
                    if (response.IsSuccessStatusCode)
                    {
                        string responseContent = response.Content.ReadAsStringAsync().Result;

                        try
                        {
                            dynamic likesData = Newtonsoft.Json.JsonConvert.DeserializeObject(responseContent);
                            int like = likesData.summary.total_count;
                            LikeCount = like.ToString();
                        }
                        catch (Newtonsoft.Json.JsonException ex)
                        {

                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return LikeCount;
        }

        //update facebook page Post Likes

        [HttpPost]
        public async Task<Result> UpdateLikePointsFacebookPagePostLikes(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";

            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                try
                {
                    string OldLikeCount = "0";
                    string NewLikeCount = "0";
                    string mac = GetClientMAC(GetIPAddress());
                    string clientIpAddress = GetIPAddress();
                    if (HttpContext.Session.GetString("likeCount") != null)
                    {
                        OldLikeCount = HttpContext.Session.GetString("likeCount");
                        NewLikeCount = CallGetRateApiFacebookPagePostLikes(objRegisterRequest.videoid, objRegisterRequest.PagePostId);
                        //if (Convert.ToInt32(NewLikeCount) == Convert.ToInt32(OldLikeCount))
                        //if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
                        //{
                        string UserSession = HttpContext.Session.GetString("RegNo");
                        SqlParameter[] arrParam = new SqlParameter[9];

                        arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                        arrParam[0].Value = Convert.ToInt32(UserSession);

                        arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                        arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                        arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                        arrParam[2].Value = HttpContext.Session.GetString("VideoURL");

                        arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 1000);
                        arrParam[3].Value = 1;

                        arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 1000);
                        arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                        arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 1000);
                        arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");

                        arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                        arrParam[6].Value = clientIpAddress;
                        arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                        arrParam[7].Value = mac;
                        arrParam[8] = new SqlParameter("@intResult", SqlDbType.Int);
                        arrParam[8].Direction = ParameterDirection.Output;

                        int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                        if (res > 0)
                        {
                            TempData["Message"] = "Your points for Page like generated successfully.";

                        }
                        else
                        {
                            TempData["Message"] = "Server error in generate points for Page like ,Please contact to admin..";
                        }
                        //}
                        //else
                        //{
                        //    TempData["Message"] = "Please complete Page like process.";
                        //}
                    }
                    else
                    {
                        TempData["Message"] = "Please complete Page like process.";
                    }

                    HttpContext.Session.SetString("ActionType", "");

                    HttpContext.Session.SetString("VideoURL", "");

                    HttpContext.Session.SetString("VideoId", "");

                    HttpContext.Session.SetString("PackageId", "");

                    HttpContext.Session.SetString("TaskId", "");

                    HttpContext.Session.SetString("AssigneeId", "");
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Please try again.";

                }
            }
            catch (Exception)
            {
                TempData["Message"] = "Please try again.";
            }
            return obj;
        }

        //returen records  
        [HttpPost]
        public async Task<Result> FacebookPostLikeInitiaizationpage(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            HttpContext.Session.SetString("Postid", objRegisterRequest.Postid);
            HttpContext.Session.SetString("YTFbInstaTwiAcesstoke", objRegisterRequest.YTFbInstaTwiAcesstoke);
            try
            {
                try
                {
                    string likeCount = CallGetRateApiFacebookPagePostLikes(objRegisterRequest.Postid, objRegisterRequest.YTFbInstaTwiAcesstoke);
                    HttpContext.Session.SetString("likeCount", likeCount);
                    obj.status = "success";
                    obj.message = likeCount;
                }
                catch (Exception ex)
                {
                    obj.status = "success";
                    obj.message = "0";
                }
            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "0";

            }
            return obj;
        }


        //----------------------------------------------------Facebook Post Comment ke Actions
        //fb post Comment get method

        [Route("facebook/post-comment")]
        public IActionResult facebookpostcomment()
        {
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "FbPostComments");
                tasklistAdsCon = con.Query<ContentModel>("Get_ContentCategry", param, commandType: CommandType.StoredProcedure).ToList();

                if (tasklistAdsCon.Count > 0)
                {
                    ContentModel content = tasklistAdsCon[0];

                    string SocialImage = content.SocialImage;
                    ViewBag.SocialImage = SocialImage;

                    string Content1 = content.Content1;
                    ViewBag.Content1 = Content1;
                    string Content2 = content.Content2;
                    ViewBag.Content2 = Content2;
                    string Content3 = content.Content3;
                    ViewBag.Content3 = Content3;
                    string Content4 = content.Content4;
                    ViewBag.Content4 = Content4;
                    string Content5 = content.Content5;
                    ViewBag.Content5 = Content5;
                    string Content6 = content.Content6;
                    ViewBag.Content6 = Content6;
                    string Content7 = content.Content7;
                    ViewBag.Content7 = Content7;
                    string Content8 = content.Content8;
                    ViewBag.Content8 = Content8;
                    string Content9 = content.Content9;
                    ViewBag.Content9 = Content9;
                    string Content10 = content.Content10;
                    ViewBag.Content10 = Content10;
                    string Content11 = content.Content11;
                    ViewBag.Content11 = Content11;
                    string Content12 = content.Content12;
                    ViewBag.Content12 = Content12;

                    string ContentHeading1 = content.ContentHeading1;
                    ViewBag.ContentHeading1 = ContentHeading1;
                    string ContentHeading2 = content.ContentHeading2;
                    ViewBag.ContentHeading2 = ContentHeading2;
                    string ContentHeading3 = content.ContentHeading3;
                    ViewBag.ContentHeading3 = ContentHeading3;
                    string ContentHeading4 = content.ContentHeading4;
                    ViewBag.ContentHeading4 = ContentHeading4;
                    string ContentHeading5 = content.ContentHeading5;
                    ViewBag.ContentHeading5 = ContentHeading5;
                    string ContentHeading6 = content.ContentHeading6;
                    ViewBag.ContentHeading6 = ContentHeading6;
                    string ContentHeading7 = content.ContentHeading7;
                    ViewBag.ContentHeading7 = ContentHeading7;
                    string ContentHeading8 = content.ContentHeading8;
                    ViewBag.ContentHeading8 = ContentHeading8;
                    string ContentHeading9 = content.ContentHeading9;
                    ViewBag.ContentHeading9 = ContentHeading9;
                    string ContentHeading10 = content.ContentHeading10;
                    ViewBag.ContentHeading10 = ContentHeading10;
                    string ContentHeading11 = content.ContentHeading11;
                    ViewBag.ContentHeading11 = ContentHeading11;
                    string ContentHeading12 = content.ContentHeading12;
                    ViewBag.ContentHeading12 = ContentHeading12;
                    string ContentHeading13 = content.ContentHeading13;
                    ViewBag.ContentHeading13 = ContentHeading13;
                    string ContentHeading14 = content.ContentHeading14;
                    ViewBag.ContentHeading14 = ContentHeading14;
                }
                else
                {
                    ViewBag.hideshowbutton = 0;
                }
            }
            //Facebook post Comment Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 41);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Facebook post Comment Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 41);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 18);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 18);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            //}
            return View(model);
        }

        [HttpPost]
        public async Task<Result> UpdatefacebookComments(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            try
            {
                string uniqueFileName = "";
                if (objRegisterRequest.ImageBase64 != null)
                {
                    string fileExtension = Path.GetExtension(objRegisterRequest.ImageBase64.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                    {
                        long maxFileSize = 10 * 1024 * 1024;
                        if (objRegisterRequest.ImageBase64.Length <= maxFileSize)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "YoutubeFbInstaCaptimg");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + objRegisterRequest.ImageBase64.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                objRegisterRequest.ImageBase64.CopyTo(fileStream);
                            }

                            objRegisterRequest.Image = uniqueFileName;
                            string UserSession = HttpContext.Session.GetString("RegNo");
                            SqlParameter[] arrParam = new SqlParameter[9];

                            arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                            arrParam[0].Value = Convert.ToInt32(UserSession);

                            arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                            arrParam[1].Value = objRegisterRequest.PackageId;

                            arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                            arrParam[2].Value = objRegisterRequest.VideoURL;

                            arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 50);
                            arrParam[3].Value = 1;

                            arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 50);
                            arrParam[4].Value = objRegisterRequest.TaskId;
                            arrParam[6] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 50);
                            arrParam[6].Value = objRegisterRequest.AssigneeId;

                            arrParam[7] = new SqlParameter("@Image", SqlDbType.VarChar, 500);
                            arrParam[7].Value = objRegisterRequest.Image;
                            arrParam[8] = new SqlParameter("@Comment", SqlDbType.VarChar, 1000);
                            arrParam[8].Value = objRegisterRequest.comment;

                            arrParam[5] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[5].Direction = ParameterDirection.Output;

                            int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuserForYoutubeComment");
                            if (res > 0)
                            {
                                TempData["Message"] = "Your comment submitted successfully, please wait for approval.";
                            }
                            else
                            {
                                TempData["Message"] = "Server error in submitting comment, please try again.";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                    }
                }
                else
                {
                    TempData["Message"] = "Please upload your comment screenshot .";

                }
            }
            catch (Exception ex)
            {
                //TempData["Message"] = "Server error in submitting comment, please try again.";
                TempData["Message"] = "Your comment submitted successfully, please wait for approval.";
            }
            return obj;
        }

        public class RegisterRequest
        {
            public string SID { get; set; }
            public string UID { get; set; }
            public string TaskId { get; set; }
            public string latitude { get; set; }
            public string RAddress { get; set; }
            public string longitude { get; set; }
            public string videourl { get; set; }
            public int VideoSecond { get; set; }
            public int currentTimerValue { get; set; }
            public string URLType { get; set; }
            public string videoid { get; set; }
            public string Taskurl { get; set; }
            public string password { get; set; }
            public string txn { get; set; }
            public string address { get; set; }
            public string amountlist { get; set; }
            public string kid { get; set; }
            public string level { get; set; }
            public string regno { get; set; }
            public string trxvalue { get; set; }
            public string totalUsdValue { get; set; }
            public string totalTokenValue { get; set; }
            public string packageName { get; set; }
            public string sponserId { get; set; }
            public string side { get; set; }
            public string BNBAmount { get; set; }
            public string otp { get; set; }
            public string PackageId { get; set; }
            public string VideoURL { get; set; }
            public string Facebookpageurl { get; set; }
            public string AssigneeId { get; set; }
            public string Postid { get; set; }
            public string CategoryImage { get; set; }
            public string YTFbInstaTwiAcesstoke { get; set; }
            public string PagePostId { get; set; }
            public string PageId { get; set; }
            public string comment { get; set; }
            public string Image { get; set; }
            public IFormFile ImageBase64 { get; set; }
        }
        public class Result
        {
            public string status { get; set; }
            public string message { get; set; }
            public string AccountDetails { get; set; }
            public string remark { get; set; }
            public string txtAmountEnabled { get; set; }
            public string lnkresend { get; set; }

        }

        //Ip Address Save 
        private string GetIPAddress()
        {
            string ipAddress = string.Empty;

            try
            {
                // Check if running behind a proxy or load balancer
                ipAddress = HttpContext.Request.Headers["X-Forwarded-For"];
                //ipAddress = HttpContext.Request.Headers["HTTP_X_FORWARDED_FOR"];

                // If X-Forwarded-For header is not present, get the remote IP address
                if (string.IsNullOrEmpty(ipAddress))
                {
                    ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
                }
            }
            catch (Exception ex)
            {
                // Handle exception
                Console.WriteLine("Error getting IP address: " + ex.Message);
            }

            return ipAddress;
        }


        [DllImport("Iphlpapi.dll")]
        private static extern int SendARP(Int32 dest, Int32 host, ref Int64 mac, ref Int32 length);

        [DllImport("Ws2_32.dll")]
        private static extern Int32 inet_addr(string ip);
        private static string GetClientMAC(string strClientIP)
        {
            string mac_dest = "";
            try
            {
                Int32 ldest = inet_addr(strClientIP);
                Int32 lhost = inet_addr("");
                Int64 macinfo = new Int64();
                Int32 len = 6;
                int res = SendARP(ldest, 0, ref macinfo, ref len);
                string mac_src = macinfo.ToString("X");

                while (mac_src.Length < 12)
                {
                    mac_src = mac_src.Insert(0, "0");
                }

                for (int i = 0; i < 11; i++)
                {
                    if (0 == (i % 2))
                    {
                        if (i == 10)
                        {
                            mac_dest = mac_dest.Insert(0, mac_src.Substring(i, 2));
                        }
                        else
                        {
                            mac_dest = "-" + mac_dest.Insert(0, mac_src.Substring(i, 2));
                        }
                    }
                }
            }
            catch (Exception err)
            {
                throw new Exception("Lỗi " + err.Message);
            }
            return mac_dest;
        }

        [Route("facebook/buy-facebook-page-likes")]
        public IActionResult buyfacebookpagelikes()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "facebook/buy-youtube-views.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-facebook-page-likes.html");
        }
      
        [Route("facebook/buy-facebook-followers")]
        public IActionResult buyfacebookfollowers()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "facebook/buy-facebook-followers.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-facebook-followers.html");
        }
       
        [Route("facebook/buy-facebook-post-likes")]
        public IActionResult buyfacebookpostlikes()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "facebook/buy-facebook-post-likes.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-facebook-post-likes.html");
        }

        [Route("facebook/buy-facebook-comments")]
        public IActionResult buyfacebookcomments()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "facebook/buy-facebook-comments.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-facebook-comments.html");
        }
       
        [Route("facebook/buy-facebook-post-share")]
        public IActionResult buyfacebookpostshare()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "facebook/buy-facebook-post-shares.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-facebook-post-shares.html");
        }



        //Checkout wale actions-----------------------------------------
       
        [Route("facebook/check-out-fb-followers")]
        public IActionResult checkoutfbfollowers()
        {
            return View();
        }
      
        [Route("facebook/check-out-fb-page-like")]
        public IActionResult checkoutfbpagelike()
        {
            return View();
        }
       
        [Route("facebook/check-out-fb-post-like")]
        public IActionResult checkoutfbpostlike()
        {
            return View();
        }
   
        [Route("facebook/check-out-fb-post-comment")]
        public IActionResult checkoutfbpostcomment()
        {
            return View();
        }
        
        [Route("acebook/check-out-fb-page-share")]
        public IActionResult checkoutfbpageshare()
        {
            return View();
        }
    }
}
