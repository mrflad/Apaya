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
        Task<ResultModel<List<GetDetailDataDC>>> GetDetailPicklist(int idHeaderPicklist);
        Task<ResultModel<List<GetHeaderPicklist>>> GetHeaderPicklist(string token, Int32 departureSite);

        Task<ResultModel<List<HistoryInitialWithStatus>>> GetHistoryInitialWithStatus(string token, string initial);
        Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(string idstatus, string toSiteId, string token);
        Task<ResultModel<List<GetHeaderDataDC>>> GetHeaderDataDC(decimal departureSite);

     
        Task<ResultModel<List<GetDetailDataDC>>> GetDetailDataDC(int idHeaderDataDc);

        Task<ResultModel<List<GetHeaderDataToko>>> GetHeaderDataToko(decimal departureSite);
        Task<ResultModel<List<GetDetailDataToko>>> GetDetailDataToko(int idHeaderDataToko);

        Task<ResultModel<List<ItemDetailsToko>>> GetItemDetailsToko(string token, Int64 barcode, string noKoli);

        Task<ResultModel<List<ItemDetailsTokoLott>>> GetItemDetailsTokoLott(string token, Int64 barcode, string noKoli);

        Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumber(string token, decimal itemNo, string initials, Int32 IdSite, string lotts);

        Task<ResultModel<List<DataByInitialAndItemNo>>> GetDataByInitialAndItemNo(string token, string initials, string itemNo, string tosideid, string lottaw);

        Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcode(string token, Int64 barcode, string initials, int DepartureSite);

        Task<ResultModel<List<ItemDetailsLott>>> GetItemLottable2ByBarcode(string token, Int64 barcode, string initials, int DepartureSite);
        Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcodess(string token, Int32 IdSite);

		Task<ResultModel<byte[]>> GetReconciledDC(string token, string departureSite, string initials);

        Task<ResultModel<List<ReconciledDC>>> GetReconciledDCHeader(string token, string departureSite, string initials);


        Task<ResultModel<List<ReconciledTokoHeader>>> GetReconciledTokoHeader(string token, string toSiteId, string initials);

        Task<ResultModel<byte[]>> GetDataByWaveNumber(string token, int toSideId, string initials);

        Task<ResultModel<byte[]>> GetDataSJKoli(string token, string initials, int departurSite);


        //Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(string token, string initials, int toSideId, );

        Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(string token, string initials, int toSideId, string noKolis);

        Task<ResultModel<byte[]>> GetInitialByIdHeaderPicklist(string token, string initial, int toSideId);


        Task<List<LoadData>> LoadData(string token, string waveNumber, int toSideId);


        Task<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>> UpdateDetailDataDCStatus(string token, QueryModel<DetailDataDCStatusUpdateModel> data);

        Task<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>> UpdateRejectDetailDataTokoStatus(string token, QueryModel<UpdateRejectDetailDataTokoStatus> data);


        Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatus(string token, QueryModel<PicklistUpdateModel> data);

        Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatusToko(string token, QueryModel<PicklistUpdateModel> data);

        Task<ResultModel<InitialModel>> GenerateInitial();

        Task<ResultModel<QueryModel<PicklistDetailUpdateModel>>> UpdateAndLogDetailPicklistTotalQty(string token, QueryModel<PicklistDetailUpdateModel> File);


        Task<ResultModel<List<HistoryEditPicklistModel>>> GetHistoryEditPicklistByDetailId(string token, int idDetailPicklist);

        Task<ResultModel<List<HistoryRejectPicklistModel>>> GetHistoryRejectPicklistByDetailId(string token, int idDetailPicklist);

        Task<ResultModel<QueryModel<AllUpdateModelcs>>> UpdatePicklistStatus(string token, QueryModel<AllUpdateModelcs> data);
        Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatus(string token, QueryModel<AllApprovedModelcs> data);


        Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatusToko(string token, QueryModel<AllApprovedModelcs> data);

        Task<ResultModel<List<DataNoKoli>>> GetDataNoKoli(string initials, Int32 toSideId);


      
        Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataToko(string token, QueryModel<HeaderDetailDataTokoModelInsert> File);

        Task<ResultModel<List<Item>>> GetItemByItemNoMasterItem(string token, string itemNo);

        Task<ResultModel<List<DataScale>>> GetDetailDataDCScale(QueryModel<DataScale> File, string token);

        Task<ResultModel<bool>> InsertDataRekonsileDCScale(QueryModel<DataScale> File, string token);

        Task<ResultModel<bool>> SentDataScale(QueryModel<List<DataScale>> File, string token);

        Task<ResultModel<bool>> UpdateDetailDataDCScale(QueryModel<List<DataScale>> File, string token);
        Task<ResultModel<QueryModel<EditItemName>>> UpdateItemName(string token, QueryModel<EditItemName> data);
        Task<ResultModel<List<NoKoliData>>> GetDataByNoKoli(string token, string noKoli);
        Task<ResultModel<byte[]>> GetHistoryInitialWithStatusDownload(string token, string initials);
        Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumberDC(string token, decimal itemNo, string initials, Int32 IdSite, string lottabel2);

    }
}
