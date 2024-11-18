namespace SupplyChainApplication.Shared.MainModel.ReportDC
{
    public class ReportDOValue
    {
        public string DepartureSite { get; set; } = string.Empty;
        public string DepartureSiteName { get; set; } = string.Empty;
        public string DestinationSite { get; set; } = string.Empty;
        public string DestinationSiteName { get; set; } = string.Empty;
        public string NoVehicle { get; set; } = string.Empty;
        public string NoContainer { get; set; } = string.Empty;
        public string VehicleTypeName { get; set; } = string.Empty;
        public string InflictionSiteName { get; set; } = string.Empty;
        public string NoSeal { get; set; } = string.Empty;
        public string DODate { get; set; } = string.Empty;
        public string DeliveryOrderNo { get; set; } = string.Empty;
        public string LoadManifestNo { get; set; } = string.Empty;
        public string ExternalDocumentNo { get; set; } = string.Empty;
        public string NoPO { get; set; } = string.Empty;
        public string ExternalDocumentTo { get; set; } = string.Empty;
        public string DeliveryNoteNo { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int Qty { get; set; } = 0;
        public string UOM { get; set; } = string.Empty;
        public decimal CostAmount { get; set; } = 0;
        public decimal TransportFee { get; set; } = 0;
        public decimal Kg { get; set; } = 0;
        public decimal M3 { get; set; } = 0;
        public string DeliveryOrderStatus { get; set; } = string.Empty;
        public string TransporterTypeName { get; set; } = string.Empty;
        public decimal ValueReceiptExcludeTax { get; set; } = 0;
        public string InvoiceNo { get; set; } = string.Empty;
        public string CustomerNo { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
    }
}
