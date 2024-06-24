using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderTrackingUser
    {
        public int? IdHeaderTrackingUser { get; set; }
        public string store { get; set; }
        public string externalDocumentNo { get; set; }
        public string AuditUsername { get; set; }
        public string AuditDateTime { get; set; }
        public string AuditActivity { get; set; }
    }
}
