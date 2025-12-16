using SupplyChainApplication.Client.Services.TransportTrackingServices;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;
using System.Net.Http.Json;

namespace SupplyChainApplication.Client.Services.TransportTrackingV2
{
   
  
        public class TransportTrackingV2Service : ITransportTrackingV2Service
    {
            private readonly HttpClient _http;
                public TransportTrackingV2Service(HttpClient http)
                {
                    _http = http;
                }

                public async Task<ResultModel<List<AGetTypeTruckModel>>> GetTypeKendaraan(QueryModel<GetParameterFromSite> data, string Token)
                {
                    ResultModel<List<AGetTypeTruckModel>> res = new ResultModel<List<AGetTypeTruckModel>>();

                    try
                    {
                        _http.DefaultRequestHeaders.Clear();
                        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                        var result = await _http.PostAsJsonAsync<QueryModel<GetParameterFromSite>>($"api/TransportTrackingV2ToFacade/GetTypeKendaraan", data);
                        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AGetTypeTruckModel>>>();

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


                public async Task<ResultModel<List<NoPolisiCekList>>> GetCekNoPolisiDC(QueryModel<NoPolisiCekModel> data, string Token)
                {
                    ResultModel<List<NoPolisiCekList>> res = new ResultModel<List<NoPolisiCekList>>();

                    try
                    {
                        _http.DefaultRequestHeaders.Clear();
                        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                        var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiCekModel>>($"api/TransportTrackingV2ToFacade/GetCekNoPolisiDC", data);
                        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiCekList>>>();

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

        public async Task<ResultModel<QueryModel<ASentDataMasukDCParameter>>> SaveSentListArrivalDC(string token, QueryModel<ASentDataMasukDCParameter> File)
        {
            ResultModel<QueryModel<ASentDataMasukDCParameter>> res = new ResultModel<QueryModel<ASentDataMasukDCParameter>>();

            try
            {

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ASentDataMasukDCParameter>>("api/TransportTrackingV2ToFacade/SaveSentListArrivalDC", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ASentDataMasukDCParameter>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<ResultModel<List<GetDataAntrianMobil>>> GetAntrianMobil(string Token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2ToFacade/GetAntrianMobil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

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
        public async Task<ResultModel<int?>> GetAntrianMobilTotalRow(string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2ToFacade/GetAntrianMobilTotalRow", data);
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

        public async Task<List<DailyDelivery>> DailyDeliveryCekLMV2(QueryModel<DailyDeliveryModelQuery> data, string Token)
        {
            List<DailyDelivery> res = new List<DailyDelivery>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DailyDeliveryModelQuery>>("api/TransportTrackingV2ToFacade/DailyDeliveryCekLMV2", data);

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

        public async Task<ResultModel<ReturnMessageAntrian>> CekNopolOutboundV2(string token, QueryModel<CekNopolAntrian> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<CekNopolAntrian>>("api/TransportTrackingV2ToFacade/CekNopolOutboundV2", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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

        public async Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataProsesMuatV2(string token, QueryModel<TransportTrackingDetailParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailParam>>("api/TransportTrackingV2ToFacade/SentOutboundDataProsesMuatV2", File);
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


        public async Task<ResultModel<ReturnMessageCekLM>> CekNopolLMV2(string token, QueryModel<TransportTrackingNoPolisiParam> File)
        {
            ResultModel<ReturnMessageCekLM> res = new ResultModel<ReturnMessageCekLM>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingNoPolisiParam>>("api/TransportTrackingV2ToFacade/CekNopolLMV2", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageCekLM>>();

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


        public async Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataSelesaiMuatV2(string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>("api/TransportTrackingV2ToFacade/SentOutboundDataSelesaiMuatV2", File);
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

        public async Task<ResultModel<List<IsiNoPolLM>>> GetNopolLM(QueryModel<ParameterNoLM> data, string Token)
        {
            ResultModel<List<IsiNoPolLM>> res = new ResultModel<List<IsiNoPolLM>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>($"api/TransportTrackingV2ToFacade/GetNopolLM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiNoPolLM>>>();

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



        public async Task<ResultModel<ReconcileOutboundResult>> ReconcileOutboundDataSelesaiMuatV2(
    string token, QueryModel<ParameterSelesaiMuat> File)
        {
            var res = new ResultModel<ReconcileOutboundResult>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? token : $"Bearer {token}");

                var resp = await _http.PostAsJsonAsync("api/TransportTrackingV2ToFacade/ReconcileOutboundDataSelesaiMuatV2", File);
                var result = await resp.Content.ReadFromJsonAsync<ResultModel<ReconcileOutboundResult>>();

                res.Data = result?.Data;
                res.isSuccess = result?.isSuccess ?? false;
                res.ErrorCode = result?.ErrorCode;
                res.ErrorMessage = result?.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessageInsertDC>> SentUpdateDataAntrian(QueryModel<SaveUpdateAntrianDCParam> File, string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>("api/TransportTrackingV2ToFacade/SentUpdateDataAntrian", File);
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


        public async Task<ResultModel<List<IsiDataMOD>>> GetDataModApproved(QueryModel<GetDataMODParam> data, string Token)
        {
            ResultModel<List<IsiDataMOD>> res = new ResultModel<List<IsiDataMOD>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2ToFacade/GetDataModApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiDataMOD>>>();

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


        public async Task<ResultModel<List<IsiDetailDataMOD>>> GetDetailDataModApproved(QueryModel<GetDataMODParam> data, string Token)
        {
            ResultModel<List<IsiDetailDataMOD>> res = new ResultModel<List<IsiDetailDataMOD>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2ToFacade/GetDetailDataModApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiDetailDataMOD>>>();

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


        public async Task<ResultModel<ReturnMessageInsertDC>> UpdateApprovedMOD(string token, QueryModel<UpdateApprovedMODParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<UpdateApprovedMODParam>>("api/TransportTrackingV2ToFacade/UpdateApprovedMOD", File);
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

        public async Task<List<DailyDelivery>> DailyDeliveryCekLMMultiDropV2(QueryModel<DailyDeliveryMultiDropModelQuery> data, string Token)
        {
            List<DailyDelivery> res = new List<DailyDelivery>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DailyDeliveryMultiDropModelQuery>>("api/TransportTrackingV2ToFacade/DailyDeliveryCekLMMultiDropV2", data);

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
        public async Task<ResultModel<ReturnMessageAntrian>> GetDataKeluarDC(string token, QueryModel<ParameterNoLM> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>("api/TransportTrackingV2ToFacade/GetDataKeluarDC", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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
        public async Task<ResultModel<ReturnMessageInsertDC>> SentInsertKeluarDC(QueryModel<SaveUpdateAntrianDCParam> File, string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>("api/TransportTrackingV2ToFacade/SentInsertKeluarDC", File);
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

        public async Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataProsesMuatMultiDropV2(string token, QueryModel<TransportTrackingMultiDropParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingMultiDropParam>>("api/TransportTrackingV2ToFacade/SentOutboundDataProsesMuatMultiDropV2", File);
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

        public async Task<ResultModel<ReturnMessageAntrian>> GetDataStore(string token, QueryModel<TransportTrackingSentDataTokoParam> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentDataTokoParam>>("api/TransportTrackingV2ToFacade/GetDataStore", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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

        public async Task<ResultModel<ReturnMessageInsertDC>> SentInsertMasukToko(QueryModel<TransportTrackingSaveMasukTokoParam> File, string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveMasukTokoParam>>("api/TransportTrackingV2ToFacade/SentInsertMasukToko", File);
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

        public async Task<ResultModel<ReturnMessageInsertDC>> SentOutboundDataSelesaiMuatAwalV2(string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>("api/TransportTrackingV2ToFacade/SentOutboundDataSelesaiMuatAwalV2", File);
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

        public async Task<ResultModel<ReturnMessageInsertDC>> SentInsertSelesaiBongkarToko(QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam> File, string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam>>("api/TransportTrackingV2ToFacade/SentInsertSelesaiBongkarToko", File);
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

        public async Task<ResultModel<ReturnMessageAntrian>> GetNopolInbound(QueryModel<SentDataProsesBongkarInbound> File, string token)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SentDataProsesBongkarInbound>>("api/TransportTrackingV2ToFacade/GetNopolInbound", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();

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

        public async Task<ResultModel<ReturnMessageInsertDC>> SentInsertSelesaiBongkarInbound(QueryModel<TransportTrackingSaveSelesaiBongkarParam> File, string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarParam>>("api/TransportTrackingV2ToFacade/SentInsertSelesaiBongkarInbound", File);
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


        public async Task<ResultModel<ReturnMessageInsertDC>> SentInsertKeluarDCInbound(QueryModel<SaveInsertKeluarDCInboundParam> File, string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SaveInsertKeluarDCInboundParam>>("api/TransportTrackingV2ToFacade/SentInsertKeluarDCInbound", File);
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


        public async Task<ResultModel<List<GetDataAntrianMobil>>> GetAntrianMobilInbound(string Token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2ToFacade/GetAntrianMobilInbound", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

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

        public async Task<ResultModel<int?>> GetAntrianMobilInboundTotalRow(string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2ToFacade/GetAntrianMobilInboundTotalRow", data);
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


        public async Task<ResultModel<List<DetailDataINModel>>> GetDetailTrackingMobilDCSupplierIN(QueryModel<DetailTrackingMobilINModel> data, string Token)
        {
            ResultModel<List<DetailDataINModel>> res = new ResultModel<List<DetailDataINModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2ToFacade/GetDetailTrackingMobilDCSupplierIN", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataINModel>>>();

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

        public async Task<ResultModel<List<TransportTrackingFileIN>>> GetDetailFotoTrackingMobilDCIN(string InboundId, Int32 locationid, string Token)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2ToFacade/GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}");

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

        public async Task<ResultModel<List<DetailDataOUTModel>>> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilINModel> data, string Token)
        {
            ResultModel<List<DetailDataOUTModel>> res = new ResultModel<List<DetailDataOUTModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2ToFacade/GetDetailTrackingMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataOUTModel>>>();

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
        public async Task<ResultModel<List<TransportTrackingFileIN>>> GetDetailFotoTrackingMobilDCOUT(string OutbondId, Int32 locationid, string Token)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2ToFacade/GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}");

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
        public async Task<ResultModel<byte[]>> GetDataReportMobilDC(QueryModel<GetDataTrackingParam> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataTrackingParam>>($"api/TransportTrackingV2ToFacade/GetDataReportMobilDC", data);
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
