namespace SCFacade.Models.TransportTrackingV2
{
    public class ParameterSelesaiMuat
    {

        public DailyDeliveryModelQuerySelesaiMuat SentDataSelesaiMuatReportService { get; set; } = new DailyDeliveryModelQuerySelesaiMuat();
       
        public List<SentNoKoliV2> TransportTrackingNoKoliV2Parameter { get; set; } = new List<SentNoKoliV2>();
    }
}
