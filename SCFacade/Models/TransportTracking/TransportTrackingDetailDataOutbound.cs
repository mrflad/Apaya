namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingDetailDataOutbound
    {
        public SentScanLPDC SentScanLPDC { get; set; } = new SentScanLPDC();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();
        public List<SentLoadingManifest> TransportTrackingLoadingManifest { get; set; } = new List<SentLoadingManifest>();
    }
}
