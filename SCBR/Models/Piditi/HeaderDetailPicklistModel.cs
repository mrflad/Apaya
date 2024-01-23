using System.Data;

namespace SCBR.Models.Piditi
{
    public class HeaderDetailPicklistModel
    {
        public GetNewHeaderPicklist Header { get; set; }
        public List<DetailPicklist> Details { get; set; }
    }

}
