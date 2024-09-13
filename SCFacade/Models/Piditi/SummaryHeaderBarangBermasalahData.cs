namespace SCFacade.Models.Piditi
{
    public class SummaryHeaderBarangBermasalahData
    {
        public GetHeaderBarangBermasalahDCModel GetHeaderBarangBermasalahDC { get; set; } = new GetHeaderBarangBermasalahDCModel();
        public List<GetHeaderBarangBermasalah> GetHeaderPicklistsToko { get; set; } = new List<GetHeaderBarangBermasalah>();
        public int PageNumber { get; set; } = 0;
        public string Condition { get; set; } = string.Empty;
    }
}
