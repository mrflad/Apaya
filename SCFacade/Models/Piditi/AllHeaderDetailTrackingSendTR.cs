namespace SCFacade.Models.Piditi
{
    public class AllHeaderDetailTrackingSendTR
    {
        public AHeaderTrackingSendTRStatusTypeModel HeaderTrackingSend { get; set; }
        public List<ADetailTrackingSendTRStatusTypeModelInsert> DetailTrackingSend { get; set; }
        public List<AInsertDetailTrackingUser> DetailTrackingUserInsert { get; set; }

    }
}
