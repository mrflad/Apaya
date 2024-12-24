namespace SCFacade.Models.TransportTracking
{
    public class AGetHeaderTrackingMobilModel
    {
        public GetHeaderTrackingMobil GetHeaderTrackingMobilModel { get; set; } = new GetHeaderTrackingMobil();
        public List<GetSummaryMobil> GetHeaderTrackingMobilList { get; set; } = new List<GetSummaryMobil>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;

    }
}
