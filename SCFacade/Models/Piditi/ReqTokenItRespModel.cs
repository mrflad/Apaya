namespace SCFacade.Models.Piditi
{
    public class ReqTokenItRespModel
    {
        public string Token { get; set; }
        public string UserName { get; set; }
        public string Validity { get; set; }
        public string RefreshToken { get; set; }
        public string Id { get; set; }
        public string EmailId { get; set; }
        public string GuidId { get; set; }
        public DateTime ExpiredTime { get; set; }
        public string SessionId { get; set; }
        public string ApplicationId { get; set; }
        public string CompanyId { get; set; }
        public string LocationId { get; set; }
        public string Ip { get; set; }
        public string MacAddress { get; set; }
    }
    public class ReqTokenItModel
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public int CompanyId { get; set; } = 1;
        public string LocationId { get; set; } = "";
        public string FromApplicationId { get; set; } = "";
        public string FromApplicationSession { get; set; } = "";
        public string ipClient { get; set; } = "";
        public string macAddress { get; set; } = "";
    }
}
