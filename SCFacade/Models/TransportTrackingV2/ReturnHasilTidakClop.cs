namespace SCFacade.Models.TransportTrackingV2
{
    public class ReturnHasilTidakClop
    {
        public string ShipmentId { get; set; }
        public string ItemNo { get; set; }
        public string TotalQty { get; set; }
        public string JumlahKoliTidakClop { get; set; }
        public string NoKoliTidakClop { get; set; }

        public string JumlahInitialTidakClop { get; set; }
        public string InitialTidakClop { get; set; }
    }
}
