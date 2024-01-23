using SupplyChainApplication.Shared.MainModel.Stream;

namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDataPO
    {
        public List<ImportDetailPO> ImportDetailPO { get; set; } = new List<ImportDetailPO>();
        public List<ImportDetailPOGL> ImportDetailPOGL { get; set; } = new List<ImportDetailPOGL>();
        public ImportHeaderPO ImportHeadersPO { get; set; } = new ImportHeaderPO();
        public StreamData Stream1 { get; set; } = new StreamData();
        public StreamData Stream2 { get; set; } = new StreamData();
        public StreamData Stream3 { get; set; } = new StreamData();

    }
}
