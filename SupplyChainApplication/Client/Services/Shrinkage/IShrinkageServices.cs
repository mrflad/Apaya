using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Shrinkage;

namespace SupplyChainApplication.Client.Services.Shrinkage
{
    public interface IShrinkageServices
    {
        #region Get

        Task<ResultModel<List<ShrinkageDCLog>>> ShrinkageGetDCLog_BySiteCodeMY(string token, QueryModel<ShrinkageDCLog> data);
        Task<ResultModel<List<ShrinkageDCLog>>> ShrinkageGetDCLog_UI(string token, QueryModel<ShrinkageDCLog> data);
        Task<ResultModel<int?>> ShrinkageGetDCLog_UITotalRow(string token, QueryModel<ShrinkageDCLog> data);
        Task<ResultModel<List<ShrinkageTarget>>> ShrinkageGetTarget_BySiteCodeMY(string token, QueryModel<ShrinkageTarget> data);
        Task<ResultModel<List<ShrinkageTarget>>> ShrinkageGetTarget_UI(string token, QueryModel<ShrinkageTarget> data);
        Task<ResultModel<int?>> ShrinkageGetTarget_UITotalRow(string token, QueryModel<ShrinkageTarget> data);
        Task<ResultModel<List<ShrinkageMasterDalkot>>> ShrinkageGetMasterDalkot(string token, QueryModel<ShrinkageMasterDalkot> data);
        Task<ResultModel<List<ShrinkageMasterDCLog>>> ShrinkageGetMasterDCLog(string token, QueryModel<ShrinkageMasterDCLog> data);
        Task<ResultModel<List<ShrinkageMasterKorwil>>> ShrinkageGetMasterKorwil(string token, QueryModel<ShrinkageMasterKorwil> data);
        Task<ResultModel<List<ShrinkageMasterMonth>>> ShrinkageGetMasterMonth(string token, QueryModel<ShrinkageMasterMonth> data);
        Task<ResultModel<List<ShrinkageMasterRM>>> ShrinkageGetMasterRM(string token, QueryModel<ShrinkageMasterRM> data);
        Task<ResultModel<List<ShrinkageMasterSite>>> ShrinkageGetMasterSite(string token, QueryModel<ShrinkageMasterSite> data);
        Task<ResultModel<List<ShrinkageMasterYear>>> ShrinkageGetMasterYear(string token, QueryModel<ShrinkageMasterYear> data);
        Task<ResultModel<byte[]>> ShrinkageGetTemplateTarget(string token, QueryModel<ShrinkageTarget> data);
        Task<ResultModel<byte[]>> ShrinkageGetTemplateDCLog(string token, QueryModel<ShrinkageDCLog> data);
        Task<ResultModel<byte[]>> ShrinkageGetTargetDownload(string token, QueryModel<ShrinkageTarget> data);
        Task<ResultModel<byte[]>> ShrinkageGetDCLogDownload(string token, QueryModel<ShrinkageDCLog> data);

        #endregion

        #region Insert

        Task<ResultModel<QueryModel<List<ShrinkageDCLog>>>> ShrinkageInsertDCLog(string token, QueryModel<List<ShrinkageDCLog>> data);
        Task<ResultModel<QueryModel<List<ShrinkageTarget>>>> ShrinkageInsertTarget(string token, QueryModel<List<ShrinkageTarget>> data);
        Task<ResultModel<QueryModel<List<ShrinkageMasterSite>>>> ShrinkageInsertMasterSite(string token, QueryModel<List<ShrinkageMasterSite>> data);
        Task<ResultModel<QueryModel<ShrinkageMasterDalkot>>> ShrinkageInsertMasterDalkot(string token, QueryModel<ShrinkageMasterDalkot> data);
        Task<ResultModel<QueryModel<ShrinkageMasterDCLog>>> ShrinkageInsertMasterDCLog(string token, QueryModel<ShrinkageMasterDCLog> data);
        Task<ResultModel<QueryModel<ShrinkageMasterKorwil>>> ShrinkageInsertMasterKorwil(string token, QueryModel<ShrinkageMasterKorwil> data);
        Task<ResultModel<QueryModel<ShrinkageMasterRM>>> ShrinkageInsertMasterRM(string token, QueryModel<ShrinkageMasterRM> data);
        #endregion

        #region Update

        Task<ResultModel<QueryModel<ShrinkageTarget>>> ShrinkageUpdateTarget(string token, QueryModel<ShrinkageTarget> data);

        #endregion

        #region Delete
        Task<ResultModel<QueryModel<ShrinkageTarget>>> ShrinkageDeleteTarget(string token, QueryModel<ShrinkageTarget> data);
        Task<ResultModel<QueryModel<ShrinkageDCLog>>> ShrinkageDeleteDCLog_Site(string token, QueryModel<ShrinkageDCLog> data);
        Task<ResultModel<QueryModel<ShrinkageDCLog>>> ShrinkageDeleteDCLog_ALL(string token, QueryModel<ShrinkageDCLog> data);

        #endregion

    }
}
