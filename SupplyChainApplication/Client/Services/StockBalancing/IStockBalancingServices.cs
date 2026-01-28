using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.StockBalancing;

namespace SupplyChainApplication.Client.Services.StockBalancing
{
    public interface IStockBalancingServices
    {
        #region V1

        Task<ResultModel<List<StockBalancingHeader>>> StockBalancingGetUIHeader(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<int?>> StockBalancingGetUIHeaderTotalRow(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<List<StockBalancingMasterItem>>> StockBalancingGetUIMasterItem(string token, QueryModel<StockBalancingMasterItem> data);
        Task<ResultModel<int?>> StockBalancingGetUIMasterItemTotalRow(string token, QueryModel<StockBalancingMasterItem> data);
        Task<ResultModel<StockBalancingHeader>> StockBalancingGetUIHeaderById(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<StockBalancingHeader>> StockBalancingGetRepsysTotalRowDate(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<List<StockBalancingDetail>>> StockBalancingGetUIDetailByHeaderId(string token, QueryModel<StockBalancingDetail> data);
        Task<ResultModel<byte[]>> StockBalancingGetUIDownload(string token, QueryModel<string> data);
        Task<ResultModel<byte[]>> StockBalancingGetUIDownloadMasterItem(string token, QueryModel<string> data);


        #endregion

        #region V2

        Task<ResultModel<QueryModel<StockBalancingV2Param>>> StockBalancingV2InsertData(string token, QueryModel<StockBalancingV2Param> data);
        Task<ResultModel<QueryModel<StockBalancingV2HeaderStoreData>>> StockBalancingSentBridgeTR(string token, QueryModel<StockBalancingV2HeaderStoreData> data);
        Task<ResultModel<List<StockBalancingV2Header>>> StockBalancingV2GetHeader(string token, QueryModel<StockBalancingV2Header> data);
        Task<ResultModel<int?>> StockBalancingV2GetHeaderTotalRow(string token, QueryModel<StockBalancingV2Header> data);
        Task<ResultModel<StockBalancingV2HeaderStoreData>> StockBalancingV2GetHeaderStoreData(string token, QueryModel<StockBalancingV2HeaderStore> data);
        Task<ResultModel<List<StockBalancingV2HeaderStore>>> StockBalancingV2UpdateHeaderStoreStatus(string token, QueryModel<List<StockBalancingV2HeaderStore>> data);
        Task<ResultModel<StockBalancingV2Header>> StockBalancingGetUIDateRepsys(string token, QueryModel<string> data);
        Task<ResultModel<List<StockBalancingV2Param>>> StockBalancingGetUIOrderDayRepsys(string token, QueryModel<string> data);
        Task<ResultModel<List<StockBalancingV2HeaderStore>>> StockBalancingGetUISiteRepsys(string token, QueryModel<string> data);
        Task<ResultModel<StockBalancingV2Header>> StockBalancingV2GetHeaderById(string token, QueryModel<StockBalancingV2Header> data);
        Task<ResultModel<List<StockBalancingV2HeaderStore>>> StockBalancingV2GetHeaderStoreStatus(string token, QueryModel<List<StockBalancingV2HeaderStore>> data);
        Task<ResultModel<byte[]>> StockBalancingGetV2DownloadData(string token, QueryModel<string> data);
        Task<ResultModel<List<StockBalancingTRTracking>>> StockBalancingGetV2TRTracking(string token, QueryModel<StockBalancingTRTracking> data);
        Task<ResultModel<byte[]>> StockBalancingTemplateItem(string token, QueryModel<string> data);
        Task<ResultModel<byte[]>> StockBalancingTemplateSite(string token, QueryModel<string> data);

        #endregion
    }
}
