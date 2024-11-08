namespace SCFacade.Models.Piditi
{
    public class PiditiAddItem
    {
        public string IdHeaderPicklist { get; set; } = string.Empty;
        public string ItemNo { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Lottable { get; set; } = string.Empty;

        public string UOM { get; set; } = string.Empty;
        public string WaveNumber { get; set; } = string.Empty;
        public string IdHeaderSuggestBarangRusak { get; set; } = string.Empty;
        public string ShipmentID { get; set; } = string.Empty;
    }
}
