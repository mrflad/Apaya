namespace SCDA.Models.Planogram
{
    public class PlanogramDownload
    {
        public PlanogramParam PlanogramDownloadData { get; set; } = new PlanogramParam();

        public List<PlanogramDownloadModel> PlanogramDownloadDataDetail { get; set; } = new List<PlanogramDownloadModel>();

    }

}
