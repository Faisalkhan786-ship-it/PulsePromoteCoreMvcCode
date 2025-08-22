using BussinessLogicLayer.UserModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Repository
{
    public interface IAccounts
    {

        DirectMemberModel GetDirectMemberList(DirectMemberModel paramObj);
        PersonalTeamListModel GetPersonalTeamList(PersonalTeamListModel paramObj);
        MemberRewardModel GetMemberReward(MemberRewardModel paramObj);
        DividendIncomeModel GetDividendIncome(DividendIncomeModel paramObj);
        machingModel GetInteractivemaching(machingModel paramObj);
        SwapWalletHistoryModel GetSwapWalletHistory(SwapWalletHistoryModel paramObj);
        OrderHistoryModel GetOrderHistory(OrderHistoryModel paramObj);
        SwapWalletStatementModel GetSwapWalletStatement(SwapWalletStatementModel paramObj);
        WorkingWalletHistoryModel GetWorkingWalletHistory(WorkingWalletHistoryModel paramObj);
        AccStatementCoinModel GetAccStatementCoin(AccStatementCoinModel paramObj);
        AccountModel CheckUserLogin(AccountModel paramObj);
        int ChangeUserPassword(ChangePasswordModel model);
        
        UserDashBoardModel GetUserDashBoard(string regno);
        BankKycModel GetBankKyc(BankKycModel paramObj);
        int UpdateBankKyc(BankKycModel model);
        MemberKycModel GetMemberKyc(int RegNo);
        int InsertMemberKyc(MemberKycModel model);
        FundUploadModel GetFundUploadmenualy(FundUploadModel paramObj);
        int InsertFundUpload(FundUploadModel model);
        FundUploadModel GetPaymentDetailByID(int Id);
        UserProfileModel GetUserprofile(int RegNo);
        int UpdateUserprofile(UserProfileModel model);
        AccountStatementModel GetAccountStatememnt(AccountStatementModel model);       
    }
}
