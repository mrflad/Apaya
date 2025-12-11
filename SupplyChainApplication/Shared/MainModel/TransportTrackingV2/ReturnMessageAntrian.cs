namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class ReturnMessageAntrian
    {
        public string message { get; set; }
        public string OutbondId { get; set; }
        public string NoAntrian { get; set; }
        public string Type { get; set; }
        public string Nopol { get; set; }
        public string DriverName { get; set; }
        public string Expedisi { get; set; }
        public string IdStatus { get; set; }

        public string ToSiteId { get; set; }
        public string ToSiteName { get; set; }

    }
}
