using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ELogBook;

namespace SupplyChainApplication.Client.Services.ElogBookServices
{
    public interface IELogBookServices
    {
        Task<ResultModel<List<CategoryDetail>>> GetCategoryDetail(string IdCategoryHeader, string Area, string Token);
        Task<ResultModel<List<CategoryHeader>>> GetCategoryHeader(string IdType, string Area, string Token);
        Task<ResultModel<SiteArea>> GetLogBookSiteArea(string IdSite, string Token);
        Task<ResultModel<List<SiteArea>>> GetLogBookSite(string Token);
        Task<ResultModel<List<Division>>> GetDivision(string IdEventOption, string Token);
        Task<ResultModel<List<InformationSource>>> GetInformationSource(string Token);
        Task<ResultModel<List<SupplyChainApplication.Shared.MainModel.ELogBook.Location>>> GetLocation(string Area, string Token);
        Task<ResultModel<List<Position>>> GetPosition(string IdEventOption, string Token);
        Task<ResultModel<List<TypeData>>> GetType(string Token);
        Task<ResultModel<List<Status>>> GetLogBookStatus(string Token);
        Task<ResultModel<List<int>>> GetLogBookYear(string IdSite, string Token);
        Task<ResultModel<List<EventOption>>> GetEventOption(string Token);
        Task<ResultModel<List<LogBook>>> GetLogBook(QueryModel<LogBookPagingFilter> data, string Token);
        Task<ResultModel<List<LogBook>>> GetLogBookDashboard(QueryModel<LogBookPagingFilter> data, string Token);
        Task<ResultModel<int?>> GetLogBookTotalRow(QueryModel<LogBookPagingFilter> data, string Token);
        Task<ResultModel<List<LogBook>>> GetLogBookALL(QueryModel<LogBookPagingFilter> data, string Token);
        Task<ResultModel<int?>> GetLogBookALLTotalRow(QueryModel<LogBookPagingFilter> data, string Token);
        Task<ResultModel<LogBookData>> GetLogBookDetail(string IdSite, string Id, string Token);
        Task<ResultModel<List<LogBookTracking>>> GetLogBookTracking(string IdSite, string Id, string Token);
        Task<ResultModel<LogBookFile>> GetLogBookFile(string IdSite, string Id, string Token);
        Task<ResultModel<QueryModel<LogBookData>>> InsertLogBook(QueryModel<LogBookData> data, string Token);
        Task<ResultModel<QueryModel<LogBook>>> UpdateLogBookClosed(QueryModel<LogBook> data, string Token);
        Task<ResultModel<QueryModel<LogBook>>> UpdateLogBookRejected(QueryModel<LogBook> data, string Token);
        Task<ResultModel<byte[]>> GetLogBookExport(QueryModel<LogBook> data, string Token);
        Task<ResultModel<byte[]>> GetLogBookExportALL(QueryModel<LogBook> data, string Token);

    }
}
