namespace SCFacade.Models.TransportTrackingV2
{
    public class TransportTrackingSentDataTokoParam
    {
        public SentDataToko SendDataTokoParameter { get; set; } = new SentDataToko();

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();

    }
}
