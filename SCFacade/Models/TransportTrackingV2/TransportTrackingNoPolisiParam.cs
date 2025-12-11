namespace SCFacade.Models.TransportTrackingV2
{
    public class TransportTrackingNoPolisiParam
    {
        public CekDataLMNopol CekNopolLM { get; set; } = new CekDataLMNopol();

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();

    }

}
