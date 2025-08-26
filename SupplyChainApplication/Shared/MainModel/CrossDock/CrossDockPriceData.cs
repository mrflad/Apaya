using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockPriceData
    {
        public List<CrossDockPrice> CrossDockPriceDetail { get; set; } = new List<CrossDockPrice>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
