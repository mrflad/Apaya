using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class TransportTrackingDetailDataPintuKeluar
    {
        public SentScanLPDCPintuKeluar SentScanLPDCPintuKeluar { get; set; } = new SentScanLPDCPintuKeluar();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();
        public List<SentLoadingManifest> TransportTrackingLoadingManifest { get; set; } = new List<SentLoadingManifest>();
    }
}
