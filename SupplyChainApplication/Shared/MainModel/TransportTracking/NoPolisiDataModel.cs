using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class NoPolisiDataModel
    {
        public string NoPolisi { get; set; }
        public string Type { get; set; }
        public string Brand { get; set; }
        public string FromSite { get; set; }
        public string Condition { get; set; } = string.Empty;
    }
}
