using RestSharp;
using Newtonsoft.Json.Linq;
using SCFacade.Models.AutoWave;
using Newtonsoft.Json;

namespace SCFacade.Services
{
    public class AutoWaveServices
    {
        #region FormatApi


        public async Task<ShipmentRequest> ProcessDataScaleShipmentsSplit(string LineNum, decimal Qty)
        {

            ShipmentRequest detail = new();

            var root = new ShipmentDetail
            {
                InternalShipmentLineNum = Convert.ToInt32(LineNum),
                SplitQuantity = Convert.ToInt32(Qty)
            };

            detail.ShipmentDetails.Add(root);


            return detail;
        }

        public async Task<CreateWaveRequest> ProcessDataCreateWave(string Location, string WaveType)
        {

            var root = new CreateWaveRequest
            {
                WaveName = null,
                WaveMaster = WaveType,
                WaveFlow = null,
                Warehouse = Location,
                AutoReleased = null

            };

            return root;
        }

        public async Task<AddShipmentToWaveRequest> ProcessDataAddShipmentToWaveDetailSplit(List<AutoWaveDetailSplit> data, int internalLaunchNum)
        {
            data = data.Where(x => x.IdStatus == 2 && x.InternalShipNumNew != "0").ToList();

            var request = new AddShipmentToWaveRequest
            {
                InternalShipmentNums = data
                    .Select(x => x.InternalShipNumNew)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList(),

                FromLaunchNums = null,

                InternalLaunchNum = internalLaunchNum,

                Transfer = false
            };

            return request;
        }

        public async Task<AddShipmentToWaveRequest> ProcessDataAddShipmentToWaveDetail(List<AutoWaveDetail> data, int internalLaunchNum)
        {

            data = data.Where(x => x.Active == true).ToList();

            var request = new AddShipmentToWaveRequest
            {
                InternalShipmentNums = data
                    .Select(x => x.InternalShipNum)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList(),

                FromLaunchNums = null,

                InternalLaunchNum = internalLaunchNum,

                Transfer = false
            };

            return request;
        }



        #endregion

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
                    Models.Piditi.DataScaleAccessTokenResponse? accessTokenResponse = JsonConvert.DeserializeObject<Models.Piditi.DataScaleAccessTokenResponse>(response.Content);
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

        public async Task<AutoWaveData> ShipmentsSplit(string url, AutoWaveData GeneralData, string token, string Username)
        {
            foreach (var dataGroup in GeneralData.AutoWaveDetailSplit)
            {
                if (dataGroup.InternalShipNumNew == "0" && dataGroup.IdStatus == 1)
                {
                    AutoWaveDetailSplitTracking tracking = new();


                    ShipmentRequest root = await ProcessDataScaleShipmentsSplit(dataGroup.InternalShipmentLineNumber, dataGroup.QtyBase);

                    try
                    {
                        string isn = dataGroup.InternalShipNumOld;

                        var urlval = url + isn;
                        var client = new RestClient(urlval);
                        RestRequest request = new RestRequest();
                        request.Method = Method.Post;
                        request.AddHeader("Content-Type", "application/json");
                        request.AddHeader("Accept", "application/json");
                        request.AddHeader("Warehouse", GeneralData.AutoWaveHeader.LocationCode);
                        request.AddHeader("UserName", "randy.kautsar");
                        request.AddHeader("Authorization", "Bearer " + token);

                        request.AddJsonBody(root);
                        var jsonContent = JsonConvert.SerializeObject(root);

                        RestResponse response = client.Execute(request);
                        string contentData = response.Content ?? string.Empty;

                        // Default = ERROR
                        dataGroup.IdStatus = 7;
                        dataGroup.Remark = "Unknown error occurred.";

                        if (!string.IsNullOrWhiteSpace(contentData))
                        {
                            try
                            {
                                var json = JObject.Parse(contentData);

                                // === ERROR RESPONSE ===
                                if (json["ErrorType"] != null ||
                                    json["MessageCode"]?.ToString()?.StartsWith("ERR") == true)
                                {
                                    dataGroup.Remark =
                                        json["Message"]?.ToString() ?? "Error from service.";
                                }
                                // === SUCCESS RESPONSE ===
                                else if (json["SplitShipment"]?["InternalShipmentNum"] != null)
                                {
                                    int internalShipmentNumNew =
                                        json["SplitShipment"]?["InternalShipmentNum"]?.Value<int>() ?? 0;

                                    if (internalShipmentNumNew > 0)
                                    {
                                        dataGroup.IdStatus = 2;
                                        dataGroup.InternalShipNumNew = internalShipmentNumNew.ToString();
                                        dataGroup.Remark = string.Empty;
                                    }
                                    else
                                    {
                                        dataGroup.Remark = "InternalShipmentNum is zero.";
                                    }
                                }
                                else
                                {
                                    dataGroup.Remark = "SplitShipment or InternalShipmentNum not found in response.";
                                }
                            }
                            catch (Exception ex)
                            {
                                dataGroup.Remark = $"Invalid JSON response: {ex.Message}";
                            }
                        }



                        tracking.TrackingId = Guid.NewGuid().ToString();
                        tracking.AutoWaveDetailSplitId = dataGroup.AutoWaveDetailSplitId;
                        tracking.SentJson = jsonContent;
                        tracking.RespondJson = contentData;
                        tracking.AuditUserName = Username;
                        if (dataGroup.IdStatus == 2)
                        {
                            tracking.IsSuccess = true;
                        }
                        else
                        {
                            tracking.IsSuccess = false;
                        }
                        tracking.AuditDateTime = DateTime.Now;
                        tracking.AuditActivity = "I";

                        GeneralData.AutoWaveDetailSplitTracking.Add(tracking);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        throw;
                    }


                }
                else if (dataGroup.InternalShipNumNew != "0" && dataGroup.IdStatus == 1)
                {
                    dataGroup.IdStatus = 2;
                }
            }

            return GeneralData;
        }

