using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class ReturnMessageCekLM
    {
        public string MESSAGE { get; set; }
        public string OutbondId { get; set; }
        public string Type { get; set; }
        public string Nopol { get; set; }
        public string DriverName { get; set; }
        public string Expedisi { get; set; }
        public string ToSiteId { get; set; }
        public string ToSiteName { get; set; }
    }
}
