using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;

namespace SupplyChainApplication.Client.Services.ReceiveWMS
{
    public interface IReceiveWMSServices
    {
        #region Get

        Task<ResultModel<List<ReceiveWMSHeader>>> GetReceiveWMSHeaderStatus(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<List<ReceiveWMSHeader>>> GetReceiveWMSHeaderPage(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<int?>> GetReceiveWMSHeaderPageTotal(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<List<ReceiveWMSTrailer>>> GetReceiveWMSSCALETrailerIdPage(string token, QueryModel<ReceiveWMSTrailerData> data);
        Task<ResultModel<int?>> GetReceiveWMSSCALETrailerIdPageTotal(string token, QueryModel<ReceiveWMSTrailerData> data);
        Task<ResultModel<ReceiveWMSHeader>> GetReceiveWMSHeader(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSChecker(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<List<ReceiveWMSDetail>>> GetReceiveWMSDetail(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<List<ReceiveWMSStatus>>> GetReceiveWMSStatus(string token, QueryModel<string> data);
        Task<ResultModel<List<ReceiveWMSMasterItem>>> GetReceiveWMSBarcode(string token, QueryModel<ReceiveWMSMasterItem> data);
        Task<ResultModel<ReceiveWMSHeader>> GetReceiveWMSHeaderByTrailerId(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSCheckerByUser(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSCheckerByUserPage(string token, QueryModel<ReceiveWMSTrailerData> data);
        Task<ResultModel<int?>> GetReceiveWMSCheckerByUserPageTotal(string token, QueryModel<ReceiveWMSTrailerData> data);
        Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSCheckLicencePlate(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<List<ReceiveWMSScaleData>>> GetReceiveWMSSCALE(string token, QueryModel<ReceiveWMSScaleData> data);
        Task<ResultModel<bool>> GetReceiveWMSCheckTrailerId(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<byte[]>> GetReceiveWMSDetailDownload(string token, QueryModel<ReceiveWMSDetailDownload> data);
        Task<ResultModel<byte[]>> GetReceiveWMSCheckerDownload(string token, QueryModel<ReceiveWMSCheckerDownload> data);
        Task<ResultModel<List<ReceiveWMSReportReceiptTrailer>>> GetReceiveDataTrailer(string token, QueryModel<ReceiveWMSReportReceiptTrailer> data);
        Task<ResultModel<List<ReceiveWMSReportReceiptTrailer>>> GetReceiveDataTrailerAddReceipt(string token, QueryModel<ReceiveWMSReportReceiptTrailer> data);
        Task<ResultModel<List<ReceiveWMSDispCode>>> GetReceiveDataDispCode(string token, QueryModel<ReceiveWMSDispCode> data);
        Task<ResultModel<byte[]>> GetReceiveWMSTemplateUploadTrailer(string token, QueryModel<string> data);
        Task<ResultModel<byte[]>> GetReceiveWMSTemplateUOM(string token, QueryModel<string> data);
        Task<ResultModel<List<ReceiveWMSItemUOM>>> GetReceiveWMSSCALEItemUOMNewPage(string token, QueryModel<ReceiveWMSItemUOMData> data);
        Task<ResultModel<int?>> GetReceiveWMSSCALEItemUOMNewPageTotal(string token, QueryModel<ReceiveWMSItemUOMData> data);
        Task<ResultModel<List<ReceiveWMSItemUOM>>> ReceiveWMSSCALEItemUOMUpdatePage(string token, QueryModel<ReceiveWMSItemUOMData> data);
        Task<ResultModel<int?>> ReceiveWMSSCALEItemUOMUpdatePageTotal(string token, QueryModel<ReceiveWMSItemUOMData> data);
        Task<ResultModel<byte[]>> ReceiveWMSGetReportLPN(string token, QueryModel<ReceiveWMSHeader> data);
        Task<ResultModel<byte[]>> ReceiveWMSGetReportLPNChecker(string token, QueryModel<ReceiveWMSChecker> data);

        #endregion

        #region Insert

        Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> InsertReceiveWMSChecker(string token, QueryModel<ReceiveWMSHeaderDetail> data);

        Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> InsertReceiveWMSHeaderAndDetail(string token, QueryModel<ReceiveWMSHeaderDetail> data);

        Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> InsertReceiveWMSDetail(string token, QueryModel<ReceiveWMSHeaderDetail> data);

        #endregion

        #region Update

        Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> UpdateReceiveWMSCheckerStatus(string token, QueryModel<ReceiveWMSHeaderDetail> data);

        Task<ResultModel<QueryModel<ReceiveWMSHeader>>> UpdateReceiveWMSHeaderStatus(string token, QueryModel<ReceiveWMSHeader> data);

        Task<ResultModel<QueryModel<ReceiveWMSGeneralModel>>> UpdateReceiveWMSSCALEStatus(string token, QueryModel<ReceiveWMSGeneralModel> data);

        Task<ResultModel<QueryModel<ReceiveWMSGeneralModel>>> UpdateReceiveWMSSCALE(string token, QueryModel<ReceiveWMSGeneralModel> data);

        #endregion

        #region SCALE

        Task<ResultModel<List<SCALEItemUOM>>> GetItemUOMs(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<List<RespondValiedateCont>>> ContainersValidate(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<ReceiveWMSGeneralModel>> receiptcheckin(string token, QueryModel<ReceiveWMSGeneralModel> data);
        Task<ResultModel<ReceiveWMSGeneralModel>> LocatePending(string token, QueryModel<ReceiveWMSGeneralModel> data);
        Task<ResultModel<ReceiveWMSTrailerData>> AssignedToTrailerId(string token, QueryModel<ReceiveWMSTrailerData> data);
        Task<ResultModel<ReceiveWMSHeaderDetail>> DetailUpdateQty(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<ReceiveWMSHeaderDetail>> DeletedReceiptDetails(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<ReceiveWMSHeaderDetail>> DeletedReceipt(string token, QueryModel<ReceiveWMSHeaderDetail> data);
        Task<ResultModel<ReceiveWMSItemUOMData>> itemUnitOfMeasuresApiNew(string token, QueryModel<ReceiveWMSItemUOMData> data);
        Task<ResultModel<ReceiveWMSItemUOMData>> itemUnitOfMeasuresApiUpdate(string token, QueryModel<ReceiveWMSItemUOMData> data);

        #endregion

    }
}
