using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class DetailTrackingMobil
    {
        public string IdHeaderLPDC { get; set; }
        public string TransporterName { get; set; }
        public string Plat_Nomor { get; set; }
        public string Type { get; set; }
        public string Initial { get; set; }
        public string InitialCancel { get; set; }
        public string Id_Tracking { get; set; }
        public string Nama_Status { get; set; }
        public string ToSideId { get; set; }
        public string FromSiteID { get; set; }
        public string Nomor_LD { get; set; }
        public string AuditDateTime { get; set; }
        public string IdStatus { get; set; }
        public int SequenceNumber { get; set; }

    }
}
