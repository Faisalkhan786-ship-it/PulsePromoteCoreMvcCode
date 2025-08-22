using BussinessLogicLayer.UserModels;
using Dapper;
using DataAccessLayer.Repository;
using Google.Apis.YouTube.v3;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Google.Apis.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using Stripe;
using Stripe.Checkout;
using Sln_HypeDapp.Models;
using Microsoft.VisualBasic.CompilerServices;
using Razorpay.Api;
using Microsoft.Extensions.Options;

namespace Sln_HypeDapp.Controllers
{
    public class youtubeController : Controller
    {
        private readonly IAccounts _memberRepo;
        private IHostingEnvironment _hostingEnvironment;
        private IConfiguration _config;
        private readonly IWebHostEnvironment webHostEnvironment;
        static string strConnectionString = DataAccess.GetConnection();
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



        public youtubeController(IConfiguration config, IWebHostEnvironment env, IHostingEnvironment hostingEnvironment, IAccounts memberRepo, IWebHostEnvironment hostEnvironment, YouTubeService youTubeService)
        {
            _env = env;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _memberRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
            _youTubeService = youTubeService;
            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
        }
        public IActionResult Index()
        {
            return View();
        }


        // YoutTube View Video ke Action------------------------------------------------------------------------------------


        //Youtube View Get Action 
        [Route("youtube/youtube-view")]
        public IActionResult youtubeview()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();

            List<TaskModel> tasklist = new List<TaskModel>();
            List<TaskMasterAdsModel> list = new List<TaskMasterAdsModel>();
            TaskModel models = new TaskModel();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "YTViews");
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

