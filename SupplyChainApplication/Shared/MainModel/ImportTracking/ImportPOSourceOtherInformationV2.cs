namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPOSourceOtherInformationV2
    {
        public string Id { get; set; } = string.Empty;
        public string PaymentMethodCode { get; set; } = string.Empty;
        public int CurrencyType { get; set; } = 0;
        public decimal CurrencyValue { get; set; } = 0;
        public string ProformaInvoice { get; set; } = string.Empty;
        public string PaymentMethodDescription { get; set; } = string.Empty;
        public string PortId { get; set; } = string.Empty;
        public string TotalParty { get; set; } = string.Empty;
        public string DeliveryTime { get; set; } = string.Empty;
        public string IncoTerm { get; set; } = string.Empty;

    }
}
