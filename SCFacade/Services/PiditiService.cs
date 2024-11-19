using System.Net.NetworkInformation;
using System.Reflection;
using static System.Net.WebRequestMethods;
using SCFacade.Models;
using SCFacade.Models.PurchaseImport;
using SCFacade.Models.DbModel;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SCFacade.Models.Piditi;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.SwaggerGen;
using RestSharp;
using Newtonsoft.Json.Linq;

using System.Data;

namespace SCFacade.Services
{
    public class PiditiService
    {
        public async Task<ResultModel<List<DataScale>>> GetDataScale(HttpClient _http, QueryModel<DataScale> data)
        {
            ResultModel<List<DataScale>> res = new ResultModel<List<DataScale>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiBR/GetDetailDataDCScale", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataScale>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return res;
        }

        public async Task<List<DataScaleContainer>> ProcessDataScale(HttpClient _http, List<DataScale> Data)
        {
            List<DataScale> FileResult = new List<DataScale>();
            List<DataScaleContainer> DataScale = new List<DataScaleContainer>();

            try
            {
                QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
                scaleDC.Data = new DataScale();
                scaleDC.Data.IdHeaderPiclist = Data.Select(item => item.IdHeaderPiclist).FirstOrDefault();
                scaleDC.Data.DepartureSite = Data.Select(item => item.DepartureSite).FirstOrDefault();

                var data = await GetDataScale(_http, scaleDC);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }

                foreach (var ValueData in FileResult)
                {
                    if (ValueData.IdStatus != 11 && ValueData.IdStatus != 13 && ValueData.IdStatus != 14)
                    {
                        if (ValueData.Lottable2 == "" && ValueData.Lottable2 == string.Empty)
                        {
                            DataScaleContainerDetail containerDetail = new DataScaleContainerDetail();

                            containerDetail.InternalLineNum = ValueData.InternalShipmentLineNumber;
                            containerDetail.InternalShipmentNum = ValueData.InternalShipmentNumber;
                            containerDetail.QuantityToPack = ValueData.AdjustedQtyPicklist;
                            containerDetail.EnteredItem = ValueData.ItemNo;
                            containerDetail.EnteredWeight = 0;
                            containerDetail.OverPackReasonCode = string.Empty;
                            containerDetail.OverPackQty = 0;
                            containerDetail.Error = string.Empty;

                            DataScaleContainer container = new DataScaleContainer();

                            container.ContainerId = ValueData.NoKoli;
                            container.ContainerType = "Standard";
                            container.IsNewContainer = true;
                            container.PackingDetails.Add(containerDetail);
                            container.NewContainerCreated = true;
                            container.InternalContainerNum = 0;
                            container.PartialError = string.Empty;
                            DataScale.Add(container);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return DataScale;

        }

        public async Task<List<DataScaleContainerLot>> ProcessDataScaleLot(HttpClient _http, List<DataScale> Data)
        {
            List<DataScale> FileResult = new List<DataScale>();
            List<DataScaleContainerLot> DataScale = new List<DataScaleContainerLot>();

            try
            {
                QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
                scaleDC.Data = new DataScale();
                scaleDC.Data.IdHeaderPiclist = Data.Select(item => item.IdHeaderPiclist).FirstOrDefault();
                scaleDC.Data.DepartureSite = Data.Select(item => item.DepartureSite).FirstOrDefault();

                var data = await GetDataScale(_http, scaleDC);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }

                foreach (var ValueData in FileResult)
                {
                    if (ValueData.IdStatus != 11 && ValueData.IdStatus != 13 && ValueData.IdStatus != 14 && ValueData.IdStatus != 15)
                    {

                        var checkData = DataScale.Where(data => data.ContainerId == ValueData.NoKoli).FirstOrDefault();

                        if (checkData == null)
                        {
                            if (Data.Any(valtmp => valtmp.NoKoli == ValueData.NoKoli && valtmp.IdStatus != 12))
                            {

                                DataScaleContainerDetailLotData containerDetailLot = new DataScaleContainerDetailLotData();
                                containerDetailLot.Lot = ValueData.Lottable2;
                                containerDetailLot.Quantity = ValueData.AdjustedQtyPicklist;

                                DataScaleContainerDetailLot containerDetail = new DataScaleContainerDetailLot();
                                containerDetail.InternalLineNum = ValueData.InternalShipmentLineNumber;
                                containerDetail.InternalShipmentNum = ValueData.InternalShipmentNumber;
                                containerDetail.QuantityToPack = ValueData.AdjustedQtyPicklist;
                                containerDetail.EnteredItem = ValueData.ItemNo;
                                containerDetail.EnteredWeight = 0;
                                containerDetail.OverPackReasonCode = string.Empty;
                                containerDetail.OverPackQty = 0;
                                containerDetail.Error = string.Empty;
                                containerDetail.Lots.Add(containerDetailLot);

                                DataScaleContainerLot container = new DataScaleContainerLot();
                                container.ContainerId = ValueData.NoKoli;
                                container.ContainerType = "Standard";
                                container.IsNewContainer = false;
                                container.PackingDetails.Add(containerDetail);
                                container.NewContainerCreated = false;
                                container.InternalContainerNum = 0;
                                container.PartialError = string.Empty;
                                DataScale.Add(container);
                            }
                            else
                            {

                                DataScaleContainerDetailLotData containerDetailLot = new DataScaleContainerDetailLotData();
                                containerDetailLot.Lot = ValueData.Lottable2;
                                containerDetailLot.Quantity = ValueData.AdjustedQtyPicklist;

                                DataScaleContainerDetailLot containerDetail = new DataScaleContainerDetailLot();
                                containerDetail.InternalLineNum = ValueData.InternalShipmentLineNumber;
                                containerDetail.InternalShipmentNum = ValueData.InternalShipmentNumber;
                                containerDetail.QuantityToPack = ValueData.AdjustedQtyPicklist;
                                containerDetail.EnteredItem = ValueData.ItemNo;
                                containerDetail.EnteredWeight = 0;
                                containerDetail.OverPackReasonCode = string.Empty;
                                containerDetail.OverPackQty = 0;
                                containerDetail.Error = string.Empty;
                                containerDetail.Lots.Add(containerDetailLot);

                                DataScaleContainerLot container = new DataScaleContainerLot();
                                container.ContainerId = ValueData.NoKoli;
                                container.ContainerType = "Standard";
                                container.IsNewContainer = true;
                                container.PackingDetails.Add(containerDetail);
                                container.NewContainerCreated = true;
                                container.InternalContainerNum = 0;
                                container.PartialError = string.Empty;
                                DataScale.Add(container);
                            }
                        }
                        else
                        {
                            DataScaleContainerDetailLotData containerDetailLot = new DataScaleContainerDetailLotData();
                            containerDetailLot.Lot = ValueData.Lottable2;
                            containerDetailLot.Quantity = ValueData.AdjustedQtyPicklist;

                            DataScaleContainerDetailLot containerDetail = new DataScaleContainerDetailLot();
                            containerDetail.InternalLineNum = ValueData.InternalShipmentLineNumber;
                            containerDetail.InternalShipmentNum = ValueData.InternalShipmentNumber;
                            containerDetail.QuantityToPack = ValueData.AdjustedQtyPicklist;
                            containerDetail.EnteredItem = ValueData.ItemNo;
                            containerDetail.EnteredWeight = 0;
                            containerDetail.OverPackReasonCode = string.Empty;
                            containerDetail.OverPackQty = 0;
                            containerDetail.Error = string.Empty;
                            containerDetail.Lots.Add(containerDetailLot);

                            checkData.PackingDetails.Add(containerDetail);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return DataScale;

        }

        public async Task<List<DataScaleContainerClose>> ProcessCloseDataScale(HttpClient _http, List<DataScale> Data)
        {
            List<DataScale> FileResult = new List<DataScale>();
            List<DataScaleContainerClose> DataScale = new List<DataScaleContainerClose>();

            try
            {
                int IdSite = Data.Select(item => item.DepartureSite).FirstOrDefault();

                QueryModel<DataScale> scaleDC = new QueryModel<DataScale>();
                scaleDC.Data = new DataScale();
                scaleDC.Data.IdHeaderPiclist = Data.Select(item => item.IdHeaderPiclist).FirstOrDefault();
                scaleDC.Data.DepartureSite = IdSite;

                var data = await GetDataScale(_http, scaleDC);
                if (data.Data != null)
                {
                    FileResult = data.Data;
                }

                FileResult = FileResult = FileResult.GroupBy(data => data.NoKoli)
                      .Where(group => group.All(item => item.IdStatus == 14 || item.IdStatus == 11))
                      .SelectMany(group => group.ToList())
                      .ToList();

                foreach (var ValueData in FileResult)
                {
                    if (ValueData.IdStatus == 14 || ValueData.IdStatus == 11)
                    {
                        if (!DataScale.Any(data => data.ContainerId == ValueData.NoKoli))
                        {
                            DataScaleContainerClose valtmp = new DataScaleContainerClose();
                            valtmp.ContainerId = ValueData.NoKoli;
                            valtmp.Warehouse = IdSite.ToString();

                            DataScale.Add(valtmp);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return DataScale;

        }

        public async Task<DataScaleContainer> SentDataScale(string url, DataScaleContainer data, string token, string Warehouse)
        {
            try
            {
                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", Warehouse);
                request.AddHeader("Authorization", "Bearer " + token);

                request.AddJsonBody(data);

                RestResponse response = client.Execute(request);
                if (response.Content.Contains("ErrorType") || response.Content == "")
                {
                    DataScaleError? Response = JsonConvert.DeserializeObject<DataScaleError>(response.Content);
                    data.PartialError = Response.Message;
                }
                else
                {
                    DataScaleResponse? Response = JsonConvert.DeserializeObject<DataScaleResponse>(response.Content);
                    if (Response.PartialError != "" && Response.PartialError != string.Empty)
                    {
                        data.PartialError = Response.PartialError;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return data;
        }

        public async Task<DataScaleContainerLot> SentDataScaleLot(string url, DataScaleContainerLot data, string token, string Warehouse)
        {
            try
            {

                JObject container = JObject.Parse(JsonConvert.SerializeObject(data));

                JArray packingDetails = (JArray)container["PackingDetails"];
                foreach (JObject detail in packingDetails)
                {
                    JArray lots = (JArray)detail["Lots"];
                    for (int i = lots.Count - 1; i >= 0; i--)
                    {
                        JObject lot = (JObject)lots[i];
                        if (string.IsNullOrEmpty(lot["Lot"].ToString()))
                        {
                            lots.RemoveAt(i);
                        }
                    }

                    if (lots.Count == 0)
                    {
                        detail.Remove("Lots");
                    }
                }

                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", Warehouse);
                request.AddHeader("Authorization", "Bearer " + token);

                request.AddParameter("application/json", JsonConvert.SerializeObject(container), ParameterType.RequestBody);

                string testdata = JsonConvert.SerializeObject(container);

                RestResponse response = client.Execute(request);
                if (response.Content.Contains("ErrorType") || response.Content == "")
                {
                    DataScaleError? Response = JsonConvert.DeserializeObject<DataScaleError>(response.Content);
                    data.PartialError = Response.Message;
                }
                else
                {
                    DataScaleResponse? Response = JsonConvert.DeserializeObject<DataScaleResponse>(response.Content);

                    foreach (DataScaleContainerDetailResponse valdata in Response.PackingDetails)
                    {
                        if (valdata.Error != null)
                        {
                            var getdata = data.PackingDetails.Where(data => data.InternalLineNum == valdata.InternalLineNum && data.InternalShipmentNum == valdata.InternalShipmentNum && data.EnteredItem == valdata.EnteredItem).FirstOrDefault();

                            if (getdata != null)
                            {
                                getdata.Error = valdata.Error;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return data;
        }

        public async Task<DataScaleContainerClose> CloseDataScale(string url, DataScaleContainerClose data, string token, string Warehouse)
        {
            try
            {
                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", Warehouse);
                request.AddHeader("UserName", "randy.kautsar");
                request.AddHeader("Authorization", "Bearer " + token);

                request.AddJsonBody(data);

                RestResponse response = client.Execute(request);
                if (response.Content.Contains("ErrorType") || response.Content == "")
                {
                    DataScaleError? Response = JsonConvert.DeserializeObject<DataScaleError>(response.Content);
                    data.Message = Response.Message;
                }
                else
                {
                    DataScaleContainerClose? Response = JsonConvert.DeserializeObject<DataScaleContainerClose>(response.Content);
                    if (Response.SuccessCode != "" && Response.SuccessCode != string.Empty)
                    {
                        data.Message = Response.SuccessCode;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return data;
        }

        public string GetToken(string url, string client_id, string client_secret, string resource)
        {
            string token = string.Empty;
            try
            {
                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;

                request.AddParameter("client_id", client_id);
                request.AddParameter("client_secret", client_secret);
                request.AddParameter("grant_type", "client_credentials");
                request.AddParameter("resource", resource);


                RestResponse response = client.Execute(request);
                if (response != null && response.IsSuccessful)
                {
                    DataScaleAccessTokenResponse? accessTokenResponse = JsonConvert.DeserializeObject<DataScaleAccessTokenResponse>(response.Content);
                    token = accessTokenResponse.AccessToken;
                }

            }
            catch (Exception ex)
            {
                ex.ToString();
                Console.WriteLine(ex.Message.ToString());
            }
            return token;
        }

        public static bool CheckTransferRequestStatusDetail(List<string> externalDocumentNos, List<string> noBAs)
        {
            // Iterasi melalui setiap elemen di externalDocumentNos
            foreach (var externalDocumentNo in externalDocumentNos)
            {
                // Iterasi melalui setiap elemen di noBAs
                foreach (var noBA in noBAs)
                {
                    // Cek apakah externalDocumentNo cocok dengan noBA
                    if (externalDocumentNo == noBA)
                    {
                        return true; // Jika ditemukan kecocokan, langsung return true
                    }
                }
            }

            // Jika semua elemen sudah dicek dan tidak ada kecocokan, kembalikan false
            return false;
        }






    }
}
