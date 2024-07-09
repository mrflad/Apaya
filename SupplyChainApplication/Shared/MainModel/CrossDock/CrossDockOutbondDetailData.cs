namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockOutbondDetailData
    {
        public CrossDockOutbondDetail CrossDockOutbondDetail { get; set; } = new CrossDockOutbondDetail();
        public List<CrossDockTypeFile> CrossDockTypeFile { get; set; } = new List<CrossDockTypeFile>();
    }
}
