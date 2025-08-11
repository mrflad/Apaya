using System.Text.Json.Serialization;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class LoadData
    {

        [JsonPropertyName("wavE_NUMBER")]
        public string WaveNumber { get; set; }
        [JsonPropertyName("internaL_SHIPMENT_LINE_NUMBER")]
        public string InternalShipmentLineNumber { get; set; }

        [JsonPropertyName("lINENUMBER")]
        public string LineNumber { get; set; }


        [JsonPropertyName("internaL_SHIPMENT_NUMBER")]
        public string InternalShipmentNumber { get; set; }
        [JsonPropertyName("shipmentId")]
        public string ShipmentId  { get; set; }
        [JsonPropertyName("typeTr")]
        public string TypeTr { get; set; }

        [JsonPropertyName("tO_SITE_ID")]
        public string ToSiteId { get; set; }

        [JsonPropertyName("tO_SITE_NAME")]
        public string ToSiteName { get; set; }

        [JsonPropertyName("item")]
        public string Item { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("lottablE_2")]
        public string Lottable2 { get; set; }

        [JsonPropertyName("totaL_QTY")]
        public string TotalQty { get; set; }

        [JsonPropertyName("uom")]
        public string Uom { get; set; }

        [JsonPropertyName("weight")]
        public string Weight { get; set; }

        [JsonPropertyName("Comment")]
        public string Comment { get; set; }
        [JsonPropertyName("Trailing_STS")]
        public string TRAILING_STS { get; set; }
    }
}
