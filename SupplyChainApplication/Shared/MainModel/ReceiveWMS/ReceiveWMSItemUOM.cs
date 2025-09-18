namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSItemUOM
    {
        public string ReceiveItemUOMNewId { get; set; } = string.Empty;
        public string SiteId { get; set; } = string.Empty;
        public string SiteName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ItemId { get; set; } = 0;
        public string QtyUm { get; set; } = string.Empty;
        public int ConvertionQty { get; set; } = 0;
        public int Length { get; set; } = 0;
        public int Width { get; set; } = 0;
        public int Height { get; set; } = 0;
        public int Weight { get; set; } = 0;
        public string MovementClass { get; set; } = string.Empty;
        public int Sequence { get; set; } = 0;
        public int TreatPercent { get; set; } = 0;
        public bool TreatLoose { get; set; } = true;
        public string DimensionUm { get; set; } = string.Empty;
        public string WeightUm { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;
        public string AuditUserName { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }
}
