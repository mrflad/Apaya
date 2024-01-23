using SupplyChainApplication.Shared.MainModel.Stream;
namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDataPI
    {
        public List<ImportDetailPI> ImportDetailPI { get; set; } = new List<ImportDetailPI>();
        public ImportHeaderPI ImportHeadersPI { get; set; } = new ImportHeaderPI();
        
        public ImportPIRemarks ImportPIRemarks { get; set; } = new ImportPIRemarks();

        public ImportPISellerBank ImportPISellerBank { get; set; } = new ImportPISellerBank();

        public StreamData Stream1 { get; set; } = new StreamData();
        public StreamData Stream2 { get; set; } = new StreamData();
    }
}
