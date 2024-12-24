using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class TransportTrackingDetailDataInboundSupplier
    {
        public SentScanLPDCSupplier SentScanLPDCSupplier { get; set; } = new SentScanLPDCSupplier();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();

    }
}
