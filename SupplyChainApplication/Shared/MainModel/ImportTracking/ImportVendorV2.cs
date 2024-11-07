

namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportVendorV2
    {
        public string No_ { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Name2 { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Address2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string PhoneNo_ { get; set; } = string.Empty;
        public int import { get; set; } = 0;
        public string postCode_ { get; set; } = string.Empty;
        public string country { get; set; } = string.Empty;
        public List<ImportVendorBankActV2> bankAccount { get; set; } = new List<ImportVendorBankActV2>();
    }
}
