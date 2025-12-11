namespace SCFacade.Models.TransportTrackingV2
{
    public class CekNopolAntrian
    {

        public string NoPolisi { get; set; }
        public string JumlahLM { get; set; }
        public List<string> NoLM { get; set; } = new List<string>();
    }
}
