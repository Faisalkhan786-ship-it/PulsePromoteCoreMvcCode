using BussinessLogicLayer.UserModels;
using Dapper;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MTGTask.Models;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace FXTCoreDApp.Components
{
    public class MenuBarViewComponent : ViewComponent
    {
        static string strConnectionString = DataAccess.GetConnection();
        public IViewComponentResult Invoke()
        {
            string userid = HttpContext.Session.GetString("UserID");
            UserPermission model = new UserPermission();
            var MenuItem = HttpContext.Session.GetObject<UserPermission>("MenuItem");
            if (MenuItem == null)
            {
                using (SqlConnection con = new SqlConnection(strConnectionString))
                {
                    if (con.State == ConnectionState.Closed)
                        con.Open();
                    DynamicParameters param = new DynamicParameters();
                    //  param.Add("@regno", UserSession);
                    param.Add("@UserID", userid);
                    model.listMenu = con.Query<UserPermission>("usp_GetUserPermissionMenuById", param, commandType: CommandType.StoredProcedure).ToList();
                    model.listSubMenu = con.Query<UserPermission>("usp_GetUserPermissionSubMenuById", param, commandType: CommandType.StoredProcedure).ToList();
                    HttpContext.Session.SetObject("MenuItem", model);
                }
            }
            else
                model = MenuItem;
            return View(model);
        }
    }
}
