using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class ReadMonitoring
    {
        public int Id { get; set; }
        public int IdHeaderMonitoring { get; set; }
        public string Name { get; set; }
        public DateTime ReadDate { get; set; }
    }
}
