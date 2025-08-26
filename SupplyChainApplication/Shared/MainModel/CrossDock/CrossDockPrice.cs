namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockPrice
    {
        public int Id { get; set; } = 0;
        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string ToSiteId { get; set; } = string.Empty;
        public string ToSiteName { get; set; } = string.Empty;
        public decimal PriceKg { get; set; } = 0;
        public decimal PriceM3 { get; set; } = 0;
        public int Action { get; set; } = 0;
    }
}
