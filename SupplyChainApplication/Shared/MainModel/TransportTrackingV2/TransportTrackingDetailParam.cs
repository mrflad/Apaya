namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class TransportTrackingDetailParam
    {
        public ScanProsesMuatParam ScanProsesMuatDC { get; set; } = new ScanProsesMuatParam();
        public List<TransportTrackingTypeFileDC> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFileDC>();
        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();

    }

}
