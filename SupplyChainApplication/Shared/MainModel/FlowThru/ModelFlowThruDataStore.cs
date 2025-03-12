namespace SupplyChainApplication.Shared.MainModel.FlowThru
{
    public class ModelFlowThruDataStore
    {
        public ModelFlowThruStoreHeader ModelFlowThruStoreHeader { get; set; } = new();
        public List<ModelFlowThruStoreDetail> ModelFlowThruStoreDetail { get; set; } = new();
        public List<ModelFlowThruStoreHeaderTR> ModelFlowThruStoreHeaderTR { get; set; } = new();
    }

    public class ModelFlowThruStoreHeader
    {
        public int FlowThruStoreHeaderId { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime? AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruStoreDetail
    {
        public int Id { get; set; } = 0;
        public int FlowThruStoreHeaderId { get; set; } = 0;
        public string ItemNo { get; set; } = string.Empty;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public decimal MultipleTransferQty { get; set; } = 0;
        public decimal SystemSuggestedQuantity { get; set; } = 0;
        public decimal OutstandingQty { get; set; } = 0;
        public decimal TotalQty { get; set; } = 0;
        public decimal Quantity { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruStoreHeaderTR
    {
        public string Id { get; set; } = string.Empty;
        public int FlowThruStoreHeaderId { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string TRNoNav { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public int SourceId { get; set; } = 0;
        public string SourceofSupplied { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string ExternalDocumentNo { get; set; } = string.Empty;
        public int SourceofSuppliedType { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public string Notes { get; set; } = string.Empty;
        public string TransactionNo { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;
        public List<ModelFlowThruStoreDetailTR> ModelFlowThruStoreDetailTR { get; set; } = new();
        public List<ModelFlowThruStoreDetailTRReceiving> ModelFlowThruStoreDetailTRReceiving { get; set; } = new();
    }

    public class ModelFlowThruStoreDetailTR
    {
        public int LineNo { get; set; } = 0;
        public string Id { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public string LotNo { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruStoreDetailTRReceiving
    {
        public int LineNo { get; set; } = 0;
        public string Id { get; set; } = string.Empty;
        public string DocumentNo { get; set; } = string.Empty;
        public string ReceivingNo { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }

}
