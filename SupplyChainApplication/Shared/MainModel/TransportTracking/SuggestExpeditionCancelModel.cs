using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class SuggestExpeditionCancelModel
    {

        public string TransporterName { get; set; }
        public string Plat_Nomor { get; set; }
        public string Type { get; set; }
        public string Jenis_Kendaraan { get; set; }
        public string ToSideId { get; set; }
    }
}
