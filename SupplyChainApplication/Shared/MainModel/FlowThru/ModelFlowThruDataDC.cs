namespace SupplyChainApplication.Shared.MainModel.FlowThru
{
    public class ModelFlowThruDataDC
    {
        public ModelFlowThruDCHeader ModelFlowThruDCHeader { get; set; } = new();
        public List<ModelFlowThruDCDetail> ModelFlowThruDCDetail { get; set; } = new();
        public List<ModelFlowThruDCHeaderTR> ModelFlowThruDCHeaderTR { get; set; } = new();
    }

    public class ModelFlowThruDCHeader
    {
        public int FlowThruDCHeaderId { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Status { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } 
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruDCDetail
    {
        public int Id { get; set; } = 0; 
        public int FlowThruDCHeaderId { get; set; } = 0;
        public string ItemNo { get; set; } = string.Empty; 
        public string UnitofMeasureCode { get; set; } = string.Empty; 
        public decimal Quantity { get; set; } = 0; 
        public string AuditUsername { get; set; } = string.Empty; 
        public DateTime AuditDateTime { get; set; } 
        public string AuditActivity { get; set; } = string.Empty; 
    }

    public class ModelFlowThruDCHeaderTR
    {
        public string Id { get; set; } = string.Empty; 
        public int FlowThruDCHeaderId { get; set; } = 0; 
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
        public List<ModelFlowThruDCDetailTR> ModelFlowThruDCDetailTR { get; set; } = new();
        public List<ModelFlowThruDCDetailTRReceiving> ModelFlowThruDCDetailTRReceiving { get; set; } = new();
    }

    public class ModelFlowThruDCDetailTR
    {
        public int LineNo { get; set; } = 0; 
        public string Id { get; set; } = string.Empty; 
        public string ItemNo { get; set; } = string.Empty; 
        public decimal Quantity { get; set; } = 0; 
        public string UnitofMeasureCode { get; set; } = string.Empty; 
        public string LotNo { get; set; } = string.Empty; 
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruDCDetailTRReceiving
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
