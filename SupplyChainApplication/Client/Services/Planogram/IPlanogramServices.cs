using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.MainModel.Planogram;

namespace SupplyChainApplication.Client.Services.Planogram
{
    public interface IPlanogramServices
    {
        #region Insert
        //Task<ResultModel<QueryModel<CrossDockHeaderData>>> InsertCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<QueryModel<CrossDockInbondDetailData>>> InsertCrossDockInbondDetail(string token, QueryModel<CrossDockInbondDetailData> data);
        //Task<ResultModel<QueryModel<CrossDockOutbondDetailData>>> InsertCrossDockOutbondDetail(string token, QueryModel<CrossDockOutbondDetailData> data);
        //Task<ResultModel<QueryModel<CrossDockHeaderTransitData>>> InsertCrossDockTransitInbondDetail(string token, QueryModel<CrossDockHeaderTransitData> data);
        //Task<ResultModel<QueryModel<CrossDockHeaderTransitData>>> InsertCrossDockTransitOutbondDetail(string token, QueryModel<CrossDockHeaderTransitData> data);

        #endregion

        #region Update

        //Task<ResultModel<QueryModel<CrossDockHeaderData>>> UpdateCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data);

        //Task<ResultModel<QueryModel<CrossDockInbondDetailData>>> UpdateCrossDockInbondDetail(string token, QueryModel<CrossDockInbondDetailData> data);

        //Task<ResultModel<QueryModel<CrossDockOutbondDetailData>>> UpdateCrossDockOutbondDetail(string token, QueryModel<CrossDockOutbondDetailData> data);

        //Task<ResultModel<QueryModel<CrossDockHeaderDelivery>>> UpdateCrossDockHeaderDelivery(string token, QueryModel<CrossDockHeaderDelivery> data);

        //Task<ResultModel<QueryModel<CrossDockHeaderData>>> UpdateCrossDockHeaderTransit(string token, QueryModel<CrossDockHeaderData> data);

        //Task<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>> UpdateCrossDockHeaderDeliveryTransit(string token, QueryModel<CrossDockHeaderDeliveryTransit> data);

        //Task<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>> UpdateCrossDockInbondDetailTransit(string token, QueryModel<CrossDockHeaderDeliveryTransit> data);

        //Task<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>> UpdateCrossDockOutbondDetailTransit(string token, QueryModel<CrossDockHeaderDeliveryTransit> data);

        //Task<ResultModel<QueryModel<CrossDockInbondDetailData>>> UpdateCrossDockKoliInbond(string token, QueryModel<CrossDockInbondDetailData> dataDetail);
        //Task<ResultModel<QueryModel<CrossDockVendor>>> UpdateCrossDockVendor(string token, QueryModel<CrossDockVendor> dataDetail);
        //Task<ResultModel<QueryModel<CrossDockHeaderData>>> UpdateVendorCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data);
        #endregion

        #region Get

        //Task<ResultModel<List<CrossDockHeader>>> GetCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<int?>> GetCrossDockHeaderTotalRow(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<List<CrossDockHeader>>> GetCrossDockHeaderTransit(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<int?>> GetCrossDockHeaderTransitTotalRow(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<CrossDockHeader>> GetCrossDockHeaderId(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<CrossDockHeader>> GetCrossDockHeaderIdCode(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<List<CrossDockHeaderTR>>> GetCrossDockHeaderTR(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<List<CrossDockHeaderTracking>>> GetCrossDockHeaderTracking(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<List<CrossDockInbondDetail>>> GetCrossDockInbondDetail(string token, QueryModel<CrossDockInbondDetail> data);
        //Task<ResultModel<List<CrossDockInbondDetail>>> GetCrossDockInbondDetailNoKoli(string token, QueryModel<CrossDockInbondDetail> data);
        //Task<ResultModel<List<CrossDockTypeFile>>> GetCrossDockInbondDetailFile(string token, QueryModel<CrossDockInbondDetail> data);
        //Task<ResultModel<List<CrossDockTypeFile>>> GetCrossDockOutbondDetailFile(string token, QueryModel<CrossDockOutbondDetail> data);
        //Task<ResultModel<List<CrossDockTrackingFile>>> GetCrossDockAllFiles(string token, QueryModel<CrossDockHeader> data);
        //Task<ResultModel<CrossDockTypeFile>> GetCrossDockDownloadFile(string token, QueryModel<CrossDockTypeFile> data);
        //Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockOutbondDetail(string token, QueryModel<CrossDockOutbondDetail> data);
        //Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockOutbondDetailByCrossDockID(string token, QueryModel<CrossDockInbondDetail> data);
        //Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockTransitInbondDetailByCrossDockID(string token, QueryModel<CrossDockInbondDetail> data);
        //Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockTransitOutbondDetailByCrossDockID(string token, QueryModel<CrossDockInbondDetail> data);
        //Task<ResultModel<List<CrossDockVendor>>> GetCrossDockVendor(string token);
        //Task<ResultModel<CrossDockPrice>> GetCrossDockPrice(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<List<CrossDockHeaderTR>>> GetDataDOWithValue(string token, QueryModel<CrossDockLMData> data);
        //Task<ResultModel<List<CrossDockHeader>>> GetCrossDockSummary(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<int?>> GetCrossDockSummaryTotalRow(string token, QueryModel<CrossDockHeaderData> data);
        //Task<ResultModel<byte[]>> GetCrossDockData(string token, QueryModel<CrossDockHeaderData> data);

        Task<ResultModel<List<PlanogramModel>>> PlanogramGetData(string token, QueryModel<PlanogramData> data); //[CrossDock].[GetCrossDockVendorDetail]
        Task<ResultModel<int?>> PlanogramGetDataTotalRow(string token, QueryModel<PlanogramData> data); // [GetCrossDockVendorDetailTotalRow]

        Task<ResultModel<List<PlanogramModel>>> PlanogramRepsysGetData(string token, QueryModel<PlanogramData> data); //[CrossDock].[GetCrossDockVendorDetail]
        Task<ResultModel<int?>> PlanogramRepsysGetDataTotalRow(string token, QueryModel<PlanogramData> data); // [GetCrossDockVendorDetailTotalRow]
        Task<ResultModel<List<PlanogramDataCount>>> PlanogramCount(string token);
        Task<ResultModel<List<PlanogramRepsysDataCount>>> PlanogramRepsysCount(string token);

        Task<ResultModel<byte[]>> PlanogramDownload(QueryModel<PlanogramDownload> data, string Token);
        Task<ResultModel<byte[]>> PlanogramRepsysDownload(QueryModel<PlanogramDownload> data, string Token);
        Task<ResultModel<List<PlanogramFailed>>> PlanogramGetFailedFiles(string token, QueryModel<PlanogramFailed> data);
        #endregion

        #region Download
        //Task<ResultModel<byte[]>> CrossDockDownloadReportYear(string token, QueryModel<reqCrossDockDownloadReportYear> data);



        //Task<ResultModel<List<CrossDockVendor>>> GetCrossDockVendorData(string token, QueryModel<CrossDockVendorData> data); //[CrossDock].[GetCrossDockVendorDetail]
        //Task<ResultModel<int?>> GetCrossDockVendorTotalRow(string token, QueryModel<CrossDockVendorData> data); // [GetCrossDockVendorDetailTotalRow]

        #endregion
    }
}
