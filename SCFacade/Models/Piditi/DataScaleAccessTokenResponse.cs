using Newtonsoft.Json;

namespace SCFacade.Models.Piditi
{
    public class DataScaleAccessTokenResponse
    {
        [JsonProperty("token_type")]
        public string TokenType { get; set; } = string.Empty;

        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; } = string.Empty;

        [JsonProperty("ext_expires_in")]
        public string ExtExpiresIn { get; set; } = string.Empty;

        [JsonProperty("expires_on")]
        public string ExpiresOn { get; set; } = string.Empty;

        [JsonProperty("not_before")]
        public string NotBefore { get; set; } = string.Empty;

        [JsonProperty("resource")]
        public string Resource { get; set; } = string.Empty;

        [JsonProperty("access_token")]
        public string AccessToken { get; set; } = string.Empty;
    }
}
