namespace SCFacade.Models.TransportTrackingV2
{
    public class TransportTrackingSaveSelesaiBongkarTokoParam
    {
        public SaveMasukTokoParam SaveMasukTokoParameter { get; set; } = new SaveMasukTokoParam();

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();

        public List<TransportTrackingTypeFileDC> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFileDC>();

    }
}
