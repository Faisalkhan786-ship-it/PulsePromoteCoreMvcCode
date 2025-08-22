using BussinessLogicLayer.UserModels;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DataAccessLayer.Repository
{

    public class MemberRepo
    {
        static string strConnectionString = DataAccess.GetConnection();
    }
}
