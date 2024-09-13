using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AGetHeaderPicklistTokoModel
    {
        public GetHeaderBarangBermasalahDCModel GetHeaderBarangBermasalahDC { get; set; } = new GetHeaderBarangBermasalahDCModel();
        public List<GetHeaderPicklistToko> GetHeaderPicklistsToko { get; set; } = new List<GetHeaderPicklistToko>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
