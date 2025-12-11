namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2

{
    public class AGetTrackingMobilModel
    {
        public GetTrackingMobil GetTrackingMobilModels { get; set; } = new GetTrackingMobil();
        public List<GetDataAntrianMobil> GetTrackingMobilList { get; set; } = new List<GetDataAntrianMobil>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;

    }
}
