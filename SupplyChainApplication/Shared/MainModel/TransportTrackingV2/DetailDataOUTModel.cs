using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTrackingV2
{
    public class DetailDataOUTModel
    {
        public string Nopol { get; set; }
        public string Type { get; set; }
        public string Jenis { get; set; }
        public string DriverName { get; set; }
        public string Expedisi { get; set; }

        public string StatusName { get; set; }

        public string SafetyChecklist { get; set; }
        public string RTG { get; set; }
        public string Checker { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }

      
        public string JumlahTR { get; set; }
        public string QtyLD { get; set; }
        public string JumlahPalet { get; set; }
        public string JumlahKoli { get; set; }
        public string JumlahBoxKoli { get; set; }
        public string ToSiteName { get; set; }

    }
}
