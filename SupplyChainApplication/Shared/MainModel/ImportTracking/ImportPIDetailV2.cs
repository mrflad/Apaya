namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIDetailV2
    {
        public int Id { get; set; } = 0;
        public int IdImportPIHeader { get; set; } = 0;
        public string IdItem { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public string HSCode { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; } = 0;
        public decimal CartonBox { get; set; } = 0;
        public decimal PcsBox { get; set; } = 0;
        public decimal SqmBox { get; set; } = 0;
        public decimal Qty { get; set; } = 0;
        public decimal NetWeight { get; set; } = 0;
        public decimal GrossWeight { get; set; } = 0;
        public decimal TotalNetWeight { get; set; } = 0;
        public decimal TotalGrossWeight { get; set; } = 0;
        public decimal TotalPcs { get; set; } = 0;
        public decimal TotalSqm { get; set; } = 0;
        public decimal Amount { get; set; } = 0;
        public string IdCategory { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ItemMasterBrand { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
    }
}
