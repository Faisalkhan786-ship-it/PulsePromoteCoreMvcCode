using BussinessLogicLayer.UserModels;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

using System.Text;

namespace DataAccessLayer.Repository
{
    public class AccountRepo : IAccounts
    {

        static string strConnectionString = DataAccess.GetConnection();
        public DirectMemberModel GetDirectMemberList(DirectMemberModel paramObj)
        {
            List<DirectMemberModel> list = new List<DirectMemberModel>();
            DirectMemberModel model = new DirectMemberModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mregno", paramObj.RegNo);
                    list = con.Query<DirectMemberModel>("usp_DirectMember", param, commandType: CommandType.StoredProcedure).ToList();
                }
                model.directmemberlist = list;
            }
            catch (Exception)
            {
            }

            return model;
        }

        public PersonalTeamListModel GetPersonalTeamList(PersonalTeamListModel paramObj)
        {
            List<PersonalTeamListModel> list = new List<PersonalTeamListModel>();
            PersonalTeamListModel model = new PersonalTeamListModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mregno", paramObj.regno);
                    list = con.Query<PersonalTeamListModel>("spGetPersonalTeamList", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.directmemberlist = list;
            }
            catch (Exception)
            {
            }

            return model;
        }
        public MemberRewardModel GetMemberReward(MemberRewardModel paramObj)
        {
            List<MemberRewardModel> list = new List<MemberRewardModel>();
            MemberRewardModel model = new MemberRewardModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", paramObj.RegNo);
                    list = con.Query<MemberRewardModel>("USP_GetRewardStatusDashboard", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.MemberRewardList = list;
            }
            catch (Exception)
            {
            }
            return model;
        }

        public DividendIncomeModel GetDividendIncome(DividendIncomeModel paramObj)
        {
            List<DividendIncomeModel> list = new List<DividendIncomeModel>();
            DividendIncomeModel model = new DividendIncomeModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mregno", paramObj.RegNo);
                    list = con.Query<DividendIncomeModel>("getInstallment", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.DividendIncomelist = list;
            }
            catch (Exception)
            {
            }
            return model;

        }
        public machingModel GetInteractivemaching(machingModel paramObj)
        {
            List<machingModel> list = new List<machingModel>();
            machingModel model = new machingModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mregno", paramObj.RegNo);
                    list = con.Query<machingModel>("SpGetAccStatement", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.machinglist = list;
            }
            catch (Exception)
            {
            }
            return model;
        }
        public SwapWalletHistoryModel GetSwapWalletHistory(SwapWalletHistoryModel paramObj)
        {
            List<SwapWalletHistoryModel> list = new List<SwapWalletHistoryModel>();
            SwapWalletHistoryModel model = new SwapWalletHistoryModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", paramObj.RegNo);
                    list = con.Query<SwapWalletHistoryModel>("Nusp_GetFundWalletTransactionHistoryForUser", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.SwapWalletHistorylist = list;
            }
            catch (Exception)
            {
            }
            return model;
        }
        public OrderHistoryModel GetOrderHistory(OrderHistoryModel paramObj)
        {
            List<OrderHistoryModel> list = new List<OrderHistoryModel>();
            OrderHistoryModel model = new OrderHistoryModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", paramObj.RegNo);
                    list = con.Query<OrderHistoryModel>("usp_GetPortfolio", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.OrderHistoryModellist = list;
            }
            catch (Exception ex)
            {
            }
            return model;
        }
        public SwapWalletStatementModel GetSwapWalletStatement(SwapWalletStatementModel paramObj)
        {
            List<SwapWalletStatementModel> list = new List<SwapWalletStatementModel>();
            SwapWalletStatementModel model = new SwapWalletStatementModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", paramObj.RegNo);
                    list = con.Query<SwapWalletStatementModel>("SpGetAccStatementTopup", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.SwapWalletStatementlist = list;
            }
            catch (Exception)
            {
            }
            return model;
        }
        public WorkingWalletHistoryModel GetWorkingWalletHistory(WorkingWalletHistoryModel paramObj)
        {
            List<WorkingWalletHistoryModel> list = new List<WorkingWalletHistoryModel>();
            WorkingWalletHistoryModel model = new WorkingWalletHistoryModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", paramObj.RegNo);
                    param.Add("@Transtype", paramObj.TransType);
                    list = con.Query<WorkingWalletHistoryModel>("NSp_GetWorkingAccStatement", param, commandType: CommandType.StoredProcedure).ToList();


                }
                model.WorkingWalletHistorylist = list;
            }
            catch (Exception)
            {
            }
            return model;
        }
        public AccStatementCoinModel GetAccStatementCoin(AccStatementCoinModel paramObj)
        {
            List<AccStatementCoinModel> list = new List<AccStatementCoinModel>();
            AccStatementCoinModel model = new AccStatementCoinModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mregno", paramObj.RegNo);
                    list = con.Query<AccStatementCoinModel>("", param, commandType: CommandType.StoredProcedure).ToList();


                }
                model.AccStatementCoinlist = list;
            }
            catch (Exception)
            {
            }
            return model;
        }

        public AccountModel CheckUserLogin(AccountModel paramObj)
        {
            AccountModel model = new AccountModel();

            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@loginid", paramObj.userid);
                    param.Add("@Password", paramObj.password);
                    model = con.Query<AccountModel>("usp_Login_Member", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
            }
            catch (Exception ex)
            {
                return model;
            }
            return model;
        }

        public UserDashBoardModel GetUserDashBoard(string regno)
        {
            UserDashBoardModel model = new UserDashBoardModel();

            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", Convert.ToInt64(regno));

                    model = con.Query<UserDashBoardModel>("Nusp_GetUserDashBoard", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
            }
            catch (Exception ex)
            {
                return model;
            }
            return model;
        }
        public BankKycModel GetBankKyc(BankKycModel paramObj)
        {
            BankKycModel model = new BankKycModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regNo", paramObj.Regno);
                    model = con.Query<BankKycModel>("NSP_GetUserProfileByregNo", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                }


            }
            catch (Exception)
            {
            }
            return model;
        }

        public int UpdateBankKyc(BankKycModel model)
        {
            List<BankKycModel> obj = new List<BankKycModel>();

            int result1 = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Regno", model.Regno);
                    param.Add("@AccHolderName", model.NameOnAccount);
                    param.Add("@accountNo", model.accountNo);
                    param.Add("@bankname", model.coreBank);
                    param.Add("@ifsccode", model.ifsccode);
                    //param.Add("@IntResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    result1 = con.Query<int>("NSP_EditBankDetails", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                    //result1 = param.Get<int>("IntResult");
                }

            }
            catch (Exception ex)
            {
                result1 = 0;
            }
            return result1;

        }
        public MemberKycModel GetMemberKyc(int RegNo)
        {
            List<MemberKycModel> list = new List<MemberKycModel>();
            MemberKycModel model = new MemberKycModel();

            try
            {

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();


                    list = con.Query<MemberKycModel>("NSP_KYCMaster", param, commandType: CommandType.StoredProcedure).ToList();
                    model.memberdoctype = list;
                }

                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", RegNo);
                    list = con.Query<MemberKycModel>("NSP_GetuserKYC", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.MemberKyclist = list;
            }
            catch (Exception)
            {
            }
            return model;
        }

        public int InsertMemberKyc(MemberKycModel model)
        {
            List<MemberKycModel> obj = new List<MemberKycModel>();
            string pathvc_aadhar_pic = "/MemberKyc/" + Convert.ToString(model.DocNo);
            int newID = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", model.RegNo);
                    param.Add("@docid", model.Docid);
                    param.Add("@DocPath", model.DocPath);
                    param.Add("@DocNo", model.DocNo);
                    //param.Add("@IntResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    newID = con.Query<int>("NPS_InsertUpdateKYC", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                    //newID = param.Get<int>("IntResult");
                }

            }
            catch (Exception ex)
            {
                newID = 0;
            }
            return newID;

        }

        public FundUploadModel GetFundUploadmenualy(FundUploadModel paramObj)
        {
            List<FundUploadModel> list = new List<FundUploadModel>();
            FundUploadModel model = new FundUploadModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@RegNo", paramObj.regno);
                    list = con.Query<FundUploadModel>("NSP_GetfundRequestManual", param, commandType: CommandType.StoredProcedure).ToList();

                }
                model.FundUploadlist = list;
            }
            catch (Exception ex)
            {
            }
            return model;
        }

        public FundUploadModel GetPaymentDetailByID(int id)
        {
            List<FundUploadModel> list = new List<FundUploadModel>();
            FundUploadModel model = new FundUploadModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Id", id);
                    model = con.Query<FundUploadModel>("NSP_GetPaymentDetailByID", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            return model;
        }

        public int InsertFundUpload(FundUploadModel model)
        {
            List<FundUploadModel> obj = new List<FundUploadModel>();
            string pathvc_aadhar_pic = "/FndUpdImg/" + Convert.ToString(model.docpath);
            int newID = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", model.regno);
                    param.Add("@Ramount", model.Ramount);
                    param.Add("@PaymentMode", model.PaymentMode);
                    param.Add("@refrenceNo", model.refrenceNo);
                    param.Add("@Commentbox", model.Commentbox);
                    param.Add("@docpath", model.docpath);

                    //param.Add("@IntResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    newID = con.Query<int>("NSP_InsertFundUpload", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                    //newID = param.Get<int>("IntResult");
                }

            }
            catch (Exception ex)
            {
                newID = 0;
            }
            return newID;


        }
        public int ChangeUserPassword(ChangePasswordModel model)
        {
            int result1 = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@UserId", model.RegNo);
                    param.Add("@OldPassword", model.CurrentPassword);
                    param.Add("@NewPass", model.NewPassword);
                    result1 = con.Query<int>("Sp_ChangeMemberPassword", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                }

            }
            catch (Exception ex)
            {
                result1 = 0;
            }
            return result1;
        }
        public UserProfileModel GetUserprofile(int RegNo)
        {
            UserProfileModel model = new UserProfileModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@regno", RegNo);

                model = con.Query<UserProfileModel>("nsp_GetUserProfileByregNo", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

            }
            return model;
        }
        public int UpdateUserprofile(UserProfileModel model)
        {
            int Result = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();

                    param.Add("@regno", model.regno);
                    //param.Add("@UserName", model.userName);
                    param.Add("@fname", model.FName);
                    param.Add("@cid", model.Cid);
                    param.Add("@email", model.emailID);
                    param.Add("@mobile ", model.mobile);
                    param.Add("@address", model.address);
                    param.Add("@wallet_address", model.bitcoin_address);
                    Result = con.Query<int>("[Nsp_updateprofileMember]", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

                    //newID = param.Get<int>("IntResult");
                }

            }
            catch (Exception ex)
            {

            }
            return Result;
        }
        public AccountStatementModel GetAccountStatememnt(AccountStatementModel model)
        {
            List<AccountStatementModel> list = new List<AccountStatementModel>();
            AccountStatementModel model2 = new AccountStatementModel();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", model.UserId);
                    param.Add("@Transtype", model.TransType);
                    list = con.Query<AccountStatementModel>("SpGetAccStatement", param, commandType: CommandType.StoredProcedure).ToList();


                }
                model.list = list;
            }
            catch (Exception)
            {
            }
            return model;
        }

        public int InsertYoutubeComment(int regNo, string packageId, string taskUrl, string taskId, string assigneeId, string image, string comment)
        {
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("NSP_TaskInserByuserForYoutubeComment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RegNo", regNo);
                    cmd.Parameters.AddWithValue("@pacakageid", packageId);
                    cmd.Parameters.AddWithValue("@TaskUrl", taskUrl);
                    cmd.Parameters.AddWithValue("@Review", 1); // Assuming this is a constant value
                    cmd.Parameters.AddWithValue("@TaskId", taskId);
                    cmd.Parameters.AddWithValue("@AssigneeId", assigneeId);
                    cmd.Parameters.AddWithValue("@Image", image);
                    cmd.Parameters.AddWithValue("@Comment", comment);
                    cmd.Parameters.Add("@intResult", SqlDbType.Int).Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    return (int)cmd.Parameters["@intResult"].Value;
                }
            }
        }

        public List<TaskModellkn> lknpendingTaskList(int RegNo)
        {
            List<TaskModellkn> list = new List<TaskModellkn>();
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", RegNo);
                    param.Add("@Package", 1);
                    param.Add("@MaxCount", 5);
                    list = con.Query<TaskModellkn>("NSP_GetSocialMediaTask_New", param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            return list;
        }
    }

}

