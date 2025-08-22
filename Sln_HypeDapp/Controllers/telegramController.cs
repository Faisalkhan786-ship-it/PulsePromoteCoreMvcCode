using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using BussinessLogicLayer.UserModels;
using Dapper;
using DataAccessLayer.Repository;
using Google.Apis.YouTube.v3;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Sln_HypeDapp.Controllers
{
    public class telegramController : Controller
    {
        private readonly IAccounts _memberRepo;
        private IHostingEnvironment _hostingEnvironment;
        private IConfiguration _config;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly YouTubeService _youTubeService;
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
        public telegramController(IConfiguration config, IHostingEnvironment hostingEnvironment, IAccounts memberRepo, IWebHostEnvironment hostEnvironment, YouTubeService youTubeService)
        {
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _memberRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
            _youTubeService = youTubeService;

        }

        public IActionResult Index()
        {
            return View();
        }

        //get  telegram
        public IActionResult telegramjoin()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@Package", 45);
                    param.Add("@MaxCount", 1);
                    listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                    //string videoid = "abc";
                    //CalltelegramApi(videoid);                   
                }

                if (Convert.ToInt32(UserSession) != 0)
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@package", 45);
                        tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                    }
                }              
            }

            catch (Exception ex)
            {

            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            return View(model);
        }


        //telegram new and old add group and apis call
        [HttpPost]
        public async Task<Result> telegramgroupaddLikeInitiaization(RegisterRequest objRegisterRequest)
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
                    string likeCount = CalltelegramApi(objRegisterRequest.videoid);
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


        //Apis calls telegram group
        public string CalltelegramApi(string videoid)
        {
            string LikeCount = "0";
            //windfall
            if (videoid== "windfall")
            {
                string botToken = "7366809997:AAH6D6qAd81q015i3JJuJg8-uo1rb0nD7pw";
                string chatId = "-1001535826150";

                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        string url = $"https://api.telegram.org/bot{botToken}/getChatMembersCount?chat_id={chatId}";
                        HttpResponseMessage response = client.GetAsync(url).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            // Parse the response
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonResponse);

                            // Check if response is successful and contains member count
                            if (data != null && data.ok == true && data.result != null)
                            {
                                LikeCount = data.result.ToString();
                                return LikeCount;
                            }
                        }
                        else
                        {
                            // Log the error or throw exception
                            string errorMessage = $"API call failed with status code: {response.StatusCode}";
                            throw new Exception(errorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log or handle the exception
                        // Optionally, you can log the exception message to a logging system
                        throw new Exception("Error while calling Telegram API: " + ex.Message, ex);
                    }
                }
            }
            //rohit
            else if (videoid == "rohit")
            {
                string botToken = "7025897625:AAF37pfzxNoh1nP5-dPDOLjbB6YWf-Arqvw";
                string chatId = "-1002098337354";

                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        string url = $"https://api.telegram.org/bot{botToken}/getChatMembersCount?chat_id={chatId}";
                        HttpResponseMessage response = client.GetAsync(url).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            // Parse the response
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonResponse);

                            // Check if response is successful and contains member count
                            if (data != null && data.ok == true && data.result != null)
                            {
                                LikeCount = data.result.ToString();
                                return LikeCount;
                            }
                        }
                        else
                        {
                            // Log the error or throw exception
                            string errorMessage = $"API call failed with status code: {response.StatusCode}";
                            throw new Exception(errorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log or handle the exception
                        // Optionally, you can log the exception message to a logging system
                        throw new Exception("Error while calling Telegram API: " + ex.Message, ex);
                    }
                }
            }
            //ira block
            else 
            {
                string botToken = "7451624341:AAF_LZW3nVyjSKMItYn_3iMfNrSVwJiqJAI";
                string chatId = "-1002067598945";

                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                        string url = $"https://api.telegram.org/bot{botToken}/getChatMembersCount?chat_id={chatId}";
                        HttpResponseMessage response = client.GetAsync(url).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            // Parse the response
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            dynamic data = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonResponse);

                            // Check if response is successful and contains member count
                            if (data != null && data.ok == true && data.result != null)
                            {
                                LikeCount = data.result.ToString();
                                return LikeCount;
                            }
                        }
                        else
                        {
                            // Log the error or throw exception
                            string errorMessage = $"API call failed with status code: {response.StatusCode}";
                            throw new Exception(errorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log or handle the exception
                        // Optionally, you can log the exception message to a logging system
                        throw new Exception("Error while calling Telegram API: " + ex.Message, ex);
                    }
                }
            }
            
            // If unable to retrieve member count, return 0
            return LikeCount;
        }

        //update and new points add telegram group call apis
        [HttpPost]
        public async Task<Result> UpdatetelegramgroupjoinPoints(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("VideoURL", objRegisterRequest.videourl);
            HttpContext.Session.SetString("VideoId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            HttpContext.Session.SetString("Phoneno", objRegisterRequest.Phoneno);
            try
            {
                try
                {
                    string OldLikeCount = "0";
                    string NewLikeCount = "0";                   
                    if (HttpContext.Session.GetString("likeCount") != null)
                    {
                        OldLikeCount = HttpContext.Session.GetString("likeCount");
                        NewLikeCount = CalltelegramApi(objRegisterRequest.videoid);
                        //if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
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
                            arrParam[6].Value = "";
                            arrParam[7] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 100);
                            arrParam[7].Value = objRegisterRequest.Phoneno;

                            arrParam[8] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[8].Direction = ParameterDirection.Output;

                            int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                            if (res > 0)
                            {
                                TempData["Message"] = "Your points for add group successfully.";

                            }
                            else
                            {
                                TempData["Message"] = "Server error in generate points for add group ,Please contact to admin..";
                            }
                        //}
                        //else
                        //{
                        //    TempData["Message"] = "Please complete add group process.";
                        //}
                    }
                    else
                    {
                        TempData["Message"] = "Please complete add group  process.";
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
            public string Phoneno { get; set; }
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

        public class Result
        {
            public string status { get; set; }
            public string message { get; set; }
            public string AccountDetails { get; set; }
            public string remark { get; set; }
            public string txtAmountEnabled { get; set; }
            public string lnkresend { get; set; }

        }

        public class MasterClassToGetVideoLikeDetails
        {
            public string kind { get; set; }
            public string etag { get; set; }
            public Item[] items { get; set; }
            public Pageinfo pageInfo { get; set; }
        }
        public class Item
        {
            public string kind { get; set; }
            public string etag { get; set; }
            public string id { get; set; }
            public Statistics statistics { get; set; }
        }

        public class Pageinfo
        {
            public int totalResults { get; set; }
            public int resultsPerPage { get; set; }
        }
        public class Statistics
        {
            public string viewCount { get; set; }
            public string likeCount { get; set; }
            public string favoriteCount { get; set; }
            public string commentCount { get; set; }
        }
      
    }
}
