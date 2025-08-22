using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class UserDashBoardModel
    {
        public string UserId { get; set; }
        public string TotalCoupon { get; set; }
        public string UsedCoupan { get; set; }
        public string ExpireCoupon { get; set; }
        public string UnUsedCoupan { get; set; }
        public string ActiveCoupan { get; set; }
        public string WalletBalance { get; set; }
        public string IncomeWallet { get; set; }

        
        public string FundWallet { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string ReferIncome { get; set; }

        public string Country { get; set; }
        public string State { get; set; }
        public string TotalSpent { get; set; }
        public string WalletIncome { get; set; }
        public string TotalEarning { get; set; }
        public string RegDate { get; set; }
        public string ReferalCode { get; set; }
        public string UserImage { get; set; }
        public string TaskIncomeWallet { get; set; }
        public string Address { get; set; }
        public string YoutubeShareStatus { get; set; }
        public string YoutubeViewStatus { get; set; }
        public string YoutubeLikeStatus { get; set; }
        public string YoutubeSubscribeStatus { get; set; }
        public string YoutubeCommentStatus { get; set; }
        public string QualifyTeamPointPoints { get; set; }
        public string TotalTeamPointPoints { get; set; }

        public string PendingPoints { get; set; }
        public string NoofLevelsOpen { get; set; }
        public string TotalTeamMembers        { get; set; }
        public string PointsWithdrawal { get; set; }
        public string TotalPoints { get; set; }
        public string TodayPoints { get; set; }
        public string Remark { get; set; }
        public string CategoryImage { get; set; }



        public List<UserDashBoardModel> tasklistAds { get; set; }
        public List<UserDashBoardModel> tasklistSingleAds { get; set; }
        public List<AccountStatementModel> list { get; set; }

    }
    public class UserPermission
    {
        public int FormId { get; set; }
        public string ModuleId { get; set; }
        public string FormType { get; set; }
        public string FormName { get; set; }
        public string FormUrl { get; set; }
        public List<UserPermission> listMenu { get; set; }
        public List<UserPermission> listSubMenu { get; set; }
    }
}
