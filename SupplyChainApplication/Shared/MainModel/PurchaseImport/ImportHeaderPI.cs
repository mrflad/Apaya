namespace SupplyChainApplication.Shared.MainModel.PurchaseImport
{
    public class ImportHeaderPI
    {
        public int Id { get; set; } = 0;
        public int IdImportHeader { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public int IdFile { get; set; } = 0;
        public string FileName { get; set; } = string.Empty;
        public string IdVendor { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string VendorAddress { get; set; } = string.Empty;
        public int Type { get; set; } = 0;
        public int Status { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string PONumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public string SellerTelp { get; set; } = string.Empty;
        public string SellerSalesPerson { get; set; } = string.Empty;
        public decimal FreightCost { get; set; } = 0;
        public decimal InsuranceCost { get; set; } = 0;
        public decimal TotalBoxes { get; set; } = 0;
        public decimal TotalNetWeight { get; set; } = 0;
        public decimal TotalGrossWeight { get; set; } = 0;
        public decimal TotalPcs { get; set; } = 0;
        public decimal TotalSqm { get; set; } = 0;
        public decimal TotalAmount { get; set; }= 0;
        public string RowMD1 { get; set; } = string.Empty;
        public decimal RowMD1Value { get; set; } = 0;
        public string RowMD2 { get; set; } = string.Empty;
        public decimal RowMD2Value { get; set; } = 0;
        public string RowMD3 { get; set; } = string.Empty;
        public decimal RowMD3Value { get; set; } = 0;
        public decimal GrandTotal { get; set; } = 0;
        public string Remark { get; set; } = string.Empty;


    }
}
