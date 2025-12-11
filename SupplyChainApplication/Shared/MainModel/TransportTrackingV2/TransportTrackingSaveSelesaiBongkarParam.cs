using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class TransportTrackingSaveSelesaiBongkarParam
    {
        public SaveSelesaiBongkarParam SaveProsesBongkarParameter { get; set; } = new SaveSelesaiBongkarParam();


        public List<TransportTrackingTypeFileDC> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFileDC>();

    }
}
