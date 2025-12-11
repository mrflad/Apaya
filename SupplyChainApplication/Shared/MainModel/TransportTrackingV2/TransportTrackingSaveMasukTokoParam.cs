using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class TransportTrackingSaveMasukTokoParam
    {
        public SaveMasukTokoParam SaveMasukTokoParameter { get; set; } = new SaveMasukTokoParam();

        public List<SentLoadingManifestV2> TransportTrackingLoadingManifestV2 { get; set; } = new List<SentLoadingManifestV2>();

    }
}
