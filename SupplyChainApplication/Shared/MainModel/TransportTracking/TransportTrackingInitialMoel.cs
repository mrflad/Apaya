using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class TransportTrackingInitialMoel
    {
        public SentSuggestExpedition SentScanLPDC { get; set; } = new SentSuggestExpedition();
        public List<SentInitial> TransportTrackingInitial { get; set; } = new List<SentInitial>();
    }

}
