using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class PicklistDetailUpdateModel
    {
        public int IdDetailPicklist { get; set; }
        public decimal NewTotalQty { get; set; }
        public string Reasonnya { get; set; }
        public string AuditUsername { get; set; }
        public char AuditActivity { get; set; }
    }

}
