namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockInbondDetailData
    {
        public CrossDockInbondDetail CrossDockInbondDetail { get; set; } = new CrossDockInbondDetail();
        public List<CrossDockTypeFile> CrossDockTypeFile { get; set; } = new List<CrossDockTypeFile>();
    }
}
