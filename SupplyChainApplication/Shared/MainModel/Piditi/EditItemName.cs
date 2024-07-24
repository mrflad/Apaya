namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class EditItemName
    {
        public int IdItem { get; set; } = 0;
        public string NewItemName { get; set; } = string.Empty;
        public string AuditUsername { get; set; } = string.Empty;
        public string Side { get; set; } = string.Empty;
    }

}
