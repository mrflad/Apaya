namespace SupplyChainApplication.Shared.MainModel.ELogBook
{
    public class LogBookPagingFilter
    {
        public int IdSite { get; set; } = 0;
        public int IdStatus { get; set; } = 0;
        public int PageNumber { get; set; } = 1;
        public string Filter { get; set; } = string.Empty;
        public int Year { get; set; } = 0;
    }
}
