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

        Task<ResultModel<List<HistoryInitialWithStatus>>> GetHistoryInitialWithStatus(QueryModel<KoliDataModel> data, string Token);


        Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(QueryModel<GetHeaderPicklistTokoModel> data, string Token);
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

        Task<ResultModel<List<DataNoKoli>>> GetDataNoKoli(QueryModel<DataNoKoliModel> data, string Token);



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

    }
}
