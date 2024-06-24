using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class HeaderDetailBarangRusakTokoInsert
    {
        public InsertHeaderSuggestBarangRusak HeaderSuggestBarangRusakToko { get; set; }
        public List<InsertDetailBarangRusakToko> DetailSuggestBarangRusakToko { get; set; }
    }
}
