namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPISellerBankV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public string Beneficiary { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Bank { get; set; } = string.Empty;
        public string BankAddress { get; set; } = string.Empty;
        public string BillTo { get; set; } = string.Empty;
        public string AccountNo { get; set; } = string.Empty;
        public string SwiftCode { get; set; } = string.Empty;

    }
}
