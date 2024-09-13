namespace SCFacade.Models.Piditi
{
    public class AGetHeaderPicklistTokoModel
    {
        public GetHeaderBarangBermasalahDCModel GetHeaderBarangBermasalahDC { get; set; } = new GetHeaderBarangBermasalahDCModel();
        public List<GetHeaderPicklistToko> GetHeaderPicklistsToko { get; set; } = new List<GetHeaderPicklistToko>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
