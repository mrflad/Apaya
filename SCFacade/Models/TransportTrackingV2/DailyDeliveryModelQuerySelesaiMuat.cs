namespace SCFacade.Models.TransportTrackingV2
{
    public class DailyDeliveryModelQuerySelesaiMuat
    {

        public string ToSiteId { get; set; }
        public string StatusCode { get; set; }
        public string LMStatus { get; set; }
        public string NoPolisi { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();



    }
}
