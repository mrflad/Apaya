using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.BIStockSales
{
    public class BIStockSalesData
    {
        

        public List<BIStockSalesModel> BIStockSalesDetail { get; set; } = new List<BIStockSalesModel>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
        public string PeriodStart { get; set; }
        public string PeriodEnd { get; set; }
    }
}
