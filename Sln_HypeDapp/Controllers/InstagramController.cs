using BussinessLogicLayer.UserModels;
using Dapper;
using DataAccessLayer.Repository;
using Google.Apis.YouTube.v3;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MTGTask.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sln_HypeDapp.Controllers
{
    public class InstagramController : Controller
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

        public InstagramController(IConfiguration config, IWebHostEnvironment env, IHostingEnvironment hostingEnvironment, IAccounts memberRepo, IWebHostEnvironment hostEnvironment, YouTubeService youTubeService)
        {
            _env = env;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _memberRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
            _youTubeService = youTubeService;

        }

        //---------------------------------------Instagram Page ke Likes ke Actions

        //Instagram like page load

        [Route("instagram/page-follow")]
        public IActionResult InstagramPageLike()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "InstaPageFollow");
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
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 4);
                param.Add("@MaxCount", 5);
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
                    param.Add("@package", 4);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
                //CallGetRateApiInstagram(UserSession);
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            return View(model);

        }

        //Insta page like count apis
        public string CallGetRateApiInstagram(string videoid)
        {
            MasterClassToGetVideoLikeDetails model = new MasterClassToGetVideoLikeDetails();
            string LikeCount = "0";
            string username = videoid;
            string url = $"https://www.instagram.com/{username}/";
            HtmlWeb web = new HtmlWeb();
            HtmlDocument document = web.Load(url);
            try
            {
                // XPath to extract follower count
                string xpath = "//meta[@name='description']/@content";
                HtmlNode descriptionNode = document.DocumentNode.SelectSingleNode(xpath);

                if (descriptionNode != null)
                {
                    string content = descriptionNode.GetAttributeValue("content", "");
                    Match match = Regex.Match(content, @"\b(\d+)\s+Followers\b");
                    if (match.Success)
                    {
                        string followerCount = match.Groups[1].Value;
                        LikeCount = followerCount;
                    }
                }
                else
                {

                }
            }
            catch
            {
                LikeCount = "0";
            }

            return LikeCount;
        }

        //return records
        [HttpPost]
        public async Task<Result> InstgramFollowInitiaizationpage(RegisterRequest objRegisterRequest)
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
                    string likeCount = CallGetRateApiInstagram(objRegisterRequest.videoid);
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

        //update instagram page Follows 
        [HttpPost]
        public async Task<Result> UpdateFollowPointsInsta(RegisterRequest objRegisterRequest)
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
                    if (HttpContext.Session.GetString("likeCount") != null)
                    {
                        OldLikeCount = HttpContext.Session.GetString("likeCount");
                        NewLikeCount = CallGetRateApiInstagram(objRegisterRequest.videoid);
                        // if (Convert.ToInt32(NewLikeCount) > Convert.ToInt32(OldLikeCount))
                        //if (String.Compare(NewLikeCount, OldLikeCount) > 0)
                        // {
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
                            TempData["Message"] = "Your points for Page Follow generated successfully.";

                        }
                        else
                        {
                            TempData["Message"] = "Server error in generate points for Page Follow ,Please contact to admin..";
                        }
                        //}
                        //else
                        //{
                        //    TempData["Message"] = "Please complete Page Follow process.";
                        //}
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

        //---------------------------------------Instagram Insta post like ke Actions

        [Route("instagram/post-like")]
        public IActionResult Instapostlike()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "InstaPostLike");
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

            //task list
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 13);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            //pending list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 13);
                    //param.Add("@package", 21);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }

            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            return View(model);
        }


        //---------------------------------------Instagram insta post comment ke Actions

        [Route("instagram/post-comment")]
        public IActionResult instapostcomment()
        {
            string UserId = HttpContext.Session.GetString("RegNo");
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();

            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            TaskModel model = new TaskModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "InstaPostComments");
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
                param.Add("@regno ", Convert.ToInt32(UserId));
                param.Add("@Package", 12);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserId));
                param.Add("@package", 12);
                tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            return View(model);
        }


        [HttpPost]
        public async Task<Result> instapostcomment(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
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

        //---------------------------------------Instagram insta post share ke Actions

        [Route("instagram/post-share")]
        public IActionResult instapostshare()
        {
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            string UserId = HttpContext.Session.GetString("RegNo");
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            TaskModel model = new TaskModel();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "InstaPostShares");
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
                param.Add("@regno ", Convert.ToInt32(UserId));
                param.Add("@Package", 11);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserId));
                param.Add("@package", 11);
                tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            return View(model);
        }

        //update fb link
        [HttpPost]
        public async Task<Result> instajkSharedLink(RegisterRequest objRegisterRequest)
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


        //Affiliate share -
        [Route("affiliate/affiliatedownload")]
        public IActionResult Affiliate()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 21);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@package", 21);
                //param.Add("@package", 21);
                tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            //}
            return View(model);
        }

        [HttpPost]
        public async Task<Result> SaveSharedLink(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
            HttpContext.Session.SetString("Email", objRegisterRequest.Email);
            HttpContext.Session.SetString("Phoneno", objRegisterRequest.Phoneno);
            HttpContext.Session.SetString("profileurl", objRegisterRequest.profileurl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                //string uniqueFileName = "";
                //if (objRegisterRequest.ImageBase64 != null)
                //{
                //    string fileExtension = Path.GetExtension(objRegisterRequest.ImageBase64.FileName).ToLower();
                //    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".pdf" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx")
                //    {
                //        long maxFileSize = 10 * 2024 * 2024;
                //        if (objRegisterRequest.ImageBase64.Length <= maxFileSize)
                //        {
                //string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "YoutubeFbInstaCaptimg");
                //uniqueFileName = Guid.NewGuid().ToString() + "_" + objRegisterRequest.ImageBase64.FileName;
                //string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                //using (var fileStream = new FileStream(filePath, FileMode.Create))
                //{
                //    objRegisterRequest.ImageBase64.CopyTo(fileStream);
                //}

                //objRegisterRequest.Image = uniqueFileName;
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[12];

                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt32(UserSession);

                arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.Int);
                arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 2000);
                arrParam[2].Value = HttpContext.Session.GetString("Taskurl");

                arrParam[3] = new SqlParameter("@Review", SqlDbType.Int);
                arrParam[3].Value = 1;

                arrParam[4] = new SqlParameter("@TaskId", SqlDbType.Int);
                arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.Int);
                arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");

                //arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                //arrParam[6].Value = HttpContext.Session.GetString("profileurl");

                arrParam[6] = new SqlParameter("@Userurl", SqlDbType.VarChar, 2000);
                arrParam[6].Value = HttpContext.Session.GetString("profileurl");

                arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                arrParam[7].Value = HttpContext.Session.GetString("profileurl");


                arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                arrParam[8].Value = HttpContext.Session.GetString("Email");

                arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                arrParam[9].Value = HttpContext.Session.GetString("Phoneno");


                arrParam[10] = new SqlParameter("@PayBillSleep", SqlDbType.VarChar, 500);
                arrParam[10].Value = objRegisterRequest.Image;

                arrParam[11] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[11].Direction = ParameterDirection.Output;

                //int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                if (res > 0)
                {
                    TempData["Message"] = "You have Submited your Affiliate  please Wait for Approval.";
                    obj.status = "success";
                    obj.message = "You have Submited your Affiliate  please Wait for Approval.";
                }
                else
                {
                    obj.status = "success";
                    TempData["Message"] = "Server Error in Submit Affiliate, Please try again.";
                    obj.message = "Server Error in Submit Affiliate, Please try again.";
                }
                //        }
                //        else
                //        {
                //            TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG,pdf And PNG File.";
                //        }
                //    }
                //    else
                //    {
                //        TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG And PNG File.";
                //    }
                //}
                //else
                //{
                //    TempData["Message"] = "Please upload your Content File.";

                //}
            }
            catch (Exception ex)
            {
                obj.status = "success";
                TempData["Message"] = "Server error in submitAffiliate ,Please try again.";
                obj.message = "Server error in submit Affiliate ,Please try again.";
            }
            HttpContext.Session.SetString("ActionType", "");

            HttpContext.Session.SetString("VideoURL", "");

            HttpContext.Session.SetString("VideoId", "");

            HttpContext.Session.SetString("PackageId", "");

            HttpContext.Session.SetString("TaskId", "");

            HttpContext.Session.SetString("AssigneeId", "");
            return obj;
        }

        //Affiliate share -
        [Route("affiliate/affiliateregister")]
        public IActionResult Affiliateregistration()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 53);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                //if (listPendingTask.Count > 0)
                //{
                //    // Check the first model in the list
                //    TaskModel models = listPendingTask[0];
                //    if (model != null) // Assuming 'model' is a valid TaskModel object
                //    {
                //        ViewBag.mobiletxt = models.Mobiletextboxstatus;
                //        ViewBag.emailtxt = models.Emailtextboxstatus;
                //        ViewBag.passwordtxt = models.Paswordtextboxstatus;
                //        ViewBag.profileUrltxt = models.ProfileUrltextboxstatus;
                //        ViewBag.imagestatus = models.Imagestatus;
                //    }

                //    // Check the second model in the list, if it exists
                //    if (listPendingTask.Count > 1)
                //    {
                //        TaskModel models1 = listPendingTask[1];
                //        if (models1 != null) // Assuming 'model1' is a valid TaskModel object
                //        {
                //            ViewBag.mobiletxt = models1.Mobiletextboxstatus;
                //            ViewBag.emailtxt = models1.Emailtextboxstatus;
                //            ViewBag.passwordtxt = models1.Paswordtextboxstatus;
                //            ViewBag.profileUrltxt = models1.ProfileUrltextboxstatus;
                //            ViewBag.imagestatus     = models1.Imagestatus;
                //        }
                //    }
                //}


            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@package", 53);
                tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            //}
            return View(model);
        }

        [HttpPost]
        public async Task<Result> SaveSharedLinkregister(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
            HttpContext.Session.SetString("Email", objRegisterRequest.Email);
            HttpContext.Session.SetString("Phoneno", objRegisterRequest.Phoneno);
            HttpContext.Session.SetString("profileurl", objRegisterRequest.profileurl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                string uniqueFileName = "";
                if (objRegisterRequest.ImageBase64 != null)
                {
                    string fileExtension = Path.GetExtension(objRegisterRequest.ImageBase64.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".pdf" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx")
                    {
                        long maxFileSize = 10 * 2024 * 2024;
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
                            SqlParameter[] arrParam = new SqlParameter[12];

                            arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                            arrParam[0].Value = Convert.ToInt32(UserSession);

                            arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.Int);
                            arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                            arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 2000);
                            arrParam[2].Value = HttpContext.Session.GetString("Taskurl");

                            arrParam[3] = new SqlParameter("@Review", SqlDbType.Int);
                            arrParam[3].Value = 1;

                            arrParam[4] = new SqlParameter("@TaskId", SqlDbType.Int);
                            arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                            arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.Int);
                            arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");

                            //arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                            //arrParam[6].Value = HttpContext.Session.GetString("profileurl");

                            arrParam[6] = new SqlParameter("@Userurl", SqlDbType.VarChar, 2000);
                            arrParam[6].Value = HttpContext.Session.GetString("profileurl");

                            arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                            arrParam[7].Value = HttpContext.Session.GetString("profileurl");


                            arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                            arrParam[8].Value = HttpContext.Session.GetString("Email");

                            arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                            arrParam[9].Value = HttpContext.Session.GetString("Phoneno");


                            arrParam[10] = new SqlParameter("@CategoryImage", SqlDbType.VarChar, 500);
                            arrParam[10].Value = objRegisterRequest.Image;

                            arrParam[11] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[11].Direction = ParameterDirection.Output;

                            //int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                            int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                            if (res > 0)
                            {
                                TempData["Message"] = "You have Submited your Affiliate  please Wait for Approval.";
                                obj.status = "success";
                                obj.message = "You have Submited your Affiliate  please Wait for Approval.";
                            }
                            else
                            {
                                obj.status = "success";
                                TempData["Message"] = "Server Error in Submit Affiliate, Please try again.";
                                obj.message = "Server Error in Submit Affiliate, Please try again.";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG,pdf And PNG File.";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG And PNG File.";
                    }
                }
                else
                {
                    TempData["Message"] = "Please upload your Content File.";

                }
            }
            catch (Exception ex)
            {
                obj.status = "success";
                TempData["Message"] = "Server error in submitAffiliate ,Please try again.";
                obj.message = "Server error in submit Affiliate ,Please try again.";
            }
            HttpContext.Session.SetString("ActionType", "");

            HttpContext.Session.SetString("VideoURL", "");

            HttpContext.Session.SetString("VideoId", "");

            HttpContext.Session.SetString("PackageId", "");

            HttpContext.Session.SetString("TaskId", "");

            HttpContext.Session.SetString("AssigneeId", "");
            return obj;
        }

        //Affiliate share 
        [Route("affiliate/affiliateappdownload")]
        public IActionResult AffiliateDownload()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> listPendingTask1 = new List<TaskModel>();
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
                    param.Add("@RegNO", Convert.ToInt32(UserSession));
                    listPendingTask1 = con.Query<TaskModel>("Getappownload", param, commandType: CommandType.StoredProcedure).ToList();
                    if (listPendingTask1.Count > 0)
                    {
                        ViewBag.regno = listPendingTask1[0].RegNO; // Access the RegNO of the first item
                    }
                    else
                    {
                        ViewBag.regno = 0;
                    }

                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    //param.Add("@Package", 21);
                    param.Add("@Package", 54);
                    param.Add("@MaxCount", 1);
                    listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 54);
                    //param.Add("@package", 21);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
                model.pendingTaskList = listPendingTask;
                model.tasklist = tasklist;
            }
            return View(model);
        }


        [HttpPost]
        public async Task<Result> SaveSharedLinkdownload(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                string uniqueFileName = "";
                if (objRegisterRequest.ImageBase64 != null)
                {
                    string fileExtension = Path.GetExtension(objRegisterRequest.ImageBase64.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".pdf" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx")
                    {
                        long maxFileSize = 10 * 2024 * 2024;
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
                            SqlParameter[] arrParam = new SqlParameter[12];

                            arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                            arrParam[0].Value = Convert.ToInt32(UserSession);

                            arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.Int);
                            arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                            arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 2000);
                            arrParam[2].Value = HttpContext.Session.GetString("Taskurl");

                            arrParam[3] = new SqlParameter("@Review", SqlDbType.Int);
                            arrParam[3].Value = 1;

                            arrParam[4] = new SqlParameter("@TaskId", SqlDbType.Int);
                            arrParam[4].Value = HttpContext.Session.GetString("TaskId");

                            arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.Int);
                            arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");

                            arrParam[6] = new SqlParameter("@Userurl", SqlDbType.VarChar, 2000);
                            arrParam[6].Value = HttpContext.Session.GetString("profileurl");

                            arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                            arrParam[7].Value = HttpContext.Session.GetString("profileurl");


                            arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                            arrParam[8].Value = HttpContext.Session.GetString("Email");

                            arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                            arrParam[9].Value = HttpContext.Session.GetString("Phoneno");


                            arrParam[10] = new SqlParameter("@CategoryImage", SqlDbType.VarChar, 500);
                            arrParam[10].Value = objRegisterRequest.Image;

                            arrParam[11] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[11].Direction = ParameterDirection.Output;

                            int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                            if (res > 0)
                            {
                                TempData["Message"] = "You have Submited your Affiliate  please Wait for Approval.";
                                obj.status = "success";
                                obj.message = "You have Submited your Affiliate  please Wait for Approval.";
                            }
                            else
                            {
                                obj.status = "success";
                                TempData["Message"] = "Server Error in Submit Affiliate, Please try again.";
                                obj.message = "Server Error in Submit Affiliate, Please try again.";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG,pdf And PNG File.";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG And PNG File.";
                    }
                }
                else
                {
                    TempData["Message"] = "Please Upload Image.";

                }
            }
            catch (Exception ex)
            {
                obj.status = "success";
                TempData["Message"] = "Server error in submitAffiliate ,Please try again.";
                obj.message = "Server error in submit Affiliate ,Please try again.";
            }
            HttpContext.Session.SetString("ActionType", "");

            HttpContext.Session.SetString("VideoURL", "");

            HttpContext.Session.SetString("VideoId", "");

            HttpContext.Session.SetString("PackageId", "");

            HttpContext.Session.SetString("TaskId", "");

            HttpContext.Session.SetString("AssigneeId", "");
            return obj;
        }

        [HttpPost]
        public async Task<Result> SaveSharedLinkdownload1(RegisterRequest objRegisterRequest, IFormFile ImageBase128)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            try
            {
                string uniqueFileName = "";
                if (objRegisterRequest.ImageBase128 != null)
                {
                    string fileExtension = Path.GetExtension(objRegisterRequest.ImageBase128.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png" || fileExtension == ".pdf" || fileExtension == ".doc" || fileExtension == ".xlsx" || fileExtension == ".docx")
                    {
                        long maxFileSize = 10 * 2024 * 2024;
                        if (objRegisterRequest.ImageBase128.Length <= maxFileSize)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "YoutubeFbInstaCaptimg");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + objRegisterRequest.ImageBase128.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                objRegisterRequest.ImageBase128.CopyTo(fileStream);
                            }

                            objRegisterRequest.Image = uniqueFileName;
                            string UserSession = HttpContext.Session.GetString("RegNo");
                            SqlParameter[] arrParam = new SqlParameter[3];

                            arrParam[0] = new SqlParameter("@RegNO", SqlDbType.BigInt);
                            arrParam[0].Value = Convert.ToInt32(UserSession);


                            arrParam[1] = new SqlParameter("@Image", SqlDbType.VarChar, 1000);
                            arrParam[1].Value = objRegisterRequest.Image;

                            arrParam[2] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[2].Direction = ParameterDirection.Output;

                            int res = objDUT.ExecuteSqlSP(arrParam, "insertappownload");
                            if (res > 0)
                            {
                                TempData["Message"] = "Submitted Successfully !! 2 Din baad again same Aap ko apne phone se open kre, Uske baad screen - shot le kar submit kre."; ;
                                obj.status = "success";
                                obj.message = "Submitted Successfully !! 2 Din baad again same Aap ko apne phone se open kre, Uske baad screen - shot le kar submit kre.";
                            }
                            else
                            {
                                obj.status = "success";
                                TempData["Message"] = "Server Error in Submit Affiliate, Please try again.";
                                obj.message = "Server Error in Submit Affiliate, Please try again.";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG,pdf And PNG File.";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 20 Mb File, Only Accept JPG,JPEG And PNG File.";
                    }
                }
                else
                {
                    TempData["Message"] = "Please Upload Image.";

                }
            }
            catch (Exception ex)
            {
                obj.status = "success";
                TempData["Message"] = "Server error in submitAffiliate ,Please try again.";
                obj.message = "Server error in submit Affiliate ,Please try again.";
            }
            HttpContext.Session.SetString("ActionType", "");

            HttpContext.Session.SetString("VideoURL", "");

            HttpContext.Session.SetString("VideoId", "");

            HttpContext.Session.SetString("PackageId", "");

            HttpContext.Session.SetString("TaskId", "");

            HttpContext.Session.SetString("AssigneeId", "");
            return obj;
        }

       
        [Route("instagram/buy-instagram-followers")]
        public IActionResult buyinstagramfollowers()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "instagram/buy-insta-followers.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-insta-followers.html");
        }

        [Route("instagram/buy-insta-post-likes")]
        public IActionResult buyinstapostlikes()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "instagram/buy-insta-post-likes.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            return Redirect("buy-insta-post-likes.html");
        }

        [Route("instagram/buy-insta-comment")]
        public IActionResult buyinstacomment()
        {
            var webRoot = _env.WebRootPath;
            var path = Path.Combine(webRoot, "instagram/buy-insta-comments.html");

            if (!System.IO.File.Exists(path))
            {
                return NotFound($"File not found: {path}");
            }
            //return PhysicalFile(path, "text/html");
            return Redirect("buy-insta-comments.html");
        }

        //buy---------------------

        [Route("instagram/check-out-insta-followers")]
        public IActionResult checkoutinstafollowers()
        {
            return View();
        }

        [Route("instagram/check-out-insta-post-like")]
        public IActionResult checkoutinstapostlike()
        {
            return View();
        }

        [Route("instagram/check-out-insta-comment")]
        public IActionResult checkoutinstacomment()
        {
            return View();
        }

        public class MasterClassToGetVideoLikeDetails
        {
            public string kind { get; set; }
            public string etag { get; set; }
            public Item[] items { get; set; }
            public Pageinfo pageInfo { get; set; }
        }

        public class Pageinfo
        {
            public int totalResults { get; set; }
            public int resultsPerPage { get; set; }
        }

        public class RegisterRequest
        {
            public string SID { get; set; }
            public string UID { get; set; }
            public string Email { get; set; }
            public string Phoneno { get; set; }
            public string profileurl { get; set; }
            public string TaskId { get; set; }
            public string RAddress { get; set; }
            public string videourl { get; set; }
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
            public IFormFile ImageBase128 { get; set; }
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

        public class TaskMasterModel
        {
            public String Videolink { get; set; }
            public String Description { get; set; }
            public int MembersCount { get; set; }
            public String refrealurl { get; set; }
            public String tittle { get; set; }
            public String PostTitle { get; set; }
            public String Posturl { get; set; }
            public String Taskurl { get; set; }
            public List<TaskMasterModel> pendingTaskListE { get; set; }
            public List<TaskMasterModel> list { get; set; }
            public List<TaskMasterModel> refrealurllist { get; set; }
        }
        public IActionResult whatsapi()
        {
            TaskMasterModel model = new TaskMasterModel();
            string query = "SELECT COUNT(*) FROM WhatsAppGroupMembers WHERE GroupId = @GroupId";

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                // Assuming ki aapke stored procedure 'sp_getWhatsAppGroupMembersCount' members ka count return karta hai
                int membersCount = con.Query<int>("sp_getWhatsAppGroupMembersCount", commandType: CommandType.StoredProcedure).FirstOrDefault();

                // Agar count milta hai to usse model ya kisi variable me store karein
                model.MembersCount = membersCount;

                Console.WriteLine("WhatsApp Group me total members: " + membersCount);
            }

            using (SqlConnection connection = new SqlConnection(strConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@GroupId", 1); // Replace with actual Group ID

                try
                {
                    connection.Open();
                    int memberCount = (int)command.ExecuteScalar();
                    Console.WriteLine("Total members in the group: " + memberCount);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                return View();
            }

        }
    }
}


