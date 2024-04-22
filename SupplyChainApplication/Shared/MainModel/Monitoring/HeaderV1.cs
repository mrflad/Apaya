using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class HeaderV1
    {
        public int Id { get; set; }
        public string IdCode { get; set; }
        public string Email { get; set; }
        public string EmailTo { get; set; }
        public int StatusRead { get; set; }
        public int New { get; set; }
        public int Feedback { get; set; }
        public int FeedbackIc { get; set; }
        public DateTime AuditDatetime { get; set; }
        public string Status { get; set; }
        public string Category { get; set; }
    }
}