        public async Task<AutoWaveData> CreateWave(string url, AutoWaveData GeneralData, string token, string Username)
        {

            AutoWaveDetailSplitTracking tracking = new();


            if (GeneralData.AutoWaveHeader.LocationCode != string.Empty)
            {
                CreateWaveRequest root = await ProcessDataCreateWave(GeneralData.AutoWaveHeader.LocationCode, GeneralData.AutoWaveHeader.WaveType);

                try
                {
                    var client = new RestClient(url);
                    RestRequest request = new RestRequest();
                    request.Method = Method.Put;
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Warehouse", GeneralData.AutoWaveHeader.LocationCode);
                    request.AddHeader("UserName", "randy.kautsar");
                    request.AddHeader("Authorization", "Bearer " + token);

                    request.AddJsonBody(root);
                    var jsonContent = JsonConvert.SerializeObject(root);

                    RestResponse response = client.Execute(request);
                    string contentData = response.Content ?? string.Empty;

                    GeneralData.AutoWaveHeader.IdStatus = 7;
                    GeneralData.AutoWaveHeader.Remark = "Unknown error occurred.";

                    if (!string.IsNullOrWhiteSpace(contentData))
                    {
                        try
                        {
                            var json = JObject.Parse(contentData);

                            // === ERROR RESPONSE ===
                            if (json["ErrorType"] != null || json["MessageCode"]?.ToString()?.StartsWith("ERR") == true)
                            {
                                GeneralData.AutoWaveHeader.Remark =
                                    json["Message"]?.ToString() ?? "Error from wave service.";
                            }
                            // === SUCCESS RESPONSE ===
                            else if (json["InternalLaunchNum"] != null)
                            {
                                int wave = json["InternalLaunchNum"]!.ToObject<int>();

                                GeneralData.AutoWaveHeader.IdStatus = 2;
                                GeneralData.AutoWaveHeader.InternalLaunchNum = wave.ToString();
                                GeneralData.AutoWaveHeader.Remark = string.Empty;
                            }
                            else
                            {
                                GeneralData.AutoWaveHeader.Remark = "Invalid response format.";
                            }
                        }
                        catch (Exception ex)
                        {
                            // JSON tidak valid
                            GeneralData.AutoWaveHeader.Remark = $"Invalid JSON response: {ex.Message}";
                        }
                    }

                    tracking.TrackingId = Guid.NewGuid().ToString();
                    tracking.AutoWaveDetailSplitId = GeneralData.AutoWaveHeader.AutoWaveHeaderId;
                    tracking.SentJson = jsonContent;
                    tracking.RespondJson = contentData;
                    tracking.AuditUserName = Username;
                    if (GeneralData.AutoWaveHeader.IdStatus == 2)
                    {
                        tracking.IsSuccess = true;
                    }
                    else
                    {
                        tracking.IsSuccess = false;
                    }
                    tracking.AuditDateTime = DateTime.Now;
                    tracking.AuditActivity = "I";

                    GeneralData.AutoWaveHeaderTracking.Add(tracking);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    throw;
                }

            }

            return GeneralData;
        }

