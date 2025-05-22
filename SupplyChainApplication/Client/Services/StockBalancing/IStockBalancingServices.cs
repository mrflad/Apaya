using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.StockBalancing;

namespace SupplyChainApplication.Client.Services.StockBalancing
{
    public interface IStockBalancingServices
    {
        Task<ResultModel<List<StockBalancingHeader>>> StockBalancingGetUIHeader(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<int?>> StockBalancingGetUIHeaderTotalRow(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<List<StockBalancingMasterItem>>> StockBalancingGetUIMasterItem(string token, QueryModel<StockBalancingMasterItem> data);
        Task<ResultModel<int?>> StockBalancingGetUIMasterItemTotalRow(string token, QueryModel<StockBalancingMasterItem> data);
        Task<ResultModel<StockBalancingHeader>> StockBalancingGetUIHeaderById(string token, QueryModel<StockBalancingHeader> data);
        Task<ResultModel<List<StockBalancingDetail>>> StockBalancingGetUIDetailByHeaderId(string token, QueryModel<StockBalancingDetail> data);
        Task<ResultModel<byte[]>> StockBalancingGetUIDownload(string token, QueryModel<string> data);
        Task<ResultModel<byte[]>> StockBalancingGetUIDownloadMasterItem(string token, QueryModel<string> data);
    }
}
