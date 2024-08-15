namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeaderTracking
    {
        public int Id { get; set; } = 0;

        public int CrossDockHeaderId { get; set; } = 0;

        public string FromSiteId { get; set; } = string.Empty;

        public string FromSiteName { get; set; } = string.Empty;

        public string ToTransitId { get; set; } = string.Empty;

        public string ToTransitName { get; set; } = string.Empty;

        public string NoLM { get; set; } = string.Empty;

        public int IdStatus { get; set; } = 0;

        public string StatusName { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public DateTime AuditDateTime { get; set; } = DateTime.MinValue;
    }
}
