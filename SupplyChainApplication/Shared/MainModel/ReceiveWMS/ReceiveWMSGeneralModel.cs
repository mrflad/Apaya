namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSGeneralModel
    {
        public List<ReceiveWMSScaleData> ReceiveWMSScaleData { get; set; } = new List<ReceiveWMSScaleData>();
        public List<ReceiveWMSScaleTracking> ReceiveWMSScaleTracking { get; set; } = new List<ReceiveWMSScaleTracking>();
        public List<ReceiveWMSScaleTracking> ReceiveWMSScaleTrackingLocate { get; set; } = new List<ReceiveWMSScaleTracking>();
        public string Warehouse { get; set; } = string.Empty;
    }
}
