namespace SCDA.Models.Piditi
{
    public class HeaderDetailDataTokoModelInsert
    {
        public InsertHeaderDataToko HeaderToko { get; set; } = new InsertHeaderDataToko();
        public List<InsertDetailDataTokoItem> DetailDataToko { get; set; } = new List<InsertDetailDataTokoItem>();
    }
}
