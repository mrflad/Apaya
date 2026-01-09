using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.FlowThru;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Services.FlowThru
{
    public interface IFlowThruServices
    {
        Task<ResultModel<List<ModelFlowThruHeaderPO>>> FlowThruGetHeaderPO(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<int?>> FlowThruGetHeaderPOTotalRow(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<ModelFlowThruDataPO>> FlowThruDataPO(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<List<ModelFlowThruDataStore>>> FlowThruDataStore(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<List<ModelFlowThruDataDC>>> FlowThruDataDC(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<List<ModelFlowThruItemDetail>>> FlowThruGetItemDetail(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<int?>> FlowThruGetItemDetailTotalRow(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<byte[]>> FlowThruGetDownloadAll(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<byte[]>> FlowThruGetDownloadAll_ItemDetail(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<List<ModelFlowThruMasterSupplier>>> FlowThruGetMasterSupplier(string token, QueryModel<string> data);
        Task<ResultModel<bool>> FlowThruGetCheckStatusAll(string token, QueryModel<ModelFlowThruHeaderPO> data);
        Task<ResultModel<List<ModelFlowThruMasterSupplier>>> FlowThruGetMasterSupplier_UI_2(string token, QueryModel<ModelFlowThruMasterSupplier> data);
        Task<ResultModel<int?>> FlowThruGetMasterSupplier_UI_2TotalRow(string token, QueryModel<ModelFlowThruMasterSupplier> data);
        Task<ResultModel<bool>> FlowThruDeleteMasterItem(string token, QueryModel<ModelFlowThruMasterSupplier> data);
        Task<ResultModel<bool>> FlowThruBatchDeleteMasterItem(string token, QueryModel<List<ModelFlowThruMasterSupplier>> data);

        Task<ResultModel<List<ModelFlowThruMasterSupplier>>> FlowThruInsertMasterItem(string token, QueryModel<List<ModelFlowThruMasterSupplier>> data);
        Task<ResultModel<byte[]>> FlowThruGetMasterItemSupplier(string token, QueryModel<string> data);
        Task<ResultModel<byte[]>> FlowThruTemplateUpload(string token, QueryModel<string> data);

    }
}
