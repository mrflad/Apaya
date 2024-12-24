namespace SCDA.Models.TransportTracking
{
    public class NoPolisiData
    {
        public string IdHeaderLPDC { get; set; }

       
        public string IdStatus { get; set; }


        public string TransporterName { get; set; }
        public string Plat_Nomor { get; set; }
        public string Jenis_Kendaraan { get; set; }
        public string Type { get; set; }
        public string TositeId { get; set; }

        public string AdaMuatan { get; set; }
        public string NamaSupplier { get; set; } = string.Empty;
        public string NoLD { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
    }
}
