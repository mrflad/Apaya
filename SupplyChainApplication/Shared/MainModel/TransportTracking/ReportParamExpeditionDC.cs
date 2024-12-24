using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class ReportParamExpeditionDC
    {
        public string FromSide { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string NameExpedition { get; set; } = string.Empty;
    }
}
