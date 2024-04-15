using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class GetMasterStatus
    {
        public int IdStatus { get; set; }
        public string StatusName { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDatetime { get; set; }
        public char AuditActivity { get; set; }
    }
}
