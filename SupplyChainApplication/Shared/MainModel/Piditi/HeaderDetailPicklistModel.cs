using System.Data;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class HeaderDetailPicklistModel
    {
        public GetNewHeaderPicklist Header { get; set; }
        public List<DetailPicklist> Details { get; set; }
    }

}
