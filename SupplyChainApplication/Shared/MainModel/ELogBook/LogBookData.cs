namespace SupplyChainApplication.Shared.MainModel.ELogBook
{
    public class LogBookData
    {
        public LogBook LogBook { get; set; } = new LogBook();
        public List<LogBookFile> LogBookFile { get; set; } = new List<LogBookFile>();
    }
}
