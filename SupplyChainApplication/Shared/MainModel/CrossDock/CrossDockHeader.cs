namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeader
    {
        public int Id { get; set; } = 0;

        public string IdCode { get; set; } = string.Empty;

        public DateTime CreateDate { get; set; } = DateTime.MinValue;

        public int IdStatus { get; set; } = 0;

        public string StatusName { get; set; } = string.Empty;

        public string FromSiteId { get; set; } = string.Empty;

        public string FromSiteName { get; set; } = string.Empty;

        public string VendorCode { get; set; } = string.Empty;

        public string VendorName { get; set; } = string.Empty;

        public string ToSiteId { get; set; } = string.Empty;

        public string ToSiteName { get; set; } = string.Empty;

        public string NoLMVendor { get; set; } = string.Empty;
        public string QRCode { get; set; } = string.Empty;
    }
}
