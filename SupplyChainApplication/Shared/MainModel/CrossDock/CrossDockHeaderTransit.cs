namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeaderTransit
    {
        public int Id { get; set; } = 0;

        public int CrossDockInbondDetailId { get; set; } = 0;

        public int IdStatus { get; set; } = 0;

        public string StatusName { get; set; } = string.Empty;

        public string FromSiteId { get; set; } = string.Empty;

        public string FromSiteName { get; set; } = string.Empty;

        public string ToSiteId { get; set; } = string.Empty;

        public string ToSiteName { get; set; } = string.Empty;

        public string NoLMVendor { get; set; } = string.Empty;
    }
}
