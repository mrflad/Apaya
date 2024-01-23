namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportDetailCustomClearance
    {
        public int Id { get; set; } = 0;
        public int IdCustomClearance { get; set; } = 0;
        public int IdMasterCustomClearance { get; set; } =  0;
        public string MasterCustomClearanceName { get; set; } = string.Empty;
        public int NoGL { get; set; } = 0;
        public DateTime GLDate { get; set; } = DateTime.MinValue;
        public decimal Value { get; set; } = 0;
    }
}
