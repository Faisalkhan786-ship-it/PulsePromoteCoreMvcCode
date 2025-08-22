using BussinessLogicLayer.UserModels;
using Dapper;
using DataAccessLayer.Repository;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Sln_HypeDapp.Models;
using iText.Kernel.Colors;
using iText.Layout.Borders;
using System.Web;

namespace Sln_HypeDapp.Controllers
{

    public class Member : Controller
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
        public Member(IConfiguration config, IWebHostEnvironment env, IHostingEnvironment hostingEnvironment, IAccounts memberRepo, IWebHostEnvironment hostEnvironment, YouTubeService youTubeService)
        {
            _env = env;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _memberRepo = memberRepo;
            webHostEnvironment = hostEnvironment;
            _youTubeService = youTubeService;

        }





        public IActionResult Index()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            string RegNo = HttpContext.Session.GetString("RegNo");
            List<UserDashBoardModel> tasklistSingleAds = new List<UserDashBoardModel>();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<UserDashBoardModel> tasklistAds = new List<UserDashBoardModel>();
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            UserDashBoardModel model = new UserDashBoardModel();
            List<AccountStatementModel> list = new List<AccountStatementModel>();
            if (RegNo == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    model = _memberRepo.GetUserDashBoard(RegNo);
                    if (HttpContext.Session.GetString("EmailId") != null)
                    {
                        ViewBag.rftxt = "https://pulsepromote.world/signup?REF=" + HttpContext.Session.GetString("EmailId");
                    }
                    else
                    {
                        ViewBag.rftxt = "https://pulsepromote.world/signup?REF=" + model.Email;
                    }
                    if (model != null)
                    {
                        ViewBag.UserId = model.UserId;
                        ViewBag.TotalCoupon = model.TotalCoupon;
                        ViewBag.UsedCoupan = model.UsedCoupan;
                        ViewBag.ExpireCoupon = model.ExpireCoupon;
                        ViewBag.UnUsedCoupan = model.UnUsedCoupan;
                        ViewBag.ActiveCoupan = model.ActiveCoupan;
                        ViewBag.WalletBalance = model.WalletBalance;
                        ViewBag.FundWallet = model.FundWallet;
                        ViewBag.IncomeWallet = model.IncomeWallet;
                        ViewBag.Name = model.Name;
                        ViewBag.Mobile = model.Mobile;
                        ViewBag.Email = model.Email;
                        ViewBag.ReferIncome = model.ReferIncome;
                        ViewBag.Country = model.Country;
                        ViewBag.State = model.State;
                        ViewBag.TotalSpent = model.TotalSpent;
                        ViewBag.WalletIncome = model.WalletIncome;

                        ViewBag.TotalEarning = model.TotalEarning;
                        ViewBag.TaskIncomeWallet = model.TaskIncomeWallet;
                        ViewBag.RegDate = model.RegDate;

                        ViewBag.ReferalCode = model.ReferalCode;
                        ViewBag.UserImage = model.UserImage;
                        ViewBag.Address = model.Address;

                        ViewBag.YoutubeShareStatus = model.YoutubeShareStatus;
                        ViewBag.YoutubeViewStatus = model.YoutubeViewStatus;
                        ViewBag.YoutubeLikeStatus = model.YoutubeLikeStatus;
                        ViewBag.YoutubeSubscribeStatus = model.YoutubeSubscribeStatus;
                        ViewBag.YoutubeCommentStatus = model.YoutubeCommentStatus;

                        ViewBag.TotalTeamPointPoints = model.TotalTeamPointPoints;
                        ViewBag.QualifyTeamPointPoints = model.QualifyTeamPointPoints;


                        ViewBag.PendingPoints = model.PendingPoints;

                        ViewBag.NoofLevelsOpen = model.NoofLevelsOpen;
                        ViewBag.TotalTeamMembers = model.TotalTeamMembers;
                        ViewBag.PointsWithdrawal = model.PointsWithdrawal;
                        ViewBag.TotalPoints = model.TotalPoints;
                        ViewBag.TodayPoints = model.TodayPoints;


                        HttpContext.Session.SetString("UsersName", model.Name);
                        HttpContext.Session.SetString("UsersImage", model.UserImage);
                    }

                    //dybnic Dash bboard Content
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
                    }                    //dybnic Dash bboard Content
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

