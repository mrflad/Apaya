using Microsoft.AspNetCore.Mvc;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using SupplyChainApplication.Shared.MainModel.TransportTrackingV2;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/TransportTrackingV2ToFacade")]
    [ApiController]
    public class TransportTrackingV2Controller : ControllerBase
        {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;


        public TransportTrackingV2Controller(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        [HttpPost("GetTypeKendaraan")]
        public async Task<IActionResult> GetTypeKendaraan([FromHeader(Name = "Authorization")] string token, QueryModel<GetParameterFromSite> data)
        {
            ResultModel<List<AGetTypeTruckModel>> res = new ResultModel<List<AGetTypeTruckModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetParameterFromSite>>($"api/TransportTrackingV2FACADE/GetTypeKendaraan", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AGetTypeTruckModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("GetCekNoPolisiDC")]
        public async Task<IActionResult> GetCekNoPolisiDC([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiCekModel> data)
        {
            ResultModel<List<NoPolisiCekList>> res = new ResultModel<List<NoPolisiCekList>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiCekModel>>($"api/TransportTrackingV2FACADE/GetCekNoPolisiDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiCekList>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SaveSentListArrivalDC")]
        public async Task<IActionResult> UpdatePicklistStatus([FromHeader(Name = "Authorization")] string token, QueryModel<ASentDataMasukDCParameter> File)
        {

            ResultModel<QueryModel<ASentDataMasukDCParameter>> res = new ResultModel<QueryModel<ASentDataMasukDCParameter>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ASentDataMasukDCParameter>>("api/TransportTrackingV2FACADE/SaveSentListArrivalDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ASentDataMasukDCParameter>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
                actionResult = Ok(res);

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetAntrianMobil")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2FACADE/GetAntrianMobil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetAntrianMobilTotalRow")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2FACADE/GetAntrianMobilTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }
        [HttpPost("DailyDeliveryCekLMV2")]
        public async Task<IActionResult> DailyDeliveryCekLM([FromHeader(Name = "Authorization")] string token, QueryModel<DailyDeliveryModelQuery> data)
        {
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", token);
                var result = await _http.PostAsJsonAsync("api/TransportTrackingV2FACADE/DailyDeliveryCekLMV2", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<List<DailyDelivery>>();
                    return respBody != null ? Ok(respBody) : BadRequest("Data tidak ditemukan.");
                }
                else
                {
                    return BadRequest("Gagal mengambil data dari FACADE.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("CekNopolOutboundV2")]
        public async Task<IActionResult> CekNopolOutbound([FromHeader(Name = "Authorization")] string token, QueryModel<CekNopolAntrian> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageAntrian dataresult = new ReturnMessageAntrian();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<CekNopolAntrian>>("api/TransportTrackingV2FACADE/CekNopolOutboundV2", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }



        [HttpPost("SentOutboundDataProsesMuatV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailParam>>("api/TransportTrackingV2FACADE/SentOutboundDataProsesMuatV2", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }



        [HttpPost("CekNopolLMV2")]
        public async Task<IActionResult> CekNopolLMV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingNoPolisiParam> File)
        {
            ResultModel<ReturnMessageCekLM> res = new ResultModel<ReturnMessageCekLM>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageCekLM dataresult = new ReturnMessageCekLM();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingNoPolisiParam>>("api/TransportTrackingV2FACADE/CekNopolLMV2", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageCekLM>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>("api/TransportTrackingV2FACADE/SentOutboundDataSelesaiMuatV2", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }
        [HttpPost("GetNopolLM")]
        public async Task<IActionResult> GetNopolLM([FromHeader(Name = "Authorization")] string token, QueryModel<ParameterNoLM> data)
        {
            ResultModel<List<IsiNoPolLM>> res = new ResultModel<List<IsiNoPolLM>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>($"api/TransportTrackingV2FACADE/GetNopolLM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiNoPolLM>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }
        [HttpPost("ReconcileOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> ReconcileOutboundDataSelesaiMuatV2(
     [FromHeader(Name = "Authorization")] string token,
     QueryModel<ParameterSelesaiMuat> File)
        {
            var res = new ResultModel<ReconcileOutboundResult>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? token : $"Bearer {token}");

                var resp = await _http.PostAsJsonAsync("api/TransportTrackingV2FACADE/ReconcileOutboundDataSelesaiMuatV2", File);
                var result = await resp.Content.ReadFromJsonAsync<ResultModel<ReconcileOutboundResult>>();

                res.Data = result?.Data;
                res.isSuccess = result?.isSuccess ?? false;
                res.ErrorCode = result?.ErrorCode;
                res.ErrorMessage = result?.ErrorMessage;

                return Ok(res);
            }
            catch
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                return BadRequest(res);
            }
        }
        [HttpPost("SentUpdateDataAntrian")]
        public async Task<IActionResult> SentUpdateDataAntrian(QueryModel<SaveUpdateAntrianDCParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>("api/TransportTrackingV2FACADE/SentUpdateDataAntrian", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("GetDataModApproved")]
        public async Task<IActionResult> GetDataModApproved(QueryModel<GetDataMODParam> data, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<IsiDataMOD>> res = new ResultModel<List<IsiDataMOD>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2FACADE/GetDataModApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiDataMOD>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetDetailDataModApproved")]
        public async Task<IActionResult> GetDetailDataModApproved(QueryModel<GetDataMODParam> data, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<IsiDetailDataMOD>> res = new ResultModel<List<IsiDetailDataMOD>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataMODParam>>($"api/TransportTrackingV2FACADE/GetDetailDataModApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<IsiDetailDataMOD>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("UpdateApprovedMOD")]
        public async Task<IActionResult> UpdateApprovedMOD([FromHeader(Name = "Authorization")] string token, QueryModel<UpdateApprovedMODParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<UpdateApprovedMODParam>>("api/TransportTrackingV2FACADE/UpdateApprovedMOD", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("DailyDeliveryCekLMMultiDropV2")]
        public async Task<IActionResult> DailyDeliveryCekLMMultiDropV2([FromHeader(Name = "Authorization")] string token, QueryModel<DailyDeliveryMultiDropModelQuery> data)
        {
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", token);
                var result = await _http.PostAsJsonAsync("api/TransportTrackingV2FACADE/DailyDeliveryCekLMMultiDropV2", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<List<DailyDelivery>>();
                    return respBody != null ? Ok(respBody) : BadRequest("Data tidak ditemukan.");
                }
                else
                {
                    return BadRequest("Gagal mengambil data dari FACADE.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("GetDataKeluarDC")]
        public async Task<IActionResult> GetDataKeluarDC([FromHeader(Name = "Authorization")] string token, QueryModel<ParameterNoLM> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageAntrian dataresult = new ReturnMessageAntrian();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<ParameterNoLM>>("api/TransportTrackingV2FACADE/GetDataKeluarDC", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentInsertKeluarDC")]
        public async Task<IActionResult> SentInsertKeluarDC(QueryModel<SaveUpdateAntrianDCParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SaveUpdateAntrianDCParam>>("api/TransportTrackingV2FACADE/SentInsertKeluarDC", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentOutboundDataProsesMuatMultiDropV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatMultiDropV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingMultiDropParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingMultiDropParam>>("api/TransportTrackingV2FACADE/SentOutboundDataProsesMuatMultiDropV2", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("GetDataStore")]
        public async Task<IActionResult> GetDataStore([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingSentDataTokoParam> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageAntrian dataresult = new ReturnMessageAntrian();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentDataTokoParam>>("api/TransportTrackingV2FACADE/GetDataStore", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentInsertMasukToko")]
        public async Task<IActionResult> SentInsertMasukToko(QueryModel<TransportTrackingSaveMasukTokoParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveMasukTokoParam>>("api/TransportTrackingV2FACADE/SentInsertMasukToko", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentOutboundDataSelesaiMuatAwalV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatAwalV2([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingSentSelesaiMuatParam> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSentSelesaiMuatParam>>("api/TransportTrackingV2FACADE/SentOutboundDataSelesaiMuatAwalV2", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentInsertSelesaiBongkarToko")]
        public async Task<IActionResult> SentInsertSelesaiBongkarToko(QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam>>("api/TransportTrackingV2FACADE/SentInsertSelesaiBongkarToko", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetNopolInbound")]
        public async Task<IActionResult> GetNopolInbound([FromHeader(Name = "Authorization")] string token, QueryModel<SentDataProsesBongkarInbound> File)
        {
            ResultModel<ReturnMessageAntrian> res = new ResultModel<ReturnMessageAntrian>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageAntrian dataresult = new ReturnMessageAntrian();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SentDataProsesBongkarInbound>>("api/TransportTrackingV2FACADE/GetNopolInbound", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageAntrian>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentInsertSelesaiBongkarInbound")]
        public async Task<IActionResult> SentInsertSelesaiBongkarInbound(QueryModel<TransportTrackingSaveSelesaiBongkarParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingSaveSelesaiBongkarParam>>("api/TransportTrackingV2FACADE/SentInsertSelesaiBongkarInbound", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentInsertKeluarDCInbound")]
        public async Task<IActionResult> SentInsertKeluarDCInbound(QueryModel<SaveInsertKeluarDCInboundParam> File, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<SaveInsertKeluarDCInboundParam>>("api/TransportTrackingV2FACADE/SentInsertKeluarDCInbound", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }



        [HttpPost("GetAntrianMobilInbound")]
        public async Task<IActionResult> GetAntrianMobilInbound([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2FACADE/GetAntrianMobilInbound", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDataAntrianMobil>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("GetAntrianMobilInboundTotalRow")]
        public async Task<IActionResult> GetAntrianMobilInboundTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetTrackingMobilModel>>($"api/TransportTrackingV2FACADE/GetAntrianMobilInboundTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("GetDetailTrackingMobilDCSupplierIN")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplierIN([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataINModel>> res = new ResultModel<List<DetailDataINModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2FACADE/GetDetailTrackingMobilDCSupplierIN", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataINModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }
        [HttpGet("GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDC([FromHeader(Name = "Authorization")] string token, string InboundId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2FACADE/GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataOUTModel>> res = new ResultModel<List<DetailDataOUTModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilINModel>>($"api/TransportTrackingV2FACADE/GetDetailTrackingMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataOUTModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDCOUT([FromHeader(Name = "Authorization")] string token, string OutbondId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFileIN>>>($"api/TransportTrackingV2FACADE/GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetDataReportMobilDC")]
        public async Task<IActionResult> GetDataReportMobilDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataTrackingParam> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataTrackingParam>>($"api/TransportTrackingV2FACADE/GetDataReportMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }
    }
}
