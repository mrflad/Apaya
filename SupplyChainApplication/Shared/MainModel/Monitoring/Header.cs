using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Monitoring
{
    public class Header
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmailTo { get; set; } = string.Empty;
        public int StatusRead { get; set; } = 0;
    }
}
