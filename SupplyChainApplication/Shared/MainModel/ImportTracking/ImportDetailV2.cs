namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportDetailV2
    {
        public int Id { get; set; } = 0;    
        public int IdImportHeader { get; set; } = 0;
        public string IdCategory { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ItemMasterBrand { get; set; } = string.Empty;
        public string IdItem { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 0;
        public decimal QtyRevisi { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
    }
}
