using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Monitoring;

namespace SupplyChainApplication.Client.Services.Monitoring
{
    public interface IMonitoringServices
    {
        Task<ResultModel<string?>> testing(string id, string Token);
        Task<ResultModel<Message>> UploadIC(QueryModel<UploadICReq> File, string Token);
        Task<ResultModel<Message>> UpdateMD(QueryModel<UpdateMDReq> File, string Token);
        Task<ResultModel<Message>> UpdateIC(QueryModel<UpdateMDReq> File, string Token);
        Task<ResultModel<List<Header>>> GetHeader(QueryModel<string> File, string Token);
        Task<ResultModel<List<HeaderV1>>> GetHeaderV1(QueryModel<string> File, string Token);
        Task<ResultModel<List<HeaderComplete>>> GetHeaderComplete(QueryModel<string> File, string Token);
        Task<ResultModel<List<Detail>>> GetDetail(QueryModel<Id> File, string Token);
        Task<ResultModel<List<GetProcess>>> GetProcess(QueryModel<Id> File, string Token);
        Task<ResultModel<List<GetMasterStatus>>> GetMasterStatus(string Token);
        Task<ResultModel<List<GetMasterGroup>>> GetMasterGroup(string Token);
        Task<ResultModel<List<GetMasterEmail>>> GetMasterEmail(string Token);
        Task<ResultModel<byte[]>> DownloadUpdateTemplate(QueryModel<Id> File, string Token);
        Task<ResultModel<Message>> UpdateICbyId(QueryModel<Detail> File, string Token);
        Task<ResultModel<Message>> UpdateMDbyId(QueryModel<Detail> File, string Token);
        Task<ResultModel<Message>> RejectbyId(QueryModel<Detail> File, string Token);
        Task<ResultModel<Message>> TrigerRead(QueryModel<Header> File, string Token);
        Task<ResultModel<List<ReadMonitoring>>> GetReader(QueryModel<Header>File, string Token);
        Task<ResultModel<List<ReadMonitoring>>> GetReaderByIdHead(QueryModel<Id> File, string Token);
        Task<ResultModel<byte[]>> GetTempKosong(QueryModel<string>File, string Token);
        Task<ResultModel<byte[]>> GetDownloadSummary(QueryModel<ReqDS> File, string Token);
        Task<ResultModel<List<MasterFeedback>>> GetMasterFeedback(QueryModel<Id> File, string Token);
        Task<ResultModel<byte[]>> DownloadReportSummarybyDate(QueryModel<ReqDS> File, string Token);
    }
}
