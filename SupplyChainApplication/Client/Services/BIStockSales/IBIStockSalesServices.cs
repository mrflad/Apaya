using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.MainModel.BIStockSales;

namespace SupplyChainApplication.Client.Services.BIStockSales
{
    public interface IBIStockSalesServices
    {
        Task<ResultModel<List<BIStockSalesModel>>> GetBIStockSalesData(string token, QueryModel<BIStockSalesData> data); 
        Task<ResultModel<int?>> GetBIStockSalesDataTotalRow(string token, QueryModel<BIStockSalesData> data); 
        Task<ResultModel<byte[]>> BIStockSalesGetDownload(QueryModel<BIStockSalesDownload> data, string Token);
        Task<ResultModel<List<BIStockSalesCategory>>> BIStockSalesGetCategory(string token, QueryModel<BIStockSalesCategory> data);

    }
}
