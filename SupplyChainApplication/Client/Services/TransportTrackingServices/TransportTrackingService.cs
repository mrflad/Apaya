using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;
using System.Net.Http.Json;

namespace SupplyChainApplication.Client.Services.TransportTrackingServices
{
    public class TransportTrackingService : ITransportTrackingService
    {
        private readonly HttpClient _http;
        public TransportTrackingService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ResultModel<List<NoPolisiData>>> GetNopolDriver(QueryModel<NoPolisiDataModel> data, string Token)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingToFacade/GetNopolDriver", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentAvailable(string token, QueryModel<TransportTrackingDetailData> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailData>>("api/TransportTrackingToFacade/SentAvailable", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

       

        public async Task<ResultModel<List<SuggestExpeditionModel>>> SuggestExpedition(QueryModel<SearchExpeditionModel> data, string Token)
        {
            ResultModel<List<SuggestExpeditionModel>> res = new ResultModel<List<SuggestExpeditionModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SearchExpeditionModel>>($"api/TransportTrackingToFacade/SuggestExpedition", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SuggestExpeditionModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentSuggestExpeditionData(string token, QueryModel<TransportTrackingInitialMoel> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingInitialMoel>>("api/TransportTrackingToFacade/SentSuggestExpeditionData", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }
      

        public async Task<List<DailyDelivery>> DailyDeliveryCekLM(QueryModel<DailyDeliveryModelQuery> data, string Token)
        {
            List<DailyDelivery> res = new List<DailyDelivery>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DailyDeliveryModelQuery>>("api/TransportTrackingToFacade/DailyDeliveryCekLM", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<List<DailyDelivery>>();
                    return respBody ?? new List<DailyDelivery>();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service Error: {ex.Message}");
                return null;
            }
        }




        public async Task<ResultModel<List<NoPolisiData>>> CekNopolOutbound(QueryModel<NoPolisiDataModel> data, string Token)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingToFacade/CekNopolOutbound", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentOutboundData(string token, QueryModel<TransportTrackingDetailDataOutbound> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingToFacade/SentOutboundData", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<TransportTrackingInitial>>> GetInitialTransportTrackingService(QueryModel<GetInitialTransportTracking> data, string Token)
        {
            ResultModel<List<TransportTrackingInitial>> res = new ResultModel<List<TransportTrackingInitial>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingToFacade/GetInitialTransportTrackingService", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<TransportTrackingInitial>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<List<SearchExpeditionModel>>> SearchExpedition(QueryModel<GetInitialTransportTracking> data, string Token)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingToFacade/SearchExpedition", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SearchExpeditionModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataSelesaiMuat(string token, QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat>>("api/TransportTrackingToFacade/SentOutboundDataSelesaiMuat", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }
        public async Task<ResultModel<List<NoPolisiDataSelesaiMuat>>> CekNopolSelesaiMuat(QueryModel<NoPolisiDataModel> data, string Token)
        {
            ResultModel<List<NoPolisiDataSelesaiMuat>> res = new ResultModel<List<NoPolisiDataSelesaiMuat>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingToFacade/CekNopolSelesaiMuat", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiDataSelesaiMuat>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<ReturnMessageInsertDC>> SentMeninggalkanDC(string token, QueryModel<TransportTrackingDetailDataPintuKeluar> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataPintuKeluar>>("api/TransportTrackingToFacade/SentMeninggalkanDC", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<List<NoPolisiDataMasukToko>>> CekNopolMasukToko(string Token, QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiDataMasukToko>> res = new ResultModel<List<NoPolisiDataMasukToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingToFacade/CekNopolMasukToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiDataMasukToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<ReturnMessageInsertDC>> SentKedatanganToko(string token, QueryModel<TransportTrackingDetailDataToko> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingToFacade/SentKedatanganToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }



        public async Task<ResultModel<List<CekLMModelnya>>> CekLMnya(QueryModel<CekLMToko> data, string Token)
        {
            ResultModel<List<CekLMModelnya>> res = new ResultModel<List<CekLMModelnya>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CekLMToko>>($"api/TransportTrackingToFacade/CekLMnya", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CekLMModelnya>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentProsesBongkarToko(string token, QueryModel<TransportTrackingDetailDataToko> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingToFacade/SentProsesBongkarToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentSelesaiBongkarToko(string token, QueryModel<TransportTrackingDetailDataToko> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingToFacade/SentSelesaiBongkarToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<GetSummaryMobil>>> GetHeaderPicklistTokoSummary(string Token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<DetailTrackingMobil>>> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilModel> data, string Token)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingToFacade/GetDetailTrackingMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTrackingMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<int?>> GetHeaderPicklistTokoSummaryTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetHeaderPicklistTokoSummaryTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<SearchExpeditionModel>>> FindExpeditionData(QueryModel<NoPolisiDataModel> data, string Token)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingToFacade/FindExpeditionData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SearchExpeditionModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<ReturnMessageInsertDC>> SentInboundData(string token, QueryModel<TransportTrackingDetailDataOutbound> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingToFacade/SentInboundData", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSelesaiBongkar(string token, QueryModel<TransportTrackingDetailDataOutbound> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingToFacade/SentInboundDataSelesaiBongkar", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<ReturnMessageInsertDC>> SentMenungguMuatan(string token, QueryModel<SentScanLPDC> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SentScanLPDC>>("api/TransportTrackingToFacade/SentMenungguMuatan", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<NoPolisiData>>> CekLMDulu(string token, QueryModel<TransportTrackingDetailDataOutboundLM> File)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>("api/TransportTrackingToFacade/CekLMDulu", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        //public async Task<ResultModel<byte[]>> GetDetailFotoTrackingMobilDC(QueryModel<DetailFileTransportTrackingModel> data, string Token)
        //{
        //    ResultModel<byte[]> res = new ResultModel<byte[]>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<DetailFileTransportTrackingModel>>($"api/TransportTrackingToFacade/GetDetailFotoTrackingMobilDC", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        public async Task<ResultModel<List<TransportTrackingFile>>> GetDetailFotoTrackingMobilDC(string IdStatus, string IdHeaderLPDC, string idtracking, Int32 locationid, string Token)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingToFacade/GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<ReturnMessageInsertDC>> CancelData(string token, QueryModel<SentScanLPDCCancel> Data)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SentScanLPDCCancel>>("api/TransportTrackingToFacade/CancelData", Data);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }
        public async Task<ResultModel<ReturnMessageInsertDC>> SentKedatanganSupplier(string token, QueryModel<TransportTrackingDataSupplier> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDataSupplier>>("api/TransportTrackingToFacade/SentKedatanganSupplier", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<NoPolisiSupplierData>>> GetDataNoPolisiSupplier(QueryModel<GetDataSupplierModel> data, string Token)
        {
            ResultModel<List<NoPolisiSupplierData>> res = new ResultModel<List<NoPolisiSupplierData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataSupplierModel>>($"api/TransportTrackingToFacade/GetDataNoPolisiSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiSupplierData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSupplier(string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingToFacade/SentInboundDataSupplier", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSupplierSelesaiBongkar(string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingToFacade/SentInboundDataSupplierSelesaiBongkar", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }
        public async Task<ResultModel<ReturnMessageInsertDC>> SentInboundDataSupplierMeninggalkanDC(string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingToFacade/SentInboundDataSupplierMeninggalkanDC", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }
        public async Task<ResultModel<int?>> GetSummarySupplierTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetSummarySupplierTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        public async Task<ResultModel<List<GetSummaryMobil>>> GetSummarySupplier(string Token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetSummarySupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<NoPolisiSupplierDataModel>>> GetDetailTrackingMobilDCSupplier(QueryModel<DetailTrackingMobilModel> data, string Token)
        {
            ResultModel<List<NoPolisiSupplierDataModel>> res = new ResultModel<List<NoPolisiSupplierDataModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingToFacade/GetDetailTrackingMobilDCSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiSupplierDataModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<List<GetSummaryMobil>>> GetAllHeaderPicklistTokoSummary(string Token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetAllHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<int?>> GetAllHeaderPicklistTokoSummaryTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetAllHeaderPicklistTokoSummaryTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<List<GetSummaryMobil>>> GetAllSummaryTokoReport(string Token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetAllSummaryTokoReport", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<int?>> GetAllSummaryTokoReportTotalRow(string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingToFacade/GetAllSummaryTokoReportTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }
            return res;
        }


        public async Task<ResultModel<List<DetailTrackingMobil>>> GetDetailTrackingToko(QueryModel<DetailTrackingMobilModel> data, string Token)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingToFacade/GetDetailTrackingToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTrackingMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }



        public async Task<ResultModel<List<TransportTrackingFile>>> GetDetailFotoTrackingMobilToko(string IdStatus, string IdHeaderLPDC, string idtracking, string fromSideID, string Token)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingToFacade/GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<List<TransportTrackingFile>>> GetDetailFotoTrackingMobilSupplierDC(string IdStatus, string IdHeaderSupplier, string idtrackingSupplier, Int32 locationid, string Token)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingToFacade/GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<byte[]>> GetReportExpeditionDC(string Token, QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingToFacade/GetReportExpeditionDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<byte[]>> GetReportSupplierDC(string Token, QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingToFacade/GetReportSupplierDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
    }
}
