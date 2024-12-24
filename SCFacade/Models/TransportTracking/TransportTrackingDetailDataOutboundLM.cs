namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingDetailDataOutboundLM
    {
        public CekLMDuluAh CekLMDuluAh { get; set; } = new CekLMDuluAh();

        public List<SentLoadingManifest> TransportTrackingLoadingManifest { get; set; } = new List<SentLoadingManifest>();
    }
}
