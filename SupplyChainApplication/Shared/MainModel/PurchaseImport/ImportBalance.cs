namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportBalance
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public string PINumber { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public int Type { get; set; } = 0;
        public int NoGL { get; set; } = 0;
        public DateTime GLDate { get; set; } = DateTime.MinValue;
        public decimal PIValue { get; set; } = 0;
        public decimal FreightCost { get; set; } = 0;
        public decimal InsuranceCost { get; set; } = 0;
        public string RowMD1 { get; set; } = string.Empty;
        public decimal RowMD1Value { get; set; } = 0;
        public string RowMD2 { get; set; } = string.Empty;
        public decimal RowMD2Value { get; set; } = 0;
        public string RowMD3 { get; set; } = string.Empty;
        public decimal RowMD3Value { get; set; } = 0;
        public decimal GrandTotal { get; set; } = 0;
        public decimal DPValue { get; set; } = 0;
        public decimal BalanceValue { get; set; } = 0;
        public decimal Kurs { get; set; } = 0;
        public decimal BalanceValueIDR { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}
