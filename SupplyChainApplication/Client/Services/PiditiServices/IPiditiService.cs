using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;

namespace SupplyChainApplication.Client.Services.PiditiServices
{
    public interface IPiditiService
    {
        Task<ResultModel<QueryModel<HeaderDetailPicklistModel>>> InsertHeaderAndDetailPicklist(QueryModel<HeaderDetailPicklistModel> File);

        Task<ResultModel<QueryModel<HeaderDetailPicklistModel>>> InsertHeaderAndDetailPicklistTambahan(QueryModel<HeaderDetailPicklistModel> File);
        Task<ResultModel<QueryModel<HeaderDetailDataDCModel>>> InsertHeaderAndDetailDataDC(QueryModel<HeaderDetailDataDCModel> File);
        Task<ResultModel<List<GetDetailDataDC>>> GetDetailPicklist(int idHeaderPicklist);
        Task<ResultModel<List<GetHeaderPicklist>>> GetHeaderPicklist(Int16 departureSite);
        Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(decimal toSiteId);
        Task<ResultModel<List<GetHeaderDataDC>>> GetHeaderDataDC(decimal departureSite);
        Task<ResultModel<List<GetDetailDataDC>>> GetDetailDataDC(int idHeaderDataDc);

        Task<ResultModel<List<GetHeaderDataToko>>> GetHeaderDataToko(decimal departureSite);
        Task<ResultModel<List<GetDetailDataToko>>> GetDetailDataToko(int idHeaderDataToko);

        Task<ResultModel<List<ItemDetailsToko>>> GetItemDetailsToko(Int64 barcode, string noKoli);

        Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumber(decimal itemNo, string initials);

        Task<ResultModel<List<DataByInitialAndItemNo>>> GetDataByInitialAndItemNo(decimal itemNo, string initials);

        Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcode(Int64 barcode, string initials);
        
        Task<ResultModel<byte[]>> GetReconciledDC(string departureSite, string WaveNumbers);

        Task<ResultModel<List<ReconciledDC>>> GetReconciledDCHeader(string departureSite, string initials);


        Task<ResultModel<List<ReconciledTokoHeader>>> GetReconciledTokoHeader(string toSiteId, string waveNumbers);

        Task<ResultModel<byte[]>> GetDataByWaveNumber(string initials);


        Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(string initials, string noKolis);

        Task<ResultModel<byte[]>> GetInitialByIdHeaderPicklist(int idHeaderPicklist);


        Task<List<LoadData>> LoadData(string waveNumber);


        Task<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>> UpdateDetailDataDCStatus(QueryModel<DetailDataDCStatusUpdateModel> data);

        Task<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>> UpdateRejectDetailDataTokoStatus(QueryModel<UpdateRejectDetailDataTokoStatus> data);


        Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatus(QueryModel<PicklistUpdateModel> data);

        Task<ResultModel<InitialModel>> GenerateInitial();

        Task<ResultModel<QueryModel<PicklistDetailUpdateModel>>> UpdateAndLogDetailPicklistTotalQty(QueryModel<PicklistDetailUpdateModel> File);


        Task<ResultModel<List<HistoryEditPicklistModel>>> GetHistoryEditPicklistByDetailId(int idDetailPicklist);

        Task<ResultModel<List<HistoryRejectPicklistModel>>> GetHistoryRejectPicklistByDetailId(int idDetailPicklist);

        Task<ResultModel<QueryModel<AllUpdateModelcs>>> UpdatePicklistStatus(QueryModel<AllUpdateModelcs> data);
        Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatus(QueryModel<AllApprovedModelcs> data);

        Task<ResultModel<List<DataNoKoli>>> GetDataNoKoli(string initials);

        Task<ResultModel<QueryModel<HeaderDetailDataTokoModelInsert>>> InsertHeaderAndDetailDataToko(QueryModel<HeaderDetailDataTokoModelInsert> File);

    }
}
