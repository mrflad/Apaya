namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class ItemDetailsToko
    {
        public string ItemNo { get; set; }
        public string NoKoli { get; set; }
        public string Description { get; set; }
        public string Initial { get; set; }

        public int Qty { get; set; }
		public string Lottable2 { get; set; }
        public DateTime? TanggalPilihan { get; set; } = null;

    }

}
