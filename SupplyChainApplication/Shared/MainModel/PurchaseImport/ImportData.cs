using SupplyChainApplication.Shared.MainModel.Stream;
namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportData
    {
        public List<ImportDetail> ImportDetail { get; set; } = new List<ImportDetail>();
        public ImportHeader ImportHeaders { get; set; } = new ImportHeader();
        public StreamData Stream { get; set; } = new StreamData();
    }
}
