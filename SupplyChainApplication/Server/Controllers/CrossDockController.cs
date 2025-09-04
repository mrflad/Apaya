using Irony.Parsing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.CrossDock;
using SupplyChainApplication.Shared.MainModel.Stream;
using static System.Net.WebRequestMethods;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/CrossDock")]
    [ApiController]
    public class CrossDockController : Controller
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public CrossDockController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        #region Insert

        [HttpPost("InsertCrossDockHeader")]
        public async Task<IActionResult> InsertCrossDockHeader([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/InsertCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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

        [HttpPost("InsertCrossDockInbondDetail")]
        public async Task<IActionResult> InsertCrossDockInbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockFacade/InsertCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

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

        [HttpPost("InsertCrossDockOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockOutbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockOutbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDockFacade/InsertCrossDockOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockOutbondDetailData>>>();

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

        [HttpPost("InsertCrossDockTransitInbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitInbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDockFacade/InsertCrossDockTransitInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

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

        [HttpPost("InsertCrossDockTransitOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitOutbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDockFacade/InsertCrossDockTransitOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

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


        #endregion

        #region Update

        [HttpPost("UpdateCrossDockHeader")]
        public async Task<IActionResult> UpdateCrossDockHeader([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/UpdateCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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

        [HttpPost("UpdateCrossDockInbondDetail")]
        public async Task<IActionResult> UpdateCrossDockInbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockFacade/UpdateCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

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

        [HttpPost("UpdateCrossDockOutbondDetail")]
        public async Task<IActionResult> UpdateCrossDockOutbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockOutbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDockFacade/UpdateCrossDockOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockOutbondDetailData>>>();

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

        [HttpPost("UpdateCrossDockHeaderDelivery")]
        public async Task<IActionResult> UpdateCrossDockHeaderDelivery([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderDelivery> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDelivery>> res = new ResultModel<QueryModel<CrossDockHeaderDelivery>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDelivery>>($"api/CrossDockFacade/UpdateCrossDockHeaderDelivery", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDelivery>>>();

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

        [HttpPost("UpdateCrossDockHeaderTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderTransit([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/UpdateCrossDockHeaderTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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

        [HttpPost("UpdateCrossDockHeaderDeliveryTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderDeliveryTransit([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockFacade/UpdateCrossDockHeaderDeliveryTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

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

        [HttpPost("UpdateCrossDockInbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockInbondDetailTransit([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockFacade/UpdateCrossDockInbondDetailTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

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

        [HttpPost("UpdateCrossDockOutbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockOutbondDetailTransit([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDockFacade/UpdateCrossDockOutbondDetailTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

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

        [HttpPost("UpdateCrossDockKoliInbond")]
        public async Task<IActionResult> UpdateCrossDockKoliInbond([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDockFacade/UpdateCrossDockKoliInbond", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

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

        [HttpPost("UpdateCrossDockVendor")]
        public async Task<IActionResult> UpdateCrossDockVendor([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockVendor> data)
        {
            ResultModel<QueryModel<CrossDockVendor>> res = new ResultModel<QueryModel<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendor>>($"api/CrossDockFacade/UpdateCrossDockVendor", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockVendor>>>();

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

        [HttpPost("UpdateVendorCrossDockHeader")]
        public async Task<IActionResult> UpdateVendorCrossDockHeader([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/UpdateVendorCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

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
        [HttpPost("UpdateCrossDockPrice")]
        public async Task<IActionResult> UpdateCrossDockPrice([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockPrice> data)
        {
            ResultModel<QueryModel<CrossDockPrice>> res = new ResultModel<QueryModel<CrossDockPrice>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPrice>>($"api/CrossDockFacade/UpdateCrossDockPrice", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockPrice>>>();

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

        #endregion

        #region Get

        [HttpPost("GetCrossDockHeader")]
        public async Task<IActionResult> GetCrossDockHeader([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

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

        [HttpPost("GetCrossDockHeaderTotalRow")]
        public async Task<IActionResult> GetCrossDockHeaderTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderTotalRow", data);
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

        [HttpPost("GetCrossDockHeaderTransit")]
        public async Task<IActionResult> GetCrossDockHeaderTransit([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderTransit", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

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

        [HttpPost("GetCrossDockHeaderTransitTotalRow")]
        public async Task<IActionResult> GetCrossDockHeaderTransitTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderTransitTotalRow", data);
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

        [HttpPost("GetCrossDockHeaderId")]
        public async Task<IActionResult> GetCrossDockHeaderId([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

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

        [HttpPost("GetCrossDockHeaderIdCode")]
        public async Task<IActionResult> GetCrossDockHeaderIdCode([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderIdCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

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

        [HttpPost("GetCrossDockHeaderTR")]
        public async Task<IActionResult> GetCrossDockHeaderTR([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTR>>>();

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

        [HttpPost("GetCrossDockHeaderTracking")]
        public async Task<IActionResult> GetCrossDockHeaderTracking([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeaderTracking>> res = new ResultModel<List<CrossDockHeaderTracking>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTracking>>>();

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

        [HttpPost("GetCrossDockInbondDetail")]
        public async Task<IActionResult> GetCrossDockInbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockFacade/GetCrossDockInbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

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

        [HttpPost("GetCrossDockInbondDetailNoKoli")]
        public async Task<IActionResult> GetCrossDockInbondDetailNoKoli([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockFacade/GetCrossDockInbondDetailNoKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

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

        [HttpPost("GetCrossDockInbondDetailFile")]
        public async Task<IActionResult> GetCrossDockInbondDetailFile([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockFacade/GetCrossDockInbondDetailFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTypeFile>>>();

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

        [HttpPost("GetCrossDockOutbondDetailFile")]
        public async Task<IActionResult> GetCrossDockOutbondDetailFile([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDockFacade/GetCrossDockOutbondDetailFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTypeFile>>>();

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

        [HttpPost("GetCrossDockAllFiles")]
        public async Task<IActionResult> GetCrossDockAllFiles([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeader> data)
        {
            ResultModel<List<CrossDockTrackingFile>> res = new ResultModel<List<CrossDockTrackingFile>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeader>>($"api/CrossDockFacade/GetCrossDockAllFiles", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTrackingFile>>>();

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

        [HttpPost("GetCrossDockDownloadFile")]
        public async Task<IActionResult> GetCrossDockDownloadFile([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockTypeFile> data)
        {
            ResultModel<CrossDockTypeFile> res = new ResultModel<CrossDockTypeFile>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockTypeFile>>($"api/CrossDockFacade/GetCrossDockDownloadFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockTypeFile>>();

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

        [HttpPost("GetCrossDockOutbondDetail")]
        public async Task<IActionResult> GetCrossDockOutbondDetail([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDockFacade/GetCrossDockOutbondDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpPost("GetCrossDockOutbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockOutbondDetailByCrossDockID([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockFacade/GetCrossDockOutbondDetailByCrossDockID", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpPost("GetCrossDockTransitInbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockTransitInbondDetailByCrossDockID([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockFacade/GetCrossDockTransitInbondDetailByCrossDockID", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpPost("GetCrossDockTransitOutbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockTransitOutbondDetailByCrossDockID([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDockFacade/GetCrossDockTransitOutbondDetailByCrossDockID", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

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

        [HttpGet("GetCrossDockVendor")]
        public async Task<IActionResult> GetCrossDockVendor([FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<CrossDockVendor>>>($"api/CrossDockFacade/GetCrossDockVendor");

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

        [HttpPost("GetCrossDockPrice")]
        public async Task<IActionResult> GetCrossDockPrice([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockPrice> res = new ResultModel<CrossDockPrice>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockPrice", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockPrice>>();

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

        [HttpPost("GetDataDOWithValue")]
        public async Task<IActionResult> GetDataDOWithValue([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockLMData> data)
        {
            ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockLMData>>($"api/CrossDockFacade/GetDataDOWithValue", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTR>>>();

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

        [HttpPost("GetCrossDockSummary")]
        public async Task<IActionResult> GetCrossDockSummary([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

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

        [HttpPost("GetCrossDockSummaryTotalRow")]
        public async Task<IActionResult> GetCrossDockSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockSummaryTotalRow", data);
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

        [HttpPost("GetCrossDockData")]
        public async Task<IActionResult> GetCrossDockData([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDockFacade/GetCrossDockData", data);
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

        [HttpPost("GetCrossDockVendorData")]
        public async Task<IActionResult> GetCrossDockVendorData([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockVendorData> data)
        {
            ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendorData>>($"api/CrossDockFacade/GetCrossDockVendorData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockVendor>>>();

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

        [HttpPost("GetCrossDockVendorTotalRow")]
        public async Task<IActionResult> GetCrossDockVendorTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockVendorData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendorData>>($"api/CrossDockFacade/GetCrossDockVendorTotalRow", data);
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
        [HttpPost("GetCrossDockPriceData")]
        public async Task<IActionResult> GetCrossDockPriceData([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockPriceData> data)
        {
            ResultModel<List<CrossDockPrice>> res = new ResultModel<List<CrossDockPrice>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPriceData>>($"api/CrossDockFacade/GetCrossDockPriceData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockPrice>>>();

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

        [HttpPost("GetCrossDockPriceTotalRow")]
        public async Task<IActionResult> GetCrossDockPriceTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<CrossDockPriceData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<CrossDockPriceData>>($"api/CrossDockFacade/GetCrossDockPriceTotalRow", data);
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
        #endregion

        #region Download
        [HttpPost("CrossDockDownloadReportYear")]
        public async Task<IActionResult> CrossDockDownloadReportYear([FromHeader(Name = "Authorization")] string token, QueryModel<reqCrossDockDownloadReportYear> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDockFacade/CrossDockDownloadReportYear", data);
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
        [HttpPost("CrossDockDownloadOTSReportYear")]
        public async Task<IActionResult> CrossDockDownloadOTSReportYear([FromHeader(Name = "Authorization")] string token, QueryModel<reqCrossDockDownloadReportYear> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDockFacade/CrossDockDownloadOTSReportYear", data);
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
        #endregion
    }

}
