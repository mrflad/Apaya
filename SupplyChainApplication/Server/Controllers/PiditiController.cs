using Microsoft.AspNetCore.Mvc;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Net.Http.Json;

namespace SupplyChainApplication.Server.Controllers
{
    [Route("api/PiditiToFacade")]
    [ApiController]

    public class PiditiController : ControllerBase
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public PiditiController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _configuration = config;
            _http.BaseAddress = new Uri(_configuration.GetValue<string>("ConnectionStrings:SCFacade"));
        }

        [HttpPost("InsertHeaderAndDetailPicklist")]
        public async Task<IActionResult> InsertHeaderAndDetailPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessagePicklist dataresult = new ReturnMessagePicklist();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiFACADE/InsertHeaderAndDetailPicklist", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();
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

        [HttpPost("InsertHeaderAndDetailDataDC")]
        public async Task<IActionResult> InsertHeaderAndDetailDataDC([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailDataDCModel> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataDCModel>>("api/PiditiFACADE/InsertHeaderAndDetailDataDC", File);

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




        [HttpGet("GetHeaderPicklist/{departureSite}")]
        public async Task<IActionResult> GetHeaderPicklist([FromHeader(Name = "Authorization")] string token, Int32 departureSite)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>($"api/PiditiFACADE/GetHeaderPicklist/{departureSite}");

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

        [HttpGet("GetHeaderPicklistToko/{idstatus}/{toSiteId}")]
        public async Task<IActionResult> GetHeaderPicklistToko(string idstatus, string toSiteId, [FromHeader(Name = "Authorization")] string token)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>($"api/PiditiFACADE/GetHeaderPicklistToko/{idstatus}/{toSiteId}");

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

        //d
        [HttpGet("GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber([FromHeader(Name = "Authorization")] string token, decimal itemNo, string initials, Int32 IdSite, string lotts)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiFACADE/GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}");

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

        [HttpGet("GetDetailPicklist/{idHeaderPicklist}")]
        public async Task<IActionResult> GetDetailPicklist(decimal idHeaderPicklist)
        {
            ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/FACADE/GetDetailPicklist/{idHeaderPicklist}");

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
        [HttpGet("GetHeaderDataDC/{departureSite}")]
        public async Task<IActionResult> GetHeaderDataDC(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiFACADE/GetHeaderDataDC/{departureSite}");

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
        [HttpGet("GetDetailDataDC/{idHeaderDataDc}")]
        public async Task<IActionResult> GetDetailDataDC(decimal idHeaderDataDc)
        {
            ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/PiditiFACADE/GetDetailDataDC/{idHeaderDataDc}");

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
        [HttpGet("GetHeaderDataToko/{departureSite}")]
        public async Task<IActionResult> GetHeaderDataToko(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiFACADE/GetHeaderDataToko/{departureSite}");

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
        [HttpGet("GetDetailDataToko/{idHeaderDataToko}")]
        public async Task<IActionResult> GetDetailDataToko(decimal idHeaderDataToko)
        {
            ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiFACADE/GetDetailDataToko/{idHeaderDataToko}");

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

        [HttpGet("GetItemDetailsByBarcode/{barcode}/{initials}/{IdSite}")]
        public async Task<IActionResult> GetItemDetailsByBarcode([FromHeader(Name = "Authorization")] string token, Int64 barcode, string initials, Int32 IdSite)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiFACADE/GetItemDetailsByBarcode/{barcode}/{initials}/{IdSite}");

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

        [HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{IdSite}")]
        public async Task<IActionResult> GetItemLottable2ByBarcode([FromHeader(Name = "Authorization")] string token, Int64 barcode, string initials, Int32 IdSite)
        {
            ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiFACADE/GetItemLottable2ByBarcode/{barcode}/{initials}/{IdSite}");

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

        [HttpGet("GetItemDetailsByBarcodess/{IdSite}")]
		public async Task<IActionResult> GetItemDetailsByBarcodess([FromHeader(Name = "Authorization")] string token, Int32 IdSite)
		{
			ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
			IActionResult actionResult = null;

			try
			{
				_http.DefaultRequestHeaders.Clear();
				_http.DefaultRequestHeaders.Add("Authorization", $"{token}");

				var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiFACADE/GetItemDetailsByBarcodess/{IdSite}");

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

		[HttpGet("GetItemDetailsToko/{barcode}/{noKoli}")]
        public async Task<IActionResult> GetItemDetailsToko([FromHeader(Name = "Authorization")] string token, Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsToko>>>($"api/PiditiFACADE/GetItemDetailsToko/{barcode}/{noKoli}");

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

        [HttpGet("GetItemDetailsTokoLott/{barcode}/{noKoli}")]
        public async Task<IActionResult> GetItemDetailsTokoLott([FromHeader(Name = "Authorization")] string token, Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiFACADE/GetItemDetailsTokoLott/{barcode}/{noKoli}");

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

        [HttpGet("GetReconciledDC/{departureSite}/{initials}")]
        public async Task<IActionResult> GetReconciledDC([FromHeader(Name = "Authorization")] string token, string departureSite, string initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/GetReconciledDC/{departureSite}/{initials}");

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

        [HttpGet("GetDataByWaveNumber/{toSideId}/{initials}")]
        public async Task<IActionResult> GetDataByWaveNumber([FromHeader(Name = "Authorization")] string token, int toSideId, string initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/GetDataByWaveNumber/{toSideId}/{initials}");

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


        [HttpGet("GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}")]
        public async Task<IActionResult> GetDataByWaveNumbertoko([FromHeader(Name = "Authorization")] string token, string initials, int toSideId, string noKolis)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}");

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


        [HttpGet("CreateQRCode/{departureSite}")]
        public async Task<IActionResult> CreateQRCode(decimal departureSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/CreateQRCode/{departureSite}");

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

        [HttpGet("GetReconciledDCHeader/{departureSite}/{initials}")]
        public async Task<IActionResult> GetReconciledDCHeader([FromHeader(Name = "Authorization")] string token, string departureSite, string initials)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiFACADE/GetReconciledDCHeader/{departureSite}/{initials}");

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

        [HttpGet("GetReconciledTokoHeader/{toSiteId}/{initials}")]
        public async Task<IActionResult> GetReconciledTokoHeader([FromHeader(Name = "Authorization")] string token, string toSiteId, string initials)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>($"api/PiditiFACADE/GetReconciledTokoHeader/{toSiteId}/{initials}");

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



        [HttpGet("LoadData/{waveNumber}/{toSideId}")]
        public async Task<IActionResult> LoadData([FromHeader(Name = "Authorization")] string token, string waveNumber, int toSideId)
        {
            List<LoadData> res = new List<LoadData>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<List<LoadData>>($"api/PiditiFACADE/LoadData/{waveNumber}/{toSideId}");

                //if (result.isSuccess)
                //{
                //    res.Data = result.Data;

                //    res.isSuccess = result.isSuccess;
                //    res.ErrorCode = result.ErrorCode;
                //    res.ErrorMessage = result.ErrorMessage;

                //    actionResult = Ok(res);
                //}
                //else
                //{
                //    res.Data = null;

                //    res.isSuccess = result.isSuccess;
                //    res.ErrorCode = result.ErrorCode;
                //    res.ErrorMessage = result.ErrorMessage;

                actionResult = Ok(result);
                //}

            }
            catch (Exception ex)
            {
                //res.Data = null;
                //res.isSuccess = false;
                //res.ErrorCode = "99";
                //res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateDetailDataDCStatus")]
        public async Task<IActionResult> UpdateDetailDataDCStatus([FromHeader(Name = "Authorization")] string token, QueryModel<DetailDataDCStatusUpdateModel> data)
        {

            ResultModel<QueryModel<DetailDataDCStatusUpdateModel>> res = new ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDCStatusUpdateModel>>("api/PiditiFACADE/UpdateDetailDataDCStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>>();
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


        [HttpPost("UpdateDetailDataPicklistStatus")]
        public async Task<IActionResult> UpdateDetailDataPicklistStatus([FromHeader(Name = "Authorization")] string token, QueryModel<PicklistUpdateModel> data)
        {

            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiFACADE/UpdateDetailDataPicklistStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();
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

        [HttpPost("UpdateDetailDataPicklistStatusToko")]
        public async Task<IActionResult> UpdateDetailDataPicklistStatusToko([FromHeader(Name = "Authorization")] string token, QueryModel<PicklistUpdateModel> data)
        {

            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiFACADE/UpdateDetailDataPicklistStatusToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();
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

        [HttpPost("UpdateRejectDetailDataTokoStatus")]
        public async Task<IActionResult> UpdateRejectDetailDataTokoStatus([FromHeader(Name = "Authorization")] string token, QueryModel<UpdateRejectDetailDataTokoStatus> data)
        {

            ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateRejectDetailDataTokoStatus>>("api/PiditiFACADE/UpdateRejectDetailDataTokoStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>>();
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

        [HttpGet("GenerateInitial")]
        public async Task<IActionResult> GenerateInitial()
        {
            ResultModel<InitialModel> res = new ResultModel<InitialModel>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<InitialModel>>($"api/PiditiFACADE/GenerateInitial/");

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

        [HttpGet("GetInitialByIdHeaderPicklist/{initial}/{toSideId}")]
        public async Task<IActionResult> GetInitialByIdHeaderPicklist([FromHeader(Name = "Authorization")] string token, string initial, int toSideId)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/GetInitialByIdHeaderPicklist/{initial}/{toSideId}");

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

        [HttpPost("UpdateAndLogDetailPicklistTotalQty")]
        public async Task<IActionResult> UpdateAndLogDetailPicklistTotalQty([FromHeader(Name = "Authorization")] string token, QueryModel<PicklistDetailUpdateModel> File)
        {

            ResultModel<QueryModel<PicklistDetailUpdateModel>> res = new ResultModel<QueryModel<PicklistDetailUpdateModel>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistDetailUpdateModel>>("api/PiditiFACADE/UpdateAndLogDetailPicklistTotalQty", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistDetailUpdateModel>>>();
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

        [HttpGet("GetHistoryEditPicklistByDetailId/{idDetailPicklist}")]
        public async Task<IActionResult> GetHistoryEditPicklistByDetailId([FromHeader(Name = "Authorization")] string token, int idDetailPicklist)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>($"api/PiditiFACADE/GetHistoryEditPicklistByDetailId/{idDetailPicklist}");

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

        [HttpGet("GetHistoryRejectPicklistByDetailId/{idDetailPicklist}")]
        public async Task<IActionResult> GetHistoryRejectPicklistByDetailId([FromHeader(Name = "Authorization")] string token, int idDetailPicklist)
        {
            ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>($"api/PiditiFACADE/GetHistoryRejectPicklistByDetailId/{idDetailPicklist}");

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

        [HttpPost("UpdatePicklistStatus")]
        public async Task<IActionResult> UpdatePicklistStatus([FromHeader(Name = "Authorization")] string token, QueryModel<AllUpdateModelcs> File)
        {

            ResultModel<QueryModel<AllUpdateModelcs>> res = new ResultModel<QueryModel<AllUpdateModelcs>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllUpdateModelcs>>("api/PiditiFACADE/UpdatePicklistStatus", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllUpdateModelcs>>>();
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
        [HttpPost("UpdateApprovedStatus")]
        public async Task<IActionResult> UpdateApprovedStatus([FromHeader(Name = "Authorization")] string token, QueryModel<AllApprovedModelcs> File)
        {

            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiFACADE/UpdateApprovedStatus", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();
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

        [HttpPost("UpdateApprovedStatusToko")]
        public async Task<IActionResult> UpdateApprovedStatusToko([FromHeader(Name = "Authorization")] string token, QueryModel<AllApprovedModelcs> File)
        {

            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiFACADE/UpdateApprovedStatusToko", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();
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


        [HttpGet("GetDataNoKoli/{initials}/{toSideId}")]
        public async Task<IActionResult> GetDataNoKoli(string initials, Int32 toSideId)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataNoKoli>>>($"api/PiditiFACADE/GetDataNoKoli/{initials}/{toSideId}");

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


        [HttpPost("InsertHeaderAndDetailDataToko")]
        public async Task<IActionResult> InsertHeaderAndDetailDataToko([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailDataTokoModelInsert> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataTokoModelInsert>>("api/PiditiFACADE/InsertHeaderAndDetailDataToko", File);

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

        [HttpGet("GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}")]
        public async Task<IActionResult> GetDataByInitialAndItemNo([FromHeader(Name = "Authorization")] string token, string initials, string itemNo, string tosideid, string lottaw)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>($"api/PiditiFACADE/GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}");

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

        [HttpPost("InsertHeaderAndDetailPicklistTambahan")]
        public async Task<IActionResult> InsertHeaderAndDetailPicklistTambahan([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiFACADE/InsertHeaderAndDetailPicklistTambahan", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();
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


        [HttpGet("GetDataSJKoli/{initials}/{departurSite}")]
        public async Task<IActionResult> GetDataSJKoli([FromHeader(Name = "Authorization")] string token, string initials, int departurSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/GetDataSJKoli/{initials}/{departurSite}");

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

        [HttpGet("GetHistoryInitialWithStatus/{initial}")]
        public async Task<IActionResult> GetHistoryInitialWithStatus([FromHeader(Name = "Authorization")] string token, string initial)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>($"api/PiditiFACADE/GetHistoryInitialWithStatus/{initial}");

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

        [HttpPost("InsertMasterItem")]
        public async Task<IActionResult> InsertMasterItem([FromHeader(Name = "Authorization")] string token, QueryModel<MasterItemModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<MasterItemModel>>("api/PiditiFACADE/InsertMasterItem", File);

                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();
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

        [HttpGet("GetItemByItemNoMasterItem/{itemNo}")]
        public async Task<IActionResult> GetItemByItemNoMasterItem([FromHeader(Name = "Authorization")] string token, string itemNo)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<Item>>>($"api/PiditiFACADE/GetItemByItemNoMasterItem/{itemNo}");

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

        [HttpPost("GetDetailDataDCScale")]
        public async Task<IActionResult> GetDetailDataDCScale([FromHeader(Name = "Authorization")] string token, QueryModel<DataScale> Data)
        {
            ResultModel<List<DataScale>> res = new ResultModel<List<DataScale>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiFACADE/GetDetailDataDCScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataScale>>>();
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

        [HttpPost("InsertDataRekonsileDCScale")]
        public async Task<IActionResult> InsertDataRekonsileDCScale([FromHeader(Name = "Authorization")] string token, QueryModel<DataScale> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiFACADE/InsertDataRekonsileDCScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentDataScale")]
        public async Task<IActionResult> SentDataScale([FromHeader(Name = "Authorization")] string token, QueryModel<List<DataScale>> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>($"api/PiditiFACADE/SentDataScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateDetailDataDCScale")]
        public async Task<IActionResult> UpdateDetailDataDCScale([FromHeader(Name = "Authorization")] string token, QueryModel<List<DataScale>> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>($"api/PiditiFACADE/UpdateDetailDataDCScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateItemName")]
        public async Task<IActionResult> UpdateItemName([FromHeader(Name = "Authorization")] string token, QueryModel<EditItemName> data)
        {

            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiFACADE/UpdateItemName", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<EditItemName>>>();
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
        [HttpGet("GetDataByNoKoli/{noKoli}")]
        public async Task<IActionResult> GetDataByNoKoli([FromHeader(Name = "Authorization")] string token, string noKoli)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<NoKoliData>>>($"api/PiditiFACADE/GetDataByNoKoli/{noKoli}");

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
        [HttpGet("GetHistoryInitialWithStatusDownload/{initial}")]
        public async Task<IActionResult> GetHistoryInitialWithStatusDownload([FromHeader(Name = "Authorization")] string token, string initial)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiFACADE/GetHistoryInitialWithStatusDownload/{initial}");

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
        [HttpGet("GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottable2}")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC([FromHeader(Name = "Authorization")] string token, decimal itemNo, string initials, Int32 IdSite, string lottable2)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiFACADE/GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottable2}");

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
    }
}
