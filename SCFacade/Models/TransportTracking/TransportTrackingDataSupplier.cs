namespace SCFacade.Models.TransportTracking
{
    public class TransportTrackingDataSupplier
    {
        public DataSupplier DataSupplier { get; set; } = new DataSupplier();
        public List<TransportTrackingTypeFile> TransportTrackingTypeFiles { get; set; } = new List<TransportTrackingTypeFile>();

    }
}
