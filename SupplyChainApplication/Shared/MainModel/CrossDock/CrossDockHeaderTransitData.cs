namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeaderTransitData
    {
        public CrossDockHeaderTransit CrossDockHeaderTransit { get; set; } = new CrossDockHeaderTransit();
        public List<CrossDockTypeFile> CrossDockTypeFile { get; set; } = new List<CrossDockTypeFile>();
    }
}
