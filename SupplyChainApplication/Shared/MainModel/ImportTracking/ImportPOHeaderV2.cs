namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPOHeaderV2
    {
        public string Id { get; set; } = string.Empty;
        public int IdImportPIHeader { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public int SourceId { get; set; } = 0;
        public string SourceofSupplied { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string ExternalDocumentNo { get; set; } = string.Empty;
        public int SourceofSuppliedType { get; set; } = 0;
        public string StatusInterfaceId { get; set; } = string.Empty;
        public bool isXDock { get; set; } =false;
        public string AssortmentNo { get; set; } = string.Empty;
        public string VendorShipmentNo { get; set; } = string.Empty;
        public string VendorInvoiceNo { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string Notes { get; set; } = string.Empty;
    }
}
