namespace SCFacade.Models.ImportTracking
{
    public class ImportMasterCurrencyV2
    {
        public int IdCurrency { get; set; } = 0;
        public string? CurrencyName { get; set; } = null;
        public decimal? Kurs { get; set; } = null;
    }
}
