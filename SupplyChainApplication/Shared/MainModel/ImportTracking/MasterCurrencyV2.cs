namespace SupplyChainApplication.Shared.MainModel.ImportTracking
{
    public class MasterCurrencyV2
    {
        public int IdCurrency { get; set; } = 0;
        public string CurrencyName { get; set; } = string.Empty;
        public decimal Kurs { get; set; } = 0;
    }
}
