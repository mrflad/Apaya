namespace SCFacade.Models.TransportTrackingV2
{
    public class TransportTrackingSaveSelesaiBongkarParam
    {
        public SaveSelesaiBongkarParam SaveProsesBongkarParameter { get; set; } = new SaveSelesaiBongkarParam();


        public List<TransportTrackingTypeFileDC> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFileDC>();

    }
}
