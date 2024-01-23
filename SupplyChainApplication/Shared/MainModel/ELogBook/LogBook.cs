namespace SupplyChainApplication.Shared.MainModel.ELogBook
{
    public class LogBook
    {
        public int Id { get; set; } = 0;
        public string IdCode { get; set; } = string.Empty;
        public DateTime EventDate { get; set; } = DateTime.MinValue;
        public DateTime EventTime { get; set; } = DateTime.MinValue;
        public int IdSite { get; set; } = 0;
        public string SiteName { get; set; } = string.Empty;
        public int IdLocation { get; set; } = 0;
        public string LocationName { get; set; } = string.Empty;
        public int IdType { get; set; } = 0;
        public string TypeName { get; set; } = string.Empty;
        public int IdCategoryHeader { get; set; } = 0;
        public string CategoryHeaderName { get; set; } = string.Empty;
        public int IdCategoryDetail { get; set; } = 0;
        public string CategoryDetailName { get; set; } = string.Empty;
        public int IdPosition { get; set; } = 0;
        public string PositionName { get; set; } = string.Empty;
        public int IdDivision { get; set; } = 0;
        public string DivisionName { get; set; } = string.Empty;
        public int IdInformationSource { get; set; } = 0;
        public string InformationName { get; set; } = string.Empty;
        public int IdEventOption { get; set; } = 0;
        public string EventOptionName { get; set; } = string.Empty;
        public int IdStatus { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
        public string EventDetail { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;

    }
}

