using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.BIStockSales
{
    public class BIStockSalesDownloadRequest
    {
        public LocationResp Location { get; set; } = new LocationResp();
        public BIStockSalesDownload Data { get; set; } = new BIStockSalesDownload();
    }
}
