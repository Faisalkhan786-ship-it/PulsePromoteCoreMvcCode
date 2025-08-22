using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sln_HypeDapp.Models
{
    public class UserPermissionModel
    {
        public int UserID { get; set; }
        public int FormId { get; set; }
        public int UserModuleID { get; set; }
        public string ModuleId { get; set; }
        public string FormType { get; set; }
        public string FormName { get; set; }
        public bool IsActive { get; set; }
        public string UserPermission { get; set; }
        public bool IsDeleted { get; set; }
        public List<AdminUserModel> listUser { get; set; }
        public List<UserPermissionModel> list { get; set; }
        public List<FormTypeModel> listFormType { get; set; }

    }

    public class FormTypeModel
    {
        public int FormId { get; set; }
        public string FormType { get; set; }
        public List<FormTypeModel> list { get; set; }

    }
}
