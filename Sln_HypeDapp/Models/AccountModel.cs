using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace FXTCoreDApp.Models
{
    public class AccountModel
    {
        public int ID { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string image { get; set; }
        public string userid { get; set; }
        public string OTPOne { get; set; }
        public string OTPTwo { get; set; }
        public string OTPThree { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public string Mobile3 { get; set; }
        public string StatusType { get; set; }


        static string strConnectionString = DataAccess.GetConnection();
        public AccountModel ValidateUser(AccountModel model)
        {
            AccountModel objmodel = new AccountModel();
            if (model == null)
                return objmodel;
            using (SqlConnection oCon = new SqlConnection(strConnectionString))
            {
                if (oCon.State == ConnectionState.Closed)
                    oCon.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@username", model.username);
                param.Add("@password", model.password);
                param.Add("@OTPOne", model.OTPOne);
                param.Add("@OTPTwo", model.OTPTwo);
                param.Add("@OTPThree", model.OTPThree);
                objmodel = SqlMapper.Query<AccountModel>(oCon, "NSp_CheckAdminLoginBYOTP", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
               
            };
            return objmodel;
        }

        public AccountModel ValidateUserSpecial(AccountModel model)
        {
            AccountModel objmodel = new AccountModel();
            if (model == null)
                return objmodel;
            using (SqlConnection oCon = new SqlConnection(strConnectionString))
            {
                if (oCon.State == ConnectionState.Closed)
                    oCon.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@username", model.username);
                param.Add("@password", model.password);
              
                objmodel = SqlMapper.Query<AccountModel>(oCon, "NSp_CheckAdminLogin", param, commandType: CommandType.StoredProcedure).FirstOrDefault();

            };
            return objmodel;
        }
    }
}
