namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingDetailDataInboundSupplier
    {
        public SentScanLPDCSupplier SentScanLPDCSupplier { get; set; } = new SentScanLPDCSupplier();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();

    }
}
