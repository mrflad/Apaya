namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportPIRemarks
    {
        public int Id { get; set; } = 0;
        public string Incoterm { get; set; } = string.Empty;
        public string PortOfLoading { get; set; } = string.Empty;
        public string TOP { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string TotalParty { get; set; } = string.Empty;
        public string DeliveryTime { get; set; } = string.Empty;
        public string PartialShipment { get; set; } = string.Empty;
        public string Transhipment { get; set; } = string.Empty;
        public string BrandMarks { get; set; } = string.Empty;
        public string EBSCIC { get; set; } = string.Empty;
    }
}
