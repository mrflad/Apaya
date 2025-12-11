using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class TransportTrackingMultiDropParam
    {
        public ScanProsesMuatMultiDropParam ScanProsesMuatMultDropDC { get; set; } = new ScanProsesMuatMultiDropParam();
        public List<TransportTrackingTypeFileDC> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFileDC>();
        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();
        public List<SentToSiteIdV2> TransportTrackingSentToSiteIdV2 { get; set; } = new List<SentToSiteIdV2>();
        public List<SentToSiteNameV2> TransportTrackingSentToSiteNameV2 { get; set; } = new List<SentToSiteNameV2>();

    }
}
