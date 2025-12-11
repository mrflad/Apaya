using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class IsiDetailDataMOD
    {

        public string OutbondId { get; set; }
        public string Nopol { get; set; }
        public string Type { get; set; }
        public string Jenis { get; set; }
        public string DriverName { get; set; }
        public string Expedisi { get; set; }
        public string NoAntrian { get; set; }

        public int IdStatus { get; set; }


    }
}
