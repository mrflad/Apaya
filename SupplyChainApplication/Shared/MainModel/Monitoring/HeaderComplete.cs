using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class HeaderComplete
    {
        public int Id { get; set; }
        public string IdCode { get; set; }
        public string Email { get; set; }
        public string EmailTo { get; set; }
        public int StatusRead { get; set; }
        public DateTime AuditDatetime { get; set; }
    }
}
