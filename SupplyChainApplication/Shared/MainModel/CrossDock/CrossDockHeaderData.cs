
namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockHeaderData
    {
        public CrossDockHeader CrossDockHeader { get; set; } = new CrossDockHeader();
        public List<CrossDockHeaderTR> CrossDockHeaderTR { get; set; } = new List<CrossDockHeaderTR>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
