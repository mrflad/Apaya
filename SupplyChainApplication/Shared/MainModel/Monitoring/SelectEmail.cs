using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class SelectEmail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string EmailName { get; set; }
        public string CategoryName { get; set; }
        public string DivisionName { get; set; }
        public string AuditUsername { get; set; }
        public DateTime AuditDatetime { get; set; }
        public char AuditActivity { get; set; }
        public bool Selected { get; set; } = false;
    }
}
