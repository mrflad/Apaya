namespace SCFacade.Models.TransportTrackingV2
{
    public class ReturnHasilNya
    {
        public string ShipmentId { get; set; }
        public string ItemNo { get; set; }
        public string TotalQty { get; set; }
        public string TotalShipmentId { get; set; }

        public string ToSiteId { get; set; }

        public string NoKoli { get; set; }
        public string Initial { get; set; }
    }
}
