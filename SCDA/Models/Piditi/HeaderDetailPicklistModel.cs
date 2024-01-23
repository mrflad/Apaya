using System.Data;

namespace SCDA.Models.Piditi
{
    public class HeaderDetailPicklistModel
    {
        public GetNewHeaderPicklist Header { get; set; }
        public List<DetailPicklist> Details { get; set; }
    }

}
