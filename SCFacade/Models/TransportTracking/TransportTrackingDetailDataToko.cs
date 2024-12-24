namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingDetailDataToko
    {
        public SentScanLPToko SentScanLPToko { get; set; } = new SentScanLPToko();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();
    }
}
