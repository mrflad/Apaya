using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ReportDC;

namespace SupplyChainApplication.Client.Services.ReportDC
{
    public interface IReportDCServices
    {
        Task<ResultModel<List<ReportDOValue>>> GetDataDOWithValue(string token, QueryModel<ReportDOValue> data);
    }
}
