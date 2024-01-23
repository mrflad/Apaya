
namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDataProgress
    { 
        public ImportHeader ImportHeaders { get; set; } = new ImportHeader();
        public ImportHeaderPI ImportHeadersPI { get; set; } = new ImportHeaderPI();
        public ImportPIRemarks ImportPIRemarks { get; set; } = new ImportPIRemarks();
        public ImportHeaderPO ImportHeadersPO { get; set; } = new ImportHeaderPO();

        public DateTime ReceiveDCDate { get; set; }

    }
}
