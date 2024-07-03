using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class GetHeaderPicklistModel
    {
        public Int32 DepartureSite { get; set; }
        public int IdStatus { get; set; } = 0;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
