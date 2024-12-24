namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingDetailDataOutboundSelesaiMuat
    {
        public SentScanLPDC SentScanLPDC { get; set; } = new SentScanLPDC();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();

    }
}
