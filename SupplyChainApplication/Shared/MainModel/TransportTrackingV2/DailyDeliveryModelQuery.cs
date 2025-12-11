namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class DailyDeliveryModelQuery
    {

        public string ToSiteId { get; set; }
        public string StatusCode { get; set; }
        public string LMStatus { get; set; }
        public string NoPolisi { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();
        public string Type { get; set; }

    }

}
