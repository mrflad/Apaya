using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class SaveUpdateAntrianDCParam
    {
        public string OutbondId { get; set; }

        public string Comment { get; set; } = string.Empty;

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();


        public string locationID { get; set; }


    }
}
