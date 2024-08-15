namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeaderDelivery
    {
        public int Id { get; set; } = 0;

        public int IdStatus { get; set; } = 0;

        public string StatusName { get; set; } = string.Empty;

        public string FromSiteId { get; set; } = string.Empty;

        public string FromSiteName { get; set; } = string.Empty;

        public string ToTransitId { get; set; } = string.Empty;

        public string ToTransiteName { get; set; } = string.Empty;

        public string NoLM { get; set; } = string.Empty;
    }
}
