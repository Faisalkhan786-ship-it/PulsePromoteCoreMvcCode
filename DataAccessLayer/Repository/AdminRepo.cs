using BussinessLogicLayer.UserModels;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace DataAccessLayer.Repository
{
    public class AdminRepo : IAdmin
    {
        static string strConnectionString = DataAccess.GetConnection();
        public AdminAccountModel ValidateUserSpecial(AdminAccountModel model)
        {
            AdminAccountModel obj = new AdminAccountModel();          

            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@loginid", model.UserID);
                    param.Add("@Password", model.password);
                    param.Add("@IPAddress", GetIPAddress());
                    model = con.Query<AdminAccountModel>("Nusp_AdminLogin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

                }
            }
            catch (Exception ex)
            {
                return model;
            }
            return model;


        }


        public string GetIPAddress()
        
        
        
        {
            String address = "";
            WebRequest request = WebRequest.Create("http://checkip.dyndns.org/");
            using (WebResponse response = request.GetResponse())
            using (StreamReader stream = new StreamReader(response.GetResponseStream()))
            {
                address = stream.ReadToEnd();
            }

            int first = address.IndexOf("Address: ") + 9;
            int last = address.LastIndexOf("</body>");
            address = address.Substring(first, last - first);

            return address;
        }
        public string GetloginIdByName(string loginid)
        {
            string UserName = string.Empty;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@loginid", loginid);
                    UserName = con.Query<string>("NSP_GetloginidlByName", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
            }
            return UserName;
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
                    param.Add("@UserID", model.loginid);
                    param.Add("@Transtype", model.TransType);
                    param.Add("@wtype", model.Walletlist);
                    list = con.Query<AccountStatementModel>("NSp_GetAllUser_AccStatement_Admin ", param, commandType: CommandType.StoredProcedure).ToList();
                    //DataTable dt = con.ExecuteScalar<DataTable>("SpGetAccStatementAccType", param, commandType: CommandType.StoredProcedure);
                }
                model.list = list;
            }
            catch (Exception)
            {
            }
            return model;
        }

        public int InsertFundUpload(DepositFundManualModel model)
        {
            List<DepositFundManualModel> obj = new List<DepositFundManualModel>();

            int newID = model.requestStatus = 1;
            try
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@regno", Convert.ToInt32(model.RegNo));
                    param.Add("@Amt", model.Amt);
                    param.Add("@CrDr", Convert.ToInt32(model.CrDr));
                    param.Add("@Remark", model.Remark);
                    param.Add("@wallettype", Convert.ToInt32(model.wallettype));
                    param.Add("@IntResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    newID = con.Query<int>("USP_FundDepositFromAdmin", param, commandType: CommandType.StoredProcedure).SingleOrDefault();
                }
            }
            catch (Exception ex)
            {
                newID = 0;
            }
            return newID;


        }
        public DepositFundManualModel GetUserprofile(string LoginID)
        {
            DepositFundManualModel model = new DepositFundManualModel();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@LoginID", LoginID);

                model = con.Query<DepositFundManualModel>("Nsp_GetDetailByLoginID", param, commandType: CommandType.StoredProcedure).SingleOrDefault();

            }
            return model;
        }
    }
}
