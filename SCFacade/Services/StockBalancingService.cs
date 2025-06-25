using Irony.Parsing;
using Newtonsoft.Json;
using System.Text;
using SCFacade.Models.StockBalancing;
using DocumentFormat.OpenXml.Vml;
using SCFacade.Models.Login;

namespace SCFacade.Services
{
    public class StockBalancingService
    {
        public async Task<StockBalancingTRTracking> SentBridgeTR(StockBalancingV2HeaderStore Header, List<StockBalancingV2HeaderStoreDetail> Detail, 
            StockBalancingV2Header Data , string _smsApi, string Token)
        {
            List<SourceLine> Line = new List<SourceLine>();
            StockBalancingTRTracking ModelPOTracking = new StockBalancingTRTracking();

            try
            {
                string Id = Guid.NewGuid().ToString();

                foreach (var tmp in Detail)
                {
                    SourceLine valdata = new SourceLine();

                    valdata.LineType = 2;
                    valdata.Id = Id;
                    valdata.LineNo = 0;
                    valdata.ItemNo = tmp.ItemNo;
                    valdata.Quantity = tmp.Qty;
                    valdata.UnitofMeasureCode = tmp.UOM;
                    valdata.ItemBonus = false;
                    valdata.Discount = 0;
                    valdata.LotNo = "";
                    valdata.NPLineNo = 0;
                    valdata.NPNo = "";
                    valdata.Description = "";
                    valdata.ExcludePrint = false;
                    Line.Add(valdata);
                }
                var data = new RootObject
                {
                    Id = Id,
                    DocumentNo = Header.ExternalDocumentNo,
                    Store = Header.ToSiteId,
                    SourceId = 5,
                    SourceofSupplied = Header.FromSiteId,
                    CategoryCode = Data.CategoryCode,
                    ExternalDocumentNo = Header.ExternalDocumentNo,
                    SourceofSuppliedType = 0,
                    StatusInterfaceId = "NEW",
                    isXDock = false,
                    AssortmentNo = "",
                    SourceLines = Line,
                    vendorShipmentNo = "",
                    vendorInvoiceNo = "",
                    Notes = Header.ExternalDocumentNo
                };


               

                var dataList = new List<RootObject> { data };
                var jsonContent = JsonConvert.SerializeObject(dataList);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                    var response = await client.PostAsync(_smsApi + "api/Bridge/SynctoBridgePOTR", content);

                    if (response.IsSuccessStatusCode)
                    {
                        string contentData = await response.Content.ReadAsStringAsync();
                        var respBody = await response.Content.ReadFromJsonAsync<Root>();

                        if (respBody.Data.PO.ErrorResult.ErrorCode == "00" && respBody.Data.TR.ErrorResult.ErrorCode == "00" && respBody.Data.PO.Data.All(x => x.ErrorResult.ErrorCode == "00"))
                        {
                            ModelPOTracking.DocumentNo = Header.ExternalDocumentNo;
                            ModelPOTracking.IdStatus = 2;
                            ModelPOTracking.SentRequest = jsonContent;
                            ModelPOTracking.RespondRequest = contentData;
                        }
                        else
                        {
                            ModelPOTracking.DocumentNo = Header.ExternalDocumentNo;
                            ModelPOTracking.IdStatus = 1;
                            ModelPOTracking.SentRequest = jsonContent;
                            ModelPOTracking.RespondRequest = contentData;
                        }
                    }
                    else
                    {
                        string contentData = await response.Content.ReadAsStringAsync();

                        ModelPOTracking.DocumentNo = Header.ExternalDocumentNo;
                        ModelPOTracking.IdStatus = 1;
                        ModelPOTracking.SentRequest = jsonContent;
                        ModelPOTracking.RespondRequest = contentData;


                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return ModelPOTracking;
        }


        public async Task<string> GetToken(int _appId, string _smsApi, string Username, string Password)
        {
            string Result = string.Empty;
            HttpClient _http = new HttpClient();
            try
            {
                FacadeLogin data = new FacadeLogin();
                data.fromApplicationId = Convert.ToInt32(_appId);
                data.companyId = 1;
                data.userName = Username;
                data.password = Password;

                _http.BaseAddress = new Uri(_smsApi);
                var result = await _http.PostAsJsonAsync<FacadeLogin>("Api/Login/AuthenticatebyUserNamePassword", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<FacadeLoginResponse>();

                    if (respBody.token != string.Empty)
                    {
                        Result = respBody.token;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                throw;
            }
            return Result;
        }

    }
}
