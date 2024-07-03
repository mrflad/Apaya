namespace SCFacade.Models.Piditi
{
    public class GetHeaderPicklistModel
    {
        public Int32 DepartureSite { get; set; }
        public int IdStatus { get; set; } = 0;
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
