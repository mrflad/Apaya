namespace SupplyChainApplication.Shared.MainModel.CrossDock
{
    public class CrossDockInbondDetail
    {
        public int Id { get; set; } = 0;

        public int CrossDockHeaderId { get; set; } = 0;

        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;

        public string NoKoli { get; set; } = string.Empty;

        public int Type { get; set; } = 0;

        public decimal Berat { get; set; } = 0;

        public decimal Panjang { get; set; } = 0;

        public decimal Lebar { get; set; } = 0;

        public decimal Tinggi { get; set; } = 0;

        public decimal Kubikasi { get; set; } = 0;

        public int Total { get; set; } = 0;

        public string FromSiteId { get; set; } = string.Empty;
        public string FromSiteName { get; set; } = string.Empty;
        public string SourceSiteId { get; set; } = string.Empty; //masukin toSiteID disini
        public string QrCode { get; set; } = string.Empty;
    }
}
