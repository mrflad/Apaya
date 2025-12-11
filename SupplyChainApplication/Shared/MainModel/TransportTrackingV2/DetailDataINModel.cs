using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class DetailDataINModel
    {
        public string Nopol { get; set; }
        public string Type { get; set; }
        public string DriverName { get; set; }
        public string Expedisi { get; set; }

        public string StatusName { get; set; }
        public string RTG { get; set; }
        public string Checker { get; set; }

        public string Operator { get; set; }


    }
}
