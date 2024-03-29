using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.DbModel
{
    public class QueryModel<T>
    {
        public T? Data { get; set; }
        public string userEmail { get; set; } = string.Empty;
        public string userAction { get; set; } = string.Empty;
        public Int32 locationid { get; set; } = 0;
        public DateTime userActionDate { get; set; } = DateTime.Now;
    }
}
