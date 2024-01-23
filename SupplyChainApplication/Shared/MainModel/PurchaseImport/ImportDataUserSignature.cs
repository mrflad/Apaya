using SupplyChainApplication.Shared.MainModel.Stream;
namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDataUserSignature
    {
        public int Id { get; set; } = 0;
        public string? Username { get; set; } = string.Empty;
        public StreamData Stream { get; set; } = new StreamData();
    }
}
