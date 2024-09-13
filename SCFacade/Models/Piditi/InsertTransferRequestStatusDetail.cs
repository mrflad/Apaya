namespace SCFacade.Models.Piditi
{
    public class InsertTransferRequestStatusDetail
    {
        public GetReportingService GetReportingServiceModel { get; set; } = new GetReportingService();
        public List<FixKirimTransferRequestStatusDetailModel> FixKirimTransferRequestStatusDetailNya { get; set; } = new List<FixKirimTransferRequestStatusDetailModel>();

    }
}
