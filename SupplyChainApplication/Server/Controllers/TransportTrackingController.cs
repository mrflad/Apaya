using Microsoft.AspNetCore.Mvc;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.TransportTracking;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/TransportTrackingToFacade")]
    [ApiController]
    public class TransportTrackingController : ControllerBase 
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;


        public TransportTrackingController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        [HttpPost("GetNopolDriver")]
        public async Task<IActionResult> GetItemDetailsToko([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingFACADE/GetNopolDriver", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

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

        [HttpPost("SentAvailable")]
        public async Task<IActionResult> SentAvailable([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailData> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailData>>("api/TransportTrackingFACADE/SentAvailable", File);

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

       

        [HttpPost("SuggestExpedition")]
        public async Task<IActionResult> SuggestExpedition([FromHeader(Name = "Authorization")] string token, QueryModel<SearchExpeditionModel> data)
        {
            ResultModel<List<SuggestExpeditionModel>> res = new ResultModel<List<SuggestExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SearchExpeditionModel>>($"api/TransportTrackingFACADE/SuggestExpedition", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SuggestExpeditionModel>>>();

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

        [HttpPost("SentSuggestExpeditionData")]
        public async Task<IActionResult> SentSuggestExpeditionData([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingInitialMoel> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingInitialMoel>>("api/TransportTrackingFACADE/SentSuggestExpeditionData", File);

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

        [HttpPost("DailyDeliveryCekLM")]
        public async Task<IActionResult> DailyDeliveryCekLM([FromHeader(Name = "Authorization")] string token, QueryModel<DailyDeliveryModelQuery> data)
        {
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", token);
                var result = await _http.PostAsJsonAsync("api/TransportTrackingFACADE/DailyDeliveryCekLM", data);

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


        [HttpPost("CekNopolOutbound")]
        public async Task<IActionResult> CekNopolOutbound([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingFACADE/CekNopolOutbound", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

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



        [HttpPost("GetInitialTransportTrackingService")]
        public async Task<IActionResult> GetInitialTransportTrackingService([FromHeader(Name = "Authorization")] string token, QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<TransportTrackingInitial>> res = new ResultModel<List<TransportTrackingInitial>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingFACADE/GetInitialTransportTrackingService", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<TransportTrackingInitial>>>();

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

        [HttpPost("SentOutboundData")]
        public async Task<IActionResult> SentOutboundData([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutbound> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingFACADE/SentOutboundData", File);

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

        [HttpPost("SearchExpedition")]
        public async Task<IActionResult> SearchExpedition([FromHeader(Name = "Authorization")] string token, QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetInitialTransportTracking>>($"api/TransportTrackingFACADE/SearchExpedition", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SearchExpeditionModel>>>();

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

        [HttpPost("SentOutboundDataSelesaiMuat")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuat([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat>>("api/TransportTrackingFACADE/SentOutboundDataSelesaiMuat", File);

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
        [HttpPost("CekNopolSelesaiMuat")]
        public async Task<IActionResult> CekNopolSelesaiMuat([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiDataSelesaiMuat>> res = new ResultModel<List<NoPolisiDataSelesaiMuat>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingFACADE/CekNopolSelesaiMuat", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiDataSelesaiMuat>>>();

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

        [HttpPost("SentMeninggalkanDC")]
        public async Task<IActionResult> SentMeninggalkanDC([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataPintuKeluar> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataPintuKeluar>>("api/TransportTrackingFACADE/SentMeninggalkanDC", File);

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

        [HttpPost("CekNopolMasukToko")]
        public async Task<IActionResult> CekNopolMasukToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiDataMasukToko>> res = new ResultModel<List<NoPolisiDataMasukToko>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingFACADE/CekNopolMasukToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiDataMasukToko>>>();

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

        [HttpPost("SentKedatanganToko")]
        public async Task<IActionResult> SentKedatanganToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataToko> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingFACADE/SentKedatanganToko", File);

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


        [HttpPost("CekLMnya")]
        public async Task<IActionResult> CekLMnya([FromHeader(Name = "Authorization")] string token, QueryModel<CekLMToko> data)
        {
            ResultModel<List<CekLMModelnya>> res = new ResultModel<List<CekLMModelnya>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CekLMToko>>($"api/TransportTrackingFACADE/CekLMnya", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CekLMModelnya>>>();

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


        [HttpPost("SentProsesBongkarToko")]
        public async Task<IActionResult> SentProsesBongkarToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataToko> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingFACADE/SentProsesBongkarToko", File);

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

        [HttpPost("SentSelesaiBongkarToko")]
        public async Task<IActionResult> SentSelesaiBongkarToko([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataToko> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataToko>>("api/TransportTrackingFACADE/SentSelesaiBongkarToko", File);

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

        [HttpPost("GetHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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
        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingFACADE/GetDetailTrackingMobilDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTrackingMobil>>>();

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
        [HttpPost("GetHeaderPicklistTokoSummaryTotalRow")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetHeaderPicklistTokoSummaryTotalRow", data);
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

        [HttpPost("FindExpeditionData")]
        public async Task<IActionResult> FindExpeditionData([FromHeader(Name = "Authorization")] string token, QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoPolisiDataModel>>($"api/TransportTrackingFACADE/FindExpeditionData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SearchExpeditionModel>>>();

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

        [HttpPost("SentInboundData")]
        public async Task<IActionResult> SentInboundData([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutbound> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingFACADE/SentInboundData", File);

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


        [HttpPost("SentInboundDataSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSelesaiBongkar([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutbound> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutbound>>("api/TransportTrackingFACADE/SentInboundDataSelesaiBongkar", File);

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


        [HttpPost("SentMenungguMuatan")]
        public async Task<IActionResult> SentMenungguMuatan([FromHeader(Name = "Authorization")] string token, QueryModel<SentScanLPDC> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<SentScanLPDC>>("api/TransportTrackingFACADE/SentMenungguMuatan", File);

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

        [HttpPost("CekLMDulu")]
        public async Task<IActionResult> CekLMDulu([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataOutboundLM>>($"api/TransportTrackingFACADE/CekLMDulu", data);
                var respBody = await resault.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiData>>>();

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

      


        [HttpGet("GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDC([FromHeader(Name = "Authorization")] string token, string IdStatus, string IdHeaderLPDC, string idtracking, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingFACADE/GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}");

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

        [HttpPost("CancelData")]
        public async Task<IActionResult> CancelData([FromHeader(Name = "Authorization")] string token, QueryModel<SentScanLPDCCancel> Data)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<SentScanLPDCCancel>>("api/TransportTrackingFACADE/CancelData", Data);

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
        [HttpPost("SentKedatanganSupplier")]
        public async Task<IActionResult> SentKedatanganSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDataSupplier> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDataSupplier>>("api/TransportTrackingFACADE/SentKedatanganSupplier", File);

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


        [HttpPost("GetDataNoPolisiSupplier")]
        public async Task<IActionResult> GetDataNoPolisiSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataSupplierModel> data)
        {
            ResultModel<List<NoPolisiSupplierData>> res = new ResultModel<List<NoPolisiSupplierData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataSupplierModel>>($"api/TransportTrackingFACADE/GetDataNoPolisiSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiSupplierData>>>();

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
        [HttpPost("SentInboundDataSupplier")]
        public async Task<IActionResult> SentInboundDataSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingFACADE/SentInboundDataSupplier", File);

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

        [HttpPost("SentInboundDataSupplierSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSupplierSelesaiBongkar([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingFACADE/SentInboundDataSupplierSelesaiBongkar", File);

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

        [HttpPost("SentInboundDataSupplierMeninggalkanDC")]
        public async Task<IActionResult> SentInboundDataSupplierMeninggalkanDC([FromHeader(Name = "Authorization")] string token, QueryModel<TransportTrackingDetailDataInboundSupplier> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<TransportTrackingDetailDataInboundSupplier>>("api/TransportTrackingFACADE/SentInboundDataSupplierMeninggalkanDC", File);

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

        [HttpPost("GetSummarySupplier")]
        public async Task<IActionResult> GetSummarySupplier([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetSummarySupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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

        [HttpPost("GetSummarySupplierTotalRow")]
        public async Task<IActionResult> GetSummarySupplierTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetSummarySupplierTotalRow", data);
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

        [HttpPost("GetDetailTrackingMobilDCSupplier")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplier([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<NoPolisiSupplierDataModel>> res = new ResultModel<List<NoPolisiSupplierDataModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingFACADE/GetDetailTrackingMobilDCSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoPolisiSupplierDataModel>>>();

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


        [HttpPost("GetAllHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetAllHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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

        [HttpPost("GetAllHeaderPicklistTokoSummaryTotalRow")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetAllHeaderPicklistTokoSummaryTotalRow", data);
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




        [HttpPost("GetAllSummaryTokoReport")]
        public async Task<IActionResult> GetAllSummaryTokoReport([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetAllSummaryTokoReport", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetSummaryMobil>>>();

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

        [HttpPost("GetAllSummaryTokoReportTotalRow")]
        public async Task<IActionResult> GetAllSummaryTokoReportTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderTrackingMobilModel>>($"api/TransportTrackingFACADE/GetAllSummaryTokoReportTotalRow", data);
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



        [HttpPost("GetDetailTrackingToko")]
        public async Task<IActionResult> GetDetailTrackingToko([FromHeader(Name = "Authorization")] string token, QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailTrackingMobilModel>>($"api/TransportTrackingFACADE/GetDetailTrackingToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTrackingMobil>>>();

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


        [HttpGet("GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilToko([FromHeader(Name = "Authorization")] string token, string IdStatus, string IdHeaderLPDC, string idtracking, string fromSideID)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingFACADE/GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}");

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



        [HttpGet("GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilSupplierDC([FromHeader(Name = "Authorization")] string token, string IdStatus, string IdHeaderSupplier, string idtrackingSupplier, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<TransportTrackingFile>>>($"api/TransportTrackingFACADE/GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}");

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

        [HttpPost("GetReportExpeditionDC")]
        public async Task<IActionResult> GetReportExpeditionDC([FromHeader(Name = "Authorization")] string token, QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingFACADE/GetReportExpeditionDC", data);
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


        [HttpPost("GetReportSupplierDC")]
        public async Task<IActionResult> GetReportSupplierDC([FromHeader(Name = "Authorization")] string token, QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReportParamExpeditionDC>>($"api/TransportTrackingFACADE/GetReportSupplierDC", data);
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
