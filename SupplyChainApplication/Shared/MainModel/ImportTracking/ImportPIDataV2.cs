namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPIDataV2
    {
        public ImportHeaderV2 ImportHeader { get; set; } = new ImportHeaderV2();
        public ImportPIHeaderV2 ImportPIHeader { get; set; } = new ImportPIHeaderV2();
        public ImportPIHeaderTotalV2 ImportPIHeaderTotal { get; set; } = new ImportPIHeaderTotalV2();
        
        public List<ImportPIDetailV2> ImportPIDetail { get; set; } = new List<ImportPIDetailV2>();
        public List<ImportPIOtherCostV2> ImportPIOtherCost { get; set; } = new List<ImportPIOtherCostV2>();
        public ImportPIHeaderFileV2 ImportPIHeaderFile { get; set; } = new ImportPIHeaderFileV2();
        public ImportPIHeaderFileV2 ImportSuggestFile { get; set; } = new ImportPIHeaderFileV2();
        public List<ImportPIHeaderFileV2> ImportAnalisaFile { get; set; } = new List<ImportPIHeaderFileV2>();
        public ImportPIRemarksV2 ImportPIRemarks { get; set; } = new ImportPIRemarksV2();
        public ImportPISellerBankV2 ImportPISellerBank { get; set; } = new ImportPISellerBankV2();
        public List<ImportPIContainerV2> ImportPIContainer { get; set; } = new List<ImportPIContainerV2>();
        public List<ImportPOHeaderV2> ImportPOHeader { get; set; } = new List<ImportPOHeaderV2>();
        public List<ImportPODetailV2> ImportPODetail { get; set; } = new List<ImportPODetailV2>();
        public List<ImportPOSourceOtherInformationV2> ImportPOSourceOtherInformation { get; set; } = new List<ImportPOSourceOtherInformationV2>();
        public List<ImportPIHeaderETDV2> ImportPIHeaderETD { get; set; } = new List<ImportPIHeaderETDV2>();
        public List<ImportPIHeaderETDV2> ImportPIHeaderETA { get; set; } = new List<ImportPIHeaderETDV2>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
        public string IdStatusRequest { get; set; } = string.Empty;
    }
}
