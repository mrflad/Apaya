namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class ScanProsesMuatParam
    {
        public string OutbondId { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string LMId { get; set; } = string.Empty;
        public string JumlahTRExcel { get; set; } = string.Empty;


    }
}
