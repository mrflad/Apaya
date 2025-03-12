namespace SupplyChainApplication.Shared.MainModel.FlowThru
{
    public class ModelFlowThruDownloadAll_ItemDetail
    {
        public string DocumentNo { get; set; } = string.Empty;
        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;
        public string Type { get; set; } = string.Empty;
    }
}
