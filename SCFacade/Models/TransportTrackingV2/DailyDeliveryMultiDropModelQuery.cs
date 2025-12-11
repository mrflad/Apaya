namespace SCFacade.Models.TransportTrackingV2
{
    public class DailyDeliveryMultiDropModelQuery
    {

        public List<string> ToSiteId { get; set; } = new List<string>();
        public string StatusCode { get; set; }
        public string LMStatus { get; set; }
        public string NoPolisi { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();
        public string Type { get; set; }

    }
}
