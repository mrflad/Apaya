namespace SCBR.Models.AutoWave
{
    public class AutoWaveDownload
    {
        public string AutoWaveHeaderId { get; set; } = string.Empty;
        public string IdCode { get; set; } = string.Empty;
        public string InternalLaunchNum { get; set; } = string.Empty;
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string TransferRequestNo { get; set; } = string.Empty;
        public string InternalShipNum { get; set; } = string.Empty;
        public string InternalShipNumNew { get; set; } = string.Empty;
        public string InternalShipmentLineNumber { get; set; } = string.Empty;
        public string TypeTR { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal QtyBaseOriginal { get; set; } = 0;
        public decimal? QtyBaseSplit { get; set; } = 0;
        public bool Active { get; set; } = false;
        public string WaveType { get; set; } = string.Empty;

    }
}
