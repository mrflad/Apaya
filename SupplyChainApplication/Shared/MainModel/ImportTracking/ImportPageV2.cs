using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class ImportPageV2
    {
        public int fuelStockPageActive { get; set; } = 0;
        public int? fuelStockNumberofPages { get; set; } = 0;
        public List<fundReturnFilterValue> advanceFilter { get; set; } = new();
        public string advanceFilterOperandi { get; set; } = string.Empty;
        public int fundReturnPageActive { get; set; } = 0;
        public bool isAdvancedFilterActive { get; set; } = false;
        public string pageActive { get; set; } = string.Empty;

    }

    public class fundReturnFilterValue
    {
        public string type { get; set; } = string.Empty;
        public string value { get; set; } = string.Empty;
    }
}
