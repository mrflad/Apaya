using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class TransportTrackingDataImage
    {
        public DetailFileTransportTrackingModel DetailFileTransportTrackingModel { get; set; } = new DetailFileTransportTrackingModel();
        public List<TransportTrackingFile> TransportTrackingFileImage { get; set; } = new List<TransportTrackingFile>();
    }
}
