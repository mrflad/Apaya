namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingInitialMoel
    {
        public SentSuggestExpedition SentScanLPDC { get; set; } = new SentSuggestExpedition();
        public List<SentInitial> TransportTrackingInitial { get; set; } = new List<SentInitial>();
    }
}