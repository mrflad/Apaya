using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class TransportTrackingSentSelesaiMuatParam
    {
        public SentDataSelesaiMuatParam SentDataSelesaiMuat { get; set; } = new SentDataSelesaiMuatParam();

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();
        public List<SentSJKoliV2> TransportTrackingNoSJKoliV2 { get; set; } = new List<SentSJKoliV2>();
        public List<SentNoKoliSelesaiMuatV2> TransportTrackingNoKoliV2 { get; set; } = new List<SentNoKoliSelesaiMuatV2>();
        public List<TransportTrackingTypeFileDC> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFileDC>();

        public List<SentOutstandingV2> TransportTrackingOutStandingV2 { get; set; } = new List<SentOutstandingV2>();
    }
}
