namespace SupplyChainApplication.Shared.MainModel.FlowThru
{
    public class ModelFlowThruDataPO
    {
        public ModelFlowThruHeaderPO ModelFlowThruHeaderPO { get; set; } = new();
        public List<ModelFlowThruDetailPO> ModelFlowThruDetailPO { get; set; } = new();
        public List<ModelFlowThruDetailPOReceiving> ModelFlowThruDetailPOReceiving { get; set; } = new();
        public List<ModelFlowThruHeaderPOTracking> ModelFlowThruHeaderPOTracking { get; set; } = new();

    }

    public class ModelFlowThruHeaderPO
    {
        public string DocumentNo { get; set; } = string.Empty;
        public string POId { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public int SourceId { get; set; } = 0;
        public string SourceofSupplied { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ExternalDocumentNo { get; set; } = string.Empty;
        public int SourceofSuppliedType { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public string Notes { get; set; } = string.Empty;
        public DateTime? RepsysDate { get; set; }
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime? AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;

        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
        public DateTime? RepsysDateFrom { get; set; }
        public DateTime? RepsysDateTo { get; set; }
    }

    public class ModelFlowThruDetailPO
    {
        public int Id { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public decimal MultiplePurchaseQty { get; set; } = 0;
        public decimal SystemSuggestedQuantity { get; set; } = 0;
        public decimal Quantity { get; set; } = 0;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruDetailPOReceiving
    {
        public int Id { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string ReceivingNo { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 0;
        public string UnitofMeasureCode { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.Now;
        public string AuditActivity { get; set; } = string.Empty;
    }

    public class ModelFlowThruHeaderPOTracking
    {
        public int Id { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string SentRequest { get; set; } = string.Empty;
        public string RespondRequest { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; }
        public string AuditActivity { get; set; } = string.Empty;
    }

}
