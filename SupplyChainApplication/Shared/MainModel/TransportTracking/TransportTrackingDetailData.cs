using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{

    public class TransportTrackingDetailData
    {
        public SentAvailableLPDC SentAvailableLPDC { get; set; } = new SentAvailableLPDC();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();
    }


}
