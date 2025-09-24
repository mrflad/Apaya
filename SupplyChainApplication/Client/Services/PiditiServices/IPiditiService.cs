using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Services.PiditiServices
{
    public interface IPiditiService
    {
        Task<ResultModel<ReturnMessagePicklist>> InsertHeaderAndDetailPicklist(string token, QueryModel<HeaderDetailPicklistModel> File);

        Task<ResultModel<ReturnMessagePicklist>> InsertHeaderAndDetailPicklistTambahan(string token, QueryModel<HeaderDetailPicklistModel> File);
        Task<ResultModel<ReturnMessagePicklist>> InsertMasterItem(string token, QueryModel<MasterItemModel> File);
        Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataDC(string token, QueryModel<HeaderDetailDataDCModel> File);
        //Task<ResultModel<List<GetDetailDataDC>>> GetDetailPicklist(int idHeaderPicklist);
        Task<ResultModel<List<GetHeaderPicklist>>> GetHeaderPicklist(QueryModel<GetHeaderPicklistModel> data, string Token);

        Task<ResultModel<int?>> GetHeaderPicklistALL(QueryModel<GetHeaderPicklistModel> data, string Token);
        Task<ResultModel<List<HistoryInitialWithStatus>>> GetHistoryInitialWithStatus(QueryModel<KoliDataModel> data, string Token);


        Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(string Token, QueryModel<AGetHeaderPicklistTokoModel> data);

        //Task<ResultModel<List<GetHeaderDataDC>>> GetHeaderDataDC(decimal departureSite);


        //Task<ResultModel<List<GetDetailDataDC>>> GetDetailDataDC(int idHeaderDataDc);

        //Task<ResultModel<List<GetHeaderDataToko>>> GetHeaderDataToko(decimal departureSite);
        //Task<ResultModel<List<GetDetailDataToko>>> GetDetailDataToko(int idHeaderDataToko);

        Task<ResultModel<List<ItemDetailsToko>>> GetItemDetailsToko(QueryModel<ItemDetailsTokoModel> data, string Token);

        //Task<ResultModel<List<ItemDetailsTokoLott>>> GetItemDetailsTokoLott(string token, Int64 barcode, string noKoli);

        Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumber(QueryModel<DetailDataDataDC> data, string Token);

        Task<ResultModel<List<DataByInitialAndItemNo>>> GetDataByInitialAndItemNo(QueryModel<DataByInitialAndItemNoModel> data, string Token);

        Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcode(QueryModel<ItemDetailsModel> data, string Token);

        //Task<ResultModel<List<ItemDetailsLott>>> GetItemLottable2ByBarcode(string token, Int64 barcode, string initials, int DepartureSite);
        Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcodess(QueryModel<NokoliModel> data, string Token);

        Task<ResultModel<byte[]>> GetReconciledDC(QueryModel<KoliDataModel> data, string Token);

        Task<ResultModel<List<ReconciledDC>>> GetReconciledDCHeader(QueryModel<ReconciledDCGet> data, string Token);

        Task<ResultModel<List<ReconciledTokoHeader>>> GetReconciledTokoHeader(QueryModel<ReconciledTokoGet> data, string Token);

        

        
        Task<ResultModel<byte[]>> GetDataByWaveNumber(QueryModel<KoliDataModel> data, string Token);

        Task<ResultModel<byte[]>> GetDataSJKoli(QueryModel<KoliDataModel> data, string Token);


        //Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(string token, string initials, int toSideId, );

        
        Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(QueryModel<KoliDataTokoModel> data, string Token);

        Task<ResultModel<byte[]>> GetInitialByIdHeaderPicklist(QueryModel<KoliDataModel> data, string Token);


        Task<List<LoadData>> LoadData(string token, string waveNumber, int toSideId);


        Task<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>> UpdateDetailDataDCStatus(string token, QueryModel<DetailDataDCStatusUpdateModel> data);

        Task<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>> UpdateRejectDetailDataTokoStatus(string token, QueryModel<UpdateRejectDetailDataTokoStatus> data);


        Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatus(string token, QueryModel<PicklistUpdateModel> data);

        Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatusToko(string token, QueryModel<PicklistUpdateModel> data);

        Task<ResultModel<InitialModel>> GenerateInitial();

        Task<ResultModel<QueryModel<PicklistDetailUpdateModel>>> UpdateAndLogDetailPicklistTotalQty(string token, QueryModel<PicklistDetailUpdateModel> File);


        Task<ResultModel<List<HistoryEditPicklistModel>>> GetHistoryEditPicklistByDetailId(QueryModel<ReconciledDCModel> data, string Token);

        Task<ResultModel<List<HistoryRejectPicklistModel>>> GetHistoryRejectPicklistByDetailId(QueryModel<ReconciledDCModel> data, string Token);

        Task<ResultModel<QueryModel<AllUpdateModelcs>>> UpdatePicklistStatus(string token, QueryModel<AllUpdateModelcs> data);
        Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatus(string token, QueryModel<AllApprovedModelcs> data);


        Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatusToko(string token, QueryModel<AllApprovedModelcs> data);

       



        Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataToko(string token, QueryModel<HeaderDetailDataTokoModelInsert> File);


       

        Task<ResultModel<List<Item>>> GetItemByItemNoMasterItem(QueryModel<ItemModel> data, string Token);

        Task<ResultModel<List<DataScale>>> GetDetailDataDCScale(QueryModel<DataScale> File, string token);

        Task<ResultModel<bool>> InsertDataRekonsileDCScale(QueryModel<DataScale> File, string token);
        Task<ResultModel<bool>> UpdateInternalShimpentScale(QueryModel<DataScale> File, string token);

        Task<ResultModel<bool>> SentDataScale(QueryModel<List<DataScale>> File, string token);

        Task<ResultModel<bool>> UpdateDetailDataDCScale(QueryModel<List<DataScale>> File, string token);
        Task<ResultModel<QueryModel<EditItemName>>> UpdateItemName(string token, QueryModel<EditItemName> data);
        Task<ResultModel<List<NoKoliData>>> GetDataByNoKoli(QueryModel<NoKoliDataModel> data, string Token);
        Task<ResultModel<byte[]>> GetHistoryInitialWithStatusDownload(QueryModel<KoliDataModel> data, string Token);
        Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumberDC(QueryModel<DetailDataDataDC> data, string Token);

        Task<ResultModel<List<GetWavenumberDC>>> GetWavenumberDC(QueryModel<ReconciledDCGet> data, string Token);

        Task<ResultModel<QueryModel<RejectWaveNumberDCModel>>> RejectWaveNumberDCALL(string token, QueryModel<RejectWaveNumberDCModel> data);




        Task<ResultModel<List<SugestBarangRusakToko>>> GetDataSugestBarangRusakToko(QueryModel<DataByBarangRusakTokoSuggest> data, string Token);


        Task<ResultModel<ReturnMessageInsertDC>> InsertSugestBarangRusakToko(string token, QueryModel<HeaderDetailSuggestBarangRusakInsert> File);



        Task<ResultModel<List<GetHeaderBarangBermasalah>>> GetHeaderBarangBermasalahDC(string token, QueryModel<SummaryHeaderBarangBermasalahData> data);

        Task<ResultModel<List<ADetailSuggestBarangRusak>>> GetDetailSuggestBarangRusak(QueryModel<DataSuggestBA> data, string Token);

        Task<ResultModel<List<ADetailSuggestBarangRusak>>> GetDetailSuggestBarangRusakDC(QueryModel<DataSuggestBA> data, string Token);

        Task<ResultModel<byte[]>> GetDetailSuggestBarangRusakDownload(QueryModel<DataSuggestBADownload> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> InsertBarangRusakToko(string token, QueryModel<HeaderDetailBarangRusakTokoInsert> File);


        Task<ResultModel<List<SugestBarangRusakToko>>> SugestBarangRusakTokoPerItem(QueryModel<DataByBarangRusakTokoPeritem> data, string Token);

        Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateReadBarangRusakDC(string token, QueryModel<AllApprovedModelcs> data);

        Task<ResultModel<Root>> SendDocumentData(string token, List<Document> data, string initial);


        Task<ResultModel<List<AddOn>>> GetDataByBarcode(QueryModel<AddOnModelInsert> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataTokoPicklistTampungan(string token, QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan> File);

        Task<ResultModel<QueryModel<EditItemName>>> UpdateShipmentIDToko(string token, QueryModel<EditItemName> data);


        Task<ResultModel<ReturnMessageInsertDC>> SendDataTR(string token, QueryModel<AllHeaderDetailTrackingSendTR> File);

        Task<ResultModel<ReturnMessageInsertDC>> InsertTrackingUser(string token, QueryModel<HeaderDetaiTrackingUserInsert> File);

       

        

        Task<ResultModel<List<GetDetailTrackingUserModel>>> GetDetailTrackingUser(QueryModel<GetDetailTRDC> data, string Token);
        //Task<ResultModel<List<DetailDataBarsakToko>>> GetDetailDataBarsakToko(string token, Int32 ToSideId, string Initial, string ItemNo);

        Task<ResultModel<QueryModel<ApprovedStatusDC>>> UpdateApprovedBarangRusakDC(string token, QueryModel<ApprovedStatusDC> data);

        Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForPicklistToko(QueryModel<GetHeaderPicklistTokoModel> data, string Token);



        Task<ResultModel<List<ItemNoBA>>> GetItemDetailsByNoBANya(QueryModel<NoBaModel> data, string Token);
       
        


        Task<ResultModel<List<GetHeaderTrackingUser>>> GetHeaderTrackingUserDC(QueryModel<GetHeaderPicklistTokoModel> data, string Token);
       
        //Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForPicklistDCSearch(string toSiteId, Int32 pageSize, string initial, string token);
        //Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForPicklistDC(string toSiteId, Int32 pageSize, string token);

        Task<ResultModel<List<GetDetailTrackingUserModel>>> GetDetailTrackingUserDC(QueryModel<GetDetailTRDC> data, string Token);

    

        //Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForTrackingUserTokoSearch(string toSiteId, Int32 pageSize, string initial, string token);
        Task<ResultModel<List<GetHeaderTrackingUser>>> TrackingUser(QueryModel<GetHeaderPicklistTokoModel> data, string Token);
        //Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForTrackingUserTokoNoSearch(string toSiteId, Int32 pageSize, string token);

        Task<ResultModel<byte[]>> GetHeaderSuggestBarsakTokoReport(string Token, QueryModel<BAReportParam> data);
        Task<ResultModel<QueryModel<UpdateTRTracking>>> UpdateTRStatus(string token, QueryModel<UpdateTRTracking> data);
        Task<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>> UpdateRejectItemBarangRusak(string token, QueryModel<RejectItemSuggestBarangRusakDC> data);
        Task<ResultModel<List<GetHeaderBarangBermasalah>>> GetHeaderBarangBermasalah(string token, QueryModel<SummaryHeaderBarangBermasalahData> data);
        Task<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>> UpdateCancelAllBA(string token, QueryModel<RejectItemSuggestBarangRusakDC> data);

        Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderDetailEditBarangRusak(string token, QueryModel<InsertHeaderEditBarangRusakModel> File);
        Task<ResultModel<List<DetailHistoryEditBarangRusakModel>>> GetDetailHistoryEditBarangRusak(QueryModel<GetDetailHistoryEdit> data, string Token);
        Task<ResultModel<QueryModel<GetDetailHistoryEdit>>> SentDataRevisiBarangRusak(string token, QueryModel<GetDetailHistoryEdit> data);


        
        Task<ResultModel<List<GetHeaderBarangBermasalah>>> GetHeaderBarangBermasalahDCSummary(string token, QueryModel<SummaryHeaderBarangBermasalahData> data);
       

        Task<ResultModel<int?>> GetTotalPagesForSuggestBarangRusakDC(string token, QueryModel<SummaryHeaderBarangBermasalahData> data);


        Task<ResultModel<List<ADetailSuggestBarangRusak>>> CancelBarangRusakGetData(QueryModel<GetDetailSuggestBarangBermasalahPerItem> data, string Token);

        Task<ResultModel<ReturnMessageInsertDC>> InsertEditBarangBermasalahReject(string token, QueryModel<InsertHeaderEditBarangRusakModel> File);

        Task<ResultModel<List<DetailHistoryEditBarangRusakModel>>> GetDetailHistoryEditBarangRusakDC(QueryModel<GetDetailHistoryEdit> data, string Token);

        Task<ResultModel<List<TransferRequestStatusDetailModel>>> RequestReportingServiceTransferRequest(QueryModel<GetReportingService> data, string Token);

        Task<ResultModel<int?>> GetTotalPagesForHeaderSuggestBarsakToko(string token, QueryModel<SummaryHeaderBarangBermasalahData> data);
       
        Task<ResultModel<List<ADetailRejectBarangRusak>>> GetDetailHistoryRejectBarangRusak(QueryModel<DataSuggestBA> data, string Token);
        Task<ResultModel<int?>> GetTotalPagesForHeaderPicklistToko(string token, QueryModel<AGetHeaderPicklistTokoModel> data);
        Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistTokoSummary(string Token, QueryModel<AGetHeaderPicklistTokoModel> data);
        Task<ResultModel<int?>> GetTotalPagesForHeaderPicklistTokoSummary(string token, QueryModel<AGetHeaderPicklistTokoModel> data);

        Task<ResultModel<int?>> GetHeaderSuggestBarsakDCSummaryTotalRow(string token, QueryModel<SummaryHeaderBarangBermasalahData> data);

        Task<ResultModel<List<DataNoKoli>>> GetDataIdApproved(QueryModel<DataNoKoliModel> data, string Token);
        Task<ResultModel<List<PiditiAddItem>>> GetDataTambahItemToko(QueryModel<GetItemoNoAddItem> data, string Token);


        Task<ResultModel<ReturnMessageInsertDC>> InsertAddItemBarangRusak(string token, QueryModel<InsertAddItemBarangRusakToko> File);

        Task<ResultModel<byte[]>> GetDatCheckerDC(QueryModel<GetDataCheckerDC> data, string Token);


        Task<ResultModel<ReturnMessageInsertDC>> CheckItemPicklist(string token, QueryModel<CheckHeaderDetailDataDCModel> File);
        Task<ResultModel<byte[]>> GetBarangRusakReportDC(string Token, QueryModel<BAReportParamDC> data);
        Task<ResultModel<ReturnMessageInsertDC>> AGetNoBAExisting(string token, QueryModel<AGetNoBAExistingInsert> File);


        Task<ResultModel<QueryModel<CancelBeritaAcara>>> CancelAllBA(string token, QueryModel<CancelBeritaAcara> data);

        //////////////////////////NEW///////////////////////////////////////////////
        Task<ResultModel<List<AItemDetailsAddNoKoli>>> GetItemDetailsByInitialAddItem(QueryModel<ItemDetailsModel> data, string Token);
        Task<ResultModel<byte[]>> GetDataScaleDC(QueryModel<GetDataCheckerDC> data, string Token);


        Task<ResultModel<List<ANoBA>>> GetNoBA(QueryModel<ANoBAParam> data, string Token);

        Task<ResultModel<List<ADetailNoBA>>> GetDataDetailNoBA(QueryModel<ADetailNoBAParam> data, string Token);

        Task<ResultModel<Root>> SendAutoTR(string token, List<Document> data);


        Task<ResultModel<List<ADetailItemAutoTR>>> GetDetailAutoTRItem(QueryModel<DataSuggestBA> data, string Token);

        Task<ResultModel<Root>> SendAutoTRAgain(string token, List<Document> data);


        //Task<ResultModel<ReturnMessageInsertDC>> InsertSugestBarangRusakTokoAutoTR(string token, QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> File);

        Task<ResultModel<List<DetailDataInsertReturn>>> InsertSugestBarangRusakTokoAutoTR(QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> data, string Token);
        Task<ResultModel<List<AGetReportSentTRList>>> GetReportSentTR(QueryModel<DataSuggestBA> data, string Token);

        Task<ResultModel<List<ADetailSuggestBarangRusakAutoTR>>> GetDetailSuggestBarangRusakAutoTR(QueryModel<DataSuggestBA> data, string Token);


    }
}