            //Youtube View Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 26);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Youtube View Ads Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 26);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Youtube View pending task
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 1);
                param.Add("@MaxCount", 100);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                //if (listPendingTask.Count > 0)
                //{
                //    ViewBag.msg = "Can complete only 14 Youtube Videos in a day";
                //}
            }

            //Youtube View Complete task
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 1);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            return View(model);
        }


        //Youtube View update youtube points
        [HttpPost]
        public Result ProcessUpdateRatingYoutubeView(RegisterRequest objRegisterRequest)
        {

            string UserSession = HttpContext.Session.GetString("RegNo");

            Result obj = new Result();
            try
            {
                SqlParameter[] arrParam = new SqlParameter[7];
                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt32(UserSession);
                arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                arrParam[1].Value = Convert.ToInt32(objRegisterRequest.kid); ;
                arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                arrParam[2].Value = objRegisterRequest.RAddress;
                arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 1000);
                arrParam[3].Value = 1;
                arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 1000);
                arrParam[4].Value = objRegisterRequest.TaskId;
                arrParam[6] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 1000);
                arrParam[6].Value = objRegisterRequest.AssigneeId;
                arrParam[5] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[5].Direction = ParameterDirection.Output;
                int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                if (res > 0)
                {
                    obj.message = "Rating Updated Successfully .";
                    obj.status = "success";
                }
                else
                {
                    obj.message = "Error in rating updated ,Please try after some time.";
                    obj.status = "failed";
                }
            }
            catch (Exception ex)
            {
                obj.message = ex.Message;
                obj.status = "failed";
            }
            return obj;
        }

        //generete Code for User Comments
        [HttpPost]
        public async Task<Result> GenerateuserCodeForComment(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            HttpContext.Session.SetString("comment", objRegisterRequest.comment);
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                WebClient client = new WebClient();
                string baseurl = "https://accounts.google.com/o/oauth2/v2/auth?client_id=729333431199-cgjj2ivlg037e06lje4f3inlkkm4cu7r.apps.googleusercontent.com&redirect_uri=http://localhost:17124/Youtube/GetCode&response_type=code&scope=https://www.googleapis.com/auth/youtube.force-ssl";
                Stream data = client.OpenRead(baseurl);
                StreamReader reader = new StreamReader(data);
                var readData = reader.ReadToEnd();
                obj.status = "success";
                obj.message = baseurl;

            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "#";

            }
            return obj;
        }

        //generate Code subscription 
        [HttpPost]
        public async Task<Result> GenerateuserCodeForSubscription(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //WebClient client = new WebClient();
                //string baseurl = "https://accounts.google.com/o/oauth2/v2/auth?client_id=729333431199-cgjj2ivlg037e06lje4f3inlkkm4cu7r.apps.googleusercontent.com&redirect_uri=https://pulsepromote.com&response_type=code&scope=https://www.googleapis.com/auth/youtube";
                //Stream data = client.OpenRead(baseurl);
                //StreamReader reader = new StreamReader(data);
                //var readData = reader.ReadToEnd();
                string baseurl = "https://accounts.google.com/o/oauth2/v2/auth?client_id=729333431199-cgjj2ivlg037e06lje4f3inlkkm4cu7r.apps.googleusercontent.com&redirect_uri=http://localhost:17124/Youtube/GetCode&response_type=code&scope=https://www.googleapis.com/auth/youtube";

                obj.status = "success";
                obj.message = baseurl;

            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "#";

            }
            return obj;
        }

        //genereate Code like user
        [HttpPost]
        public async Task<Result> GenerateuserCodeForLike(RegisterRequest objRegisterRequest)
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
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //WebClient client = new WebClient();
                //string baseurl = "https://accounts.google.com/o/oauth2/v2/auth?client_id=729333431199-cgjj2ivlg037e06lje4f3inlkkm4cu7r.apps.googleusercontent.com&redirect_uri=http://localhost:17124/Youtube/GetCode&response_type=code&scope=https://www.googleapis.com/auth/youtube";
                //Stream data = client.OpenRead(baseurl);
                //StreamReader reader = new StreamReader(data);
                //var readData = reader.ReadToEnd();

                string baseurl = "https://accounts.google.com/o/oauth2/v2/auth?client_id=729333431199-cgjj2ivlg037e06lje4f3inlkkm4cu7r.apps.googleusercontent.com&redirect_uri=http://localhost:17124/Toutube/GetCode&response_type=code&scope=https://www.googleapis.com/auth/youtube";

                obj.status = "success";
                obj.message = baseurl;

            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "#";

            }
            return obj;
        }


        // YoutTube Like Video ke Action-------------------------------------------------------------------------------------
        [Route("youtube/youtube-like")]
        public IActionResult youtubelike()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{
            //Youtube View Ads Content list

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "YTLikes");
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

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 27);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Youtube View Ads Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 27);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 7);
                param.Add("@MaxCount", 2);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 7);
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

        //update and new points add youtube like call apis
        [HttpPost]
        public async Task<Result> UpdateYoutubelikeLikePoints(RegisterRequest objRegisterRequest)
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
                        NewLikeCount = CallGetRateApi(objRegisterRequest.videoid);
                        if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
                        {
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
                                TempData["Message"] = "Your points for video like generated successfully.";

                            }
                            else
                            {
                                TempData["Message"] = "Server error in generate points for video like ,Please contact to admin..";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Please complete video like process.";
                        }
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


        //add new and old like and apis call
        [HttpPost]
        public async Task<Result> YoutubeLikeInitiaization(RegisterRequest objRegisterRequest)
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
                    string likeCount = CallGetRateApi(objRegisterRequest.videoid);
                    HttpContext.Session.SetString("likeCount", likeCount);
                    obj.status = "success";
                    obj.message = likeCount;
                }
                catch (Exception ex)
                {
                    obj.status = "success";
                    obj.message = "0";

                }

                //    string baseurl = "https://accounts.google.com/o/oauth2/v2/auth?client_id=729333431199-cgjj2ivlg037e06lje4f3inlkkm4cu7r.apps.googleusercontent.com&redirect_uri=http://localhost:17124/Youtube/GetCode&response_type=code&scope=https://www.googleapis.com/auth/youtube";

            }
            catch (Exception)
            {
                obj.status = "success";
                obj.message = "0";

            }
            return obj;
        }

        //Apis calls Yotube like
        public string CallGetRateApi(string videoid)
        {
            string LikeCount = "0";
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();
            const string apiKey = "AIzaSyBjypkkaW2Xnic9GpSmMlR_FB9sFlb-J4I";
            string videoId = videoid;
            HttpClient _httpClient = new HttpClient();
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                WebClient client = new WebClient();
                //string baseurl = "https://www.googleapis.com/youtube/v3/videos?part=statistics&id=" + videoid + "&key=AIzaSyBFHvZluUz4GzTtArZFAfISRkn8ORRqQy8";
                string baseurl = "https://www.googleapis.com/youtube/v3/videos?part=statistics&id=" + videoid + "&key=AIzaSyBjypkkaW2Xnic9GpSmMlR_FB9sFlb-J4I";
                Stream data = client.OpenRead(baseurl);
                StreamReader reader = new StreamReader(data);
                var readData = reader.ReadToEnd();
                model = JsonConvert.DeserializeObject<MasterClassToGetVideoLikeDetails>(readData);
                LikeCount = model.items[0].statistics.likeCount;
            }
            catch (Exception ex)
            {
                LikeCount = "0";
                // throw;
            }
            return LikeCount;
        }


        // YoutTube Video Comment  ke Action---------------------------------------------------------------------------------
        [Route("youtube/youtube-comment")]
        public IActionResult youtubecomment()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();

            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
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
                param.Add("@ContentPacakageName", "YTComments");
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

            //Youtube share Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 28);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Youtube share Ads Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 28);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //youtube pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 6);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                if (listPendingTask.Count > 0)
                {
                    ViewBag.msg = "Can complete only one Youtube Comments in a day";
                }
            }

            //youtube complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 6);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            //}
            return View(model);
        }

        [HttpPost]
        public async Task<Result> UpdateYoutubeComment(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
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
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return obj;
        }


        // YoutTube Video Share  ke Action----------------------------------------------------------------------------------
        [Route("youtube/youtube-share")]
        public IActionResult youtubeshare()
        {
            List<TaskMasterAdsModel> list = new List<TaskMasterAdsModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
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
                param.Add("@ContentPacakageName", "YTShares");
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

            //Youtube share Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 29);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Youtube share Ads Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 29);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 5);
                param.Add("@MaxCount", 40);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                if (listPendingTask.Count > 0)
                {
                    ViewBag.msg = "Can complete only one Share Video in a day";
                }
            }
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 5);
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
        public async Task<Result> SaveSharedLink(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {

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
                    TempData["Message"] = "Already this URL Submitted pls Submit Another.";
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


        // YoutTube Video Subscribe  ke Action----------------------------------------------------------------------------

        [Route("youtube/youtube-subscribe")]
        public IActionResult youtubesubscribe()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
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
                param.Add("@ContentPacakageName", "YTSubscribe");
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

            //Youtube share Ads Content list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 30);
                tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //Youtube share Ads Content top 1 Records 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 30);
                tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 17);
                param.Add("@MaxCount", 2);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                if (listPendingTask.Count > 0)
                {
                    ViewBag.msg = "Can complete only one Subscribe in a day";
                }
            }
            if (Convert.ToInt32(UserSession) != 0)
            {
                //Complete task list
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 17);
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
        public async Task<Result> YoutubesubscriberInitiaizationpage(RegisterRequest objRegisterRequest)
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
                    string likeCount = CallGetRateApiSubscribe(objRegisterRequest.videoid);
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

        //1-pulse promote channel subcriber Api key working all channals.
        private const string API_KEY = "AIzaSyD60t4Vgh53QbAgQMxsvqCeOtBOlbDq-kA"; // Replace apikey youtube channel
        public string CallGetRateApiSubscribe(string videoid)
        {
            string LikeCount = "0";
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();

            // Subscribe channel Apis          

            YouTubeService youtubeService = new YouTubeService(new BaseClientService.Initializer
            {
                ApiKey = API_KEY
            });
            var channelsRequest = youtubeService.Channels.List("statistics");
            channelsRequest.Id = videoid;
            var channelsResponse = channelsRequest.Execute();

            if (channelsResponse.Items.Count > 0)
            {
                var statistics = channelsResponse.Items[0].Statistics;
                string subscriberCountString = statistics.SubscriberCount.ToString();
                int SubCribeCount = int.Parse(subscriberCountString);
                LikeCount = Convert.ToString(SubCribeCount);
            }
            return LikeCount;
        }

        [HttpPost]
        public async Task<Result> UpdateSubscriberPoint(RegisterRequest objRegisterRequest)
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
                    string mac = GetClientMACS(GetIPAddressS());
                    string clientIpAddress = GetIPAddressS();
                    //if (HttpContext.Session.GetString("likeCount") != null)
                    //{
                        OldLikeCount = HttpContext.Session.GetString("likeCount");
                        //NewLikeCount = CallGetRateApiSubscribe(objRegisterRequest.videoid);
                        //if (Convert.ToInt32(NewLikeCount) == Convert.ToInt32(OldLikeCount))
                        ////if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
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
                                TempData["Message"] = "Your points for video Subscribe generated successfully.";

                            }
                            else
                            {
                                TempData["Message"] = "Server error in generate points for video like ,Please contact to admin..";
                            }
                        //}
                        //else
                        //{
                        //    TempData["Message"] = "Please complete Channel Subscribe.";
                        //}
                    //}
                    //else
                    //{
                    //    TempData["Message"] = "Please complete Page Follow process.";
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


        // YoutTube Video thousand Subscribe  ke Action----------------------------------------------------------------------------

        //YoutTube Video thousand get 
        public IActionResult YoutubeSubscribethousand()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();

            if (UserSession == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@Package", 24);
                    param.Add("@MaxCount", 1);
                    listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 24);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
                model.pendingTaskList = listPendingTask;
                model.tasklist = tasklist;
            }
            return View(model);

        }

        //YoutTube Video thousand Compare Api
        [HttpPost]
        public async Task<Result> YoutubesubscriberInitiaizationpagethousand(RegisterRequest objRegisterRequest)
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
                    string likeCount = CallGetRateApiSubscribethousand(objRegisterRequest.videoid);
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

        //1-pulse promote channel subcriber Api key working all channals.
        private const string API_KEYthousand = "AIzaSyD60t4Vgh53QbAgQMxsvqCeOtBOlbDq-kA"; // Replace apikey youtube channel


        //YoutTube Video thousand Call Api
        public string CallGetRateApiSubscribethousand(string videoid)
        {
            string LikeCount = "0";
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();

            // Subscribe channel Apis          

            YouTubeService youtubeService = new YouTubeService(new BaseClientService.Initializer
            {
                ApiKey = API_KEYthousand
            });
            var channelsRequest = youtubeService.Channels.List("statistics");
            channelsRequest.Id = videoid;
            var channelsResponse = channelsRequest.Execute();

            if (channelsResponse.Items.Count > 0)
            {
                var statistics = channelsResponse.Items[0].Statistics;
                string subscriberCountString = statistics.SubscriberCount.ToString();
                int SubCribeCount = int.Parse(subscriberCountString);
                LikeCount = Convert.ToString(SubCribeCount);

            }
            return LikeCount;
        }

        //YoutTube Video thousand Post 
        [HttpPost]
        public async Task<Result> UpdateSubscriberPointthousand(RegisterRequest objRegisterRequest)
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
                        NewLikeCount = CallGetRateApiSubscribethousand(objRegisterRequest.videoid);
                        if (Convert.ToInt32(NewLikeCount) == Convert.ToInt32(OldLikeCount))
                        //if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
                        {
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
                                TempData["Message"] = "Your points for Channel Subscribe generated successfully.";

                            }
                            else
                            {
                                TempData["Message"] = "Server error in generate points for Channel Subscribe ,Please contact to admin..";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Please complete Channel Subscribe.";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Please complete Page Follow process.";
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

        //---------------------------------------------------------------------Video Report Submisson
        //videoreport Video Get
        
        [Route("youtube/video-report")]
        public IActionResult videoreport()
        {
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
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
            //Youtube share Ads Content list
            //using (SqlConnection con = new SqlConnection(strConnectionString))
            //{
            //    if (con.State == ConnectionState.Closed)
            //        con.Open();
            //    DynamicParameters param = new DynamicParameters();
            //    param.Add("@PackageId", 30);
            //    tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
            //}

            ////Youtube share Ads Content top 1 Records 
            //using (SqlConnection con = new SqlConnection(strConnectionString))
            //{
            //    if (con.State == ConnectionState.Closed)
            //        con.Open();
            //    DynamicParameters param = new DynamicParameters();
            //    param.Add("@PackageId", 30);
            //    tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
            //}

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 20);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 20);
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

        //videoreport Video Post
        [HttpPost]
        public IActionResult videoreport(TaskModel obj, IFormFile files)
        {
            try
            {
                string uniqueFileName = "";

                if (obj.ImageBase64 != null)
                {
                    string fileExtension = Path.GetExtension(obj.ImageBase64.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                    {
                        long maxFileSize = 2 * 1024 * 1024;
                        if (obj.ImageBase64.Length <= maxFileSize)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "YoutubeFbInstaCaptimg");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + obj.ImageBase64.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                obj.ImageBase64.CopyTo(fileStream);
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 2 Mb File, Only Accept JPG,JPEG And PNG File.";
                            return RedirectToAction("videoreport", "youtube");
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 2 Mb File, Only Accept JPG,JPEG And PNG File.";
                        return RedirectToAction("videoreport", "youtube");
                    }
                }
                else
                {
                    TempData["Message"] = "Please upload your comment screenshot .";
                    return RedirectToAction("videoreport", "youtube");

                }
                obj.Image = uniqueFileName;
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[9];

                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt32(UserSession);

                arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                arrParam[1].Value = obj.PackageId;

                arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                arrParam[2].Value = obj.Taskurl;

                arrParam[3] = new SqlParameter("@Review", SqlDbType.VarChar, 50);
                arrParam[3].Value = 1;

                arrParam[4] = new SqlParameter("@TaskId", SqlDbType.VarChar, 50);
                arrParam[4].Value = obj.Id;
                arrParam[6] = new SqlParameter("@AssigneeId", SqlDbType.VarChar, 50);
                arrParam[6].Value = obj.AssigneeId;

                arrParam[7] = new SqlParameter("@Image", SqlDbType.VarChar, 500);
                arrParam[7].Value = obj.Image;
                arrParam[8] = new SqlParameter("@Comment", SqlDbType.VarChar, 1000);
                arrParam[8].Value = obj.Comment;

                arrParam[5] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[5].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuserForYoutubeComment");
                if (res > 0)
                {
                    TempData["Message"] = "Your comment submited successfully, please wait for approval."; ;

                }
                else
                {

                    TempData["Message"] = "Server error in submit comment ,Please try again.";

                }

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submit comment ,Please try again.";

            }
            return RedirectToAction("videoreport", "Youtube");
        }

        //videoreport COmment Save Image
        [HttpPost]
        public async Task<Result> SaveVedioReportImages(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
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
                        long maxFileSize = 3 * 1024 * 1024;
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
                            TempData["Message"] = "Upload Only Less then 3 Mb File, Only Accept JPG,JPEG And PNG File.";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 3 Mb File, Only Accept JPG,JPEG And PNG File.";
                    }
                }
                else
                {
                    TempData["Message"] = "Please upload your comment screenshot .";

                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return obj;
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
        public class RegisterRequest
        {
            public string SID { get; set; }
            public string UID { get; set; }
            public string TaskId { get; set; }
            public string RAddress { get; set; }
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
            public string PageId { get; set; }
            public string comment { get; set; }
            public string Image { get; set; }
            public IFormFile ImageBase64 { get; set; }

        }

        public class Pageinfo
        {
            public int totalResults { get; set; }
            public int resultsPerPage { get; set; }
        }

        public class Item
        {
            public string kind { get; set; }
            public string etag { get; set; }
            public string id { get; set; }
            public Statistics statistics { get; set; }
        }
        public class Statistics
        {
            public string viewCount { get; set; }
            public string likeCount { get; set; }
            public string favoriteCount { get; set; }
            public string commentCount { get; set; }
        }

        public class MasterClassToGetVideoLikeDetails
        {
            public string kind { get; set; }
            public string etag { get; set; }
            public Item[] items { get; set; }
            public Pageinfo pageInfo { get; set; }
        }

        //Likes ke liye ip addres gate------------------------------------------------------------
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


        //subscribe ke liye ip addres gate-------------------------------------------------------
        private string GetIPAddressS()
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
        private static extern int SendARPS(Int32 dest, Int32 host, ref Int64 mac, ref Int32 length);

        [DllImport("Ws2_32.dll")]
        private static extern Int32 inet_addrS(string ip);
        private static string GetClientMACS(string strClientIP)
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

        [Route("youtube/buy-youtube-views")]
        public IActionResult buyyoutubeviews()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "youtube/buy-youtube-views.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-youtube-views.html");
        }

       [Route("youtube/buy-youtube-comments")]
        public IActionResult buyyoutubecomments()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "youtube/buy-youtube-comments.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            return Redirect("buy-youtube-comments.html");
            //return PhysicalFile(path, "text/html");
        }
       
        [Route("youtube/buy-youtube-likes")]
        public IActionResult buyyoutubelikes()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "youtube/buy-youtube-likes.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            return Redirect("buy-youtube-likes.html");
            //return PhysicalFile(path, "text/html");
            //return View();
        }

         [Route("youtube/buy-youtube-share")]
        public IActionResult buyyoutubeshare()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "youtube/buy-youtube-shares.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-youtube-shares.html");
        }

        [Route("youtube/buy-youtube-subscribe")]
        public IActionResult buyyoutubesubscribe()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "youtube/buy-youtube-subscribers.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            // Redirect to the URL with the .html extension
            return Redirect("buy-youtube-subscribers.html");
        }
     
        public IActionResult TaskMasterAllDetails(string selectedValue)
        {
            TaskModel model = new TaskModel();
            string check = model.CheckOut;
            return View(model);
        }

        public IActionResult checkoutytview(int Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> DDlList = new List<TaskModel>();
            List<TaskModel> list = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                //int Id = Convert.ToInt32(TempData["Id"]);
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Id);
                DDlList = con.Query<TaskModel>("Get_CheckOutView", param, commandType: CommandType.StoredProcedure).ToList();
                model.list = DDlList;
                if (DDlList.Count > 0)
                {
                    string Ids = DDlList[0].Id;
                    TempData["Id"] = Ids;
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult checkoutytview(TaskModel model)
        {
            List<TaskModel> DDlList = new List<TaskModel>();
            List<TaskModel> list = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                int Id = Convert.ToInt32(TempData["Id"]);
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Id);
                DDlList = con.Query<TaskModel>("Get_CheckOutView", param, commandType: CommandType.StoredProcedure).ToList();
                model.list = DDlList;
                if (DDlList.Count > 0)
                {
                    string Ids = DDlList[0].Id;
                    TempData["Id"] = Ids;
                }
            }
            int result = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@EmailId", model.EmaiId);
                param.Add("@Url", model.URL1);
                result = con.Query<int>("SP_InsertUserCheckoutsaveinfo", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            }
            return RedirectToAction("checkout", "youtube");
        }

        [BindProperty]
        public TaskModel _orderdetails { get; set; }
        public IActionResult checkout()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> DDlList = new List<TaskModel>();
            List<TaskModel> list = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                int Id = Convert.ToInt32(TempData["Id"]);
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Id);
                DDlList = con.Query<TaskModel>("Get_CheckOutView", param, commandType: CommandType.StoredProcedure).ToList();
                model.list = DDlList;

                if (DDlList.Count > 0)
                {
                    //ViewBag.Count = DDlList[0].Count;
                    ViewBag.Count = DDlList[0].YoutubeServicesCharge;
                    ViewBag.Views = DDlList[0].Views;
                    string Ids = DDlList[0].Id;
                    TempData["Id"] = Ids;
                    //TempData["Amount"] = DDlList[0].Views;
                    TempData["Amount"] = DDlList[0].YoutubeServicesCharge;
                }

            }
            return View(model);
        }
        public TaskModel _orderdetailss { get; set; }

        public IActionResult CreateOrder()
        {
            string key = "rzp_test_dgmdlw9XAVYvR4";
            string secret = "YPQNqsFEI8FcK8Lk4LQzyUAq";
            Random _random = new Random();

            // Ensure TempData["Amount"] is not null and is a valid decimal
            if (TempData["Amount"] != null && decimal.TryParse(TempData["Amount"].ToString(), out decimal amount))
            {
                string trasactionId = _random.Next(0, 3000).ToString();
                Dictionary<string, object> input = new Dictionary<string, object>
        {
            { "amount", (int)(amount * 100) }, // Razorpay requires amount in the smallest currency unit
            { "currency", "INR" },
            { "receipt", trasactionId }
        };

                RazorpayClient client = new RazorpayClient(key, secret);
                Razorpay.Api.Order order = client.Order.Create(input);
                ViewBag.orderId = order["id"].ToString();
                return View("Payment", _orderdetails);
            }
            else
            {
                // Handle the case when TempData["Amount"] is null or not a valid decimal
                // You can redirect to an error page or show a message
                return BadRequest("Invalid or missing amount.");
            }
        }
        public IActionResult Payment(string razorpay_payment_id, string razorpay_order_id, string razorpay_signature)
        {
            RazorpayClient client = new RazorpayClient("[YOUR_KEY_ID]", "[YOUR_KEY_SECRET]");

            Dictionary<string, string> attributes = new Dictionary<string, string>();

            attributes.Add("razorpay_payment_id", razorpay_payment_id);
            attributes.Add("razorpay_order_id", razorpay_order_id);
            attributes.Add("razorpay_signature", razorpay_signature);

            Razorpay.Api.Utils.verifyPaymentSignature(attributes);
            TaskModel orderDtl = new TaskModel();
            orderDtl.TrasactionId = razorpay_payment_id;
            orderDtl.OrderId = razorpay_order_id;
            return View("PaymentSucess", orderDtl);
        }

        public IActionResult PaymentSucess()
        {
            return View();
        }


        [HttpPost]
        public IActionResult checkout(string razorpay_payment_id, string razorpay_order_id, string razorpay_signature)
        {
            RazorpayClient client = new RazorpayClient("[YOUR_KEY_ID]", "[YOUR_KEY_SECRET]");

            Dictionary<string, string> attributes = new Dictionary<string, string>();

            attributes.Add("razorpay_payment_id", razorpay_payment_id);
            attributes.Add("razorpay_order_id", razorpay_order_id);
            attributes.Add("razorpay_signature", razorpay_signature);

            Razorpay.Api.Utils.verifyPaymentSignature(attributes);
            EntityOrder orderDtl = new EntityOrder();
            orderDtl.TrasactionId = razorpay_payment_id;
            orderDtl.OrderId = razorpay_order_id;
            return View("PaymentSucess", orderDtl);
        }


        public IActionResult payoutsection()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> DDlList = new List<TaskModel>();
            List<TaskModel> list = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                int Id = Convert.ToInt32(TempData["Id"]);
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Id);
                DDlList = con.Query<TaskModel>("Get_CheckOutView", param, commandType: CommandType.StoredProcedure).ToList();
                model.list = DDlList;

                if (DDlList.Count > 0)
                {
                    ViewBag.Count = DDlList[0].Count;
                    ViewBag.Views = DDlList[0].Views;
                    string status = DDlList[0].Id;
                    TempData["Id"] = status;
                }

            }
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> PayoutSection(TaskModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.PublishableKey = _config["Stripe:PublishableKey"];
                List<TaskModel> DDlList = new List<TaskModel>();
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    int Id = Convert.ToInt32(TempData["Id"]);
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Id);
                    DDlList = con.Query<TaskModel>("Get_CheckOutView", param, commandType: CommandType.StoredProcedure).ToList();
                    model.list = DDlList;

                    if (DDlList.Count > 0)
                    {
                        ViewBag.Count = DDlList[0].Count; // Amount
                        ViewBag.Views = DDlList[0].Views;
                        string status = DDlList[0].Id;
                        TempData["Id"] = status;
                    }
                }

                var paymentResult = await ProcessPayment(model);
                if (paymentResult)
                {
                    return RedirectToAction("PaymentSuccess");
                }
                else
                {

                    ModelState.AddModelError("", "Payment processing failed. Please try again.");
                }
            }

            return View(model);
        }

        private async Task<bool> ProcessPayment(TaskModel model)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(model.Amount * 100), // Amount in cents
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Youtube Views",
                        },
                    },
                    Quantity = 1,
                },
            },
                Mode = "payment",
                SuccessUrl = "http://localhost:17124/success",
                CancelUrl = "http://localhost:17124/cancel",
            };

            var service = new SessionService();
            try
            {
                Session session = await service.CreateAsync(options);
                Response.Headers.Add("Location", session.Url);
                return true;
            }
            catch (StripeException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public IActionResult PaymentSuccess()
        {
            return View();
        }

        public class PaymentViewModel
        {
            public string OrderId { get; set; }
            public double Amount { get; set; }
            public string Currency { get; set; }
            public string RazorpayKey { get; set; }
            public string UpiId { get; set; }
        }
        public IActionResult checkoutytlike()
        {

            return View();
        }

        public IActionResult checkoutytcomment()
        {
            return View();
        }
        public IActionResult checkoutyshare()
        {
            return View();
        }
        public IActionResult checkoutytsubscibe()
        {
            return View();
        }

        //---------------------------------------------------------Fyoutube blog Share ke Actions
        //youtube blog share
        [Route("youtube/blog-share")]
        public IActionResult youtubeblogshare()
        {
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();



            //pending task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 49);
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
                    param.Add("@package", 49);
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

        //update fb link
        [HttpPost]
        public async Task<Result> SaveyoutubeblogSharedLink(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {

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
                    TempData["Message"] = "You have submited your Blog shared link please wait for approval."; ;
                    obj.status = "success";
                    obj.message = "You have submited your Blog shared link please wait for approval.";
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

        //Dynamic Drop Down buy service Youtube Views
        public async Task<IActionResult> GetDropdownDataViews()
        {
            List<DropdownItem> items = new List<DropdownItem>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPayoutYTFBInsData", conn);
                cmd.Parameters.Add("@PackageId", SqlDbType.VarChar).Value = "1";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (reader.Read())
                {
                    items.Add(new DropdownItem
                    {
                        PackageId = reader.GetInt32(0),
                        YoutubeServicesCharge = reader.GetString(1)
                    });
                }
            }
            return Json(items);
        }

        //Dynamic Drop Down buy service Youtube likes
        public async Task<IActionResult> GetDropdownDataLike()
        {
            List<DropdownItem> items = new List<DropdownItem>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPayoutYTFBInsData", conn);
                cmd.Parameters.Add("@PackageId", SqlDbType.VarChar).Value = "2";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (reader.Read())
                {
                    items.Add(new DropdownItem
                    {
                        PackageId = reader.GetInt32(0),
                        YoutubeServicesCharge = reader.GetString(1)
                    });
                }
            }
            return Json(items);
        }

        //Dynamic Drop Down buy service Youtube Shares
        public async Task<IActionResult> GetDropdownDataShares()
        {
            List<DropdownItem> items = new List<DropdownItem>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPayoutYTFBInsData", conn);
                cmd.Parameters.Add("@PackageId", SqlDbType.VarChar).Value = "4";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (reader.Read())
                {
                    items.Add(new DropdownItem
                    {
                        PackageId = reader.GetInt32(0),
                        YoutubeServicesCharge = reader.GetString(1)
                    });
                }
            }
            return Json(items);
        }

        //Dynamic Drop Down buy service Youtube Comments
        public async Task<IActionResult> GetDropdownDataComments()
        {
            List<DropdownItem> items = new List<DropdownItem>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPayoutYTFBInsData", conn);
                cmd.Parameters.Add("@PackageId", SqlDbType.VarChar).Value = "3";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (reader.Read())
                {
                    items.Add(new DropdownItem
                    {
                        PackageId = reader.GetInt32(0),
                        YoutubeServicesCharge = reader.GetString(1)
                    });
                }
            }
            return Json(items);
        }

        //Dynamic Drop Down buy service Youtube Subscribe
        public async Task<IActionResult> GetDropdownDataSubscribe()
        {
            List<DropdownItem> items = new List<DropdownItem>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllPayoutYTFBInsData", conn);
                cmd.Parameters.Add("@PackageId", SqlDbType.VarChar).Value = "5";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (reader.Read())
                {
                    items.Add(new DropdownItem
                    {
                        PackageId = reader.GetInt32(0),
                        YoutubeServicesCharge = reader.GetString(1)
                    });
                }
            }
            return Json(items);
        }
        public class DropdownItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int PackageId { get; set; }
            public string YoutubeServicesCharge { get; set; }
        }
    }
}
