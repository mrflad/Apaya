namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportItemV2
    {
        public string no { get; set; } = string.Empty;
        public string itemName { get; set; } = string.Empty;
        public string barcodeNo { get; set; } = string.Empty;
        public string baseUOM { get; set; } = string.Empty;
        public string salesUOM { get; set; } = string.Empty;
        public string purchaseUOM { get; set; } = string.Empty;
        public decimal qty_perUnitofMeasure { get; set; } = 0;
        public decimal volume { get; set; } = 0;
        public string volumeDescription { get; set; } = string.Empty;
        public string categoryCode { get; set; } = string.Empty;
        public string categoryName { get; set; } = string.Empty;
        public string subCategoryCode { get; set; } = string.Empty;
        public string subCategoryName { get; set; } = string.Empty;
        public string functionCode { get; set; } = string.Empty;
        public string functionName { get; set; } = string.Empty;
        public string subFunctionCode { get; set; } = string.Empty;
        public string subFunctionName { get; set; } = string.Empty;
        public string masterBrandCode { get; set; } = string.Empty;
        public string masterBrandName { get; set; } = string.Empty;
        public string brandCode { get; set; } = string.Empty;
        public string brandName { get; set; } = string.Empty;
        public string itemType { get; set; } = string.Empty;
        public string itemConsignment { get; set; } = string.Empty;
        public decimal orderMultiple { get; set; } = 0;
        public decimal transferMultiple { get; set; } = 0;
        public string fEFOFlag { get; set; } = string.Empty;
        public int shelfLifeDays { get; set; } = 0;
        public string requiredLotNo { get; set; } = string.Empty;
        public string localImport { get; set; } = string.Empty;
        public decimal length { get; set; } = 0;    
        public decimal height { get; set; } = 0;
        public decimal width { get; set; } = 0;
        public decimal weight { get; set; } = 0;
        public decimal cubage { get; set; } = 0;
        public string hSCode { get; set; } = string.Empty;
    }
}
