using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class TransportTrackingDetailDataOutboundLM
    {
        public CekLMDuluAh CekLMDuluAh { get; set; } = new CekLMDuluAh();

        public List<SentLoadingManifest> TransportTrackingLoadingManifest { get; set; } = new List<SentLoadingManifest>();
    }
}
