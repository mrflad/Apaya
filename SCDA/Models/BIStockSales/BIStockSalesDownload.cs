namespace SCDA.Models.BIStockSales
{
    public class BIStockSalesDownload
    {
        public BIStockSalesParam BIStockSalesDownloadData { get; set; } = new BIStockSalesParam();

        public List<BIStockSalesDownloadModel> BIStockSalesDownloadDataDetail { get; set; } = new List<BIStockSalesDownloadModel>();

    }
}
