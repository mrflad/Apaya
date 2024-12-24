using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class SentScanLPDCCancel
    {
        public string IdHeaderLPDC { get; set; }
        public string Reason { get; set; } = string.Empty;


    }
}
