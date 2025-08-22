using System;
using System.Collections.Generic;
using System.Text;

namespace BussinessLogicLayer.UserModels
{
    public class AccountUpgradeModel
    {
        public string RegNo { get; set; }
        public string kid { get; set; }
        public string kitcode { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public string MainWallet { get; set; }
        public string DepositWalet { get; set; }
        public string workingWalet { get; set; }
        public string systemwallet { get; set; }
        public string chkDGTTeam { get; set; }
        public string PackageAmount { get; set; }

        public string WorkingTopupWallet { get; set; }

        public string PackageId { get; set; }
        public string hypeTeam { get; set; }
        public List<PackageModel> PackageList { get; set; }

    }
    public class PackageModel
    {
        public int Kid { get; set; }
        public string KitCode { get; set; }

    }
}