        public async Task<AutoWaveData> AddShipmentToWaveDetailSplit(string url, AutoWaveData GeneralData, string token, string Username)
        {   
            AutoWaveDetailSplitTracking tracking = new();


            AddShipmentToWaveRequest root = await ProcessDataAddShipmentToWaveDetailSplit(GeneralData.AutoWaveDetailSplit, Convert.ToInt32(GeneralData.AutoWaveHeader.InternalLaunchNum));

            try
            {
                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", GeneralData.AutoWaveHeader.LocationCode);
                request.AddHeader("UserName", "randy.kautsar");
                request.AddHeader("Authorization", "Bearer " + token);

                request.AddJsonBody(root);
                var jsonContent = JsonConvert.SerializeObject(root);

                RestResponse response = client.Execute(request);
                string contentData = response.Content ?? string.Empty;

                if (string.IsNullOrWhiteSpace(contentData) || contentData.Contains("ErrorType"))
                {
                    var json = JObject.Parse(contentData);
                    string message = json["Message"]?.ToString() ?? "Unknown error occurred.";

                    GeneralData.AutoWaveHeader.Remark = message;
                    GeneralData.AutoWaveHeader.IdStatus = 7;

                }
                else
                {
                    GeneralData.AutoWaveHeader.IdStatus = 8;
                    GeneralData.AutoWaveHeader.Remark = string.Empty;
                }

                tracking.TrackingId = Guid.NewGuid().ToString();
                tracking.AutoWaveDetailSplitId = GeneralData.AutoWaveHeader.AutoWaveHeaderId;
                tracking.SentJson = jsonContent;
                tracking.RespondJson = contentData;
                tracking.AuditUserName = Username;
                if (GeneralData.AutoWaveHeader.IdStatus == 8)
                {
                    tracking.IsSuccess = true;
                }
                else
                {
                    tracking.IsSuccess = false;
                }
                tracking.AuditDateTime = DateTime.Now;
                tracking.AuditActivity = "I";

                GeneralData.AutoWaveHeaderTracking.Add(tracking);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return GeneralData;
        }

        public async Task<AutoWaveData> AddShipmentToWaveDetail(string url, AutoWaveData GeneralData, string token, string Username)
        {
            AutoWaveDetailSplitTracking tracking = new();


            AddShipmentToWaveRequest root = await ProcessDataAddShipmentToWaveDetail(GeneralData.AutoWaveDetail, Convert.ToInt32(GeneralData.AutoWaveHeader.InternalLaunchNum));

            try
            {
                var client = new RestClient(url);
                RestRequest request = new RestRequest();
                request.Method = Method.Post;
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", GeneralData.AutoWaveHeader.LocationCode);
                request.AddHeader("UserName", "randy.kautsar");
                request.AddHeader("Authorization", "Bearer " + token);

                request.AddJsonBody(root);
                var jsonContent = JsonConvert.SerializeObject(root);

                RestResponse response = client.Execute(request);
                string contentData = response.Content ?? string.Empty;

                // Default state = ERROR
                GeneralData.AutoWaveHeader.IdStatus = 7;
                GeneralData.AutoWaveHeader.Remark = "Unknown error occurred.";

                if (!string.IsNullOrWhiteSpace(contentData))
                {
                    try
                    {
                        var json = JObject.Parse(contentData);

                        // === ERROR RESPONSE ===
                        if (json["ErrorType"] != null || json["MessageCode"]?.ToString()?.StartsWith("ERR") == true)
                        {
                            GeneralData.AutoWaveHeader.Remark =
                                json["Message"]?.ToString() ?? "Error from service.";
                        }
                        // === SUCCESS RESPONSE ===
                        else
                        {
                            GeneralData.AutoWaveHeader.IdStatus = 8;
                            GeneralData.AutoWaveHeader.Remark = string.Empty;
                        }
                    }
                    catch (Exception ex)
                    {
                        // JSON tidak valid
                        GeneralData.AutoWaveHeader.Remark = $"Invalid JSON response: {ex.Message}";
                    }
                }






                tracking.TrackingId = Guid.NewGuid().ToString();
                tracking.AutoWaveDetailSplitId = GeneralData.AutoWaveHeader.AutoWaveHeaderId;
                tracking.SentJson = jsonContent;
                tracking.RespondJson = contentData;
                tracking.AuditUserName = Username;
                if (GeneralData.AutoWaveHeader.IdStatus == 8)
                {
                    tracking.IsSuccess = true;
                }
                else
                {
                    tracking.IsSuccess = false;
                }
                tracking.AuditDateTime = DateTime.Now;
                tracking.AuditActivity = "I";

                GeneralData.AutoWaveHeaderTracking.Add(tracking);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return GeneralData;
        }

        public async Task<List<AutoWaveMasterWave>> waveMasters(string url, AutoWaveHeader AutoWaveHeader, string token, string Username)
        {
            List<AutoWaveMasterWave> waveMaster = new();

            try
            {
                var client = new RestClient(url + AutoWaveHeader.LocationCode);
                var request = new RestRequest("", Method.Get);

                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Warehouse", AutoWaveHeader.LocationCode);
                request.AddHeader("UserName", Username);
                request.AddHeader("Authorization", "Bearer " + token);

                var response = await client.ExecuteAsync(request);
                string contentData = response.Content ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(contentData))
                {
                    try
                    {
                        var json = JToken.Parse(contentData);

                        if (json.Type == JTokenType.Object &&(json["ErrorType"] != null || json["MessageCode"]?.ToString()?.StartsWith("ERR") == true))
                        {
                           
                        }
                        else
                        {
                            if (json.Type == JTokenType.Array)
                            {
                                waveMaster = json.ToObject<List<AutoWaveMasterWave>>() ?? new List<AutoWaveMasterWave>();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ex.Message.ToString();
                        throw ;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return waveMaster;
        }



        public List<string> GetFilter(List<AutoWaveHeaderFilter> filters, string filterType)
        {
            return filters
                .Where(x => x.FilterType == filterType && !string.IsNullOrWhiteSpace(x.FilterValue))
                .SelectMany(x => x.FilterValue
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .ToList();
        }

    }
}
