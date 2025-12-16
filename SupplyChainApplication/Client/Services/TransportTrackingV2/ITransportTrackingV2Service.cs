using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Client.Services.TransportTrackingV2
{
   
        public interface ITransportTrackingV2Service
        {
            Task<ResultModel<List<AGetTypeTruckModel>>> GetTypeKendaraan(QueryModel<GetParameterFromSite> data, string Token);
            Task<ResultModel<List<NoPolisiCekList>>> GetCekNoPolisiDC(QueryModel<NoPolisiCekModel> data, string Token);
            Task<ResultModel<QueryModel<ASentDataMasukDCParameter>>> SaveSentListArrivalDC(string token, QueryModel<ASentDataMasukDCParameter> data);

            Task<ResultModel<List<GetDataAntrianMobil>>> GetAntrianMobil(string Token, QueryModel<AGetTrackingMobilModel> data);
            Task<ResultModel<int?>> GetAntrianMobilTotalRow(string token, QueryModel<AGetTrackingMobilModel> data);

            Task<List<DailyDelivery>> DailyDeliveryCekLMV2(QueryModel<DailyDeliveryModelQuery> data, string Token);

        

        Task<ResultModel<ReturnMessageAntrian>> CekNopolOutboundV2(string token, QueryModel<CekNopolAntrian> File);
        Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataProsesMuatV2(string token, QueryModel<TransportTrackingDetailParam> File);

        Task<ResultModel<ReturnMessageCekLM>> CekNopolLMV2(string token, QueryModel<TransportTrackingNoPolisiParam> File);

        Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataSelesaiMuatV2(string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File);

        Task<ResultModel<List<IsiNoPolLM>>> GetNopolLM(QueryModel<ParameterNoLM> data, string Token);

        Task<ResultModel<ReconcileOutboundResult>> ReconcileOutboundDataSelesaiMuatV2(string token, QueryModel<ParameterSelesaiMuat> File);
        Task<ResultModel<ReturnMessageInsertDC>> SentUpdateDataAntrian(QueryModel<SaveUpdateAntrianDCParam> File, string token);

        Task<ResultModel<List<IsiDataMOD>>> GetDataModApproved(QueryModel<GetDataMODParam> data, string Token);
        Task<ResultModel<List<IsiDetailDataMOD>>> GetDetailDataModApproved(QueryModel<GetDataMODParam> data, string Token);
        Task<ResultModel<ReturnMessageInsertDC>> UpdateApprovedMOD(string token, QueryModel<UpdateApprovedMODParam> File);

        Task<List<DailyDelivery>> DailyDeliveryCekLMMultiDropV2(QueryModel<DailyDeliveryMultiDropModelQuery> data, string Token);


        Task<ResultModel<ReturnMessageAntrian>> GetDataKeluarDC(string token, QueryModel<ParameterNoLM> File);

        Task<ResultModel<ReturnMessageInsertDC>> SentInsertKeluarDC(QueryModel<SaveUpdateAntrianDCParam> File, string token);
        Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataProsesMuatMultiDropV2(string token, QueryModel<TransportTrackingMultiDropParam> File);

        Task<ResultModel<ReturnMessageAntrian>> GetDataStore(string token, QueryModel<TransportTrackingSentDataTokoParam> File);

        Task<ResultModel<ReturnMessageInsertDC>> SentInsertMasukToko(QueryModel<TransportTrackingSaveMasukTokoParam> File, string token);

        Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataSelesaiMuatAwalV2(string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File);


        Task<ResultModel<ReturnMessageInsertDC>> SentInsertSelesaiBongkarToko(QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam> File, string token);

        Task<ResultModel<ReturnMessageAntrian>> GetNopolInbound(QueryModel<SentDataProsesBongkarInbound> data, string Token);
        Task<ResultModel<ReturnMessageInsertDC>> SentInsertSelesaiBongkarInbound(QueryModel<TransportTrackingSaveSelesaiBongkarParam> File, string token);

        Task<ResultModel<ReturnMessageInsertDC>> SentInsertKeluarDCInbound(QueryModel<SaveInsertKeluarDCInboundParam> File, string token);
        Task<ResultModel<List<GetDataAntrianMobil>>> GetAntrianMobilInbound(string Token, QueryModel<AGetTrackingMobilModel> data);

        Task<ResultModel<int?>> GetAntrianMobilInboundTotalRow(string token, QueryModel<AGetTrackingMobilModel> data);
        Task<ResultModel<List<DetailDataINModel>>> GetDetailTrackingMobilDCSupplierIN(QueryModel<DetailTrackingMobilINModel> data, string Token);

        Task<ResultModel<List<TransportTrackingFileIN>>> GetDetailFotoTrackingMobilDCIN(string InboundId, Int32 locationid, string Token);
        Task<ResultModel<List<DetailDataOUTModel>>> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilINModel> data, string Token);
        Task<ResultModel<List<TransportTrackingFileIN>>> GetDetailFotoTrackingMobilDCOUT(string OutbondId, Int32 locationid, string Token);
        Task<ResultModel<byte[]>> GetDataReportMobilDC(QueryModel<GetDataTrackingParam> data, string Token);
    }
}
