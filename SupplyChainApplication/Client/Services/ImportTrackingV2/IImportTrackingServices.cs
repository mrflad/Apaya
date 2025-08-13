using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;

namespace SupplyChainApplication.Client.Services.ImportTrackingV2
{
    public interface IImportTrackingServices
    {
        #region Insert

        Task<ResultModel<QueryModel<ImportDataV2>>> InsertImportHeader(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<QueryModel<ImportPIDataV2>>> InsertImportPIHeader(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<QueryModel<ImportPIDataV2>>> InsertImportPIHeaderNew(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<QueryModel<ImportPODataV2>>> InsertImportPODetail(string token, QueryModel<ImportPODataV2> data);
        Task<ResultModel<QueryModel<ImportPIHeaderETDV2>>> InsertImportPIHeaderETA(string token, QueryModel<ImportPIHeaderETDV2> data);
        Task<ResultModel<QueryModel<ImportPIHeaderETDV2>>> InsertImportPIHeaderETD(string token, QueryModel<ImportPIHeaderETDV2> data);
        Task<ResultModel<QueryModel<ImportPIDetailV2>>> InsertImportPIDetail(string token, QueryModel<ImportPIDetailV2> data);
        Task<ResultModel<QueryModel<ImportPIDataV2>>> InsertImportAnalisa(string token, QueryModel<ImportPIDataV2> data);

        #endregion

        #region Get

        #region IT

        Task<ResultModel<ImportPortResultV2>> GetPort(string token);
        Task<ResultModel<ImportCurrencyResultV2>> GetCurrency(string token);
        Task<ResultModel<ImportRequestVendorResultV2>> GetVendor(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportRequestItemResultV2>> GetItem(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportPIPriceRespond>> GetPrice(string token, QueryModel<List<ImportPIPriceRequest>> data);

        #endregion

        Task<ResultModel<List<ImportDataV2>>> GetImportHeader(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<int?>> GetImportHeaderTotalRow(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportHeaderV2>> GetImportHeaderById(string token, QueryModel<ImportHeaderV2> data);
        Task<ResultModel<ImportHeaderV2>> GetImportHeaderByIdCode(string token, QueryModel<ImportHeaderV2> data);
        Task<ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>>> GetImportHeaderTracking(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportDataV2>> GetImportDetail(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportDataV2>> GetImportDetailByIdCode(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportDataV2>> GetImportHeaderFile(string token, QueryModel<ImportDataV2> data);
        Task<ResultModel<ImportPIContainerV2>> GetImportPIContainer(string token, QueryModel<ImportPIContainerV2> data);
        Task<ResultModel<List<ImportPIDetailV2>>> GetImportPIDetail(string token, QueryModel<ImportPIDetailV2> data);
        Task<ResultModel<List<ImportPIDataV2>>> GetImportPIHeader(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<int?>> GetImportPIHeaderTotalRow(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<ImportPIDataV2>> GetImportPIHeaderById(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<ImportPIHeaderFileV2>> GetImportPIHeaderFile(string token, QueryModel<ImportPIHeaderFileV2> data);
        Task<ResultModel<List<ImportPIHeaderTrackingV2>>> GetImportPIHeaderTracking(string token, QueryModel<ImportPIHeaderTrackingV2> data);
        Task<ResultModel<ImportPIRemarksV2>> GetImportPIRemarks(string token, QueryModel<ImportPIRemarksV2> data);
        Task<ResultModel<ImportPISellerBankV2>> GetImportPISellerBank(string token, QueryModel<ImportPISellerBankV2> data);
        Task<ResultModel<List<ImportMasterCurrencyV2>>> GetImportMasterCurrency(string token);
        Task<ResultModel<List<ImportMasterStatusV2>>> GetImportMasterStatus(string token);
        Task<ResultModel<List<MasterCostV2>>> GetImportMasterCost(string token, QueryModel<MasterCostV2> data);
        Task<ResultModel<List<ImportPOHeaderV2>>> GetImportPOHeaderByIdPI(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<ImportPODataV2>> GetImportPOHeaderById(string token, QueryModel<ImportPOHeaderV2> data);
        Task<ResultModel<List<ImportPIHeaderETDV2>>> GetImportPIHeaderETA(string token, QueryModel<ImportPIHeaderETDV2> data);
        Task<ResultModel<List<ImportPIHeaderETDV2>>> GetImportPIHeaderETD(string token, QueryModel<ImportPIHeaderETDV2> data);
        Task<ResultModel<List<ImportPOReceivingV2>>> GetImportPOReceiving(string token, QueryModel<ImportPOReceivingV2> data);
        Task<ResultModel<byte[]>> QuotationNonCeramic(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<byte[]>> QuotationCeramic(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<byte[]>> GetImportPIExport(string token);
        Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterDestination(string token);
        Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterIncoTerm(string token);
        Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterLoading(string token);
        Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterTOP(string token);
        Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterEBSCIC(string token);
        Task<ResultModel<byte[]>> GetImportSuggestFile(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<byte[]>> GetImportAnalisaFile(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<byte[]>> GetImportPIFile(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<byte[]>> GetImportPIExportCost(string token);
        Task<ResultModel<byte[]>> GetImportPIExportOutstanding(string token);
        Task<ResultModel<List<ImportPOCost_2_V2>>> GetImportPOCost(string token, QueryModel<ImportPOCost_2_V2> data);
        Task<ResultModel<List<ImportPIExportV2>>> GetImportProgress(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<int?>> GetImportProgressTotalRow(string token, QueryModel<ImportPIDataV2> data);

        //////////////////////////////////// NEW ////////////////////////////
        Task<ResultModel<int?>> GetImportPIHeaderIdStatusTotalRow(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<List<ImportPIDataV2>>> GetImportPIHeaderIdStatus(string token, QueryModel<ImportPIDataV2> data);

        Task<ResultModel<byte[]>> GetImportPIExportDownload(QueryModel<ImportPIDataDownloadV2> data, string Token);
        Task<ResultModel<List<Year>>> GetYear(string token);

        #endregion

        #region Update

        Task<ResultModel<QueryModel<ImportPIDataV2>>> UpdateImportPIHeaderStatus(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<QueryModel<ImportPIHeaderV2>>> UpdateImportPIHeaderPayment(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<QueryModel<ImportPIHeaderV2>>> UpdateImportPIHeaderDP(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<QueryModel<ImportPIDataV2>>> UpdateImportPIHeaderNew(string token, QueryModel<ImportPIDataV2> data);
        Task<ResultModel<QueryModel<ImportPIDetailV2>>> UpdateImportPIDetailStatus(string token, QueryModel<ImportPIDetailV2> data);
        Task<ResultModel<QueryModel<ImportPIDetailV2>>> UpdateImportPIDetail(string token, QueryModel<ImportPIDetailV2> data);
        Task<ResultModel<QueryModel<ImportPODetailV2>>> UpdateImportPODetailCost(string token, QueryModel<ImportPODetailV2> data);
        Task<ResultModel<QueryModel<ImportPODetailV2>>> UpdateImportPODetailCostStatus(string token, QueryModel<ImportPODetailV2> data);
        Task<ResultModel<QueryModel<ImportPISellerBankV2>>> UpdateImportPISellerBank(string token, QueryModel<ImportPISellerBankV2> data);
        Task<ResultModel<QueryModel<ImportPIRemarksV2>>> UpdateImportPIRemarks(string token, QueryModel<ImportPIRemarksV2> data);
        Task<ResultModel<QueryModel<ImportPIContainerV2>>> UpdateImportPIContainer(string token, QueryModel<ImportPIContainerV2> data);
        Task<ResultModel<QueryModel<ImportPIHeaderV2>>> UpdateImportPIHeaderOther(string token, QueryModel<ImportPIHeaderV2> data);
        Task<ResultModel<QueryModel<ImportPIContainerV2>>> UpdateImportPIContainerStatus(string token, QueryModel<ImportPIContainerV2> data);
        Task<ResultModel<QueryModel<ImportPIOtherCostV2>>> UpdateImportPIOtherCost(string token, QueryModel<ImportPIOtherCostV2> data);
        Task<ResultModel<QueryModel<ImportPIOtherCostV2>>> UpdateImportPIOtherCostStatus(string token, QueryModel<ImportPIOtherCostV2> data);
        Task<ResultModel<QueryModel<ImportPOHeaderV2>>> UpdateImportPONotes(string token, QueryModel<ImportPOHeaderV2> data);

        #endregion

        #region Delete

        Task<ResultModel<QueryModel<ImportPIHeaderFileV2>>> DeleteImportAnalisaFile(string token, QueryModel<ImportPIHeaderFileV2> data);

        #endregion

    }
}
