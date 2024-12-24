namespace SCFacade.Models.TransportTracking
{

    public class TransportTrackingDetailData
    {
        public SentAvailableLPDC SentAvailableLPDC { get; set; } = new SentAvailableLPDC();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();
    }


}