                    //Google Review
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 19);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.GoogleReview = "Google Review like task Avaliable";
                        }
                    }

                    //yt Viewa
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 1);
                        param.Add("@MaxCount", 2);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.Youtube = "yt View task Avaliable";
                        }
                    }

                    //yt likes
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 7);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.Youtubelikes = "yt like task Avaliable";
                        }
                    }



                    //yt YoutubeComments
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
                            ViewBag.YoutubeComments = "yt Comment task Avaliable";
                        }
                    }

                    //yt share
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 5);
                        param.Add("@MaxCount", 2);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.Youtubeshare = "yt Comment task Avaliable";
                        }
                    }

                    ////yt Subscribe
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
                            ViewBag.Youtubesub = "yt Subscribe task Avaliable";
                        }
                    }

                    //fb page likes
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 2);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.fbfollowers = "fb followers task Avaliable";
                        }
                    }

                    //fb page follow
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 8);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.fbpagelike = "fb followers task Avaliable";
                        }
                    }

                    // fb post post like
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 9);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.fboostlike = "fb post task task Avaliable";
                        }
                    }

                    //fb post share
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 10);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.fboostshare = "fb post Share task task Avaliable";
                        }
                    }

                    //fb post Comments
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 18);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.fbpostcomment = "fb post comment task task Avaliable";
                        }
                    }

                    //insta page Follow
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 4);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.instapage = "insta page follow";
                        }
                    }

                    //insta post Comments
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 12);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.instacomment = "insta page comment";
                        }
                    }

                    //insta post share
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 11);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.instapostshare = "insta page share";
                        }
                    }

                    ////insta post like
                    //using (SqlConnection con = new SqlConnection(strConnectionString))
                    //{
                    //    if (con.State == ConnectionState.Closed)
                    //        con.Open();
                    //    DynamicParameters param = new DynamicParameters();
                    //    param.Add("@regno", Convert.ToInt32(UserSession));
                    //    param.Add("@Package", 13);
                    //    param.Add("@MaxCount", 1);
                    //    listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                    //    if (listPendingTask.Count > 0)
                    //    {
                    //        ViewBag.instapostlike = "insta page share";
                    //    }
                    //}

                    ////telegram
                    //using (SqlConnection con = new SqlConnection(strConnectionString))
                    //{
                    //    if (con.State == ConnectionState.Closed)
                    //        con.Open();
                    //    DynamicParameters param = new DynamicParameters();
                    //    param.Add("@regno", Convert.ToInt32(UserSession));
                    //    param.Add("@Package", 17);
                    //    param.Add("@MaxCount", 2);
                    //    listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                    //}

                    //Affliate task
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 21);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.Affiliate = "Affiliate task";
                        }
                    }

                    //Affliate task 2
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 53);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.Affiliate2 = "Affiliate task";
                        }
                    }

                    //Affliate task 2
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(UserSession));
                        param.Add("@Package", 54);
                        param.Add("@MaxCount", 1);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        if (listPendingTask.Count > 0)
                        {
                            ViewBag.Affiliate3 = "Affiliate task";
                        }
                    }

                }
                catch (Exception ex)
                {
                }
            }

            return View(model);
        }

        public void UpdatePendingTokenDepositStatus(string Regno)
        {
            string Id = "";
            string regno = "";
            string WalletAddress = "";
            string TokenAmount = "";
            string TransHash = "";
            string USDAmount = "";

            try
            {
                DataTable dt = objDUT.GetDataTable("usp_GetTronHashForCheckTokenDeposit " + Regno + " ");
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        Id = dr["Id"].ToString();
                        regno = dr["regno"].ToString();
                        WalletAddress = dr["WalletAddress"].ToString();
                        TokenAmount = dr["TokenAmount"].ToString();
                        TransHash = dr["TransHash"].ToString();
                        USDAmount = dr["USDAmount"].ToString();
                        bool Status = checkTransactionStatus(TransHash);
                        if (Status == true)
                        {
                            int res = 0;
                            res = ProcessToDepositToken(Id, regno, WalletAddress, TokenAmount, TransHash, USDAmount);
                        }
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {


            }
        }
        public int ProcessToDepositToken(string Id, string regno, string WalletAddress, string TokenAmount, string TransHash, string USDAmount)
        {
            try
            {

                if (Utility.checkSqlInjection(TransHash))
                {
                    return 0;
                }

                if (Utility.checkSqlInjection(WalletAddress))
                {
                    return 0;
                }


                if (Utility.checkSqlInjection(regno))
                {
                    return 0;
                }



                if (Utility.checkSqlInjection(TokenAmount))
                {
                    return 0;
                }
                if (Utility.checkSqlInjection(USDAmount))
                {
                    return 0;
                }

                string strSPInsert = "USP_depositCoinFund";

                SqlParameter[] objMemInsert = new SqlParameter[7];

                objMemInsert[0] = new SqlParameter("@regno", SqlDbType.Int, 4);
                objMemInsert[0].Value = Convert.ToInt32(regno);

                objMemInsert[1] = new SqlParameter("@OnlineFundDeposit", SqlDbType.Decimal, 4);
                objMemInsert[1].Value = USDAmount;



                objMemInsert[2] = new SqlParameter("@txtId", SqlDbType.VarChar, 200);
                objMemInsert[2].Value = TransHash;



                objMemInsert[3] = new SqlParameter("@Id", SqlDbType.Int, 4);
                objMemInsert[3].Value = Convert.ToInt32(Id);


                objMemInsert[4] = new SqlParameter("@TokenAmount", SqlDbType.VarChar, 200);
                objMemInsert[4].Value = TokenAmount;

                objMemInsert[5] = new SqlParameter("@IsToken", SqlDbType.VarChar, 20);
                objMemInsert[5].Value = "1";

                objMemInsert[6] = new SqlParameter("@IntResult", SqlDbType.Int, 4);
                objMemInsert[6].Direction = ParameterDirection.Output;

                int intResult = objDUT.ExecuteSqlSP(objMemInsert, strSPInsert);
                if (intResult > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {
                return 0;
            }

        }

        public bool checkTransactionStatus(string TransHas)
        {
            bool result = true;
            string NewTransHas = " a" + TransHas;
            try
            {

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
                WebClient client = new WebClient();
                string baseurl = "https://login2021.hypenext.io/?trxHash=" + NewTransHas + "";

                Stream data = client.OpenRead(baseurl);
                StreamReader reader = new StreamReader(data);
                var readData = reader.ReadToEnd();
                MasterClassToGetTrasnStatus model = new MasterClassToGetTrasnStatus();
                model = JsonConvert.DeserializeObject<MasterClassToGetTrasnStatus>(readData);
                bool transStatus = model.data.status;
                result = transStatus;
            }
            catch (Exception ex)
            {

                result = false;
            }
            return result;
        }
        public IActionResult ChangePassword()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            ChangePasswordModel model = new ChangePasswordModel();
            List<ChangePasswordModel> tasklistSingleAds = new List<ChangePasswordModel>();
            List<ChangePasswordModel> tasklistAds = new List<ChangePasswordModel>();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                //Youtube View Ads Content list
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PackageId", 34);
                    tasklistAds = con.Query<ChangePasswordModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
                }

                //Youtube View Ads Content top 1 Records 
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PackageId", 34);
                    tasklistSingleAds = con.Query<ChangePasswordModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
                }
                model.tasklistAds = tasklistAds;
                model.tasklistSingleAds = tasklistSingleAds;
                return View(model);
            }
        }

        public IActionResult Coupons()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            return View();
        }
        public IActionResult transferfundtieupCompany()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            return View();
        }
        public IActionResult UnUsedCoupons()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            return View();
        }
        public IActionResult UsedCoupons()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            return View();
        }

        public IActionResult WalletStatement()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            AccountStatementModel model = new AccountStatementModel();
            List<AccountStatementModel> list = new List<AccountStatementModel>();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", Convert.ToInt64(UserSession));

                    list = con.Query<AccountStatementModel>("Nusp_GetTransactionHistoryForUser", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.list = list;
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordModel model)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                if (string.IsNullOrEmpty(model.CurrentPassword))
                {


                    TempData["MessageInfo"] = "Please Enter Current Password.";
                    return View();
                }
                string result = Convert.ToString(objDUT.GetScalar("Nusp_CheckUserPassword '" + model.CurrentPassword.Trim() + "'"));
                if (Convert.ToInt32(result) == 0)
                {
                    TempData["MessageInfo"] = "Wrong Current Password.";
                    return View();

                }
                if (string.IsNullOrEmpty(model.NewPassword))
                {


                    TempData["MessageInfo"] = "Please Enter New Password.";
                    return View();
                }

                if (string.IsNullOrEmpty(model.ConfirmPassword))
                {

                    TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                    TempData["Message"] = "Please Enter Confirm Password Password.";
                    return View();
                }

                if (model.NewPassword == model.ConfirmPassword)
                {
                    try
                    {
                        model.RegNo = UserSession;
                        int res = _memberRepo.ChangeUserPassword(model);

                        if (res == 1)
                        {
                            TempData["MessageInfo"] = "Password Cahnged Successfully.";
                            return View();
                        }
                        else if (res == 0)
                        {
                            TempData["MessageInfo"] = "Please enter correct current  password .";
                            return View();
                        }
                        else
                        {
                            TempData["Message"] = "Server error in change password,Please try again.";

                            return View();
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["MessageInfo"] = "Server error in change password,Please try again.";

                        return View();
                    }
                }
                else
                {

                    TempData["MessageInfo"] = "New Password and Confirm Password Does Not Match.";
                    return View();
                }

            }
        }
        public IActionResult NewRegistration()
        {
            return View();
        }
        public IActionResult Add_Fund()
        {
            string RegNo = HttpContext.Session.GetString("RegNo");
            FundDepositModel model = new FundDepositModel();

            List<FundDepositModel> list = new List<FundDepositModel>();

            if (RegNo == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                UpdatePendingTokenDepositStatus(RegNo);
                ViewBag.hdnregno = HttpContext.Session.GetString("RegNo");
                ViewBag.lblcoinrate = String.Format("{0:f}", objDUT.GetScalar("select isnull(limits,0)   FROM settings with (nolock)   WHERE   sid=23 "));


                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt64(RegNo));
                    list = con.Query<FundDepositModel>("usp_GetTransactionHistoryForDepositCoin", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.list = list;
            }
            return View(model);
        }
        public IActionResult FundTransferMainToTopup()
        {

            return View();
        }
        public IActionResult TradingToTrading()
        {
            return View();
        }
        public IActionResult WorkingToWorking()
        {
            return View();
        }
        public IActionResult TopupAnotheruser()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");

            UserProfileModel model = new UserProfileModel();
            string RegNo = HttpContext.Session.GetString("RegNo");

            if (RegNo == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    model = _memberRepo.GetUserprofile(Convert.ToInt32(UserSession));
                    ViewBag.topUpBalance = model.topUpBalance;
                    TempData["emailid"] = model.emailID;
                    TempData["name"] = model.FName;
                    TempData["topUpBalance"] = model.topUpBalance;

                }
                catch (Exception ex)
                {


                }
                return View();
            }
        }

        [HttpPost]
        public Result GetNameByUserId(RegisterRequest objRegisterRequest)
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
                obj.message = "SponserId does not exists";
                return obj;
            }
            return obj;
        }

        public IActionResult SystemWalletTransfer()
        {
            return View();
        }

        public IActionResult WithdrawalRequest()
        {
            string RegNo = HttpContext.Session.GetString("RegNo");

            ViewBag.uKid = HttpContext.Session.GetString("uKid");

            if (RegNo == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", RegNo);
                    string IntrectiveWithdrawalBalance = con.Query<string>("usp_GetIntrectiveWithdrawalBalance", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                    ViewBag.IntrectiveWithdrawalBalance = Convert.ToDecimal(IntrectiveWithdrawalBalance);
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", RegNo);
                    int withdrawalCount = con.Query<int>("usp_GetIntrectiveWithdrawalCount", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.withdrawalCount = withdrawalCount;
                }

                IntrectiveWithdrawalModel obj = new IntrectiveWithdrawalModel();
                List<IntrectiveWithdrawalModel> list = new List<IntrectiveWithdrawalModel>();

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", RegNo);
                    obj = con.Query<IntrectiveWithdrawalModel>("usp_getMandatoryDetailsWithdrwl", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();

                    list = con.Query<IntrectiveWithdrawalModel>("NPS_withdrawalPaymentMode", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.PaymentModeList = new SelectList(list, "caption", "caption");
                }
                //DataTable dt = objDUT.GetDataTable("select   mobile,  cday =DATENAME(dw,dateadd(mi,330,getutcdate())) ,fname+' '+isnull(lName,'') as Name,emailid ,fname,isnull(corebank,'') as bank,isnull(BitCoin,'') as btcadres, isnull(accountno,'') as accno,isnull(branchcode,'') as bcode,isnull(ifsccode,'') as icode,isnull(mempan,'') as mpan from member_master with (nolock)  where regno=" + Convert.ToInt64(RegNo) + "");

                ViewBag.lblemail = obj.emailid;
                TempData["emailid"] = obj.emailid;
                TempData["name"] = obj.Name;
                TempData["WalletAddress"] = obj.btcadres;
                TempData["BankAccNo"] = obj.accno;
                //  TempData["datatbl"] = obj;
                try
                {
                    //------------- Get account balance
                    ViewBag.lblcoinrate = "0";
                    Amount = Convert.ToDouble(obj.minWid);
                    //     TempData["amt"] = Amount;
                    ViewBag.lblMin = Amount;


                }
                catch
                {

                }
            }
            return View();
        }

        [HttpPost]
        public Result SendWithdrawalRequest(WithdrawalRequestModel model)
        {
            Result obj = new Result();


            if (string.IsNullOrEmpty(model.Amount))
            {

                obj.message = "Please Enter Amount.";
                obj.status = "failed";
                return obj;

            }
            if (Convert.ToDouble(model.TotalBalnce) < Convert.ToDouble(model.MinAmount))
            {

                obj.message = "You have Insufficient  balance.";
                obj.status = "failed";
                return obj;
            }
            if (Convert.ToDouble(model.Amount) < Convert.ToDouble(model.MinAmount))
            {

                obj.message = "Please enter minimum   $ " + model.MinAmount + "";
                obj.status = "failed";
                return obj;
            }
            //if (Convert.ToDouble(model.Amount) > Convert.ToDouble(model.TotalBalnce))
            //{


            //    obj.message = "Insufficient Wallet Balance.";
            //    obj.status = "failed";
            //    return obj;
            //}
            //paymend mode --trc20 
            //double coinrate = Convert.ToDouble(model.coinRate);
            //double totalcoinvalue = Convert.ToDouble(model.Amount) * 1 / coinrate;
            //TempData["lbltokenvalue"] = string.Format("{0:f}", totalcoinvalue);
            if (string.IsNullOrEmpty(model.WalletAddress))
            {

                obj.message = "Please enter  TRC20  wallet address .";
                obj.status = "failed";
                return obj;
            }
            string checkwidsameday = "select count(*) from member_account with (nolock)  where cast(transdate as date)=cast(dateaDD(mi,330,getutcdate())  as date)  and transtype='Fund Withdrawal' and regno=" + Convert.ToInt32(HttpContext.Session.GetString("RegNo"));
            if (Convert.ToInt32(objDUT.GetScalar(checkwidsameday)) > 0)
            {
                obj.message = "Sorry! Same Day Allowed only 1 Withdrawal Request Accepted,Please try next day.";
                obj.status = "failed";
                return obj;

            }
            if (model.otp == "")
            {

                obj.message = "Enter OTP Code !.";
                obj.status = "failed";
                return obj;
            }
            else
            {
                if (model.otp != Convert.ToString(Convert.ToString(HttpContext.Session.GetString("OTP"))))
                {

                    obj.message = "OTP Code is not Match, Please Enter Correct !!";
                    obj.status = "failed";
                    return obj;
                }
            }
            if (Utility.checkSqlInjection(model.otp))
            {

                obj.message = "<Strong>*Please Enter Correct OTP Code ! </strong>  ";
                obj.status = "failed";
                return obj;

            }
            autowitdstatus = Convert.ToInt32(objDUT.GetScalar("NPS_WithdrwalActiveIds " + Convert.ToInt64(HttpContext.Session.GetString("RegNo")) + ""));
            if (autowitdstatus == 2)
            {

                obj.message = "<Strong>*Sorry ! Withdrawal not permitted </strong>  ";
                obj.status = "failed";
                return obj;
            }
            try
            {
                //************ create Parameter List **********
                SqlParameter[] arrParam = new SqlParameter[9];
                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt64(HttpContext.Session.GetString("RegNo"));
                arrParam[1] = new SqlParameter("@Amount", SqlDbType.Decimal);
                arrParam[1].Value = model.Amount;

                arrParam[2] = new SqlParameter("@PayMode", SqlDbType.VarChar, 10);
                arrParam[2].Value = model.PaymentMode;

                arrParam[3] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[3].Direction = ParameterDirection.Output;

                arrParam[4] = new SqlParameter("@BankName", SqlDbType.VarChar, 50);
                arrParam[4].Value = Convert.ToString(TempData["emailid"]);

                arrParam[5] = new SqlParameter("@acName", SqlDbType.VarChar, 100);
                arrParam[5].Value = Convert.ToString(TempData["emailid"]);

                arrParam[6] = new SqlParameter("@AccountNo", SqlDbType.VarChar, 100);
                arrParam[6].Value = Convert.ToString(TempData["BankAccNo"]);  //

                arrParam[7] = new SqlParameter("@barnch", SqlDbType.VarChar, 100);
                arrParam[7].Value = model.WalletAddress.Trim();

                arrParam[8] = new SqlParameter("@IFSC", SqlDbType.VarChar, 100);
                arrParam[8].Value = Convert.ToString(TempData["WalletAddress"]);
                int intResult = 0;
                //************ Save Details in Database

                intResult = objDUT.ExecuteSqlSP(arrParam, "SP_RequestWithDrwa");

                if (intResult == 1)
                {
                    obj.message = "Withdrawal request successfully.Please wait for approval";
                    obj.status = "Succeed";
                    return obj;


                }
                else if (intResult == 2)
                {

                    obj.message = "Insufficient Wallet Balance";
                    obj.status = "failed";
                    return obj;
                }
                else
                {


                    obj.message = "Server Error in Withdrawal,Please Wait.";
                    obj.status = "failed";
                    return obj;
                    //Response.Redirect("ESuccess.aspx?c=fail", false);
                }
            }
            catch (Exception EX)
            {


                obj.message = EX.Message;
                obj.status = "failed";
                return obj;
            }
        }

        [HttpPost]
        public Result SendOtpForTransferFundToOtherUser(WithdrawalRequestModel model)
        {
            Result obj = new Result();
            try
            {
                TempData["OTP"] = RandomString();
                HttpContext.Session.SetString("OTP", TempData["OTP"].ToString());


                if (string.IsNullOrEmpty(model.UserId))
                {

                    obj.message = "Please Enter UserId .";
                    obj.status = "failed";
                    return obj;
                }

                if (string.IsNullOrEmpty(model.Name))
                {

                    obj.message = "Please Enter UserId .";
                    obj.status = "failed";
                    return obj;
                }
                if (string.IsNullOrEmpty(model.Amount))
                {

                    obj.message = "Please Enter Amount.";
                    obj.status = "failed";
                    return obj;

                }
                string otp = Convert.ToString(TempData["OTP"]);
                string walletadress = model.WalletAddress;
                string Emailid = Convert.ToString(TempData["emailid"]);
                string name = Convert.ToString(TempData["name"]);
                string amount = model.Amount;

                if (Convert.ToDecimal(model.Amount) < Convert.ToDecimal(TempData["topUpBalance"]))
                {
                    SendOnTransferAmountToAnotherUser(Emailid, name, amount, otp);
                    obj.message = "OTP Sent on Registered Email.";
                    obj.status = "Succeed";
                    return obj;
                }
                else
                {

                    obj.message = "You Have Insufficient Wallet Balance.";
                    obj.status = "failed";
                    return obj;

                }

            }
            catch { }
            return obj;
        }

        [HttpPost]
        public Result ProcessTransferFundToOtherUser(WithdrawalRequestModel model)
        {

            Result obj = new Result();
            try
            {
                //TempData["OTP"] = RandomString();
                //HttpContext.Session.SetString("OTP", TempData["OTP"].ToString());


                if (string.IsNullOrEmpty(model.UserId))
                {

                    obj.message = "Please Enter UserId .";
                    obj.status = "failed";
                    return obj;
                }

                if (string.IsNullOrEmpty(model.Name))
                {

                    obj.message = "Please Enter UserId .";
                    obj.status = "failed";
                    return obj;
                }
                if (string.IsNullOrEmpty(model.Amount))
                {

                    obj.message = "Please Enter Amount.";
                    obj.status = "failed";
                    return obj;

                }

                if (string.IsNullOrEmpty(model.otp))
                {

                    obj.message = "Please Enter OTP.";
                    obj.status = "failed";
                    return obj;

                }

                if (model.otp.ToString() != HttpContext.Session.GetString("OTP"))
                {

                    obj.message = "OTP does not match,try again.";
                    obj.status = "failed";
                    return obj;

                }

                try
                {
                    long longtoRegNo = Convert.ToInt64(objDUT.GetScalar("select regno from member_master  with (nolock)   where loginid='" + model.UserId + "'"));
                    if (longtoRegNo < 2)
                    {

                        obj.message = "User Name Is Invalid !!.";
                        obj.status = "failed";
                        return obj;
                    }
                    SqlParameter[] arrParam = new SqlParameter[5];
                    arrParam[0] = new SqlParameter("@regno", SqlDbType.BigInt);
                    arrParam[0].Value = Convert.ToInt64(HttpContext.Session.GetString("RegNo"));
                    arrParam[1] = new SqlParameter("@RegnoReciver", SqlDbType.BigInt);
                    arrParam[1].Value = longtoRegNo;
                    arrParam[2] = new SqlParameter("@fundtye", SqlDbType.VarChar, 20);
                    arrParam[2].Value = "FundTransfer";
                    arrParam[3] = new SqlParameter("@trnsamount", SqlDbType.Decimal);
                    arrParam[3].Value = Convert.ToDouble(model.Amount);
                    arrParam[4] = new SqlParameter("@intResult", SqlDbType.Int);
                    arrParam[4].Direction = ParameterDirection.Output;
                    //************ Save Details in Database
                    int intResult = objDUT.ExecuteSqlSP(arrParam, "sp_FundTransferTokenToToken");

                    if (intResult == 1)
                    {


                        obj.message = "Fund Transfer Successfully .";
                        obj.status = "Succeed";
                        return obj;
                    }
                    else if (intResult == 3)
                    {

                        obj.message = "Please Enter Personal Downline Team UserID .";
                        obj.status = "failed";
                        return obj;


                    }
                    else if (intResult == 2)
                    {


                        obj.message = "Insufficient E-Wallet Balance.";
                        obj.status = "failed";
                        return obj;
                    }
                    else
                    {


                        obj.message = "Insufficient E-Wallet Balanc or Enter Correct Amount.";
                        obj.status = "failed";
                        return obj;
                    }
                }
                catch (Exception)
                {
                    obj.message = "Server eroor.";
                    obj.status = "failed";
                    return obj;
                }
            }
            catch
            {
                obj.message = "Server eroor.";
                obj.status = "failed";
                return obj;
            }
            return obj;
        }

        public void SendOnTransferAmountToAnotherUser(string EmailID, string Name, string widamt, string otp)
        {
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("Hello " + Name + "<br/><br/>");
                html.Append("OTP Code for Fund Withdrawal  is " + otp + "<br/><br/>");
                html.Append("Transfer  amount is $  " + widamt + "<br/><br/>");

                html.Append("If you have not requested otp for the transfer amount please contact immediately support department.");
                html.Append("<br/>");
                html.Append("<br/>");
                // html.Append("Please note that we Btcxp.com UK Limited supports instant deposit and withdrawal function, Please keep your password safe. In case of password theft. We are not responsible for the same. ");
                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");
                //end body
                bool result = oUtility.SendOnForgotPassword(EmailID, "OTP For Transfer Amount", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }
        }

        [HttpPost]
        public Result SendOtp(WithdrawalRequestModel model)
        {

            Result obj = new Result();
            try
            {
                TempData["OTP"] = RandomString();
                HttpContext.Session.SetString("OTP", TempData["OTP"].ToString());
                if (string.IsNullOrEmpty(model.Amount))
                {

                    obj.message = "Please Enter Amount.";
                    obj.status = "failed";
                    return obj;

                }
                if (Convert.ToDouble(model.TotalBalnce) < Convert.ToDouble(model.MinAmount))
                {

                    obj.message = "You have Insufficient  balance.";
                    obj.status = "failed";
                    return obj;
                }
                if (Convert.ToDouble(model.Amount) < Convert.ToDouble(model.MinAmount))
                {

                    obj.message = "Please enter minimum   $ " + model.MinAmount + "";
                    obj.status = "failed";
                    return obj;
                }
                if (Convert.ToDouble(model.Amount) > Convert.ToDouble(model.TotalBalnce))
                {
                    obj.message = "Insufficient Wallet Balance.";
                    obj.status = "failed";
                    return obj;
                }
                if (string.IsNullOrEmpty(model.WalletAddress))
                {
                    obj.message = "Please Account Details .";
                    obj.status = "failed";
                    return obj;
                }


                string otp = Convert.ToString(TempData["OTP"]);
                string walletadress = model.WalletAddress;
                string Emailid = Convert.ToString(TempData["emailid"]);
                string name = Convert.ToString(TempData["name"]);
                string amount = model.Amount;
                int chkwidsatatus = Convert.ToInt32(objDUT.GetScalar("select isnull(limits,0) from settings with (nolock) where sid=30"));
                if (chkwidsatatus == 0)
                {
                    SendOnSuccessRegistration(Emailid, name, amount, otp, walletadress);
                    obj.message = "OTP Sent on Registered Email.";
                    obj.status = "Succeed";
                    return obj;
                }
                else
                {

                    obj.message = "Your withdrawal is off please contact to support team.";
                    obj.status = "Succeed";
                    return obj;

                }
            }
            catch { }
            return obj;
        }
        public void SendOnSuccessRegistration(string EmailID, string Name, string widamt, string otp, string walletadress)
        {

            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("Hello " + Name + "<br/><br/>");
                html.Append("OTP Code for Fund Withdrawal  is " + otp + "<br/><br/>");
                html.Append("Fund Withdrawal  amount is $  " + widamt + "<br/><br/>");
                html.Append("Your Wallet Address is " + walletadress + " <br/><br/>");
                html.Append("If you have not requested otp for the withdrawal please contact immediately support department.");
                html.Append("<br/>");
                html.Append("<br/>");
                // html.Append("Please note that we Btcxp.com UK Limited supports instant deposit and withdrawal function, Please keep your password safe. In case of password theft. We are not responsible for the same. ");
                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");
                //end body
                bool result = oUtility.SendOnForgotPassword(EmailID, "OTP For Fund Withdrawal", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }

        }

        public class WithdrawalRequestModel
        {
            public string Amount { get; set; }
            public string lbltotaltoken { get; set; }
            public string upiid { get; set; }
            public string MaxAmount { get; set; }
            public string MinAmount { get; set; }
            public string TotalBalnce { get; set; }
            public string WalletAddress { get; set; }
            public string coinRate { get; set; }
            public string address { get; set; }
            public string otp { get; set; }


            public string amountlist { get; set; }
            public string amountusd { get; set; }
            public string kid { get; set; }
            public string level { get; set; }
            public string TokenAmount { get; set; }
            public string BNBAmount { get; set; }
            public string TokenRateInUSD { get; set; }
            public string actionType { get; set; }
            public string PaymentMode { get; set; }



            public string reqId { get; set; }
            public string Name { get; set; }
            public string UserId { get; set; }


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

        public IActionResult SwapWalletStatement(string TransType)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            SwapWalletStatementModel model = new SwapWalletStatementModel();
            SwapWalletStatementModel modelblnc = new SwapWalletStatementModel();
            SwapWalletStatementModel paramObj = new SwapWalletStatementModel();
            List<SwapWalletStatementModel> list = new List<SwapWalletStatementModel>();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", UserSession);
                    modelblnc = con.Query<SwapWalletStatementModel>("usp_GetSwapWalletBalance", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.TopupWalletBalnce = modelblnc.TopupWalletBalnce;
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", UserSession);
                    list = con.Query<SwapWalletStatementModel>("usp_GetTransTypeTopupWallet", param, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.TransactionList = new SelectList(list, "transType", "transType");
                }
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetSwapWalletStatement(paramObj);
                    if (TransType != null)
                    {
                        model.SwapWalletStatementlist = model.SwapWalletStatementlist.Where(m => m.transType == TransType).ToList();
                    }

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult WorkingWalletHistory(string TransType)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            WorkingWalletHistoryModel model = new WorkingWalletHistoryModel();
            WorkingWalletHistoryModel paramObj = new WorkingWalletHistoryModel();
            List<WorkingWalletHistoryModel> ddlObj = new List<WorkingWalletHistoryModel>();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", UserSession);
                        string WorkingIncomeBalance = con.Query<string>("usp_GetWorkingIncomeBalance", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        ViewBag.WorkingIncomeBalance = WorkingIncomeBalance;
                    }

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", UserSession);
                        ddlObj = con.Query<WorkingWalletHistoryModel>("usp_GetTransTypeWrkingWalletIncome", param, commandType: CommandType.StoredProcedure).ToList();
                        ViewBag.TransactionList = new SelectList(ddlObj, "TransType", "TransType");
                    }
                    //

                    if (TransType == null || TransType == "")
                    {
                        paramObj.RegNo = UserSession;
                        paramObj.TransType = "";
                    }
                    else
                    {
                        paramObj.RegNo = UserSession;
                        paramObj.TransType = TransType;
                    }

                    model = _memberRepo.GetWorkingWalletHistory(paramObj);


                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult SystemWallet()
        {
            return View();
        }

        public IActionResult AccStatementCoin()
        {

            string UserSession = HttpContext.Session.GetString("RegNo");
            AccStatementCoinModel model = new AccStatementCoinModel();
            AccStatementCoinModel paramObj = new AccStatementCoinModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetAccStatementCoin(paramObj);
                }
                catch (Exception ex)
                {
                }
            }



            return View(model);
        }

        public IActionResult Account_Upgrade()
        {
            List<AccountUpgradeModel> DDlList = new List<AccountUpgradeModel>();
            AccountUpgradeModel blncObj = new AccountUpgradeModel();
            string UserSession = HttpContext.Session.GetString("RegNo");
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                @TempData["RegNo"] = UserSession;
                try
                {


                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();

                        param.Add("@regno", UserSession);
                        blncObj = con.Query<AccountUpgradeModel>("SPGetUserWallet", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        TempData["lblTopupwallet"] = blncObj.DepositWalet;



                    }


                }
                catch (Exception ex)
                {
                }
            }
            return View();
        }
        [HttpPost]
        public Result CheckUpgradeAccount(CheckUpgradeModel model)
        {
            Result result = new Result();

            if (model.PackageAmount == "0" || model.PackageAmount == "")
            {
                result.status = "failed";
                result.message = "Please Enter Package Amount.";
                return result;
            }
            if (Utility.checkSqlInjection(model.PackageAmount))
            {

                result.status = "failed";
                result.message = "Please Enter Pakage AMount.";
                return result;
            }

            if (string.IsNullOrEmpty(model.UserId))
            {
                result.status = "failed";
                result.message = "Please Enter UserId.";
                return result;
            }
            if (Utility.checkSqlInjection(model.UserId))
            {
                result.status = "failed";
                result.message = "Please Enter UserId.";
                return result;
            }

            if (Utility.checkSqlInjection(model.Name))
            {
                result.status = "failed";
                result.message = "Please Enter Name.";
                return result;
            }

            ulngRegNo = objUT.GetRegistrationNo(model.UserId);
            if (ulngRegNo < 2)
            {
                result.status = "failed";
                result.message = "Please Enter Correct UserId UserId.";
                return result;
            }

            decimal Totavilableamt = 0;

            Totavilableamt = Convert.ToDecimal(model.DepositWalet);
            Random random = new Random();
            // ViewState["randomnoforrec"] = random.Next(10000);

            string kitPrice = "0";

            kitPrice = String.Format("{0:f}", model.PackageAmount);
            TempData["kitPrice"] = kitPrice;

            //chk bala
            decimal TotKitPrice = 0, topupwallet = 0;

            topupwallet = Convert.ToDecimal(model.DepositWalet);

            TotKitPrice = Convert.ToDecimal(kitPrice);


            if (topupwallet < TotKitPrice)
            {
                result.status = "failed";
                result.message = "Sorry ! Insufficient Topup Fund (Please Deposit Fund in Topup Wallet.";
                return result;

            }

            int success = 0;
            if (topupwallet >= TotKitPrice)
            {
                success = 1;
            }
            if (success > 0)
            {
                TempData["FirstProcess"] = "Completed";
                result.status = "succeed";
                result.message = "Ready to go next process.";
                return result;
            }
            else
            {
                result.status = "failed";
                result.message = "Sorry ! Insufficient Balance (Please Deposit Fund in Topup Wallet.";
                return result;


            }

        }
        public Result ProcessUpgradeAccount(CheckUpgradeModel model)
        {
            Result result = new Result();

            if (model.PackageAmount == "0" || model.PackageAmount == "")
            {
                result.status = "failed";
                result.message = "Please Enter Package Amount.";
                return result;
            }
            if (Utility.checkSqlInjection(model.PackageAmount))
            {

                result.status = "failed";
                result.message = "Please Enter Package Amount.";
                return result;
            }

            if (string.IsNullOrEmpty(model.UserId))
            {
                result.status = "failed";
                result.message = "Please Enter UserId.";
                return result;
            }
            if (Utility.checkSqlInjection(model.UserId))
            {
                result.status = "failed";
                result.message = "Please Enter UserId.";
                return result;
            }

            if (Utility.checkSqlInjection(model.Name))
            {
                result.status = "failed";
                result.message = "Please Enter Name.";
                return result;
            }

            lngRegNo = objUT.GetRegistrationNo(model.UserId);
            if (lngRegNo < 2)
            {
                result.status = "failed";
                result.message = "Please Enter Correct UserId UserId.";
                return result;
            }

            try
            {
                double topupfwaletused = 0;
                topupfwaletused = Convert.ToDouble(model.DepositWalet);

                if (topupfwaletused < Convert.ToDouble(model.KitPrice))
                {
                    result.status = "failed";
                    result.message = "Sorry ! Insufficient Balance.";
                    return result;
                }
                int ukid = Convert.ToInt32(model.PackageAmount);
                if (int.Parse(objDUT.GetScalar(" NSP_checkSameTopup " + lngRegNo + "," + ukid + " ").ToString()) == 0)
                {
                    result1 = objDUT.ExecuteSql("SP_UpgradeAccount " + lngRegNo + "," + ukid + "," + Convert.ToInt64(HttpContext.Session.GetString("RegNo")) + "  ");
                    try
                    {
                        if (result1 > 0)
                        {
                            result.status = "succeed";
                            result.message = "Trading Account has been Activated Sucessfully - " + model.UserId + "";
                            return result;
                        }
                        else
                        {
                            result.status = "failed";
                            result.message = "Please try to upgrade greater than current topup amount <br/> Insufficient Toupup Fund.";
                            return result;
                        }
                    }

                    catch (Exception ex)
                    {

                        result.status = "failed";
                        result.message = ex.Message;
                        return result;
                    }

                }
                else
                {

                    result.status = "failed";
                    result.message = "Sorry ! From This Package Your ID is Already Topuped. Please Enter Another Amount. ";
                    return result;
                }
            }
            catch (Exception ex)
            {

                result.status = "failed";
                result.message = "Some Error, Please Try Later. ";
                return result;
            }

        }
        public class CheckUpgradeModel
        {
            public string UserId { get; set; }
            public string PackageId { get; set; }
            public string Name { get; set; }
            public string MyProperty { get; set; }
            public string workingWalet { get; set; }
            public string DepositWalet { get; set; }
            public string KitPrice { get; set; }
            public string PackageAmount { get; set; }

        }
        public class IncomeWalletStatementModel
        {
            public string UserId { get; set; }
            public string Id { get; set; }
            public string TransDate { get; set; }
            public string Credit { get; set; }
            public string Debit { get; set; }
            public string Remark { get; set; }
            public string transtype { get; set; }
            public List<IncomeWalletStatementModel> list { get; set; }
        }

        public IActionResult PersonalTeam(string level)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            PersonalTeamListModel model = new PersonalTeamListModel();
            PersonalTeamListModel paramObj = new PersonalTeamListModel();
            List<PersonalTeamListModel> list = new List<PersonalTeamListModel>();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    if (level != null)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@mregno", Convert.ToInt64(UserSession));
                            param.Add("@level", Convert.ToInt32(level));
                            list = con.Query<PersonalTeamListModel>("Nsp_PersoalTeamMember", param, commandType: CommandType.StoredProcedure).ToList();

                        }
                    }
                    else
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@mregno", Convert.ToInt64(UserSession));
                            param.Add("@level", 1);
                            list = con.Query<PersonalTeamListModel>("Nsp_PersoalTeamMember", param, commandType: CommandType.StoredProcedure).ToList();

                        }
                    }
                    //
                    model.directmemberlist = list;
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult IncomeWalletHistory(string TransType)
        {
            decimal TotalBalance = 0;
            string UserSession = HttpContext.Session.GetString("RegNo");
            IncomeWalletStatementModel model = new IncomeWalletStatementModel();
            IncomeWalletStatementModel paramObj = new IncomeWalletStatementModel();
            List<IncomeWalletStatementModel> list = new List<IncomeWalletStatementModel>();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserId", UserSession);
                        param.Add("@transtype", "");
                        list = con.Query<IncomeWalletStatementModel>("Nusp_GetIncomeAndTaskWalletForUser", param, commandType: CommandType.StoredProcedure).ToList();
                        ViewBag.WorkingIncomeBalance = list.Sum(m => Convert.ToDecimal(m.Credit));
                    }
                    //
                    model.list = list;

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", UserSession);
                        TotalBalance = con.Query<decimal>("usp_getIncomeWalletBalance", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                        ViewBag.TotalBalance = TotalBalance;

                    }
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        public IActionResult TaskIncomeWalletHistory(string TransType)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            IncomeWalletStatementModel model = new IncomeWalletStatementModel();
            IncomeWalletStatementModel paramObj = new IncomeWalletStatementModel();
            List<IncomeWalletStatementModel> list = new List<IncomeWalletStatementModel>();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserId", UserSession);
                        param.Add("@transtype", "Task Income");
                        list = con.Query<IncomeWalletStatementModel>("Nusp_GetIncomeAndTaskWalletForUser", param, commandType: CommandType.StoredProcedure).ToList();

                    }
                    //
                    model.list = list;
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public class DiscountWalletStatementModel
        {
            public string UserId { get; set; }
            public string TransDate { get; set; }
            public string credit { get; set; }
            public string debit { get; set; }
            public string Remark { get; set; }
            public string transType { get; set; }
            public List<DiscountWalletStatementModel> list { get; set; }
        }
        public IActionResult DiscountWalletStatement()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            DiscountWalletStatementModel model = new DiscountWalletStatementModel();
            DiscountWalletStatementModel paramObj = new DiscountWalletStatementModel();
            List<DiscountWalletStatementModel> list = new List<DiscountWalletStatementModel>();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserId", UserSession);

                        list = con.Query<DiscountWalletStatementModel>("Nsp_GetDiscountWalletStatementByUser", param, commandType: CommandType.StoredProcedure).ToList();

                    }
                    //
                    model.list = list;
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult SwapWalletHistory()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            SwapWalletHistoryModel model = new SwapWalletHistoryModel();
            SwapWalletHistoryModel paramObj = new SwapWalletHistoryModel();
            List<SwapWalletHistoryModel> list = new List<SwapWalletHistoryModel>();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetSwapWalletHistory(paramObj);

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult OrderHistory()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            OrderHistoryModel model = new OrderHistoryModel();
            OrderHistoryModel paramObj = new OrderHistoryModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetOrderHistory(paramObj);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public ActionResult Logout()
        {

            HttpContext.Session.Remove("RegNo");
            //HttpContext.Session.Remove("UserName");
            HttpContext.Session.Remove("*");
            HttpContext.Session.Clear();
            return RedirectToAction("signin", "Home");

        }
        public IActionResult BinaryTree()
        {
            return View();
        }
        public IActionResult DirectMember()
        {

            string UserSession = HttpContext.Session.GetString("RegNo");
            DirectMemberModel model = new DirectMemberModel();
            DirectMemberModel paramObj = new DirectMemberModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetDirectMemberList(paramObj);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        public IActionResult LeftRightTeam()
        {
            return View();
        }
        public IActionResult MemberReward()
        {

            string UserSession = HttpContext.Session.GetString("RegNo");
            MemberRewardModel model = new MemberRewardModel();
            MemberRewardModel paramObj = new MemberRewardModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetMemberReward(paramObj);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult DividendIncome()
        {

            string UserSession = HttpContext.Session.GetString("RegNo");
            DividendIncomeModel model = new DividendIncomeModel();
            DividendIncomeModel paramObj = new DividendIncomeModel();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetDividendIncome(paramObj);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        public IActionResult DirectIncome()
        {
            return View();
        }

        public IActionResult matching()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            machingModel model = new machingModel();
            machingModel paramObj = new machingModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetInteractivemaching(paramObj);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        public Result ProcessToDepositTempToken(RegisterRequest objRegisterRequest)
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

                if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
                {
                    obj.status = "failed";
                    return obj;
                }

                if (Utility.checkSqlInjection(objRegisterRequest.regno))
                {
                    obj.status = "failed";
                    return obj;
                }


                if (Utility.checkSqlInjection(objRegisterRequest.totalTokenValue))
                {
                    obj.status = "failed";
                    return obj;
                }

                if (Utility.checkSqlInjection(objRegisterRequest.totalUsdValue))
                {
                    obj.status = "failed";
                    return obj;
                }

                string result1 = Convert.ToString(objDUT.GetScalar("USP_InsertTempTokenDeposit " + objRegisterRequest.regno + "," + objRegisterRequest.totalTokenValue + ",'" + objRegisterRequest.txn + "','" + objRegisterRequest.RAddress + "','" + objRegisterRequest.totalUsdValue + "'"));
                if (result1 != "1")
                {
                    obj.status = "failed";
                    obj.message = "Some Error  To Deposit Token Plaese contact to admin";
                    return obj;
                }
                else
                {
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

        public class RegisterRequest
        {
            public string SID { get; set; }
            public string UID { get; set; }
            public string profilelink { get; set; }
            public string Password { get; set; }
            public string SecurityKey { get; set; }
            public string TaskId { get; set; }
            public string Comment { get; set; }
            public string CategoryImage { get; set; }
            public string BillSleep { get; set; }
            public string RAddress { get; set; }
            public string videourl { get; set; }
            public int VideoSecond { get; set; }
            public int currentTimerValue { get; set; }
            public string URLType { get; set; }
            public string videoid { get; set; }
            public string Taskurl { get; set; }
            public string Email { get; set; }
            public string sharesub { get; set; }
            public string Phoneno { get; set; }
            public string password { get; set; }
            public string VideoUrl { get; set; }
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

        public class MasterClassToGetTrasnStatus
        {
            public Data data { get; set; }
        }

        public class Data
        {
            public string blockHash { get; set; }
            public int blockNumber { get; set; }
            public object contractAddress { get; set; }
            public int cumulativeGasUsed { get; set; }
            public string from { get; set; }
            public int gasUsed { get; set; }

            public string logsBloom { get; set; }
            public bool status { get; set; }
            public string to { get; set; }
            public string transactionHash { get; set; }
            public int transactionIndex { get; set; }
            public string type { get; set; }
        }
        public IActionResult BankKyc()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            BankKycModel model = new BankKycModel();
            BankKycModel paramObj = new BankKycModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.Regno = UserSession;
                    model = _memberRepo.GetBankKyc(paramObj);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult BankKyc(BankKycModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Erormsg"] = " Field not Empty";
                // if not valid return to page without saving data in database.
                return BankKyc();
            }

            string UserSession = HttpContext.Session.GetString("RegNo");

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    model.Regno = UserSession;
                    int NewID = _memberRepo.UpdateBankKyc(model);
                    if (NewID == 1)
                    {
                        TempData["Sucessmsg"] = "Updated Sussessfully. ";

                    }
                    else if (NewID == 2)
                    {
                        TempData["Sucessmsg"] = "Insert Sussessfully";
                    }
                    else
                    {
                        TempData["Sucessmsg"] = "Error ";
                    }

                }
                catch (Exception ex)
                {

                    return RedirectToAction("BankKyc", "Member");
                }

                return RedirectToAction("BankKyc", "Member");
            }
        }
        public IActionResult MemberKyc()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            MemberKycModel model = new MemberKycModel();
            MemberKycModel paramObj = new MemberKycModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    paramObj.RegNo = UserSession;

                    BindKYCMasterDDL();


                    model = _memberRepo.GetMemberKyc(Convert.ToInt32(paramObj.RegNo));

                }
                catch (Exception ex)
                {
                }
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult MemberKyc(MemberKycModel model, IFormFile FormFile)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/MemberKyc");
            //create folder if not exist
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

            model.RegNo = HttpContext.Session.GetString("RegNo");

            if (model.RegNo == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    BindKYCMasterDDL();
                    model.DocPath = "/MemberKyc/" + fileName;
                    int NewID = _memberRepo.InsertMemberKyc(model);
                    if (NewID == 1)
                    {
                        TempData["Sucessmsg"] = "Updated Sussessfully. ";

                    }
                    else if (NewID == 2)
                    {
                        TempData["Sucessmsg"] = "Insert Sussessfully";
                    }
                    else
                    {
                        TempData["Sucessmsg"] = "Error ";
                    }

                }
                catch (Exception ex)
                {

                    return RedirectToAction("MemberKyc", "Member");
                }

                return RedirectToAction("MemberKyc", "Member");
            }
        }
        public void BindKYCMasterDDL()
        {

            List<MemberKycModel> ddlObj = new List<MemberKycModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                // param.Add("@regno", UserSession);
                ddlObj = con.Query<MemberKycModel>("NSP_KYCMaster", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.DocType = new SelectList(ddlObj, "Id", "DocName");
            }

        }

        public JsonResult GetPaymentDetail(int Id)
        {
            FundUploadModel model = new FundUploadModel();
            FundUploadModel paramObj = new FundUploadModel();
            model = _memberRepo.GetPaymentDetailByID(Id);
            return Json(model.PaymentDetails);
        }


        public IActionResult EditProfile()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            UserProfileModel model = new UserProfileModel();

            List<AccountModel> DDlList = new List<AccountModel>();

            EditProfileModel model2 = new EditProfileModel();
            List<EditProfileModel> list2 = new List<EditProfileModel>();
            List<EditProfileModel> list = new List<EditProfileModel>();
            try
            {
                if (UserSession == null)
                {
                    return RedirectToAction("Login", "Home");
                }
                //country drop down list edit profile details
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //  param.Add("@regno", UserSession);
                    DDlList = con.Query<AccountModel>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.CountryList = new SelectList(DDlList, "CountryId", "CountryName");
                }
                //state drop down list edit profile details
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //  param.Add("@regno", UserSession);
                    DDlList = con.Query<AccountModel>("MUsp_GetStateList", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.StateList = new SelectList(DDlList, "StateId", "StateName");
                }

                //date wise edit user details 
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    int datebutonhideshow = con.Query<int>("NSP_GetEditUserDetailsTodayDateIn", commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.msg = datebutonhideshow;
                }

                //User details 
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", UserSession);
                    model2 = con.Query<EditProfileModel>("NUSP_GetUserProfile", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
            }
            catch (Exception ex)
            {


            }

            return View(model2);

        }

        [HttpPost]
        public IActionResult EditProfile(EditProfileModel obj, IFormFile files)
        {

            string UserSession = HttpContext.Session.GetString("RegNo");
            UserProfileModel model = new UserProfileModel();

            List<AccountModel> DDlList = new List<AccountModel>();

            EditProfileModel model2 = new EditProfileModel();
            List<EditProfileModel> list2 = new List<EditProfileModel>();

            try
            {
                string uniqueFileName = "";

                if (obj.ImageBase64 != null)
                {
                    string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "UserImages");
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + obj.ImageBase64.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        obj.ImageBase64.CopyTo(fileStream);
                    }
                }
                obj.Image = uniqueFileName;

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
                    param.Add("@Image", obj.Image);
                    result = con.Query<int>("Nusp_UpdateUserProfile", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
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

                    DDlList = con.Query<AccountModel>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.CountryList = new SelectList(DDlList, "CountryId", "CountryName");
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();

                    DDlList = con.Query<AccountModel>("MUsp_GetStateList", null, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.StateList = new SelectList(DDlList, "StateId", "StateName");
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", UserSession);
                    model2 = con.Query<EditProfileModel>("NUSP_GetUserProfile", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
            }
            catch (Exception ex)
            {


            }

            return View(model2);

        }

        public class EditProfileModel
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
            public List<EditProfileModel> list { get; set; }
        }
        public ActionResult SendOTP()
        {
            string strnumber = "0123456789";
            Random objRandom = new Random();
            string strRandom = string.Empty;
            for (int i = 0; i < 6; i++)
            {
                int temp = objRandom.Next(0, strnumber.Length);
                strRandom += temp;
            }

            HttpContext.Session.SetString("OTP", strRandom);

            TempData["otp"] = strRandom;
            TempData["timestamp"] = DateTime.Now;
            return RedirectToAction("Editprofile");
        }

        [HttpPost]
        public Result ProcessSendOtpForTransferFund(AccountModel objRegisterRequest)
        {
            Result obj = new Result();
            string OTP = "";
            string UserSession = HttpContext.Session.GetString("RegNo");
            if (UserSession == null)
            {

            }
            else
            {

                TempData["OTP"] = RandomString();
                OTP = TempData["OTP"].ToString();

                HttpContext.Session.SetString("FundOTP", TempData["OTP"].ToString());
                AccountModel model = new AccountModel();
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@loginid", UserSession);

                        model = con.Query<AccountModel>("NUSP_GetUserDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                    }
                    if (model != null)
                    {
                        TempData["Name"] = model.Name;
                        TempData["Email"] = model.Email;
                        TempData["Password"] = model.password;
                        SendFundTransferOTP(model.Name, OTP, model.Email);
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
            }
            return obj;
        }

        public void SendFundTransferOTP(string name, string otp, string emailid)
        {
            string EmailID = emailid.Trim();
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("<div style='text-align: center;  font-family: sans-serif; padding:20px 0'>");
                html.Append("<div id='container2' style='padding-top: 0px; padding-bottom: 1px; background-color: #1d2127; width: 500px; margin: 0 auto;'>");
                html.Append("<img id='lonelyheart' src='https://pulsepromte.world/assets/images/logo-b.png' style='display: block; margin: 0 auto 20px auto; width: 148px; margin-top: 40px; padding-top: 25px' />");
                html.Append("</div>");
                html.Append("<div id='container' style='box-sizing: border-box;padding: 60px 20px 30px;border:1px solid #000; background-color: #FFF; width: 500px; margin: 0 auto;'>");
                html.Append("<p> Hi " + name + "</p>");
                html.Append("<p>Welcome to  Pulse Promote . Your fund transfer otp is :  " + otp + "<br /> </p>");
                html.Append("<p style='text-align:center;'><br /><br /><strong>Regards</strong>Team Pulse Promote <br /><br /></p>");
                html.Append("</div>");
                html.Append("</div>");

                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");

                bool result = dtcc.SendEmailCommon(EmailID, "Fund Transfer OTP ", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                // Response.Write(ex.Message);
            }

        }

        public IActionResult FundRequestList()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            FundUploadModel model = new FundUploadModel();
            FundUploadModel paramObj = new FundUploadModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    model.regno = UserSession;
                    model = _memberRepo.GetFundUploadmenualy(model);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);

        }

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
                string baseurl = "https://www.googleapis.com/youtube/v3/videos?part=statistics&id=" + videoid + "&key=AIzaSyBFHvZluUz4GzTtArZFAfISRkn8ORRqQy8";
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
        public IActionResult Youtube()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> DDlList1 = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "Home");
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@type", 1);
                model = con.Query<TaskModel>("NSP_GetSocialMediaTask", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                ViewBag.youtube = "https://www.youtube.com/watch?v=" + model.Taskurl;
                ViewBag.VideoUrl = model.VideoUrl;

                string fullurl = model.VideoUrl;
                string VideoId = fullurl.Replace("https://www.youtube.com/embed/", "");
                ViewBag.VideoId = VideoId;
                ViewBag.VSeconds = model.VSeconds;

                ViewBag.Comment = model.Comment;
                ViewBag.viewyoutubestatus = model.viewyoutubestatus;
                CallGetRateApi(VideoId);
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                DDlList1 = con.Query<TaskModel>("NSP_GetSocialMediaTaskListbypackage", param, commandType: CommandType.StoredProcedure).ToList();
            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
            }
            model.list = DDlList1;
            model.tasklist = tasklist;

            return View(model);
        }

        public class SubscriptionRequest
        {
            public Snippet snippet { get; set; }
        }

        public class Snippet
        {
            public ResourceId resourceId { get; set; }
        }

        public class ResourceId
        {
            public string kind { get; set; }
            public string channelId { get; set; }
        }
        public class AccessTokenResponse
        {
            public string access_token { get; set; }
            public int expires_in { get; set; }
            public string scope { get; set; }
            public string token_type { get; set; }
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

        private static readonly HttpClient httpClient = new HttpClient();

        public class Result
        {
            public string status { get; set; }
            public string message { get; set; }
            public string AccountDetails { get; set; }
            public string remark { get; set; }
            public string txtAmountEnabled { get; set; }
            public string lnkresend { get; set; }

        }

        public IActionResult checkgooglereviews()
        {
            return View();
        }
        //GoogleReviews COmment Get

        [Route("google/google-reviews")]
        public IActionResult googlereviews()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
            TaskModel model = new TaskModel();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                DynamicParameters param = new DynamicParameters();
                param.Add("@ContentPacakageName", "Google Review");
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

            //Google Review pending task list 
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", Convert.ToInt32(UserSession));
                param.Add("@Package", 19);
                param.Add("@MaxCount", 1);
                listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                if (listPendingTask.Count > 0)
                {
                    ViewBag.msg = "Can complete only one Google Review in a day";
                }
            }

            //Google Review Complete task list
            if (Convert.ToInt32(UserSession) != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(UserSession));
                    param.Add("@package", 19);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            return View(model);
        }

        //GoogleReviews COmment Save Image
        [HttpPost]
        public async Task<Result> SaveGoogleReviewsImages(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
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

        public IActionResult WithdrawalHistory()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            ViewBag.TotalRelease = 0;
            AccountStatementModel model = new AccountStatementModel();
            List<AccountStatementModel> list = new List<AccountStatementModel>();
            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", UserSession);
                        param.Add("@Transtype", "Fund Withdrawal");
                        list = con.Query<AccountStatementModel>("SpGetAccStatement", param, commandType: CommandType.StoredProcedure).ToList();

                        if (list.Count > 0)
                        {
                            ViewBag.TotalRelease = list.Sum(m => Convert.ToDouble(m.Debit));
                        }
                    }
                    //
                    model.list = list;

                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }

        public class TaskMasterModel
        {
            public int Id { get; set; }
            public string UserQuery { get; set; }
            public string Loginid { get; set; }
            public string username { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public string mobile { get; set; }
            public string password { get; set; }
            public string Username { get; set; }
            public String Videolink { get; set; }
            public String Description { get; set; }
            public String refrealurl { get; set; }
            public String tittle { get; set; }
            public string UserEmail { get; set; }
            public string Name { get; set; }
            public string Posturl { get; set; }
            public String PostTitle { get; set; }
            public String Taskurl { get; set; }

            public string BankName { get; set; }
            public string Accountno { get; set; }
            public string ifscCode { get; set; }
            public string PANCardno { get; set; }
            public string PanImage { get; set; }
            public string PassbookImage { get; set; }

            //public List<TaskMasterModel> MemberDetails { get; set; }
            public List<TaskMasterModel> list { get; set; }
            public List<TaskMasterModel> memberDetails { get; set; }
            public List<TaskMasterModel> pendingTaskListE { get; set; }
        }

        public IActionResult Views()
        {
            return View();
        }

        //-------------------------------------------------------------User KYC Action

        //get kyc Details  
        public IActionResult UserKyc(int Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklistSingleAds = new List<TaskModel>();
            List<TaskModel> tasklistAds = new List<TaskModel>();
            List<TaskModel> list = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            string liginid = HttpContext.Session.GetString("EmailId");

            if (UserSession != null)
            {
                try
                {
                    //Edit KYC
                    if (Id != 0)
                    {
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@userid", Id);
                            model = con.Query<TaskModel>("Edituserkyc", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }

                    //Youtube View Ads Content list
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 33);
                        tasklistAds = con.Query<TaskModel>("NSP_TaskNewAdsContentslist", param, commandType: CommandType.StoredProcedure).ToList();
                    }

                    //Youtube View Ads Content top 1 Records 
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@PackageId", 33);
                        tasklistSingleAds = con.Query<TaskModel>("NSP_NewAdsingleContents", param, commandType: CommandType.StoredProcedure).ToList();
                    }

                    //Get list kyc
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@UserID", Convert.ToInt32(UserSession));
                        list = con.Query<TaskModel>("GetUserKYC", param, commandType: CommandType.StoredProcedure).ToList();
                        //ViewBag.hideshowbutton= list.Count;
                        if (list.Count > 0)
                        {
                            int status = list[0].UserStatus;
                            ViewBag.hideshowbutton = status;
                        }
                        else
                        {
                            ViewBag.hideshowbutton = 0;
                        }
                    }
                    //Date wise Edit KYC

                    //using (SqlConnection con = new SqlConnection(strConnectionString))
                    //{
                    //    if (con.State == ConnectionState.Closed)
                    //        con.Open();
                    //    int datebutonhideshow = con.Query<int>("NSP_KYCSTOPON_FORALL", commandType: CommandType.StoredProcedure).FirstOrDefault();
                    //    ViewBag.EditKyc = datebutonhideshow;
                    //}
                }
                catch (Exception ex)
                {

                }
            }
            else
            {
                return RedirectToAction("signin", "Home");
            }
            model.list = list;
            model.tasklistAds = tasklistAds;
            model.tasklistSingleAds = tasklistSingleAds;
            return View(model);
        }

        //Post kyc Details  
        [HttpPost]
        public IActionResult UserKyc(TaskModel taskModel)
        {
            string UserSessions = HttpContext.Session.GetString("RegNo");
            if (UserSessions != null)
            {
                try
                {
                    string command = "";
                    if (taskModel.Id == null)
                    {

                        command = "Insert";
                    }
                    else
                    {
                        command = "Update";
                    }

                    //pan image
                    if (taskModel.ImageBase64 != null)
                    {
                        string uniqueFileName = "";
                        if (taskModel.ImageBase64 != null)
                        {
                            string fileExtension = Path.GetExtension(taskModel.ImageBase64.FileName).ToLower();
                            if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                            {
                                long maxFileSize = 2 * 1024 * 1024;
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
                                    TempData["Message"] = "Upload Only Less then 2 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("UserKyc", "Member");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Upload Only Less then 2 Mb File, Only Accept JPG,JPEG And PNG File.";
                                return RedirectToAction("UserKyc", "Member");
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Please Enter Name .";
                            return RedirectToAction("UserKyc", "Member");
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
                                long maxFileSize = 2 * 1024 * 1024;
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
                                    TempData["Message"] = "Upload Only Less then 2 Mb File, Only Accept JPG,JPEG And PNG File.";
                                    return RedirectToAction("UserKyc", "Member");
                                }
                            }
                            else
                            {
                                TempData["Message"] = "Upload Only Less then 2 Mb File, Only Accept JPG,JPEG And PNG File.";
                                return RedirectToAction("UserKyc", "Member");
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Please Enter Name .";
                            return RedirectToAction("UserKyc", "Member");

                        }

                        taskModel.PassbookImage = uniqueFileNames;
                    }

                    string UserSession = HttpContext.Session.GetString("RegNo");
                    SqlParameter[] arrParam = new SqlParameter[13];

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

                    arrParam[7] = new SqlParameter("@commandTpye", SqlDbType.VarChar, 1000);
                    arrParam[7].Value = command;

                    arrParam[8] = new SqlParameter("@UserID", SqlDbType.Int);
                    arrParam[8].Value = UserSession;

                    arrParam[9] = new SqlParameter("@id", SqlDbType.Int);
                    arrParam[9].Value = taskModel.Id;

                    arrParam[10] = new SqlParameter("@UPINo", SqlDbType.VarChar, 100);
                    arrParam[10].Value = taskModel.UPINo;
                    arrParam[11] = new SqlParameter("@loginid", SqlDbType.VarChar, 100);
                    arrParam[11].Value = HttpContext.Session.GetString("EmailId");

                    arrParam[12] = new SqlParameter("@intResult", SqlDbType.Int);
                    arrParam[12].Direction = ParameterDirection.Output;

                    int res = objDUT.ExecuteSqlSP(arrParam, "InsertUsersKyc");
                    if (res > 0)
                    {
                        TempData["Message"] = "KYC Completed Succesfully."; ;

                    }
                    else
                    {

                        TempData["Message"] = "Already Complete your KYC .";

                    }

                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Server error in User Kyc ,Please try again.";

                }
                return RedirectToAction("UserKyc", "Member");
            }
            return RedirectToAction("signin", "Home");
        }

        public IActionResult refresh()
        {
            return RedirectToAction("WithdrawaluserRequests", "member");
        }
        //--------------------------------------------------------Withdraw Action

        public IActionResult WithdrawaluserRequests()
        {
            decimal PointValue = 0;
            string RegNo = HttpContext.Session.GetString("RegNo");
            string Email = HttpContext.Session.GetString("EmailId");

            if (RegNo == null)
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
                    param.Add("@regno", RegNo);
                    string IntrectiveWithdrawalBalance = con.Query<string>("usp_getIncomeWalletBalance", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.IntrectiveWithdrawalBalance = IntrectiveWithdrawalBalance;
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    int datebutonhideshow = con.Query<int>("NSP_GetTodayDateIn", commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.datebutonhideshow = datebutonhideshow;
                }

                try
                {
                    IntrectiveWithdrawalModel model = new IntrectiveWithdrawalModel();
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@loginid", Email);

                        model = con.Query<IntrectiveWithdrawalModel>("NUSP_GetUserDetails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                    }
                    ViewBag.PaidKid = Convert.ToInt32(model.PaidKid);
                    ViewBag.withdrawalCount = Convert.ToInt32(model.widcounttoday);
                    ViewBag.widonoffstatus = model.widonoffstatus;
                    ViewBag.widpagemsg = model.widpagemsg;
                    ViewBag.lblemail = model.Email;
                    TempData["emailid"] = model.Email;
                    TempData["name"] = model.Name;

                    Amount = Convert.ToDouble(model.minWid);
                    ViewBag.lblMax = Convert.ToDouble(model.maxWid);
                    //------------- Get account balance
                    ViewBag.lblcoinrate = model.coinrate;

                    //------------  Get Maximum Wid Limit Amount -------------
                    if (Amount < 2)
                    {
                        Amount = 100; // Convert.ToDouble(objDUT.GetScalar("spGetWidLimits " + Convert.ToInt64(Session["MaxReg"]) + "").ToString());
                    }
                    ViewBag.lblMin = Amount;

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        //param.Add("@regno", RegNo);
                        PointValue = con.Query<decimal>("Nsp_Get1PointValue", commandType: CommandType.StoredProcedure).SingleOrDefault();
                        ViewBag.PointValue = PointValue;

                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return View();
        }

        string adminPVTKey = "92f0ea0ad1fe17b2b1d280a8a178b17149f02cbb39310798e60278c6f7fb878f";

        [HttpPost]
        public Result SendWithdrawaluserRequest(WithdrawalRequestModel model)
        {
            Result obj = new Result();
            if (string.IsNullOrEmpty(model.Amount))
            {
                obj.message = "Please Enter Amount.";
                obj.status = "failed";
                return obj;
            }

            if (Convert.ToDouble(model.Amount) > Convert.ToDouble(model.TotalBalnce))
            {
                obj.message = "Insufficient Wallet Balance.";
                obj.status = "failed";
                return obj;
            }
            if (Convert.ToDouble(model.TotalBalnce) < Convert.ToDouble(model.MinAmount))
            {
                obj.message = "You have Insufficient  balance.";
                obj.status = "failed";
                return obj;
            }

            // string getcoinrateQuery = "nsp_getliverate";
            double coinrate = 1;  // Convert.ToDouble(objDUT.GetScalar(getcoinrateQuery));
            double totalcoinvalue = Convert.ToDouble(model.Amount) * 1 / coinrate;
            TempData["lbltokenvalue"] = string.Format("{0:f}", totalcoinvalue);

            if (model.otp == "")
            {
                obj.message = "Enter OTP Code !.";
                obj.status = "failed";
                return obj;
            }
            else
            {
                if (model.otp != Convert.ToString(Convert.ToString(HttpContext.Session.GetString("OTP"))))
                {
                    obj.message = "OTP Code is not Match, Please Enter Correct !!";
                    obj.status = "failed";
                    return obj;
                }
            }
            if (Utility.checkSqlInjection(model.otp))
            {
                obj.message = "<Strong>*Please Enter Correct OTP Code ! </strong>  ";
                obj.status = "failed";
                return obj;
            }

            try
            {
                //************ create Parameter List **********
                SqlParameter[] arrParam = new SqlParameter[3];
                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt64(HttpContext.Session.GetString("RegNo"));
                arrParam[1] = new SqlParameter("@withAmount", SqlDbType.Decimal);
                arrParam[1].Value = model.Amount;

                arrParam[2] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[2].Direction = ParameterDirection.Output;
                int intResult = 0;
                intResult = objDUT.ExecuteSqlSP(arrParam, "nsp_WithdrawalRequest_IncomeWallet");
                if (intResult > 0)
                {
                    ViewBag.Message = "Withdrawal request proceed successfully.";
                    obj.message = "Withdrawal request proceed successfully.";
                    obj.status = "Succeed";
                    return obj;

                }
                else if (intResult == -2)
                {
                    obj.message = "Insufficient E-Wallet Balance";
                    obj.status = "failed";
                    return obj;
                }
                else
                {
                    obj.message = "Server Error in Withdrawal,Please Wait.";
                    obj.status = "failed";
                    return obj;
                }
            }
            catch (Exception EX)
            {
                obj.message = EX.Message;
                obj.status = "failed";
                return obj;
            }
            //}

            return obj;

        }

        public class CheckWitdrawalStatus
        {
            public string widStatus { get; set; }
            public string maxwidauto { get; set; }
        }

        [HttpPost]
        public Result SendOtpForWithdrawal(WithdrawalRequestModel model)
        {
            Result obj = new Result();
            try
            {
                TempData["OTP"] = RandomString();
                HttpContext.Session.SetString("OTP", TempData["OTP"].ToString());
                if (string.IsNullOrEmpty(model.Amount))
                {
                    obj.message = "Please Enter Amount.";
                    obj.status = "failed";
                    return obj;
                }
                if (Convert.ToDouble(model.Amount) < Convert.ToDouble(model.MinAmount))
                {
                    obj.message = "Please enter minimum Amounts " + model.MinAmount + "";
                    obj.status = "failed";
                    return obj;
                }

                if (Convert.ToDouble(model.TotalBalnce) < Convert.ToDouble(model.MinAmount))
                {
                    obj.message = "You have Insufficient  balance.";
                    obj.status = "failed";
                    return obj;
                }

                if (Convert.ToDouble(model.Amount) > Convert.ToDouble(model.TotalBalnce))
                {
                    obj.message = "Insufficient Wallet Balance.";
                    obj.status = "failed";
                    return obj;
                }

                double coinrate = Convert.ToDouble(model.coinRate);
                double totalcoinvalue = Convert.ToDouble(model.Amount) * 1 / coinrate;
                TempData["lbltokenvalue"] = string.Format("{0:f}", totalcoinvalue);
                string otp = Convert.ToString(TempData["OTP"]);
                string Emailid = Convert.ToString(TempData["emailid"]);
                string name = Convert.ToString(TempData["name"]);
                string amount = model.Amount;
                string totaltoken = model.lbltotaltoken;
                int chkwidsatatus = Convert.ToInt32(objDUT.GetScalar("select isnull(limits,0) from settings with (nolock) where sid=30"));
                if (chkwidsatatus == 0)
                {
                    SendOTPOnEmailOnWithdrawal(Emailid, name, totaltoken, otp);
                    obj.message = "OTP Sent on Registered Email.";
                    string emailotpwallet = "OTP " + otp;
                    //dtcc.SendEmailBody(Convert.ToInt64(HttpContext.Session.GetString("RegNo")), Emailid, emailotpwallet, "Withdrawal");
                    TempData["OTP"] = otp;
                    obj.status = "Succeed";
                    return obj;
                }
                else
                {
                    obj.message = "The withdrawals functions allowed from 00:00 IST to 12:00PM IST only.";
                    obj.status = "Succeed";
                    return obj;
                }
            }
            catch { }
            return obj;
        }
        public void SendOTPOnEmailOnWithdrawal(string EmailID, string Name, string widamt, string otp)
        {
            // EmailID = EmailID + ",noreply@goldenbulls.live";
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("Hello " + Name + "<br/><br/>");
                html.Append("OTP Code for Fund Withdrawal  is " + otp + "<br/><br/>");
                html.Append("Fund Withdrawal  amount is RS  " + widamt + "<br/><br/>");

                html.Append("If you have not requested otp for the withdrawal please contact immediately support department.");
                html.Append("<br/>");
                html.Append("<br/>");
                // html.Append("Please note that we Btcxp.com UK Limited supports instant deposit and withdrawal function, Please keep your password safe. In case of password theft. We are not responsible for the same. ");
                html.Append("<br/>");
                html.Append("<br/>");
                html.Append("Thank You.");

                html.Append("We inform you to keep your account passwords safe from hackers preventing.");
                html.Append("Thank you.");
                //end body
                bool result = dtcc.SendEmailCommon(EmailID, "Pulse promote OTP For Fund Withdrawal", html.ToString(), true);

                //---tested by 
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public IActionResult WithdrawalHistoryuser()
        {
            List<WithdrawalHistoryModel> objList = new List<WithdrawalHistoryModel>();
            WithdrawalHistoryModel model = new WithdrawalHistoryModel();
            string UserSession = HttpContext.Session.GetString("RegNo");
            List<WithdrawalHistoryModel> listPendingTask = new List<WithdrawalHistoryModel>();
            List<WithdrawalHistoryModel> tasklist = new List<WithdrawalHistoryModel>();
            List<WithdrawalHistoryModel> tasklistSingleAds = new List<WithdrawalHistoryModel>();
            List<WithdrawalHistoryModel> tasklistAds = new List<WithdrawalHistoryModel>();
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
                    param.Add("@Userid", UserSession);
                    listPendingTask = con.Query<WithdrawalHistoryModel>("Nusp_GetWithApprovedForIncomeWallet", param, null, commandType: CommandType.StoredProcedure).ToList();
                    if (listPendingTask.Count > 0)
                    {
                        string fundRequestString = listPendingTask[0].FundRequest;

                        // Parse the string to decimal
                        if (decimal.TryParse(fundRequestString, out decimal fundRequestValue))
                        {
                            // Format the decimal without trailing zeros
                            model.FundRequest = fundRequestValue.ToString("G29");
                            ViewBag.FundRequest = model.FundRequest;
                        }

                    }
                }
                model.tasklistAds = tasklistAds;
                model.tasklistSingleAds = tasklistSingleAds;
                model.pendingTaskList = listPendingTask;
            }
            return View(model);
        }

        public IActionResult Support()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            SupportModel model = new SupportModel();
            SupportModel paramObj = new SupportModel();
            List<SupportModel> DDlList = new List<SupportModel>();
            if (UserSession == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                int RunningTicketCount = Convert.ToInt32(objDUT.GetScalar("Nusp_GetRunningTicketCount  " + Convert.ToInt64(HttpContext.Session.GetString("RegNo")) + ""));
                ViewBag.RunningTicketCount = RunningTicketCount;
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        int datebutonhideshow = con.Query<int>("NSP_GEtTicketTodayedateIn", commandType: CommandType.StoredProcedure).FirstOrDefault();
                        ViewBag.datebutonhideshow = datebutonhideshow;
                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        DDlList = con.Query<SupportModel>("Nsp_getCategory", null, commandType: CommandType.StoredProcedure).ToList();
                        ViewBag.CategoryList = new SelectList(DDlList, "CategoryName", "CategoryName");
                    }

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", UserSession);
                        model = con.Query<SupportModel>("NSP_ProfileDetail", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        TempData["LoginId"] = model.LoginId;
                        TempData["Name"] = model.Name;
                        TempData["RegNo"] = model.RegNo;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return View();
        }

        [HttpPost]
        public IActionResult Support(SupportModel model)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            List<SupportModel> DDlList = new List<SupportModel>();
            string TicketId = "B" + AutoGenerateQueryString.GenerateTicketId(10);
            if (UserSession == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                try
                {

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        DDlList = con.Query<SupportModel>("Nsp_getCategory", null, commandType: CommandType.StoredProcedure).ToList();
                        ViewBag.CategoryList = new SelectList(DDlList, "CategoryName", "CategoryName");
                    }
                    string constring = DataAccess.GetConnection();
                    SqlConnection con2 = new SqlConnection(constring);
                    if (con2.State != ConnectionState.Open)
                        con2.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand("sp_insertSupportDetail", con2);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RegNo", HttpContext.Session.GetString("RegNo"));
                        cmd.Parameters.AddWithValue("@CatName", model.CategoryId);
                        cmd.Parameters.AddWithValue("@Subject", model.Subject);
                        cmd.Parameters.AddWithValue("@Message", model.Message);
                        cmd.Parameters.AddWithValue("@Doc", "");
                        cmd.Parameters.AddWithValue("@TicketId", TicketId);
                        int res = cmd.ExecuteNonQuery();
                        if (res > 0)
                        {
                            TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                            //TempData["Message"] = "Thank you for reaching out to us. Your request has been received, and a support ticket has been created. Our team will review it and respond personally within 24 hours.";
                        }
                        else
                        {
                            TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                            TempData["Message"] = "Server error in generate ticket,Please try again.";
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                        TempData["Message"] = "Server error in generate ticket,Please try again.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                    TempData["Message"] = "Server error in generate ticket,Please try again.";
                }
            }
            return RedirectToAction("Support", "Member");
        }
        public IActionResult SupportDetail()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            SupportModel model = new SupportModel();
            SupportModel paramObj = new SupportModel();
            List<SupportModel> DDlList = new List<SupportModel>();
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
                    param.Add("@regno", Convert.ToInt64(HttpContext.Session.GetString("RegNo")));
                    DDlList = con.Query<SupportModel>("USPGetTickeList", param, commandType: CommandType.StoredProcedure).ToList();
                    model.list = DDlList;
                }
            }
            return View(model);
        }
        public IActionResult SupportOpen(string id)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            SupportModel model = new SupportModel();
            SupportModel paramObj = new SupportModel();
            List<SupportModel> DDlList = new List<SupportModel>();
            List<SupportModel> QList = new List<SupportModel>();
            List<SupportModel> AList = new List<SupportModel>();

            if (UserSession == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                if (id != null)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder("");
                        DataSet ds = objDUT.GetDataSet("sp_SupportReplyByTicket '" + id + "'");
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            DataTable dt = ds.Tables[0];
                            foreach (DataRow dr in dt.Rows)
                            {
                                SupportModel ob = new SupportModel();
                                ViewBag.lblticket = dr["TicketId"].ToString();
                                HttpContext.Session.SetString("TicketId", dr["TicketId"].ToString());
                                ViewBag.lblcategory = dr["CatName"].ToString();
                                HttpContext.Session.SetString("CatName", dr["CatName"].ToString());
                                ViewBag.lblsubject = dr["Subject"].ToString();
                                HttpContext.Session.SetString("Subject", dr["Subject"].ToString());
                                ViewBag.lblmessage = dr["Message"].ToString();
                                HttpContext.Session.SetString("Message", dr["Message"].ToString());
                                ViewBag.lbldate = dr["Date"].ToString();
                                HttpContext.Session.SetString("Date", dr["Date"].ToString());
                                ob.Date = dr["Date"].ToString();
                                ob.question = dr["Message"].ToString();
                                QList.Add(ob);
                            }
                        }
                        model.questionList = QList;
                        DataSet ds2 = objDUT.GetDataSet("sp_SupportReplyByTicket2 '" + id + "'");
                        if (ds2.Tables[0].Rows.Count > 0)
                        {
                            DataTable dt2 = ds2.Tables[0];
                            foreach (DataRow dr2 in dt2.Rows)
                            {
                                SupportModel ob = new SupportModel();
                                ob.Date = dr2["Date"].ToString();
                                ob.answer = dr2["Message"].ToString();
                                AList.Add(ob);
                            }
                        }
                        model.answerlist = AList;
                        using (SqlConnection Con = new SqlConnection(strConnectionString))
                        {
                            if (Con.State == ConnectionState.Closed)
                                Con.Open();
                            int datebutttopnhide = Con.Query<int>("NSP_GEtTicketTodayedateIn", null, commandType: CommandType.StoredProcedure).FirstOrDefault();
                            ViewBag.datebutonhideshow = datebutttopnhide;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult SupportOpen(SupportModel model)
        {
            if (model.Query == "")
            {
                TempData["Message"] = "Pleae Enter your Reply !";
                return Redirect("/Member/SupportOpen?id=" + HttpContext.Session.GetString("TicketId"));
            }
            double currentFileSize = 0;
            string imagename = "";
            objDUT.ExecuteSql("sp_insertSupportDetailbyUser  @CatName ='" + HttpContext.Session.GetString("CatName") + "',@Subject='" + HttpContext.Session.GetString("Subject") + "',@Message='" + model.Query + "',@Doc='" + imagename + "',@RegNo=" + Convert.ToInt32(HttpContext.Session.GetString("RegNo")) + ",@TicketId='" + HttpContext.Session.GetString("TicketId") + "'");
            TempData["Message"] = "Your Query Sent To The Support Team  We Will Reply Soon.";
            return Redirect("/Member/SupportOpen?id=" + HttpContext.Session.GetString("TicketId"));
        }


        [Route("affiliate/e-commerce")]
        public IActionResult category()
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> pendinglist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> tasklist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            //else
            //{
            //using (SqlConnection con = new SqlConnection(strConnectionString))
            //{
            //    if (con.State == ConnectionState.Closed)
            //        con.Open();
            //    DynamicParameters param = new DynamicParameters();
            //    //  param.Add("@regno", UserSession);
            //    DdlList = con.Query<TaskMasterModelAnother>("NUSP_Category", null, commandType: CommandType.StoredProcedure).ToList();
            //    TempData["TaskTypeList"] = new SelectList(DdlList, "Pacakageid", "Category");
            //}

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", UserSession);
                param.Add("@Package", 23);
                param.Add("@MaxCount", 2);
                pendinglist = con.Query<TaskMasterModelAnother>("NSP_GetSocialMediaTask_AffiliateAmazon", param, commandType: CommandType.StoredProcedure).ToList();
                model.pendingTaskList = pendinglist;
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
                    param.Add("@package", 23);
                    tasklist = con.Query<TaskMasterModelAnother>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                    model.tasklist = tasklist;
                }
            }
            //}
            return View(model);
        }
        [HttpPost]
        public async Task<Result> SaveSharedLinkCategory(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
            HttpContext.Session.SetString("Email", objRegisterRequest.Email);
            HttpContext.Session.SetString("Phoneno", objRegisterRequest.Phoneno);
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
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                    {
                        long maxFileSize = 10 * 1024 * 1024;
                        if (objRegisterRequest.ImageBase64.Length <= maxFileSize)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + objRegisterRequest.ImageBase64.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                objRegisterRequest.ImageBase64.CopyTo(fileStream);
                            }

                            objRegisterRequest.Image = uniqueFileName;
                            string UserSession = HttpContext.Session.GetString("RegNo");
                            SqlParameter[] arrParam = new SqlParameter[13];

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

                            arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                            arrParam[6].Value = "";

                            arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                            arrParam[7].Value = "";

                            arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                            arrParam[8].Value = HttpContext.Session.GetString("Email");

                            arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                            arrParam[9].Value = HttpContext.Session.GetString("Phoneno");

                            arrParam[10] = new SqlParameter("@CategoryImage", SqlDbType.VarChar, 1000);
                            arrParam[10].Value = HttpContext.Session.GetString("CategoryImage");

                            arrParam[11] = new SqlParameter("@PayBillSleep", SqlDbType.VarChar, 1000);
                            arrParam[11].Value = objRegisterRequest.Image;

                            arrParam[12] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[12].Direction = ParameterDirection.Output;

                            int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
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

        //taskmaster all dropdown record
        public IActionResult TaskMasterDetailsAnother(string selectedValue)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", UserSession);
                param.Add("@Package", selectedValue);
                param.Add("@MaxCount", 50);
                model.pendingTaskList = con.Query<TaskMasterModelAnother>("NSP_Getsearcrecords", param, commandType: CommandType.StoredProcedure).ToList();
            }
            return PartialView("_Category", model);
        }

        //user education page task kaise Complete karte hai


        [Route("education/user-education")]
        public IActionResult usereducation()
        {
            TaskMasterModel model = new TaskMasterModel();
            List<TaskMasterModel> listPendingTask = new List<TaskMasterModel>();
            List<TaskMasterModel> tasklist = new List<TaskMasterModel>();
            // Check if UserID exists in session
            var userId = HttpContext.Session.GetString("UserID");

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@PackageId", 22);
                listPendingTask = con.Query<TaskMasterModel>("NSP_GetEducationTask_New", param, commandType: CommandType.StoredProcedure).ToList();
            }
            model.pendingTaskListE = listPendingTask;
            // If UserID doesn't exist in session, render UserEducation view
            return View(model);
        }

        [Route("task/video-submission")]
        public IActionResult videosubmission()
        {
            TaskMasterModelAnother model = new TaskMasterModelAnother();
            List<TaskMasterModelAnother> pendinglist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> tasklist = new List<TaskMasterModelAnother>();
            List<TaskMasterModelAnother> DdlList = new List<TaskMasterModelAnother>();
            var userId = HttpContext.Session.GetString("UserID");
            string UserSession = HttpContext.Session.GetString("RegNo");
            if (string.IsNullOrEmpty(userId))
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    DdlList = con.Query<TaskMasterModelAnother>("Nusp_videosubmissionlist", null, commandType: CommandType.StoredProcedure).ToList();
                    TempData["TaskTypeList"] = new SelectList(DdlList, "Id", "Category");
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@userid", UserSession);
                    pendinglist = con.Query<TaskMasterModelAnother>("nusp_videosubmission", param, commandType: CommandType.StoredProcedure).ToList();
                    model.list = pendinglist;
                }
                return View(model);
            }
            else
            {
                // If UserID exists in session, redirect to login page
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public IActionResult videosubmission(TaskMasterModelAnother model)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            if (UserSession == null)
            {
                return RedirectToAction("Login", "Home");
            }


            //pan image
            if (model.ImageBase192 != null)
            {
                string uniqueFileName = "";
                if (model.ImageBase192 != null)
                {
                    string fileExtension = Path.GetExtension(model.ImageBase192.FileName).ToLower();
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                    {
                        long maxFileSize = 10 * 1024 * 1024;
                        if (model.ImageBase192.Length <= maxFileSize)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "YoutubeFbInstaCaptimg");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageBase192.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                model.ImageBase192.CopyTo(fileStream);
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                            return RedirectToAction("video-submission", "task");
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                        return RedirectToAction("video-submission", "task");
                    }
                }
                else
                {
                    TempData["Message"] = "Please Enter Name .";
                    return RedirectToAction("video-submission", "task");
                }
                model.VSubmissionImg = uniqueFileName;
            }

            SqlParameter[] arrParam = new SqlParameter[8];

            arrParam[0] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
            arrParam[0].Value = model.Name;

            arrParam[1] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 100);
            arrParam[1].Value = model.Phoneno;

            arrParam[2] = new SqlParameter("@EmailId", SqlDbType.VarChar, 100);
            arrParam[2].Value = model.EmaiId;

            arrParam[3] = new SqlParameter("@UploadLink", SqlDbType.VarChar, 1000);
            arrParam[3].Value = model.UploadLink;

            arrParam[4] = new SqlParameter("Category", SqlDbType.VarChar, 100);
            arrParam[4].Value = model.Category;

            arrParam[5] = new SqlParameter("@Userid", SqlDbType.VarChar, 100);
            arrParam[5].Value = UserSession;

            arrParam[6] = new SqlParameter("@VSubmissionImg", SqlDbType.VarChar, 1000);
            arrParam[6].Value = model.VSubmissionImg;

            arrParam[7] = new SqlParameter("@intResult", SqlDbType.Int);
            arrParam[7].Direction = ParameterDirection.Output;

            int res = objDUT.ExecuteSqlSP(arrParam, "nusp_insertvideosubmissionlist");
            if (res > 0)
            {
                TempData["Message"] = "Your Submission  submitted successfully.";
            }
            else
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return RedirectToAction("video-submission", "task");
        }
        public IActionResult BuyPacakage()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            FundUploadModel model = new FundUploadModel();
            FundUploadModel paramObj = new FundUploadModel();

            if (UserSession == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    model.regno = UserSession;
                    BindPayModeDDL();
                    model = _memberRepo.GetFundUploadmenualy(model);
                }
                catch (Exception ex)
                {
                }
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult BuyPacakage(FundUploadModel model, IFormFile FormFile)
        {
            if (string.IsNullOrEmpty(model.Ramount))
            {
                TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                TempData["Message"] = "Please enter amount.";
                return RedirectToAction("BuyPacakage", "Member");
            }
            if (Utility.checkSqlInjection(model.Ramount))
            {

                TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                TempData["Message"] = "Please Enter Correct Amount.";
                return RedirectToAction("BuyPacakage", "Member");

            }

            if (string.IsNullOrEmpty(model.PaymentDetails))
            {
                TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                TempData["Message"] = "Please Enter Payment Details.";
                return RedirectToAction("BuyPacakage", "Member");
            }

            if (string.IsNullOrEmpty(model.refrenceNo))
            {
                TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                TempData["Message"] = "Please Enter Refrence No.";
                return RedirectToAction("BuyPacakage", "Member");
            }
            if (Utility.checkSqlInjection(model.refrenceNo))
            {

                TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                TempData["Message"] = "Please Enter Correct Refrence No.";
                return RedirectToAction("BuyPacakage", "Member");
            }

            if (Utility.checkSqlInjection(model.Commentbox))
            {

                TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                TempData["Message"] = "Please Enter Correct Comment.";
                return RedirectToAction("BuyPacakage", "Member");
            }
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/FundUploadImage");
            //create folder if not exist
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

            model.regno = HttpContext.Session.GetString("RegNo");

            if (model.regno == null)
            {
                return RedirectToAction("signin", "Home");
            }
            else
            {
                try
                {
                    BindPayModeDDL();
                    model.docpath = "/FundUploadImage/" + fileName;
                    int NewID = _memberRepo.InsertFundUpload(model);
                    if (NewID == 1)
                    {
                        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                        TempData["Message"] = "Fund Requested Successfully.";
                        return RedirectToAction("BuyPacakage", "Member");
                    }
                    else if (NewID == 2)
                    {
                        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                        TempData["Message"] = "Fund Requested Successfully.";
                        return RedirectToAction("BuyPacakage", "Member");
                    }
                    else
                    {
                        TempData["JavaScriptFunction"] = "ShowPopupSucess()";
                        TempData["Message"] = "Server Error In Request Fund.";
                        return RedirectToAction("BuyPacakage", "Member");
                    }

                }
                catch (Exception ex)
                {

                    return RedirectToAction("BuyPacakage", "Member");
                }

                return RedirectToAction("BuyPacakage", "Member");
            }
        }
        public void BindPayModeDDL()
        {

            List<FundUploadModel> ddlObj = new List<FundUploadModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                // param.Add("@regno", UserSession);
                ddlObj = con.Query<FundUploadModel>("NSP_PayModeMaster ", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.ddlPayMode = new SelectList(ddlObj, "id", "PaymentMode");

            }

        }

        //upload Content user site get 
        [Route("task/upload-content")]
        public IActionResult UploadContent()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> singleAds = new List<TaskModel>();
            List<TaskModel> Adslist = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            string userid = HttpContext.Session.GetString("RegNo");
            string UserSession = HttpContext.Session.GetString("RegNo");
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
                            param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Package", 43);
                            param.Add("@MaxCount", 5);
                            list = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                            model.list = list;
                        }
                        //complete task list
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Close();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@package", 43);
                            tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                            model.tasklist = tasklist;

                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return View(model);
        }

        //Upload Video Contentpost method
        [HttpPost]
        public async Task<Result> UploadContent(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            try
            {
                string uniqueFileName = "";

                if (objRegisterRequest.ImageBase64 != null)
                {
                    string fileExtension = Path.GetExtension(objRegisterRequest.ImageBase64.FileName).ToLower();
                    //excel ,pdf and doc file upload and image jpg , jpeg and pnb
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
                                TempData["Message"] = "Your Content submitted successfully, please wait for approval.";
                            }
                            else
                            {
                                TempData["Message"] = "Server error in submitting comment, please try again.";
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
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return obj;
        }


        //upload Video user site get 
        [Route("task/upload-video")]
        public IActionResult UploadVideo()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            string Userid = HttpContext.Session.GetString("RegNo");
            //if (UserSession == null)
            //{
            //    return RedirectToAction("Login", "Home");
            //}
            if (Userid != "")
            {
                if (Userid != null)
                {
                    try
                    {
                        //pending task list
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Close();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@Package", 42);
                            param.Add("@MaxCount", 5);
                            list = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                            //param.Add("@PackageId", 42);
                            //list = con.Query<TaskModel>("nusp_GetuploaduserVideo", param, commandType: CommandType.StoredProcedure).ToList();
                            model.list = list;
                        }
                        //complete task list
                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            if (con.State == ConnectionState.Closed)
                                con.Close();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@regno", Convert.ToInt32(UserSession));
                            param.Add("@package", 42);
                            tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                            model.tasklist = tasklist;

                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return View(model);
        }


        //fb UpdateUploadVideo post method
        [HttpPost]
        public async Task<Result> UpdateUploadVideo(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            try
            {
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[11];

                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt32(UserSession);

                arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.VarChar, 50);
                arrParam[1].Value = objRegisterRequest.PackageId;

                arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 1000);
                arrParam[2].Value = objRegisterRequest.Taskurl;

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

                arrParam[9] = new SqlParameter("@NoofSub", SqlDbType.Int);
                arrParam[9].Value = objRegisterRequest.sharesub;
                arrParam[10] = new SqlParameter("@Userurl", SqlDbType.VarChar, 500);
                arrParam[10].Value = objRegisterRequest.VideoUrl;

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
            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return obj;
        }


        public IActionResult checkoutgooglereview()
        {
            return View();
        }

        public IActionResult Influencer(int Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> DDlList = new List<TaskModel>();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> DDlCuntryList = new List<TaskModel>();
            string RegNo = HttpContext.Session.GetString("RegNo");
            if (RegNo != null)
            {
                try
                {
                    //Edit KYC
                    if (Id != 0)
                    {

                        using (SqlConnection con = new SqlConnection(strConnectionString))
                        {
                            //ViewBag.msg = "checked";

                            if (con.State == ConnectionState.Closed)
                                con.Open();
                            DynamicParameters param = new DynamicParameters();
                            param.Add("@Id", Id);
                            model = con.Query<TaskModel>("get_Editinfluincer", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                        }
                    }

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@RegNo", RegNo);
                        list = con.Query<TaskModel>("get_influincer", param, commandType: CommandType.StoredProcedure).ToList();
                        model.list = list;
                    }

                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        DDlList = con.Query<TaskModel>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                        SelectList selectList = new SelectList(DDlList, "CountryId", "CountryName");
                        SelectListItem defaultItem = selectList.FirstOrDefault(item => item.Text == "India (+91)");
                        if (defaultItem != null)
                        {
                            defaultItem.Selected = true;
                        }
                        TempData["TaskTypeList"] = selectList;
                    }
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
                return RedirectToAction("signin", "Home");
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Influencer(TaskModel objRegisterRequest)
        {
            List<TaskModel> DDlList = new List<TaskModel>();
            List<TaskModel> DDlSocilamediaList = new List<TaskModel>();
            List<TaskModel> DDlCuntryList = new List<TaskModel>();
            string RegNo = HttpContext.Session.GetString("RegNo");
            Result obj = new Result();
            if (RegNo != null)
            {
                try
                {
                    int result = 0;
                    string Command = "";
                    if (objRegisterRequest.Id == null)
                    {
                        Command = "Insert";
                    }
                    else
                    {
                        Command = "Update";
                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@Id", objRegisterRequest.Id);
                        param.Add("@Name", objRegisterRequest.Name);
                        param.Add("@Email", objRegisterRequest.Email);
                        param.Add("@Country", objRegisterRequest.CountryId);
                        param.Add("@Phoneno", objRegisterRequest.Phoneno);
                        param.Add("@Channel", Convert.ToInt32(objRegisterRequest.ChannelId));
                        param.Add("@Audience", objRegisterRequest.Audience);
                        param.Add("@Yourinterest", objRegisterRequest.Yourinterest);
                        param.Add("@Desccribechannel", objRegisterRequest.Desccribechannel);
                        param.Add("@Youtubelink", objRegisterRequest.Youtubelink);
                        param.Add("@FBlink", objRegisterRequest.FBlink);
                        param.Add("@Instalink", objRegisterRequest.Instalink);
                        param.Add("@youtubeSubscriber", objRegisterRequest.youtubeSubscriber);
                        param.Add("@FbFollwers", objRegisterRequest.FbFollwers);
                        param.Add("@InstaFollowers", objRegisterRequest.InstaFollowers);
                        param.Add("@Command", Command);
                        param.Add("@RegNo", RegNo);
                        result = con.Query<int>("sp_InsertInfluincer", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    }
                    //string result1 = Convert.ToString(objDUT.GetScalar("Nusp_UserInfluincer '" + objRegisterRequest.MobileNo + "','" + objRegisterRequest.Password + "','" + objRegisterRequest.EmailId + "','" + objRegisterRequest.Name + "'," + Convert.ToInt32(objRegisterRequest.CountryId) + ",'" + objRegisterRequest.ChannelId + "'"));
                    //HttpContext.Session.SetString("OTP", "");
                    if (Convert.ToInt32(result) > 0)
                    {
                        obj.status = "success";
                        //obj.remark = result;
                        //TempData["Registeredreg"] = result;
                        TempData["Registeredreg"] = "Register user successfully";
                        return RedirectToAction("Influencer", "Member");
                    }
                    else
                    {
                        obj.status = "failed";
                        //obj.remark = result;
                        //obj.message = "User already registered";
                        TempData["Registeredreg"] = "This EmailId already registered";
                        return RedirectToAction("Influencer", "Member");
                    }
                }
                catch (Exception ex)
                {
                    obj.status = "failed";
                    obj.remark = "0";
                    obj.message = ex.Message;

                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    DDlList = con.Query<TaskModel>("MUsp_GetCountryList", null, commandType: CommandType.StoredProcedure).ToList();
                    SelectList selectList = new SelectList(DDlList, "CountryId", "CountryName");
                    SelectListItem defaultItem = selectList.FirstOrDefault(item => item.Text == "India (+91)");
                    if (defaultItem != null)
                    {
                        defaultItem.Selected = true;
                    }
                    TempData["TaskTypeList"] = selectList;
                }
                return RedirectToAction("Influencer", "Member");
            }
            return RedirectToAction("Login", "Member");
            //return obj;
        }

        //user email get
        public IActionResult Email()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            string RegNo = HttpContext.Session.GetString("RegNo");
            if (RegNo != null)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(RegNo));
                        param.Add("@Package", 46);
                        param.Add("@MaxCount", 4);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        model.pendingTaskList = listPendingTask;

                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(RegNo));
                        param.Add("@package", 46);
                        tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                        model.tasklist = tasklist;
                    }
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
                return RedirectToAction("signin", "Home");
            }
            return View(model);
        }

        //user email save post
        [HttpPost]
        public async Task<Result> SaveSharedEmail(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("SecurityKey", objRegisterRequest.SecurityKey);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
            HttpContext.Session.SetString("Email", objRegisterRequest.Email);
            HttpContext.Session.SetString("Phoneno", objRegisterRequest.Phoneno);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);

            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[14];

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

                arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                arrParam[6].Value = objRegisterRequest.SecurityKey;

                arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                arrParam[7].Value = objRegisterRequest.Password;

                arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                arrParam[8].Value = "";

                arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                arrParam[9].Value = HttpContext.Session.GetString("Phoneno");

                arrParam[10] = new SqlParameter("@CategoryImage", SqlDbType.VarChar, 1000);
                arrParam[10].Value = HttpContext.Session.GetString("CategoryImage");

                arrParam[11] = new SqlParameter("@PayBillSleep", SqlDbType.VarChar, 1000);
                arrParam[11].Value = objRegisterRequest.Image;


                arrParam[12] = new SqlParameter("@NewUserEmail", SqlDbType.VarChar, 1000);
                arrParam[12].Value = objRegisterRequest.Email;

                arrParam[13] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[13].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                if (res > 0)
                {
                    TempData["Message"] = "Your Email And Security key submitted successfully";
                }
                else
                {
                    TempData["Message"] = "Already Rigister this Email and Security Key";
                }

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return obj;
        }

        //user question get
        public IActionResult userquestions()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            string RegNo = HttpContext.Session.GetString("RegNo");
            if (RegNo != null)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(RegNo));
                        param.Add("@Package", 47);
                        param.Add("@MaxCount", 3);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        model.pendingTaskList = listPendingTask;

                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(RegNo));
                        param.Add("@package", 47);
                        tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                        model.tasklist = tasklist;
                    }
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
                return RedirectToAction("signin", "Home");
            }
            return View(model);
        }

        //user question save post
        [HttpPost]
        public async Task<Result> Saveuserquestion(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("profilelink", objRegisterRequest.profilelink);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("Comment", objRegisterRequest.Comment);

            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[13];

                arrParam[0] = new SqlParameter("@RegNo", SqlDbType.BigInt);
                arrParam[0].Value = Convert.ToInt32(UserSession);

                arrParam[1] = new SqlParameter("@pacakageid", SqlDbType.Int);
                arrParam[1].Value = HttpContext.Session.GetString("PackageId");

                arrParam[2] = new SqlParameter("@TaskUrl", SqlDbType.VarChar, 2000);
                arrParam[2].Value = objRegisterRequest.Comment;

                arrParam[3] = new SqlParameter("@Review", SqlDbType.Int);
                arrParam[3].Value = 1;

                arrParam[4] = new SqlParameter("@TaskId", SqlDbType.Int);
                arrParam[4].Value = HttpContext.Session.GetString("TaskId");
                arrParam[5] = new SqlParameter("@AssigneeId", SqlDbType.Int);
                arrParam[5].Value = HttpContext.Session.GetString("AssigneeId");

                arrParam[6] = new SqlParameter("@IpAdress", SqlDbType.VarChar, 100);
                arrParam[6].Value = objRegisterRequest.profilelink;

                arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                arrParam[7].Value = objRegisterRequest.Password;

                arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                arrParam[8].Value = objRegisterRequest.Email;

                arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                arrParam[9].Value = HttpContext.Session.GetString("Phoneno");

                arrParam[10] = new SqlParameter("@CategoryImage", SqlDbType.VarChar, 1000);
                arrParam[10].Value = HttpContext.Session.GetString("CategoryImage");

                arrParam[11] = new SqlParameter("@PayBillSleep", SqlDbType.VarChar, 1000);
                arrParam[11].Value = objRegisterRequest.Image;

                arrParam[12] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[12].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                if (res > 0)
                {
                    TempData["Message"] = "Your  Profile Link  submitted successfully";
                }
                else
                {
                    TempData["Message"] = "Already Rigister this Profile Link";
                }

            }
            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return obj;
        }

        //user Answer get
        public IActionResult useranswer()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            string RegNo = HttpContext.Session.GetString("RegNo");
            if (RegNo != null)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(RegNo));
                        param.Add("@Package", 48);
                        param.Add("@MaxCount", 100);
                        listPendingTask = con.Query<TaskModel>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                        model.pendingTaskList = listPendingTask;

                    }
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();
                        DynamicParameters param = new DynamicParameters();
                        param.Add("@regno", Convert.ToInt32(RegNo));
                        param.Add("@package", 48);
                        tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                        model.tasklist = tasklist;
                    }
                }
                catch (Exception ex)
                {
                }
            }
            else
            {
                return RedirectToAction("signin", "Home");
            }
            return View(model);
        }

        //user Answer save Post
        [HttpPost]
        public async Task<Result> Saveuseranswer(RegisterRequest objRegisterRequest, IFormFile ImageBase64)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("profilelink", objRegisterRequest.profilelink);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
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
                    if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                    {
                        long maxFileSize = 10 * 1024 * 1024;
                        if (objRegisterRequest.ImageBase64.Length <= maxFileSize)
                        {
                            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "CategoriesImages");
                            uniqueFileName = Guid.NewGuid().ToString() + "_" + objRegisterRequest.ImageBase64.FileName;
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                objRegisterRequest.ImageBase64.CopyTo(fileStream);
                            }

                            objRegisterRequest.Image = uniqueFileName;
                            string UserSession = HttpContext.Session.GetString("RegNo");
                            SqlParameter[] arrParam = new SqlParameter[13];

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

                            arrParam[6] = new SqlParameter("@Userurl", SqlDbType.VarChar, 100);
                            arrParam[6].Value = objRegisterRequest.profilelink;

                            arrParam[7] = new SqlParameter("@MacAdress", SqlDbType.VarChar, 100);
                            arrParam[7].Value = objRegisterRequest.Password;

                            arrParam[8] = new SqlParameter("@EmaiId", SqlDbType.VarChar, 1000);
                            arrParam[8].Value = objRegisterRequest.Email;

                            arrParam[9] = new SqlParameter("@Phoneno", SqlDbType.VarChar, 12);
                            arrParam[9].Value = HttpContext.Session.GetString("Phoneno");

                            arrParam[10] = new SqlParameter("@CategoryImage", SqlDbType.VarChar, 1000);
                            arrParam[10].Value = HttpContext.Session.GetString("CategoryImage");

                            arrParam[11] = new SqlParameter("@PayBillSleep", SqlDbType.VarChar, 1000);
                            arrParam[11].Value = objRegisterRequest.Image;

                            arrParam[12] = new SqlParameter("@intResult", SqlDbType.Int);
                            arrParam[12].Direction = ParameterDirection.Output;

                            int res = objDUT.ExecuteSqlSP(arrParam, "NSP_TaskInserByuser");
                            if (res > 0)
                            {
                                TempData["Message"] = "Your Answer list  submitted successfully";
                            }
                            else
                            {
                                TempData["Message"] = "Already Rigister this this question";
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

        public IActionResult AccStatementCoin(string TransType)
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            AccStatementCoinModel model = new AccStatementCoinModel();
            AccStatementCoinModel modelblnc = new AccStatementCoinModel();
            AccStatementCoinModel paramObj = new AccStatementCoinModel();
            List<AccStatementCoinModel> list = new List<AccStatementCoinModel>();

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
                    param.Add("@regno", UserSession);
                    modelblnc = con.Query<AccStatementCoinModel>("NUsp_GetCoinWalletBalance", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.AccStatementBalance = modelblnc.AccStatementBalance;
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", UserSession);
                    list = con.Query<AccStatementCoinModel>("usp_GetCoinWalletTransType", param, commandType: CommandType.StoredProcedure).ToList();
                    ViewBag.TransactionList = new SelectList(list, "transType", "transType");
                }
                try
                {
                    paramObj.RegNo = UserSession;
                    model = _memberRepo.GetAccStatementCoin(paramObj);
                    if (TransType != null)
                    {
                        model.AccStatementCoinlist = model.AccStatementCoinlist.Where(m => m.transType == TransType).ToList();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return View(model);
        }

        //Manage Course----------------------------------------
        public IActionResult Managecourse(int Id)
        {
            TaskModel model = new TaskModel();
            List<TaskModel> list = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            List<TaskModel> DdlList1 = new List<TaskModel>();
            List<TaskModel> DdlList2 = new List<TaskModel>();
            List<TaskModel> DdlList = new List<TaskModel>();
            string UserSession = HttpContext.Session.GetString("RegNo");
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DdlList = con.Query<TaskModel>("nusp_getCategory", commandType: CommandType.StoredProcedure).ToList();
                TempData["TaskTypeListCategory"] = new SelectList(DdlList, "Pacakageid", "CategoryName");
            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DdlList1 = con.Query<TaskModel>("nusp_getSubCategory", commandType: CommandType.StoredProcedure).ToList();
                TempData["TaskTypeListsubCategory"] = new SelectList(DdlList1, "Pacakageid", "SubCategoryName");
            }
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DdlList2 = con.Query<TaskModel>("nusp_getproducet", commandType: CommandType.StoredProcedure).ToList();
                TempData["TaskTypeListProduct"] = new SelectList(DdlList2, "Pacakageid", "ProductName");
            }
            if (Id != 0)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", Id);
                    model = con.Query<TaskModel>("Get_EditManageCourse", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                list = con.Query<TaskModel>("Get_ManageCourse", commandType: CommandType.StoredProcedure).ToList();
                if (list.Count > 0)
                {
                    model.list = list;
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Managecourse(TaskModel taskModel)
        {
            string UserSessions = HttpContext.Session.GetString("RegNo");
            if (UserSessions != null)
            {
                try
                {
                    string command = "";
                    if (taskModel.Id == null)
                    {
                        command = "Insert";
                    }
                    else
                    {
                        command = "Update";
                    }
                    string UserSession = HttpContext.Session.GetString("RegNo");

                    SqlParameter[] arrParam = new SqlParameter[19];
                    arrParam[0] = new SqlParameter("@LoginId", SqlDbType.VarChar, 100);
                    arrParam[0].Value = HttpContext.Session.GetString("EmailId");

                    arrParam[1] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
                    arrParam[1].Value = HttpContext.Session.GetString("Name");

                    arrParam[2] = new SqlParameter("@RegNo", SqlDbType.Int);
                    arrParam[2].Value = UserSessions;

                    arrParam[3] = new SqlParameter("@Cours", SqlDbType.VarChar, 100);
                    arrParam[3].Value = taskModel.CategoryName;

                    arrParam[4] = new SqlParameter("@Courstype", SqlDbType.VarChar, 100);
                    arrParam[4].Value = taskModel.SubCategoryName;

                    arrParam[5] = new SqlParameter("@Producttype", SqlDbType.VarChar, 1000);
                    arrParam[5].Value = taskModel.ProductName;

                    arrParam[6] = new SqlParameter("@Question1", SqlDbType.VarChar, 1000);
                    arrParam[6].Value = taskModel.Question1;

                    arrParam[7] = new SqlParameter("@Question2", SqlDbType.VarChar, 1000);
                    arrParam[7].Value = taskModel.Question2;

                    arrParam[8] = new SqlParameter("@Question3", SqlDbType.VarChar, 1000);
                    arrParam[8].Value = taskModel.Question3;

                    arrParam[9] = new SqlParameter("@Question4", SqlDbType.VarChar, 1000);
                    arrParam[9].Value = taskModel.Question4;

                    arrParam[10] = new SqlParameter("@Answer1", SqlDbType.VarChar, 1000);
                    arrParam[10].Value = taskModel.Answer1;

                    arrParam[11] = new SqlParameter("@Answer2", SqlDbType.VarChar, 1000);
                    arrParam[11].Value = taskModel.Answer2;

                    arrParam[12] = new SqlParameter("@Answer3", SqlDbType.VarChar, 1000);
                    arrParam[12].Value = taskModel.Answer3;

                    arrParam[13] = new SqlParameter("@Answer4", SqlDbType.VarChar, 1000);
                    arrParam[13].Value = taskModel.Answer4;

                    arrParam[14] = new SqlParameter("@Createdby", SqlDbType.VarChar, 1000);
                    arrParam[14].Value = HttpContext.Session.GetString("Name");

                    arrParam[15] = new SqlParameter("@UpdaetdBy", SqlDbType.VarChar, 1000);
                    arrParam[15].Value = HttpContext.Session.GetString("Name");

                    arrParam[16] = new SqlParameter("@Status", SqlDbType.Int);
                    arrParam[16].Value = taskModel.Status;


                    arrParam[17] = new SqlParameter("@commandType", SqlDbType.VarChar, 1000);
                    arrParam[17].Value = command;


                    arrParam[18] = new SqlParameter("@intResult", SqlDbType.Int);
                    arrParam[18].Direction = ParameterDirection.Output;

                    int res = objDUT.ExecuteSqlSP(arrParam, "NSP_InsertManageCourse");
                    if (res > 0)
                    {
                        TempData["Message"] = "Date Saved Succesfully."; ;

                    }
                    else
                    {

                        TempData["Message"] = "Server Error Pls Contact Admin .";

                    }

                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Server error in Question/Answer ,Please try again.";

                }
                return RedirectToAction("Managecourse", "Member");
            }
            return RedirectToAction("signin", "Home");
        }

        public class Contactmodel
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string ContactNo { get; set; }
            public string WebsiteName { get; set; }
            public string Subject { get; set; }
            public string Organization { get; set; }
            public string Services { get; set; }
            public string Department { get; set; }
            public string Messagae { get; set; }
        }

        public IActionResult testing()
        {
            return View();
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
        public IActionResult ManageOrder(int? Id)
        {
            //List<TaskModel> DDlList = new List<TaskModel>();
            TaskModel model = new TaskModel();
            //List<TaskModel> listPendingTask = new List<TaskModel>();
            //List<TaskModel> tasklist = new List<TaskModel>();
            //try
            //{
            //    using (SqlConnection con = new SqlConnection(strConnectionString))
            //    {
            //        if (con.State == ConnectionState.Closed)
            //            con.Open();
            //        DynamicParameters param = new DynamicParameters();
            //        param.Add("@Id", Id);
            //        model = con.Query<TaskModel>("Get_CheckOutView", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            //        //model.list = DDlList;
            //        //if (DDlList.Count > 0)
            //        //{
            //        //    string Ids = DDlList[0].Id;
            //        //    TempData["Id"] = Ids;
            //        //}
            //    }

            //    //if (Id != null)
            //    //{
            //    //    using (SqlConnection con = new SqlConnection(strConnectionString))
            //    //    {
            //    //        if (con.State == ConnectionState.Closed)
            //    //            con.Open();
            //    //        DynamicParameters param = new DynamicParameters();
            //    //        param.Add("Id", Id);
            //    //        model = con.Query<TaskModel>("GetEditManageUserOrder", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            //    //    }
            //    //}
            //    string CheckEmailUsers = TempData["EmailidChcek"]?.ToString() ?? "";
            //    using (SqlConnection con = new SqlConnection(strConnectionString))
            //    {
            //        if (con.State == ConnectionState.Closed)
            //            con.Open();
            //        DynamicParameters param = new DynamicParameters();
            //        param.Add("@Emailid", CheckEmailUsers);
            //        tasklist = con.Query<TaskModel>("GetManageUserOrder", param, commandType: CommandType.StoredProcedure).ToList();
            //        model.tasklist = tasklist;
            //        if (tasklist.Count > 0)
            //        {
            //            string Emailid = tasklist[0].Emailid;
            //            TempData["Emailid"] = Emailid;
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //}
            return View(model);
        }


        [HttpPost]
        public IActionResult ManageOrder(TaskModel model)
        {
            try
            {

                string command = "";
                if (model.Id == null)
                {

                    command = "Insert";
                }
                else
                {
                    command = "Update";
                }

                if (model.EmailidChcek != null)
                {
                    TempData["EmailidChcek"] = model.EmailidChcek;
                }

                Guid uniqueId = Guid.NewGuid();
                string uniqueLink = $"https://http://localhost:17124/data/{uniqueId}";
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[15];

                arrParam[0] = new SqlParameter("@Id", SqlDbType.Int);
                arrParam[0].Value = model.Id;

                arrParam[1] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
                arrParam[1].Value = model.Name;

                arrParam[2] = new SqlParameter("@MobileNo", SqlDbType.VarChar, 10);
                arrParam[2].Value = model.MobileNo;

                arrParam[3] = new SqlParameter("@Emailid", SqlDbType.VarChar, 100);
                arrParam[3].Value = model.Emailid;

                arrParam[4] = new SqlParameter("@Address", SqlDbType.VarChar, 100);
                arrParam[4].Value = model.Address;

                arrParam[5] = new SqlParameter("@URL1", SqlDbType.VarChar, 1000);
                arrParam[5].Value = model.URL1;

                arrParam[6] = new SqlParameter("@URL2", SqlDbType.VarChar, 1000);
                arrParam[6].Value = model.URL2;

                arrParam[7] = new SqlParameter("@Service", SqlDbType.VarChar, 50);
                arrParam[7].Value = model.CategoryName;

                arrParam[8] = new SqlParameter("@ServiceType", SqlDbType.VarChar, 100);
                arrParam[8].Value = model.PID;

                arrParam[9] = new SqlParameter("@TotalAmount", SqlDbType.Int);
                arrParam[9].Value = model.TotalAmount;

                arrParam[10] = new SqlParameter("@Price", SqlDbType.Int);
                arrParam[10].Value = model.Price;

                arrParam[11] = new SqlParameter("@Quantity", SqlDbType.Int);
                arrParam[11].Value = model.Quantity;

                arrParam[12] = new SqlParameter("@SystemId", SqlDbType.VarChar, 100);
                arrParam[12].Value = uniqueLink;

                arrParam[13] = new SqlParameter("@commandTpye", SqlDbType.VarChar, 50);
                arrParam[13].Value = command;

                arrParam[14] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[14].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "insertManageUserOrder");
                if (res > 0)
                {
                    TempData["Message"] = "Data Saved  submitted successfully";
                }
                else
                {
                    TempData["Message"] = "Sever error pls Contact Admin";
                }
            }

            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return RedirectToAction("ManageOrder", "Member");
        }

        //Delete Manage Order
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
                    res = con.Query<int>("DeleteManageUserOrder", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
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

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            List<Category> categories = new List<Category>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("web_cart_Category", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                await conn.OpenAsync();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    categories.Add(new Category
                    {
                        CatID = reader.GetInt32(0),
                        CategoryName = reader.GetString(1)
                    });
                }
            }
            return Json(categories);
        }

        [HttpGet]
        public async Task<IActionResult> GetPackages(int catid)
        {
            List<Package> packages = new List<Package>();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("web_cart_CateWisePackage", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@catid", catid);
                await conn.OpenAsync();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    packages.Add(new Package
                    {
                        PID = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Price = reader.GetDecimal(2)
                    });
                }
            }
            return Json(packages);
        }

        [HttpGet]
        public async Task<IActionResult> GetPackageById(int id)
        {
            Package package = null;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("web_cart_CateWisePackagePID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    package = new Package
                    {
                        PID = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Price = reader.GetDecimal(2)
                    };
                }
            }
            return Json(package);
        }

        //payment getway
        [BindProperty]
        public TaskModel _orderdetailss { get; set; }
        public TaskModel _orderdetails { get; set; }

        public IActionResult CreateOrder()
        {
            string key = "rzp_live_3s4U4fzkubS0DY";
            string secret = "Ys2PpfQw8bCYHixesEMjFO3V";
            Random _random = new Random();
            //string Email = TempData["TotalAmount"]?.ToString() ?? "";
            //int a = 1;
            TempData["Amount"] = TempData["TotalAmount"]?.ToString() ?? "";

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
                var response = new
                {
                    OrderId = order["id"].ToString(),
                    Amount = amount * 100 // Send amount in smallest currency unit
                };
                TempData["OrderId"] = order["id"].ToString();
                TempData["trasactionId"] = trasactionId;
                return Json(response);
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

            Dictionary<string, string> attributes = new Dictionary<string, string>
        {
            { "razorpay_payment_id", razorpay_payment_id },
            { "razorpay_order_id", razorpay_order_id },
            { "razorpay_signature", razorpay_signature }
        };
            //Razorpay.Api.Utils.verifyPaymentSignature(attributes);

            TaskModel orderDtl = new TaskModel
            {
                TrasactionId = razorpay_payment_id,
                OrderId = razorpay_order_id
            };
            //TempData["TrasactionId"] = orderDtl.OrderId;
            return View("PaymentSuccess", orderDtl);

        }

        public class Category
        {
            public int CatID { get; set; }
            public string CategoryName { get; set; }
            public string OperatorId { get; set; }
            public string OperatorName { get; set; }
        }

        public class Package
        {
            public int PID { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> InsertContact([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertContact", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Department", SqlDbType.VarChar).Value = model.Department;
                    cmd.Parameters.Add("@Messagae", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@PacakageId", SqlDbType.VarChar).Value = 1;
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertUserQuery([FromBody] Contactmodels model)
        {
            if (ModelState.IsValid)
            {
                Contactmodels models = new Contactmodels();
                // Check received Services
                foreach (var service in model.Services)
                {
                    Console.WriteLine("Received service: " + service);
                    TempData["service"] = service;
                }
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertQuery", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@WebsiteName", SqlDbType.VarChar).Value = model.WebsiteName;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Messagae", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Organization", SqlDbType.VarChar).Value = model.Organization;
                    cmd.Parameters.Add("@Userbudget", SqlDbType.VarChar).Value = model.Userbudget;
                    cmd.Parameters.Add("@PacakageId", SqlDbType.VarChar).Value = 2;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = TempData["service"]?.ToString() ?? "";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                // Process the data
                return Ok();
            }
            return BadRequest();
        }

        public class Contactmodels
        {
            public string FirstName { get; set; }
            public string Email { get; set; }
            public string ContactNo { get; set; }
            public string Organization { get; set; }
            public string Userbudget { get; set; }
            public string WebsiteName { get; set; }
            public string Messagae { get; set; }
            public List<string> Services { get; set; }
        }



        //--------------------------------------demo invoice        

        public IActionResult ManagerUserorder()
        {
            List<TaskModel> DDlList = new List<TaskModel>();
            TaskModel model = new TaskModel();
            List<TaskModel> tasklist = new List<TaskModel>();
            if (TempData["ChekEmailDetails"] != null)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Emailids", TempData["ChekEmailDetails"]);
                    model = con.Query<TaskModel>("GetManageUserTotalAmount", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.TotalAmount = model.TotalAmounts;
                    TempData["TotalAmount"] = model.TotalAmounts;
                    //string Email = TempData["TotalAmount"]?.ToString() ?? "";
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Emailid", TempData["ChekEmailDetails"]);
                    tasklist = con.Query<TaskModel>("GetManageUserOrder", param, commandType: CommandType.StoredProcedure).ToList();
                    model.tasklist = tasklist;
                    if (tasklist.Count > 0)
                    {
                        string status = tasklist[0].Emailid;
                        TempData["ChekEmailDetailsorder"] = status;
                    }
                }
            }
            else
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Emailids", TempData["EmaiId"]);
                    model = con.Query<TaskModel>("GetManageUserTotalAmount", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    ViewBag.TotalAmount = model.TotalAmounts;
                    TempData["TotalAmount"] = model.TotalAmounts;
                    //string Email = TempData["TotalAmount"]?.ToString() ?? "";
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Emailid", TempData["EmaiId"]);
                    tasklist = con.Query<TaskModel>("GetManageUserOrder", param, commandType: CommandType.StoredProcedure).ToList();
                    model.tasklist = tasklist;
                    if (tasklist.Count > 0)
                    {
                        string status = tasklist[0].Emailid;
                        TempData["ChekEmailDetailsorder"] = status;
                    }
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult ManagerUserorder(TaskModel model)
        {
            try
            {
                if (model.ChekEmailDetails != null)
                {
                    TempData["ChekEmailDetails"] = model.ChekEmailDetails;
                    return RedirectToAction("ManagerUserorder", "Member");
                }
                if (model.Emailid != null)
                {
                    TempData["EmaiId"] = model.Emailid;
                }
                string command = "";
                if (model.Id == null)
                {

                    command = "Insert";
                }
                else
                {
                    command = "Update";
                }

                if (model.EmailidChcek != null)
                {
                    TempData["EmailidChcek"] = model.EmailidChcek;
                }
                Random random = new Random();
                int randomNumber = random.Next();


                Guid uniqueId = Guid.NewGuid();
                //string uniqueLink = $"https://http://localhost:17124/data/{uniqueId}";
                string uniqueLink = $"{uniqueId}";
                string UserSession = HttpContext.Session.GetString("RegNo");
                SqlParameter[] arrParam = new SqlParameter[16];

                arrParam[0] = new SqlParameter("@Id", SqlDbType.Int);
                arrParam[0].Value = model.Id;

                arrParam[1] = new SqlParameter("@orderno", SqlDbType.VarChar, 100);
                arrParam[1].Value = randomNumber;


                arrParam[2] = new SqlParameter("@Name", SqlDbType.VarChar, 100);
                arrParam[2].Value = model.Name;

                arrParam[3] = new SqlParameter("@MobileNo", SqlDbType.VarChar, 10);
                arrParam[3].Value = model.MobileNo;

                arrParam[4] = new SqlParameter("@Emailid", SqlDbType.VarChar, 100);
                arrParam[4].Value = model.Emailid;

                arrParam[5] = new SqlParameter("@Address", SqlDbType.VarChar, 100);
                arrParam[5].Value = model.Address;

                arrParam[6] = new SqlParameter("@URL1", SqlDbType.VarChar, 1000);
                arrParam[6].Value = model.URL1;

                arrParam[7] = new SqlParameter("@URL2", SqlDbType.VarChar, 1000);
                arrParam[7].Value = model.URL2;

                arrParam[8] = new SqlParameter("@Service", SqlDbType.VarChar, 50);
                arrParam[8].Value = model.CategoryName;

                arrParam[9] = new SqlParameter("@ServiceType", SqlDbType.VarChar, 100);
                arrParam[9].Value = model.PID;

                arrParam[10] = new SqlParameter("@TotalAmount", SqlDbType.Int);
                arrParam[10].Value = model.TotalAmount;

                arrParam[11] = new SqlParameter("@Price", SqlDbType.Int);
                arrParam[11].Value = model.Price;

                arrParam[12] = new SqlParameter("@Quantity", SqlDbType.Int);
                arrParam[12].Value = model.Quantity;

                arrParam[13] = new SqlParameter("@SystemId", SqlDbType.VarChar, 100);
                arrParam[13].Value = uniqueLink;

                arrParam[14] = new SqlParameter("@commandTpye", SqlDbType.VarChar, 50);
                arrParam[14].Value = command;

                arrParam[15] = new SqlParameter("@intResult", SqlDbType.Int);
                arrParam[15].Direction = ParameterDirection.Output;

                int res = objDUT.ExecuteSqlSP(arrParam, "insertManageUserOrder");
                if (res > 0)
                {
                    TempData["Message"] = "Request send Successfully";
                }
                else
                {
                    TempData["Message"] = "Sever error pls Contact Admin";
                }
            }

            catch (Exception ex)
            {
                TempData["Message"] = "Server error in submitting comment, please try again.";
            }
            return RedirectToAction("ManagerUserorder", "Member");
        }
        public IActionResult UserDetails()
        {
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            TaskModel model = new TaskModel();
            string Email = TempData["ChekEmailDetailsorder"]?.ToString() ?? "";
            //string Email = "Fais@gmail.com";
            //string Email = "promsdsotepulse@gmail.com";
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Emailid", Email);
                tasklist = con.Query<TaskModel>("GetManageUserOrderDetails", param, commandType: CommandType.StoredProcedure).ToList();
                model.tasklist = tasklist;
                if (tasklist.Count > 0)
                {
                    String Emailid = tasklist[0].Emailid;
                    TempData["Emailid"] = Emailid;
                    decimal totalAmountSum = tasklist.Sum(x => x.TotalAmount);
                    ViewBag.TotalAmount = totalAmountSum;
                    Paragraph totalAmount = new Paragraph($"Total: {totalAmountSum:C}");
                }
            }
            return View(model);
        }

        public IActionResult DownloadPdf()
        {
            List<TaskModel> tasklist = new List<TaskModel>();
            string Email = TempData["Emailid"]?.ToString() ?? "";
            string ChekEmailDetailsorder = TempData["ChekEmailDetailsorder"]?.ToString() ?? "";
            //if (ChekEmailDetailsorder != null)
            //{
            //    using (SqlConnection con = new SqlConnection(strConnectionString))
            //    {
            //        if (con.State == ConnectionState.Closed)
            //            con.Open();
            //        DynamicParameters param = new DynamicParameters();
            //        param.Add("@Emailid", ChekEmailDetailsorder);
            //        tasklist = con.Query<TaskModel>("GetManageUserOrderDetails", param, commandType: CommandType.StoredProcedure).ToList();
            //    }
            //}
            //else
            //{
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Emailid", Email);
                tasklist = con.Query<TaskModel>("GetManageUserOrderDetails", param, commandType: CommandType.StoredProcedure).ToList();
                string UserName = tasklist[0].Name;
                TempData["UserName"] = UserName;
            }
            //}            
            var invoice = new TaskModel
            {
                InvoiceId = 1,
                CustomerName = Convert.ToString(TempData["UserName"]),
                InvoiceDate = DateTime.Now,
                Items = tasklist.Select(task => new TaskModel
                {
                    Service = task.Service,
                    ServiceType = task.ServiceType,
                    Quantity = task.Quantity,
                    TotalAmount = task.TotalAmount
                }).ToList(),
                CompanyAddress = "C-21, Fourth Floor, Sector-2, Noida-201301"
            };

            using (MemoryStream stream = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(stream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                // Custom colors
                DeviceRgb blueColor = new DeviceRgb(0, 0, 255); // RGB for blue
                DeviceRgb whiteColor = new DeviceRgb(255, 255, 255); // RGB for white
                DeviceRgb darkGrayColor = new DeviceRgb(64, 64, 64); // RGB for dark gray
                DeviceRgb redColor = new DeviceRgb(255, 0, 0); // RGB for red

                // Adding company address with style
                Paragraph companyAddress = new Paragraph(invoice.CompanyAddress)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(12)
                    .SetBold()
                    .SetFontColor(blueColor);

                document.Add(companyAddress);
                document.Add(new Paragraph("\n")); // Line break

                // Adding invoice details with style
                Paragraph invoiceHeader = new Paragraph("Invoice # {invoice.InvoiceId}")
                    .SetFontSize(18)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontColor(darkGrayColor);

                document.Add(invoiceHeader);
                document.Add(new Paragraph("Customer Name: {invoice.CustomerName}").SetFontSize(14).SetFontColor(darkGrayColor));
                document.Add(new Paragraph("Invoice Date: {invoice.InvoiceDate:dd MMM yyyy}").SetFontSize(14).SetFontColor(darkGrayColor));
                document.Add(new Paragraph("\n")); // Line break

                // Adding table for items with styling
                Table table = new Table(new float[] { 4, 4, 2, 3 }, true);
                table.SetWidth(UnitValue.CreatePercentValue(100)); // Set table width to 100%

                // Add table headers with background color
                Cell headerCategory = new Cell().Add(new Paragraph("Category").SetBold().SetFontColor(whiteColor));
                headerCategory.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerCategory);

                Cell headerServiceType = new Cell().Add(new Paragraph("Category Type").SetBold().SetFontColor(whiteColor));
                headerServiceType.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerServiceType);

                Cell headerQuantity = new Cell().Add(new Paragraph("Quantity").SetBold().SetFontColor(whiteColor));
                headerQuantity.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerQuantity);

                Cell headerTotalPrice = new Cell().Add(new Paragraph("Total Price").SetBold().SetFontColor(whiteColor));
                headerTotalPrice.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerTotalPrice);

                // Add table data with borders
                foreach (var item in invoice.Items)
                {
                    table.AddCell(new Cell().Add(new Paragraph(item.Service ?? "")).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(item.ServiceType ?? "")).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(item.Quantity.ToString() ?? "")).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(item.TotalAmount.ToString("C") ?? "")).SetBorder(Border.NO_BORDER));
                }

                document.Add(table);
                document.Add(new Paragraph("\n")); // Line break

                // Adding total amount with style
                Paragraph totalAmount = new Paragraph($"Total: {invoice.Items.Sum(x => x.TotalAmount):C}")
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetFontSize(14)
                    .SetBold()
                    .SetFontColor(redColor);

                document.Add(totalAmount);

                document.Close();

                return File(stream.ToArray(), "application/pdf", $"Invoice_{invoice.InvoiceId}.pdf");
            }



        }

        public IActionResult DownloadPdfonybyone()
        {
            List<TaskModel> tasklist = new List<TaskModel>();
            string Email = TempData["Emailid"]?.ToString() ?? "";
            string ChekEmailDetailsorder = TempData["ChekEmailDetailsorder"]?.ToString() ?? "";
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Emailid", ChekEmailDetailsorder);
                tasklist = con.Query<TaskModel>("GetManageUserOrderDetails", param, commandType: CommandType.StoredProcedure).ToList();
                string UserName = tasklist[0].Name;
                TempData["UserName"] = UserName;
            }
            var invoice = new TaskModel
            {
                InvoiceId = 1,
                CustomerName = Convert.ToString(TempData["UserName"]),
                InvoiceDate = DateTime.Now,
                Items = tasklist.Select(task => new TaskModel
                {
                    Service = task.Service,
                    ServiceType = task.ServiceType,
                    Quantity = task.Quantity,
                    TotalAmount = task.TotalAmount
                }).ToList(),
                CompanyAddress = "C-21, Fourth Floor, Sector-2, Noida-201301"
            };

            using (MemoryStream stream = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(stream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                // Custom colors
                DeviceRgb blueColor = new DeviceRgb(0, 0, 255); // RGB for blue
                DeviceRgb whiteColor = new DeviceRgb(255, 255, 255); // RGB for white
                DeviceRgb darkGrayColor = new DeviceRgb(64, 64, 64); // RGB for dark gray
                DeviceRgb redColor = new DeviceRgb(255, 0, 0); // RGB for red

                // Adding company address with style
                Paragraph companyAddress = new Paragraph(invoice.CompanyAddress)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(12)
                    .SetBold()
                    .SetFontColor(blueColor);

                document.Add(companyAddress);
                document.Add(new Paragraph("\n")); // Line break

                // Adding invoice details with style
                Paragraph invoiceHeader = new Paragraph($"Invoice # {invoice.InvoiceId}")
                    .SetFontSize(18)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontColor(darkGrayColor);

                document.Add(invoiceHeader);
                document.Add(new Paragraph($"Customer Name: {invoice.CustomerName}").SetFontSize(14).SetFontColor(darkGrayColor));
                document.Add(new Paragraph($"Invoice Date: {invoice.InvoiceDate:dd MMM yyyy}").SetFontSize(14).SetFontColor(darkGrayColor));
                document.Add(new Paragraph("\n")); // Line break

                // Adding table for items with styling
                Table table = new Table(new float[] { 4, 4, 2, 3 }, true);
                table.SetWidth(UnitValue.CreatePercentValue(100)); // Set table width to 100%

                // Add table headers with background color
                Cell headerCategory = new Cell().Add(new Paragraph("Category").SetBold().SetFontColor(whiteColor));
                headerCategory.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerCategory);

                Cell headerServiceType = new Cell().Add(new Paragraph("Category Type").SetBold().SetFontColor(whiteColor));
                headerServiceType.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerServiceType);

                Cell headerQuantity = new Cell().Add(new Paragraph("Quantity").SetBold().SetFontColor(whiteColor));
                headerQuantity.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerQuantity);

                Cell headerTotalPrice = new Cell().Add(new Paragraph("Total Price").SetBold().SetFontColor(whiteColor));
                headerTotalPrice.SetBackgroundColor(Color.GREEN);
                table.AddHeaderCell(headerTotalPrice);

                // Add table data with borders
                foreach (var item in invoice.Items)
                {
                    table.AddCell(new Cell().Add(new Paragraph(item.Service ?? "")).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(item.ServiceType ?? "")).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(item.Quantity.ToString() ?? "")).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(item.TotalAmount.ToString("C") ?? "")).SetBorder(Border.NO_BORDER));
                }

                document.Add(table);
                document.Add(new Paragraph("\n")); // Line break

                // Adding total amount with style
                Paragraph totalAmount = new Paragraph($"Total: {invoice.Items.Sum(x => x.TotalAmount):C}")
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetFontSize(14)
                    .SetBold()
                    .SetFontColor(redColor);

                document.Add(totalAmount);

                document.Close();

                return File(stream.ToArray(), "application/pdf", $"Invoice_{invoice.InvoiceId}.pdf");
            }



        }
        public IActionResult PaymentSuccess()
        {
            List<TaskModel> listPendingTask = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            TaskModel model = new TaskModel();
            string Email = TempData["ChekEmailDetailsorder"]?.ToString() ?? "";
            if (Email != "")
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Emailid", Email);
                    tasklist = con.Query<TaskModel>("updateuserstatus", param, commandType: CommandType.StoredProcedure).ToList();
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Emailid", Email);
                    tasklist = con.Query<TaskModel>("GetManageUserOrderDetails", param, commandType: CommandType.StoredProcedure).ToList();
                    model.tasklist = tasklist;
                    if (tasklist.Count > 0)
                    {
                        String Emailid = tasklist[0].Emailid;
                        TempData["Emailid"] = Emailid;
                        ViewBag.OrderId = TempData["OrderId"];
                        ViewBag.trasactionId = TempData["trasactionId"];
                        model.tasklist = tasklist;
                        ViewBag.Name = tasklist[0].Name;
                        ViewBag.Emailid = tasklist[0].Emailid;
                        ViewBag.MobileNo = tasklist[0].MobileNo;
                        ViewBag.Address = tasklist[0].Address;
                        ViewBag.CreateDate = tasklist[0].CreateDate;
                        decimal totalAmountSum = tasklist.Sum(x => x.TotalAmount);
                        ViewBag.TotalAmount = totalAmountSum;
                        Paragraph totalAmount = new Paragraph($"Total: {totalAmountSum:C}");
                    }
                }
            }
            else
            {
                return RedirectToAction("ManagerUserorder", "Member");
            }
            return View(model);
        }

        [HttpGet]

        public IActionResult demosss()
        {
            // Generate dynamic URL
            string dynamicUrl = GenerateDynamicUrl();

            // Add parameters to the URL
            string updatedUrl = AddCustomParameterToUrl(dynamicUrl, "pp=mobile");

            // Return the updated URL (or use it in your view as needed)
            ViewBag.UpdatedUrl = updatedUrl;

            return View();
        }

        private string GenerateDynamicUrl()
        {
            List<ContentModel> tasklistAdsCon = new List<ContentModel>();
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
                    // Ensure the URL from the database is valid
                    string url = "https://www.facebook.com/photo/?fbid=122197751402032560&set=pb.61550976813375.-2207520000";

                    // Validate the URL
                    if (Uri.IsWellFormedUriString(url, UriKind.Absolute))
                    {
                        // Return the valid dynamic URL
                        return url;
                    }
                    else
                    {
                        // Handle invalid URL (log or return a default URL)
                        return "https://www.facebook.com/story.php?story_fbid=3765548720360668&id=100007167312428";
                    }
                }
                else
                {
                    // Handle case where no URL is found
                    ViewBag.hideshowbutton = 0;
                    return "https://www.facebook.com/story.php?story_fbid=3765548720360668&id=100007167312428";
                }
            }
        }

        //------------------------------------
        private string AddCustomParameterToUrl(string baseUrl, string customParameter)
        {
            // Create UriBuilder for base URL
            var uriBuilder = new UriBuilder(baseUrl);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            // Add custom parameter
            var customParams = HttpUtility.ParseQueryString(customParameter);
            foreach (string key in customParams.AllKeys)
            {
                query[key] = customParams[key];
            }

            // Set updated query string
            uriBuilder.Query = query.ToString();

            // Return final URL with custom parameters
            return uriBuilder.ToString();
        }

        [HttpPost]
        public IActionResult SaveUrlWithLocation([FromBody] UrlLocationModel model)
        {
            // Model should contain URL, Latitude, and Longitude
            if (ModelState.IsValid)
            {
                // Save URL and location in the database
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    string query = "INSERT INTO UrlLocationTable (Url, Latitude, Longitude) VALUES (@Url, @Latitude, @Longitude)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Url", model.Url);
                        cmd.Parameters.AddWithValue("@Latitude", model.Latitude);
                        cmd.Parameters.AddWithValue("@Longitude", model.Longitude);
                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "URL and location saved successfully!" });
            }

            return Json(new { success = false, message = "Invalid data" });
        }

        public static string MobileRechargeBaseUrl()
        {
            string baseUrl = "https://console.ipayments.in/v1/service/recharge/";
            return baseUrl;
        }
        public class UrlLocationModel
        {
            public string Url { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }
        }
        /*
         * MOBILE RECHARGE CODE START
         */
        //[Route("recharge")]
        //public IActionResult recharge(int rechargeTypeId, string id)
        //{
        //    //opertorid --rechargeTypeId
        //    //CircleID --ID
        //    MobilePlanModel model = new MobilePlanModel();
        //    MobilePlanModel bindModel = new MobilePlanModel();
        //    List<MobilePlanModel> DdlList = new List<MobilePlanModel>();
        //    List<MobilePlanModel> DdlList1 = new List<MobilePlanModel>();
        //    List<MobilePlanModel> tasklist = new List<MobilePlanModel>();
        //    List<MobilePlanModel> taskMobilePlan = new List<MobilePlanModel>();
        //    List<MobilePlanModel> mobilePlanList = new List<MobilePlanModel>();
        //    if (rechargeTypeId != 0)
        //    {
        //        List<MobilePlanModel> tasklists = new List<MobilePlanModel>();

        //        using (SqlConnection con = new SqlConnection(strConnectionString))
        //        {
        //            if (con.State == ConnectionState.Closed)
        //                con.Open();

        //            DynamicParameters param = new DynamicParameters();
        //            tasklists = con.Query<MobilePlanModel>("sp_Rechargetype", param, commandType: CommandType.StoredProcedure).ToList();
        //            bindModel.tasklists = tasklists;
        //        }


        //        string baseUrl = "mobile/plan?circleId=6" + "&rechargeTypeId=0" + "&operatorId=1";
        //        //string baseUrl1 = "mobile/plan?circleId=" + model.circleId + "&rechargeTypeId=" + model.rechargeTypeId + "&operatorId=" + model.operatorId;
        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(MobileRechargeBaseUrl() + baseUrl);

        //        //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://console.ipayments.in/v1/service/recharge/mobile/plan?circleId=6&rechargeTypeId=0&operatorId=1");
        //        request.Method = "GET";
        //        request.ContentType = "application/json";
        //        string authToken = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(DataAccess.MobileRechargeUsername() + ":" + DataAccess.MobileRechargePassword()));
        //        request.Headers.Add("Authorization", "Basic " + authToken);
        //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //        {
        //            using (Stream receiveStream = response.GetResponseStream())
        //            {
        //                using (StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8))
        //                {
        //                    MobilePlanRoot rootModel = new MobilePlanRoot();
        //                    string JsonResult = readStream.ReadToEnd();
        //                    rootModel = JsonConvert.DeserializeObject<MobilePlanRoot>(JsonResult);
        //                    if (rootModel.data != null)
        //                    {
        //                        /*foreach (var item in rootModel.data)
        //                        {
        //                            MobilePlanModel resModel = new MobilePlanModel();
        //                            resModel.operatorId = item.operatorId;
        //                            resModel.circleId = item.circleId;
        //                            resModel.amount = item.amount;
        //                            resModel.validity = item.validity;
        //                            resModel.shortDesc = item.shortDesc;
        //                            resModel.longDesc = item.longDesc;
        //                            resModel.rechargeType = item.rechargeType;
        //                            resModel.updatedAt = item.updatedAt;
        //                            mobilePlanList.Add(resModel);
        //                        }*/
        //                        bindModel.listRecharge = rootModel.data;

        //                    }
        //                    else
        //                    {

        //                    }
        //                }
        //            }
        //        }
        //    }


        //    // Fetch Operator List
        //    using (SqlConnection con = new SqlConnection(strConnectionString))
        //    {
        //        if (con.State == ConnectionState.Closed)
        //            con.Open();
        //        DynamicParameters param = new DynamicParameters();
        //        DdlList = con.Query<MobilePlanModel>("sp_GetRechargeoperator", null, commandType: CommandType.StoredProcedure).ToList();
        //        ViewBag.TaskTypeList = new SelectList(DdlList, "OperatorId", "OperatorName");
        //    }
        //    using (SqlConnection con = new SqlConnection(strConnectionString))
        //    {
        //        if (con.State == ConnectionState.Closed)
        //            con.Open();
        //        DynamicParameters param = new DynamicParameters();
        //        DdlList1 = con.Query<MobilePlanModel>("sp_GetRechargeCircle", null, commandType: CommandType.StoredProcedure).ToList();
        //        ViewBag.TaskTypeLists = new SelectList(DdlList1, "CircleId", "CircleName");
        //    }
        //    return View(bindModel);
        //}

        public IActionResult ExporttoexcelTaskMasterFacebook(string PackageId, string Id)
        {
            if (int.TryParse(PackageId, out int rechargeTypeId))
            {
                return RedirectToAction("recharge", new { rechargeTypeId = rechargeTypeId, id = Id });
            }
            else
            {
                // Handle the case where PackageId could not be parsed to an integer
                return BadRequest("Invalid PackageId");
            }
        }
        public IActionResult YourActionMethod(string rechargeType, int id)
        {
            return View();
        }
        /*
         * MOBILE RECHARGE CODE CLOSE
         */

        public IActionResult mpayment()
        {
            TaskModel model = new TaskModel();
            List<TaskModel> DdlList = new List<TaskModel>();
            List<TaskModel> DdlList1 = new List<TaskModel>();
            List<TaskModel> tasklist = new List<TaskModel>();
            List<TaskModel> taskMobilePlan = new List<TaskModel>();
            return View(model);
        }

        [HttpPost]
        public IActionResult mpayment(TaskModel model)
        {
            try
            {
                //pan image
                if (model.ImageBase64 != null)
                {
                    string uniqueFileName = "";
                    if (model.ImageBase64 != null)
                    {
                        string fileExtension = Path.GetExtension(model.ImageBase64.FileName).ToLower();
                        if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                        {
                            long maxFileSize = 10 * 5024 * 1024;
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
                                return RedirectToAction("mpayment", "Member");
                            }
                        }
                        else
                        {
                            TempData["Message"] = "Upload Only Less then 10 Mb File, Only Accept JPG,JPEG And PNG File.";
                            return RedirectToAction("mpayment", "Member");
                        }
                    }
                    else
                    {
                        TempData["Message"] = "Please Enter Name .";
                        return RedirectToAction("mpayment", "Member");
                    }
                    model.payslip = uniqueFileName;
                }

                int result = 0;
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Amount", model.Amount);
                    param.Add("@UTR", model.UTRNO);
                    param.Add("@Remark", model.Remark);
                    param.Add("@payslip", model.payslip);
                    result = con.Query<int>("sp_InsertManulapayment", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (result == 0)
                    {
                        TempData["msg"] = "Request Send Successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return View(model);
        }

        [Route("rechargemm")]
        public IActionResult rechargemm(int rechargeTypeId, string id)
        {
            //opertorid --rechargeTypeId
            //CircleID --ID
            MobilePlanModel bindModel = new MobilePlanModel();
            List<MobilePlanModel> DdlList = new List<MobilePlanModel>();
            List<MobilePlanModel> DdlList1 = new List<MobilePlanModel>();
            List<MobilePlanModel> tasklist = new List<MobilePlanModel>();
            List<MobilePlanModel> taskMobilePlan = new List<MobilePlanModel>();
            List<MobilePlanModel> mobilePlanList = new List<MobilePlanModel>();

            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                DdlList = con.Query<MobilePlanModel>("sp_GetRechargeoperator", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.TaskTypeList = new SelectList(DdlList, "OperatorId", "OperatorName");
            }

            // Fetch the list of cities        
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                DdlList1 = con.Query<MobilePlanModel>("sp_GetRechargeCircle", null, commandType: CommandType.StoredProcedure).ToList();
                ViewBag.TaskTypeLists = new SelectList(DdlList1, "CircleId", "CircleName");
            }

            if (rechargeTypeId != 0)
            {
                List<MobilePlanModel> tasklists = new List<MobilePlanModel>();

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    DynamicParameters param = new DynamicParameters();
                    tasklists = con.Query<MobilePlanModel>("sp_Rechargetype", param, commandType: CommandType.StoredProcedure).ToList();
                    bindModel.tasklists = tasklists;
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    taskMobilePlan = con.Query<MobilePlanModel>("sp_GetRechargeoperator", null, commandType: CommandType.StoredProcedure).ToList();
                    bindModel.listRecharge = taskMobilePlan;
                }
                ViewBag.SelectedOperator = rechargeTypeId;
                ViewBag.SelectedCity = id;

                // Bind data to dropdowns
                ViewBag.TaskTypeList = new SelectList(DdlList, "OperatorId", "OperatorName", id);
                ViewBag.TaskTypeLists = new SelectList(DdlList1, "CircleId", "CircleName", rechargeTypeId);

            }

            return View(bindModel);
        }

        [HttpPost]
        [Route("rechargemm")]
        public IActionResult rechargemm(string MobileNumber, string OperatorName, string CircleName, string Amount)
        {
            string guid = Guid.NewGuid().ToString();
            MobilePlanModel bindModel = new MobilePlanModel();
            List<MobilePlanModel> tasklists = new List<MobilePlanModel>();
            int result = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserID", "1");
                    param.Add("@Amount", Amount);
                    param.Add("@Mobile", MobileNumber);
                    param.Add("@OperatorId", OperatorName);
                    param.Add("@PlanId", "1");
                    param.Add("@CircleId", CircleName);
                    param.Add("@IdentityKey", guid);
                    result = con.Query<int>("NSP_TempRechargeD  etails", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@IdentityKey", guid);
                    param.Add("@Mobile", MobileNumber);
                    tasklists = con.Query<MobilePlanModel>("Get_CompareDetails", param, commandType: CommandType.StoredProcedure).ToList();
                    bindModel.tasklists = tasklists;
                    if (tasklists.Count > 0)
                    {
                        string IdentityKey = tasklists[0].IdentityKey;
                        TempData["IdentityKey"] = IdentityKey;
                    }
                }

            }
            catch (Exception ex)
            {
            }
            // Assuming the data is saved successfully, return it as JSON
            var savedData = new
            {
                mobileNumber = MobileNumber,
                operatorName = OperatorName,
                circleName = CircleName,
                amount = Amount
            };

            return Json(savedData);
        }

        //public IActionResult ExporttoexcelTaskMasterFacebookmm(string PackageId, string Id)
        //{
        //    //PackageId --OperatorId
        //    //Id -- CircleId

        //    TempData["PackageId"] = PackageId;
        //    TempData["Id"] = Id;
        //    MobilePlanModel bindModel = new MobilePlanModel();
        //    List<MobilePlanModel> taskMobilePlan = new List<MobilePlanModel>();
        //    if (PackageId != null)
        //    {
        //        //string baseUrl = "mobile/plan?circleId=6" + "&rechargeTypeId=0" + "&operatorId=1";
        //        //string baseUrl = "mobile/plan?circleId=" + model.circleId + "&rechargeTypeId=" + model.rechargeTypeId + "&operatorId=" + model.operatorId;
        //        string baseUrl = "mobile/plan?circleId=" + Id + "&rechargeTypeId=0" + "&operatorId=" + PackageId;
        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(MobileRechargeBaseUrl() + baseUrl);

        //        //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://console.ipayments.in/v1/service/recharge/mobile/plan?circleId=6&rechargeTypeId=0&operatorId=1");
        //        request.Method = "GET";
        //        request.ContentType = "application/json";
        //        string authToken = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(DataAccess.MobileRechargeUsername() + ":" + DataAccess.MobileRechargePassword()));
        //        request.Headers.Add("Authorization", "Basic " + authToken);
        //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //        {
        //            using (Stream receiveStream = response.GetResponseStream())
        //            {
        //                using (StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8))
        //                {
        //                    MobilePlanRoot rootModel = new MobilePlanRoot();
        //                    string JsonResult = readStream.ReadToEnd();
        //                    rootModel = JsonConvert.DeserializeObject<MobilePlanRoot>(JsonResult);
        //                    if (rootModel.data != null)
        //                    {
        //                        foreach (var item in rootModel.data)
        //                        {
        //                            bindModel.operatorId = item.operatorId;
        //                            ViewBag.msg = bindModel.operatorId;
        //                        }
        //                        bindModel.listRecharge = rootModel.data;

        //                    }
        //                    else
        //                    {

        //                    }
        //                }
        //            }
        //        }

        //        List<MobilePlanModel> tasklists = new List<MobilePlanModel>();
        //        using (SqlConnection con = new SqlConnection(strConnectionString))
        //        {
        //            if (con.State == ConnectionState.Closed)
        //                con.Open();
        //            DynamicParameters param = new DynamicParameters();
        //            tasklists = con.Query<MobilePlanModel>("sp_Rechargetype", param, commandType: CommandType.StoredProcedure).ToList();
        //            bindModel.tasklists = tasklists;
        //        }

        //        //using (SqlConnection con = new SqlConnection(strConnectionString))
        //        //{
        //        //    if (con.State == ConnectionState.Closed)
        //        //        con.Open();
        //        //    DynamicParameters param = new DynamicParameters();
        //        //    taskMobilePlan = con.Query<MobilePlanModel>("getdemorech", null, commandType: CommandType.StoredProcedure).ToList();
        //        //    bindModel.listRecharge = taskMobilePlan;
        //        //}
        //    }
        //    return PartialView("_rechargemm", bindModel); // Make sure "_rechargemm" exists as a partial view
        //}

        //[HttpPost]
        //public IActionResult Export(string RechargeId, string OperatorName, string CircleName)
        //{

        //    // RechargeId, OperatorName, Circle
        //    //PackageId --OperatorId
        //    //Id -- CircleId
        //    MobilePlanModel bindModel = new MobilePlanModel();
        //    List<MobilePlanModel> taskMobilePlan = new List<MobilePlanModel>();
        //    if (RechargeId != null)
        //    {
        //        string baseUrl = "mobile/plan?circleId=" + CircleName + "&rechargeTypeId=" + RechargeId + "&operatorId=" + OperatorName;
        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(MobileRechargeBaseUrl() + baseUrl);
        //        request.Method = "GET";
        //        request.ContentType = "application/json";
        //        string authToken = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(DataAccess.MobileRechargeUsername() + ":" + DataAccess.MobileRechargePassword()));
        //        request.Headers.Add("Authorization", "Basic " + authToken);
        //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //        {
        //            using (Stream receiveStream = response.GetResponseStream())
        //            {
        //                using (StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8))
        //                {
        //                    MobilePlanRoot rootModel = new MobilePlanRoot();
        //                    string JsonResult = readStream.ReadToEnd();
        //                    rootModel = JsonConvert.DeserializeObject<MobilePlanRoot>(JsonResult);
        //                    if (rootModel.data != null)
        //                    {
        //                        foreach (var item in rootModel.data)
        //                        {
        //                            bindModel.operatorId = item.operatorId;
        //                            ViewBag.msg = bindModel.operatorId;
        //                        }
        //                        bindModel.listRecharge = rootModel.data;
        //                        List<MobilePlanModel> tasklists = new List<MobilePlanModel>();
        //                        using (SqlConnection con = new SqlConnection(strConnectionString))
        //                        {
        //                            if (con.State == ConnectionState.Closed)
        //                                con.Open();
        //                            DynamicParameters param = new DynamicParameters();
        //                            tasklists = con.Query<MobilePlanModel>("sp_Rechargetype", param, commandType: CommandType.StoredProcedure).ToList();
        //                            bindModel.tasklists = tasklists;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        List<MobilePlanModel> tasklists = new List<MobilePlanModel>();
        //                        using (SqlConnection con = new SqlConnection(strConnectionString))
        //                        {
        //                            if (con.State == ConnectionState.Closed)
        //                                con.Open();
        //                            DynamicParameters param = new DynamicParameters();
        //                            tasklists = con.Query<MobilePlanModel>("sp_Rechargetype", param, commandType: CommandType.StoredProcedure).ToList();
        //                            bindModel.tasklists = tasklists;
        //                        }
        //                    }
        //                }
        //            }
        //        }


        //    }


        //    return PartialView("_rechargemm", bindModel); // Make sure "_rechargemm" exists as a partial view
        //}

        public static string MobileRechargeUsername()
        {
            string username = "ipayment_581e2daa3023041a4393958093514764";
            return username;
        }
        public static string MobileRechargePassword()
        {
            string password = "778fa8d990a37c815a206f761536faec4393958093518961";
            return password;
        }

        [HttpPost]
        public IActionResult ConfirmRecharge(string MobileNumber, string RechargeAmount)
        {
            MobilePlanModel bindModel = new MobilePlanModel();
            List<MobilePlanModel> tasklists = new List<MobilePlanModel>();
            // Error Handling
            try
            {
                // Process the received values
                if (!string.IsNullOrEmpty(MobileNumber))
                {
                    using (SqlConnection con = new SqlConnection(strConnectionString))
                    {
                        if (con.State == ConnectionState.Closed)
                            con.Open();

                        DynamicParameters param = new DynamicParameters();
                        param.Add("@IdentityKey", TempData["IdentityKey"]);
                        param.Add("@Mobile", MobileNumber);
                        tasklists = con.Query<MobilePlanModel>("Get_CompareDetails", param, commandType: CommandType.StoredProcedure).ToList();
                        bindModel.tasklists = tasklists;

                        if (tasklists.Count > 0)
                        {
                            string Mobile = tasklists[0].Mobile;
                            string IdentityKey = tasklists[0].IdentityKey;
                            string operatorId = tasklists[0].OperatorId;
                            TempData["operatorId"] = operatorId;
                            String circleId = tasklists[0].CircleId;

                            TempData["circleId"] = operatorId;

                            if (IdentityKey == Convert.ToString(TempData["IdentityKey"]) || Mobile == MobileNumber)
                            {
                                ResquestToMobileRechargeModel model = new ResquestToMobileRechargeModel();
                                List<ResquestToMobileRechargeModel> result = new List<ResquestToMobileRechargeModel>();
                                ResquestRechargeParamModel resModel = new ResquestRechargeParamModel();
                                resModel.circleId = Convert.ToString(TempData["circleId"]);
                                resModel.operatorId = Convert.ToString(TempData["operatorId"]);
                                resModel.phone = MobileNumber;
                                //resModel.amount = "10";
                                resModel.amount = RechargeAmount;
                                resModel.clientRefId = "12345";
                                //string circleId = "1";
                                //string operatorId = "1";
                                //string phone = "7037959312";
                                //string clientRefId = "1236";
                                using (WebClient webClient = new WebClient())
                                {
                                    int results = 0;
                                    APiSuccessModel rootModel = new APiSuccessModel();
                                    webClient.BaseAddress = MobileRechargeBaseUrl();
                                    webClient.Headers[HttpRequestHeader.ContentType] = "application/json";
                                    string authToken = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(MobileRechargeUsername() + ":" + MobileRechargePassword()));
                                    webClient.Headers.Add(HttpRequestHeader.Authorization, "Basic " + authToken);
                                    string data = JsonConvert.SerializeObject(resModel);
                                    var response = webClient.UploadString("initiate", "POST", data);
                                    rootModel = JsonConvert.DeserializeObject<APiSuccessModel>(response);
                                    if (rootModel.status == "SUCCESS")
                                    {
                                        using (SqlConnection cons = new SqlConnection(strConnectionString))
                                        {
                                            if (cons.State == ConnectionState.Closed)
                                                cons.Open();

                                            DynamicParameters para = new DynamicParameters();
                                            param.Add("@CircleId", resModel.circleId);
                                            param.Add("@OperatorId", resModel.operatorId);
                                            param.Add("@MobileNo", resModel.phone);
                                            param.Add("@Amount", resModel.amount);
                                            results = con.Query<int>("sp_insertrechargesuccesfully", para, commandType: CommandType.StoredProcedure).FirstOrDefault();
                                        }
                                        //result.status = "succeed";
                                        //result.message = rootModel.message;
                                    }
                                    else
                                    {
                                    }
                                }


                                return Json(new { success = true, message = "Recharge processed successfully." });
                            }
                        }
                    }
                }

                // Return failure response if no matching data found
                return Json(new { success = false, message = "No matching mobile number found." });
            }
            catch (Exception ex)
            {
                // Return error message
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        public IActionResult YourActionMethodmm(string rechargeType, int id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> InsertInfluencer([FromBody] TaskModel objRegisterRequest)
        {
            try
            {
                int result = 0;
                string Command = "";
                if (objRegisterRequest.Id == null)
                {
                    Command = "Insert";
                }
                else
                {
                    Command = "Update";
                }
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", objRegisterRequest.Id);
                    param.Add("@Name", objRegisterRequest.Name);
                    param.Add("@Email", objRegisterRequest.Email);
                    param.Add("@Country", objRegisterRequest.CountryId);
                    param.Add("@Phoneno", objRegisterRequest.Phoneno);
                    param.Add("@Channel", Convert.ToInt32(objRegisterRequest.ChannelId));
                    param.Add("@Audience", objRegisterRequest.Audience);
                    param.Add("@Yourinterest", objRegisterRequest.Yourinterest);
                    param.Add("@Desccribechannel", objRegisterRequest.Desccribechannel);
                    param.Add("@Youtubelink", objRegisterRequest.Youtubelink);
                    param.Add("@FBlink", objRegisterRequest.FBlink);
                    param.Add("@Instalink", objRegisterRequest.Instalink);
                    param.Add("@youtubeSubscriber", objRegisterRequest.youtubeSubscriber);
                    param.Add("@FbFollwers", objRegisterRequest.FbFollwers);
                    param.Add("@InstaFollowers", objRegisterRequest.InstaFollowers);
                    param.Add("@Command", Command);
                    result = con.Query<int>("sp_InsertInfluincer", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if (result > 0)
                    {
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        public void SendUserUserInfo(string name, string email)
        {

            string EmailID = email.Trim();
            try
            {
                StringBuilder html = new StringBuilder();  // 3117
                html.Append("<div style='text-align: center;  font-family: sans-serif; padding:20px 0'>");
                html.Append("<div id='container2' style='padding-top: 0px; padding-bottom: 1px; background-color: #1d2127; width: 500px; margin: 0 auto;'>");
                html.Append("<img id='lonelyheart' src='https://imagedelivery.net/-mS2hdGjVuDOSCcpA924oQ/c288da15-a017-4853-8230-9ee768536400/public' style='display: block; margin: 0 auto 20px auto; width: 148px; margin-top: 40px; padding-top: 25px' />");
                html.Append("</div>");
                html.Append("<div id='container' style='box-sizing: border-box;padding: 60px 20px 30px;border:1px solid #000; background-color: #FFF; width: 500px; margin: 0 auto;'>");
                html.Append("<p> Hi " + name + "</p>");
                //html.Append("<p>Welcome to the our family Pulse Promote. Just before you can access your  account , your loginid id " + name + " & <br /> Password is :  " + name + "<br /> </p>");
                html.Append("<p>Thank you for expressing interest in our course at Pulse Promote. We have received your inquiry and appreciate your enthusiasm for our program. ");
                //html.Append("<p style='text-align:center;'><br /><br /><strong>Regards</strong>Team Pulse Promote <br /><br /></p>");
                html.Append("<p> Regards </p>");
                html.Append("<p> Team Pulse Promote </p>");
                //html.Append("<p style='text-align:center;'><br /><br /><strong>Regards</strong>Team Pulse Promote <br /><br /></p>");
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
        //Digital Marketing Services action
        [HttpPost]
        public async Task<IActionResult> Insertmarketing([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Services";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");

                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insertmarketingsecond([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Services";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insertmarketingthird([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Services";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insertmarketingfourt([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Services";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //end

        //Digital Marketing Course
        [HttpPost]
        public async Task<IActionResult> InsertDigitalMarketingCourseist([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Course";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertDigitalMarketingCoursesecond([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Course";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertDigitalMarketingCoursethird([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Course";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> InsertDigitalMarketingCoursefourth([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Digital Marketing Course";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //end

        //Digital Marketing Webiste action
        [HttpPost]
        public async Task<IActionResult> Insertwebsiteist([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Website";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insertwebsiteistsecond([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae;
                    cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Website";
                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        SendUserUserInfo(model.FirstName, model.Email);
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //end

        [Route("courses")]
        public IActionResult courses()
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
                param.Add("@Package", 52);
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
                    param.Add("@package", 52);
                    tasklist = con.Query<TaskModel>("NUSP_GetCompletedTaskListByUser", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            model.pendingTaskList = listPendingTask;
            model.tasklist = tasklist;
            return View(model);
        }

        [HttpPost]
        public async Task<Result> SaveSharedLink(RegisterRequest objRegisterRequest)
        {
            Result obj = new Result();
            string ReturnedURL = "#";
            HttpContext.Session.SetString("ActionType", objRegisterRequest.RAddress);
            HttpContext.Session.SetString("Taskurl", objRegisterRequest.Taskurl);//Email
            HttpContext.Session.SetString("Email", objRegisterRequest.Email);
            HttpContext.Session.SetString("Phoneno", objRegisterRequest.Phoneno);
            HttpContext.Session.SetString("ChannelId", objRegisterRequest.videoid);
            HttpContext.Session.SetString("PackageId", objRegisterRequest.PackageId);
            HttpContext.Session.SetString("TaskId", objRegisterRequest.TaskId);
            HttpContext.Session.SetString("AssigneeId", objRegisterRequest.AssigneeId);
            try
            {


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
                    TempData["Message"] = "You have Submited your Course  please Wait for Approval.";
                    obj.status = "success";
                    obj.message = "You have Submited your Course   please Wait for Approval.";
                }
                else
                {
                    obj.status = "success";
                    TempData["Message"] = "Server Error in Submit Courses, Please try again.";
                    obj.message = "Server Error in Submit Courses, Please try again.";
                }

            }
            catch (Exception ex)
            {
                obj.status = "success";
                TempData["Message"] = "Server error in submit Courses ,Please try again.";
                obj.message = "Server error in submit Courses ,Please try again.";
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
        public async Task<IActionResult> InsertContacts([FromBody] Contactmodel model)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertContact", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Make sure the names match the form fields
                    cmd.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = model.FirstName;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = model.Email;
                    cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = model.ContactNo;
                    cmd.Parameters.Add("@Messagae", SqlDbType.VarChar).Value = model.Messagae; // Should be 'Message' if it's a typo

                    conn.Open();
                    var result = await cmd.ExecuteNonQueryAsync();

                    if (result > 0)
                    {
                        return Ok("Data inserted successfully");
                    }
                    else
                    {
                        return StatusCode(500, "Data not inserted");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        public IActionResult test()
        {
            return View();
        }

        public IActionResult userform()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UserForm(TaskMasterModel model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters parameter = new DynamicParameters();
                    parameter.Add("@username", model.username);
                    parameter.Add("@name", model.name);
                    parameter.Add("@mobile", model.mobile);
                    parameter.Add("@email", model.email);
                    parameter.Add("@password", model.password);
                    parameter.Add("@categoryId", 25);
                    parameter.Add("@intResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    SqlMapper.Query<TaskMasterModel>(con, "SaveRegistrationDetailsForWebView", parameter, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    int newID = parameter.Get<int>("@intResult");
                    if (newID > 0)
                    {
                        TempData["msg"] = "Your details successfully submitted.";
                    }
                    else
                    {
                        TempData["msg"] = "Your details already found";
                    }
                }
            }
            return View(model); // If validation fails, return to the same page with the model data
        }

        [Route("profile")]
        public IActionResult userprofile()
        {
            string UserSession = HttpContext.Session.GetString("RegNo");
            TaskModel model = new TaskModel();
            List<TaskModel> userprofile = new List<TaskModel>();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Id", Convert.ToInt32(UserSession));
                userprofile = con.Query<TaskModel>("Get_UserProfile", param, commandType: CommandType.StoredProcedure).ToList();
                if (userprofile.Count > 0)
                {
                    TaskModel modeldata = userprofile[0];
                    ViewBag.loginid = modeldata.LoginId;
                    ViewBag.loginMob = modeldata.Mobile;
                    ViewBag.countryName = modeldata.CountryName;
                    //ViewBag.Name = modeldata.Name;
                    //ViewBag.Name = modeldata.Name;
                    var nameParts = modeldata.Name.Split(' ');
                    if (nameParts.Length > 1)
                    {
                        ViewBag.firstname = nameParts[0];
                        ViewBag.lastname = nameParts[1];
                    }
                    else
                    {
                        ViewBag.firstname = nameParts[0];
                        ViewBag.lastname = string.Empty;
                    }
                    ViewBag.LoginID = modeldata.LoginID;
                    ViewBag.Image = modeldata.Image;
                    //ViewBag.Mobile = modeldata.Mobile;
                }
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Insertwebsiteistsecondservicess(Contactmodel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strConnectionString))
                    {
                        SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                        cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                        cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                        cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae ?? string.Empty;
                        cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "Seo Services";
                        cmd.Parameters.Add("@Subject", SqlDbType.VarChar).Value = model.Subject;

                        conn.Open();
                        var result = await cmd.ExecuteNonQueryAsync();

                        if (result > 0)
                        {
                            // Optionally send an email or log the success
                            //SendUserUserInfo(model.FirstName, model.Email);
                            return Redirect("/lp/thank-you-service.html");

                            //return RedirectToAction("/thank-you-service"); // Redirect to a success page
                        }
                        else
                        {
                            ModelState.AddModelError("", "Unable to save data. Please try again.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception (use a logging framework for production)
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }

            return View(model); // Return to the form with validation messages if necessary
        }


        [HttpPost]
        public async Task<IActionResult> Insertwebsiteistsecondppcservices(Contactmodel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strConnectionString))
                    {
                        SqlCommand cmd = new SqlCommand("SP_Insert_digitalmarketingdiploma", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = model.FirstName;
                        cmd.Parameters.Add("@EmailId", SqlDbType.VarChar).Value = model.Email;
                        cmd.Parameters.Add("@Phoneno", SqlDbType.VarChar).Value = model.ContactNo;
                        cmd.Parameters.Add("@Message", SqlDbType.VarChar).Value = model.Messagae ?? string.Empty;
                        cmd.Parameters.Add("@Services", SqlDbType.VarChar).Value = "PPc Services";
                        cmd.Parameters.Add("@Subject", SqlDbType.VarChar).Value = model.Subject;

                        conn.Open();
                        var result = await cmd.ExecuteNonQueryAsync();

                        if (result > 0)
                        {
                            // Optionally send an email or log the success
                            //SendUserUserInfo(model.FirstName, model.Email);
                            return Redirect("/lp/thank-you-service.html");

                            //return RedirectToAction("/thank-you-service"); // Redirect to a success page
                        }
                        else
                        {
                            ModelState.AddModelError("", "Unable to save data. Please try again.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception (use a logging framework for production)
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }

            return View(model); // Return to the form with validation messages if necessary
        }

    }
}







