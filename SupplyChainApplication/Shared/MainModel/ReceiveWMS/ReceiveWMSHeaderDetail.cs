namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSHeaderDetail
    {
        public ReceiveWMSHeader ReceiveWMSHeader { get; set; } = new();
        public List<ReceiveWMSDetail> ReceiveWMSDetail { get; set; } = new();
        public List<ReceiveWMSScaleTracking> ReceiveWMSDetailTracking { get; set; } = new List<ReceiveWMSScaleTracking>();
        public List<ReceiveWMSChecker> ReceiveWMSChecker { get; set; } = new();
    }
}
