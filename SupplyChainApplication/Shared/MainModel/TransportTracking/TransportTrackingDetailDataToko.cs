using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class TransportTrackingDetailDataToko
    {
        public SentScanLPToko SentScanLPToko { get; set; } = new SentScanLPToko();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();
    }
}
