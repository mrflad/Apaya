using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class SaveSelesaiBongkarParam
    {
        public string InboundId { get; set; }


        public string locationID { get; set; }

        public int RTG { get; set; }

        public string Checker { get; set; }

        public string Operator { get; set; }

        public string Note { get; set; }
    }
}
