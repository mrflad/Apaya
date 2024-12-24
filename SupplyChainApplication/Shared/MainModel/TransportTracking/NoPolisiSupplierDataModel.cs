using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class NoPolisiSupplierDataModel
    {
        public string NamaSupplier { get; set; }
        public string Plat_Nomor { get; set; }
        public string IdHeaderSupplier { get; set; }
        public string Nama_Status { get; set; }
      
        public string Id_Status { get; set; }
        public string IdTrackingSupplier { get; set; }
        public string AuditDateTime { get; set; }

    }
}
