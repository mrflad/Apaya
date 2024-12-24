using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Client.Services.TransportTrackingServices
{
    public interface ITransportTrackingService
    {
        Task<ResultModel<List<NoPolisiData>>> GetNopolDriver(QueryModel<NoPolisiDataModel> data, string Token);
    
        Task<ResultModel<ReturnMessageInsertDC>> SentAvailable(string token, QueryModel<TransportTrackingDetailData> File);
       

        
        Task<ResultModel<List<SuggestExpeditionModel>>> SuggestExpedition(QueryModel<SearchExpeditionModel> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> SentSuggestExpeditionData(string token, QueryModel<TransportTrackingInitialMoel> File);
        Task<List<DailyDelivery>> DailyDeliveryCekLM(QueryModel<DailyDeliveryModelQuery> data, string Token);

        Task<ResultModel<List<NoPolisiData>>> CekNopolOutbound(QueryModel<NoPolisiDataModel> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> SentOutboundData(string token, QueryModel<TransportTrackingDetailDataOutbound> File);
        Task<ResultModel<List<TransportTrackingInitial>>> GetInitialTransportTrackingService(QueryModel<GetInitialTransportTracking> data, string Token);
        Task<ResultModel<List<SearchExpeditionModel>>> SearchExpedition(QueryModel<GetInitialTransportTracking> data, string Token);


        Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataSelesaiMuat(string token, QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> File);

        Task<ResultModel<List<NoPolisiDataSelesaiMuat>>> CekNopolSelesaiMuat(QueryModel<NoPolisiDataModel> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> SentMeninggalkanDC(string token, QueryModel<TransportTrackingDetailDataPintuKeluar> File);
        Task<ResultModel<List<NoPolisiDataMasukToko>>> CekNopolMasukToko(string Token, QueryModel<TransportTrackingDetailDataOutboundLM> data);

        Task<ResultModel<ReturnMessageInsertDC>> SentKedatanganToko(string token, QueryModel<TransportTrackingDetailDataToko> File);



        Task<ResultModel<List<CekLMModelnya>>> CekLMnya(QueryModel<CekLMToko> data, string Token);
        Task<ResultModel<ReturnMessageInsertDC>> SentProsesBongkarToko(string token, QueryModel<TransportTrackingDetailDataToko> File);

        Task<ResultModel<ReturnMessageInsertDC>> SentSelesaiBongkarToko(string token, QueryModel<TransportTrackingDetailDataToko> File);

        Task<ResultModel<List<GetSummaryMobil>>> GetHeaderPicklistTokoSummary(string Token, QueryModel<AGetHeaderTrackingMobilModel> data);

        Task<ResultModel<List<DetailTrackingMobil>>> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilModel> data, string Token);

       
        Task<ResultModel<int?>> GetHeaderPicklistTokoSummaryTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data);


        Task<ResultModel<List<SearchExpeditionModel>>> FindExpeditionData(QueryModel<NoPolisiDataModel> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> SentInboundData(string token, QueryModel<TransportTrackingDetailDataOutbound> File);
        Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSelesaiBongkar(string token, QueryModel<TransportTrackingDetailDataOutbound> File);

        Task<ResultModel<ReturnMessageInsertDC>> SentMenungguMuatan(string token, QueryModel<SentScanLPDC> File);
        Task<ResultModel<List<NoPolisiData>>> CekLMDulu(string Token, QueryModel<TransportTrackingDetailDataOutboundLM> data);

       
        Task<ResultModel<List<TransportTrackingFile>>> GetDetailFotoTrackingMobilDC(string IdStatus, string IdHeaderLPDC, string idtracking, Int32 locationid, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> CancelData(string token, QueryModel<SentScanLPDCCancel> data);


        Task<ResultModel<ReturnMessageInsertDC>> SentKedatanganSupplier(string token, QueryModel<TransportTrackingDataSupplier> File);

        Task<ResultModel<List<NoPolisiSupplierData>>> GetDataNoPolisiSupplier(QueryModel<GetDataSupplierModel> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSupplier(string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File);

        Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSupplierSelesaiBongkar(string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File);
        Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSupplierMeninggalkanDC(string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File);

        Task<ResultModel<List<GetSummaryMobil>>> GetSummarySupplier(string Token, QueryModel<AGetHeaderTrackingMobilModel> data);
        Task<ResultModel<int?>> GetSummarySupplierTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data);

        Task<ResultModel<List<NoPolisiSupplierDataModel>>> GetDetailTrackingMobilDCSupplier(QueryModel<DetailTrackingMobilModel> data, string Token);
        Task<ResultModel<List<GetSummaryMobil>>> GetAllHeaderPicklistTokoSummary(string Token, QueryModel<AGetHeaderTrackingMobilModel> data);
        Task<ResultModel<int?>> GetAllHeaderPicklistTokoSummaryTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data);


        Task<ResultModel<List<GetSummaryMobil>>> GetAllSummaryTokoReport(string Token, QueryModel<AGetHeaderTrackingMobilModel> data);
        Task<ResultModel<int?>> GetAllSummaryTokoReportTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data);

        Task<ResultModel<List<DetailTrackingMobil>>> GetDetailTrackingToko(QueryModel<DetailTrackingMobilModel> data, string Token);

        Task<ResultModel<List<TransportTrackingFile>>> GetDetailFotoTrackingMobilToko(string IdStatus, string IdHeaderLPDC, string idtracking, string fromSideID, string Token);
        Task<ResultModel<List<TransportTrackingFile>>> GetDetailFotoTrackingMobilSupplierDC(string IdStatus, string IdHeaderSupplier, string idtrackingSupplier, Int32 locationid, string Token);

        Task<ResultModel<byte[]>> GetReportExpeditionDC(string Token, QueryModel<ReportParamExpeditionDC> data);

        Task<ResultModel<byte[]>> GetReportSupplierDC(string Token, QueryModel<ReportParamExpeditionDC> data);

    }
}
