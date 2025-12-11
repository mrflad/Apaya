namespace SCFacade.Models.TransportTrackingV2
{
    public class TransportTrackingSaveMasukTokoParam
    {
        public SaveMasukTokoParam SaveMasukTokoParameter { get; set; } = new SaveMasukTokoParam();

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();

    }
}
