using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class ScanProsesMuatMultiDropParam
    {
        public string OutbondId { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();
        public List<string> ToSiteId { get; set; } = new List<string>();
        public List<string> ToSiteName { get; set; } = new List<string>();
        public string LMId { get; set; } = string.Empty;
        public string JumlahTRExcel { get; set; } = string.Empty;


    }
}
