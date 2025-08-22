using BussinessLogicLayer.UserModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Repository
{
    public interface IAdmin
    {
        AdminAccountModel ValidateUserSpecial(AdminAccountModel model);
        string GetloginIdByName(string Id);
        AccountStatementModel GetAccountStatememnt(AccountStatementModel model);
        DepositFundManualModel GetUserprofile(string UserId);
        int InsertFundUpload(DepositFundManualModel model);
    }
}
