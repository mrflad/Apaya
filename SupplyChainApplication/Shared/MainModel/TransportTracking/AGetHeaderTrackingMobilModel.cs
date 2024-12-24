using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class AGetHeaderTrackingMobilModel
    {
        public GetHeaderTrackingMobil GetHeaderTrackingMobilModel { get; set; } = new GetHeaderTrackingMobil();
        public List<GetSummaryMobil> GetHeaderTrackingMobilList { get; set; } = new List<GetSummaryMobil>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
       
    }

}
