namespace SupplyChainApplication.Shared.MainModel.FlowThru
{
    public class ModelFlowThruMasterSupplier
    {
        public int Id { get; set; } = 0;
        public string SiteMaster { get; set; } = string.Empty;
        public string VendorNo { get; set; } = string.Empty;
        public string IdCategory { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.MinValue;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
