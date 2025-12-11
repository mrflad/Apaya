using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class DailyDeliveryMultiDropModelQuery
    {

        public List<string> ToSiteId { get; set; } = new List<string>();
        public string StatusCode { get; set; }
        public string LMStatus { get; set; }
        public string NoPolisi { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();
        public string Type { get; set; }

    }

}
