using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class BAReportParam
    {
        public string ToSiteId { get; set; }
        public string IdStatus { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Initial { get; set; } = string.Empty;
    }
}
