namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSTrailerData
    {
        public List<ReceiveWMSTrailer> ReceiveWMSTrailer { get; set; } = new List<ReceiveWMSTrailer>();
        public List<ReceiveWMSScaleTracking> ReceiveWMSScaleTracking { get; set; } = new List<ReceiveWMSScaleTracking>();
        public string Warehouse { get; set; } = string.Empty;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
