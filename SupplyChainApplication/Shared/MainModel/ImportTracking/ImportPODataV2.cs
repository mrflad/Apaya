namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPODataV2
    {
        public ImportPOHeaderV2 ImportPOHeader { get; set; } = new ImportPOHeaderV2();
        public List<ImportPODetailV2> ImportPODetail { get; set; } = new List<ImportPODetailV2>();
        public ImportPOSourceOtherInformationV2 ImportPOSourceOtherInformation { get; set; } = new ImportPOSourceOtherInformationV2();
        public List<ImportPOCostV2> ImportPOCost { get; set; } = new List<ImportPOCostV2>();
    }
}
