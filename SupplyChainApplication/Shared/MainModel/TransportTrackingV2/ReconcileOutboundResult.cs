using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class ReconcileOutboundResult
    {
        public int StartDataRow { get; set; }
        public int JumlahShipmentIdExcel { get; set; }
        public int JumlahShipmentIdModel { get; set; }
        public int JumlahShipmentIdCLOP { get; set; }
        public int JumlahTRCLOP { get; set; }
        public string Match { get; set; } = "0";
        public int JumlahDataCLOP { get; set; }
        public int JumlahDataTidakCLOP { get; set; }

        public List<ReturnHasilClop> DataCLOP { get; set; } = new();
        public List<ReturnHasilTidakClop> DataTidakCLOP { get; set; } = new();

        public List<string> ReconciledShipmentIds { get; set; } = new();
    }

}
