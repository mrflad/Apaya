namespace SupplyChainApplication.Shared.MainModel.ReceiveWMS
{
    public class ReceiveWMSItemUOMData
    {
        public List<ReceiveWMSItemUOM> ReceiveWMSItemUOM { get; set; } = new List<ReceiveWMSItemUOM>();
        public List<ReceiveWMSScaleTracking> ReceiveWMSScaleTracking { get; set; } = new List<ReceiveWMSScaleTracking>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
