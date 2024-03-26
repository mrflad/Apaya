using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.Piditi;
using SCFacade.Services;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;

namespace SCFacade.Controllers
{
    [Route("api/PiditiFACADE")]
    [Authorize]
    [ApiController]

    public class SCFacadePiditiController : Controller
    {
        private readonly HttpClient _http;
        private List<byte[]> Buffer = new List<byte[]>();
        private List<string[]> ParsedData = new List<string[]>();
        private DataTable TempDataTable = new DataTable();
        private int numberOfColumns = 9;
        PiditiService PiditiService = new PiditiService();
        private string client_id = string.Empty;
        private string client_secret = string.Empty;
        private string resource = string.Empty;
        private string url = string.Empty;
        private string urlpacking_container = string.Empty;
        private string urlclose_container = string.Empty;
        private string ReportServiceWave = string.Empty;



        public SCFacadePiditiController(HttpClient http, IConfiguration config)
        {
            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true,
                Credentials = new NetworkCredential(config.GetValue<string>("Auth:UserReportService"), config.GetValue<string>("Auth:PassReportService"))

            };
            _http = new HttpClient(handler) { BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR")) };
            client_id = config.GetValue<string>("ScaleAuth:client_id");
            client_secret = config.GetValue<string>("ScaleAuth:client_secret");
            resource = config.GetValue<string>("ScaleAuth:resource");
            url = config.GetValue<string>("ScaleAuth:url");
            urlpacking_container = config.GetValue<string>("ScaleAuth:urlpacking_container");
            urlclose_container = config.GetValue<string>("ScaleAuth:urlclose_container");
            ReportServiceWave = config.GetValue<string>("BaseUri:ReportServiceWave");

        }




        [HttpGet("GetHeaderPicklist/{departureSite}")]
        public async Task<IActionResult> GetHeaderPicklist([FromHeader(Name = "Authorization")] string token, Int16 departureSite)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
            IActionResult actionResult;

            try
            {

                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>($"api/PiditiBR/GetHeaderPicklist/{departureSite}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>($"api/PiditiBR/GetHeaderPicklistToko/{idstatus}/{toSiteId}");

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

        //tes

        [HttpGet("GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber([FromHeader(Name = "Authorization")] string token, decimal itemNo, string initials, Int16 IdSite, string lotts)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiBR/GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}");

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
        public async Task<IActionResult> GetDetailPicklist(int idHeaderPicklist)
        {
            ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/PiditiBR/GetDetailPicklist/{idHeaderPicklist}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiBR/GetHeaderDataDC/{departureSite}");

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
        public async Task<IActionResult> GetDetailDataDC(int idHeaderDataDc)
        {
            ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiBR/GetDetailDataDC/{idHeaderDataDc}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiBR/GetHeaderDataToko/{departureSite}");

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
        public async Task<IActionResult> GetDetailDataToko(int idHeaderDataToko)
        {
            ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiBR/GetDetailDataToko/{idHeaderDataToko}");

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
        [HttpGet("GetItemDetailsByBarcode/{barcode}/{initials}/{DepartureSite}")]
        public async Task<IActionResult> GetItemDetailsByBarcode([FromHeader(Name = "Authorization")] string token, Int64 barcode, string initials, int DepartureSite)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiBR/GetItemDetailsByBarcode/{barcode}/{initials}/{DepartureSite}");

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

        [HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}")]
        public async Task<IActionResult> GetItemLottable2ByBarcode([FromHeader(Name = "Authorization")] string token, Int64 barcode, string initials, int DepartureSite)
        {
            ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiBR/GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}");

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
		public async Task<IActionResult> GetItemDetailsByBarcodess([FromHeader(Name = "Authorization")] string token, Int16 IdSite)
		{
			ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
			IActionResult actionResult;

			try
			{
				var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiBR/GetItemDetailsByBarcodess/{IdSite}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsToko>>>($"api/PiditiBR/GetItemDetailsToko/{barcode}/{noKoli}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiBR/GetItemDetailsTokoLott/{barcode}/{noKoli}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiBR/GetReconciledDC/{departureSite}/{initials}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiBR/GetDataByWaveNumber/{toSideId}/{initials}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiBR/GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiBR/GetReconciledDCHeader/{departureSite}/{initials}");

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

        [HttpGet("GetReconciledTokoHeader/{toSiteId}/{Initial}")]
        public async Task<IActionResult> GetReconciledTokoHeader(string toSiteId, string Initial)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>($"api/PiditiBR/GetReconciledTokoHeader/{toSiteId}/{Initial}");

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

        [HttpPost("InsertHeaderAndDetailDataDC")]
        public async Task<IActionResult> InsertHeaderAndDetailDataDC([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailDataDCModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataDCModel>>("api/PiditiBR/InsertHeaderAndDetailDataDC", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }


        [HttpPost("InsertHeaderAndDetailPicklist")]
        public async Task<IActionResult> InsertHeaderAndDetailPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiBR/InsertHeaderAndDetailPicklist", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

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
            }


            return actionResult;
        }


        [HttpGet("LoadData/{waveNumber}/{toSideId}")]
        public async Task<IActionResult> LoadData([FromHeader(Name = "Authorization")] string token, string waveNumber, int toSideId)
        {

            //string url = $"http://reportservice.mitra10.com/ReportServer/Pages/ReportViewer.aspx?%2fILS%2fManagementTR%2fRP36_PACKING_REPORT&WAREHOUSE=10062&WAVE_NUMBER={waveNumber}";
            string url = ReportServiceWave + toSideId+"&WAVE_NUMBER="+waveNumber + "&rs:Format=Pipe";

            DataTable TempDataTable = new DataTable();
            List<LoadData> ddList = new List<LoadData>();

            try
            {
                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsStreamAsync();
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        while (!reader.EndOfStream)
                        {
                            var line = await reader.ReadLineAsync();
                            if (!line.Contains("PACKING REPORT (SCALE)") && !line.Contains("Printed By : MITRA10HO") && !line.Contains("ReportTitle") && !line.Contains("WAVE_NUMBER") && !line.Contains("INTERNAL_SHIPMENT_NUMBER") && !line.Contains("TO_SITE_ID") && !line.Contains("TO_SITE_NAME") && !line.Contains("ITEM") && !line.Contains("DESCRIPTION") && !line.Contains("LOTTABLE_2") && !line.Contains("TOTAL_QTY") && line.Trim() != "")
                            {
                                string[] ct = line.Split('|');
                                LoadData dd = new LoadData();
                                dd.WAVE_NUMBER = ct[0];
                                dd.LINENUMBER = ct[1];
                                dd.INTERNAL_SHIPMENT_LINE_NUMBER = ct[2];
                                dd.INTERNAL_SHIPMENT_NUMBER = ct[3];
                                dd.SHIPMENTID = ct[4];
                                dd.TYPETR = ct[5];
                                dd.TO_SITE_ID = ct[9];
                                dd.TO_SITE_NAME = ct[10];
                                dd.ITEM = ct[11];
                                dd.DESCRIPTION = ct[12];
                                dd.LOTTABLE_2 = ct[13];
                                dd.TOTAL_QTY = ct[14];
                                dd.UOM = ct[15];
                                dd.WEIGHT = ct[16];
                                dd.COMMENT = ct[17];
                                
                                ddList.Add(dd);
                            }
                        }
                    }
                    return Ok(ddList);
                }
                else
                {
                    return StatusCode((int)response.StatusCode, response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("UpdateDetailDataDCStatus")]
        public async Task<IActionResult> UpdateDetailDataDCStatus([FromHeader(Name = "Authorization")] string token, QueryModel<DetailDataDCStatusUpdateModel> data)
        {

            ResultModel<QueryModel<DetailDataDCStatusUpdateModel>> res = new ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDCStatusUpdateModel>>("api/PiditiBR/UpdateDetailDataDCStatus", data);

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

        [HttpPost("UpdateRejectDetailDataTokoStatus")]
        public async Task<IActionResult> UpdateRejectDetailDataTokoStatus([FromHeader(Name = "Authorization")] string token, QueryModel<UpdateRejectDetailDataTokoStatus> data)
        {

            ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateRejectDetailDataTokoStatus>>("api/PiditiBR/UpdateRejectDetailDataTokoStatus", data);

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


        [HttpPost("UpdateDetailDataPicklistStatus")]
        public async Task<IActionResult> UpdateDetailDataPicklistStatus([FromHeader(Name = "Authorization")] string token, QueryModel<PicklistUpdateModel> data)
        {

            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiBR/UpdateDetailDataPicklistStatus", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiBR/UpdateDetailDataPicklistStatusToko", data);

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

        [HttpGet("GenerateInitial/")]
        public async Task<IActionResult> GenerateInitial()
        {
            ResultModel<InitialModel> res = new ResultModel<InitialModel>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<InitialModel>>($"api/PiditiBR/GenerateInitial/");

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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiBR/GetInitialByIdHeaderPicklist/{initial}/{toSideId}");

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
                var result = await _http.PostAsJsonAsync<QueryModel<PicklistDetailUpdateModel>>("api/PiditiBR/UpdateAndLogDetailPicklistTotalQty", File);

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>($"api/PiditiBR/GetHistoryEditPicklistByDetailId/{idDetailPicklist}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>($"api/PiditiBR/GetHistoryRejectPicklistByDetailId/{idDetailPicklist}");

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
                var result = await _http.PostAsJsonAsync<QueryModel<AllUpdateModelcs>>("api/PiditiBR/UpdatePicklistStatus", File);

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
                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiBR/UpdateApprovedStatus", File);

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
                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiBR/UpdateApprovedStatusToko", File);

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
        public async Task<IActionResult> GetDataNoKoli(string initials, Int16 toSideId)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataNoKoli>>>($"api/PiditiBR/GetDataNoKoli/{initials}/{toSideId}");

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
        public async Task<IActionResult> InsertHeaderAndDetailDataDC([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailDataTokoModelInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataTokoModelInsert>>("api/PiditiBR/InsertHeaderAndDetailDataToko", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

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
            }


            return actionResult;
        }

        [HttpGet("GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}")]
        public async Task<IActionResult> GetDataByInitialAndItemNo([FromHeader(Name = "Authorization")] string token, string initials, string itemNo, string tosideid, string lottaw)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>($"api/PiditiBR/GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}");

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
            IActionResult actionResult = null;
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiBR/InsertHeaderAndDetailPicklistTambahan", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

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
            }


            return actionResult;
        }

        [HttpGet("GetHeaderPicklistPercentage/{departureSite}")]
        public async Task<IActionResult> GetHeaderPicklistPercentage(decimal departureSite)
        {
            ResultModel<List<HeaderPicklistPercentage>> res = new ResultModel<List<HeaderPicklistPercentage>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HeaderPicklistPercentage>>>($"api/PiditiBR/GetHeaderPicklistPercentage/{departureSite}");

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

        [HttpGet("GetDataSJKoli/{initials}/{departurSite}")]
        public async Task<IActionResult> GetDataSJKoli([FromHeader(Name = "Authorization")] string token, string initials, int departurSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiBR/GetDataSJKoli/{initials}/{departurSite}");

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>($"api/PiditiBR/GetHistoryInitialWithStatus/{initial}");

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
            IActionResult actionResult = null;
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<MasterItemModel>>("api/PiditiBR/InsertMasterItem", File);
                var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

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
            }


            return actionResult;
        }

        [HttpGet("GetItemByItemNoMasterItem/{itemNo}")]
        public async Task<IActionResult> GetItemByItemNoMasterItem([FromHeader(Name = "Authorization")] string token, string itemNo)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<Item>>>($"api/PiditiBR/GetItemByItemNoMasterItem/{itemNo}");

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
        public async Task<IActionResult> GetDetailDataDCScale(QueryModel<DataScale> Data)
        {
            ResultModel<List<DataScale>> res = new ResultModel<List<DataScale>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiBR/GetDetailDataDCScale", Data);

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
        public async Task<IActionResult> InsertDataRekonsileDCScale(QueryModel<DataScale> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiBR/InsertDataRekonsileDCScale", Data);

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
        public async Task<IActionResult> SentDataScale(QueryModel<List<DataScale>> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;
            List<Task<DataScaleContainer>> tasks = new List<Task<DataScaleContainer>>();
            List<Task<DataScaleContainerLot>> tasksLot = new List<Task<DataScaleContainerLot>>();
            List<Task<DataScaleContainerClose>> tasksClose = new List<Task<DataScaleContainerClose>>();

            try
            {
              
                string token = PiditiService.GetToken(url, client_id, client_secret, resource);
                if (token != string.Empty && token != null)
                {

                    //List<DataScaleContainer> DataScale = await PiditiService.ProcessDataScale(_http, Data.Data);
                    List<DataScaleContainerLot> DataScaleLot = await PiditiService.ProcessDataScaleLot(_http, Data.Data);

                    int warehouse = Data.Data.Select(item => item.DepartureSite).FirstOrDefault();

                    urlpacking_container = urlpacking_container.Replace("zzzzz", warehouse.ToString());
                    urlclose_container = urlclose_container.Replace("zzzzz", warehouse.ToString());

                    //if (DataScale.Count != 0)
                    //{
                    //    foreach (var val in DataScale)
                    //    {
                    //        Task<DataScaleContainer> task = PiditiService.SentDataScale(urlpacking_container, val, token, warehouse.ToString());
                    //        tasks.Add(task);
                    //    }
                    //    await Task.WhenAll(tasks);
                    //}

                    if (DataScaleLot.Count != 0)
                    {
                        foreach (var val in DataScaleLot)
                        {
                            Task<DataScaleContainerLot> taskLot = PiditiService.SentDataScaleLot(urlpacking_container, val, token, warehouse.ToString());
                            tasksLot.Add(taskLot);
                        }
                        await Task.WhenAll(tasksLot);
                    }


                    //if (tasks.Count != 0)
                    //{
                    //    foreach (var valData in Data.Data)
                    //    {
                    //        var result = tasks.Where(data => data.Result.ContainerId == valData.NoKoli).FirstOrDefault();

                    //        if (result != null && result.Result != null)
                    //        {
                    //            if (result.Result.PartialError == "")
                    //            {
                    //                valData.IdStatus = 11;
                    //            }
                    //            else 
                    //            {
                    //                valData.IdStatus = 12;
                    //                valData.Remark = result.Result.PartialError;
                    //            }

                    //        }

                    //    }
                    //}

                    //if (tasksLot.Count != 0)
                    //{
                    //    foreach (var valData in Data.Data)
                    //    {
                    //        var result = tasksLot.Where(data => data.Result.ContainerId == valData.NoKoli).FirstOrDefault();

                    //        if (result != null && result.Result != null)
                    //        {
                    //            if (result.Result.PartialError == "")
                    //            {
                    //                valData.IdStatus = 11;
                    //            }
                    //            else
                    //            {
                    //                valData.IdStatus = 12;
                    //                valData.Remark = result.Result.PartialError;
                    //            }

                    //        }
                    //    }
                    //}

                    if (tasksLot.Count != 0)
                    {
                        foreach (var data in tasksLot)
                        {
                            foreach (var val in data.Result.PackingDetails)
                            {
                                var getData = Data.Data.Where(tmp => tmp.ItemNo == val.EnteredItem && tmp.InternalShipmentNumber == val.InternalShipmentNum && tmp.InternalShipmentLineNumber == val.InternalLineNum).FirstOrDefault();

                                if (val.Error == "")
                                {
                                    if (string.IsNullOrWhiteSpace(getData.Remark))
                                    {
                                        getData.IdStatus = 11;
                                    }
                                    else
                                    {
                                        getData.IdStatus = 12;
                                        getData.Remark = getData.Remark;
                                    }
                                }
                                else
                                {
                                    getData.IdStatus = 12;
                                    getData.Remark = val.Error;
                                }
                            }
                        }
                    }


                    await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>($"api/PiditiBR/UpdateDetailDataDCScale", Data);


                    List<DataScaleContainerClose> DataScaleClose = await PiditiService.ProcessCloseDataScale(_http, Data.Data);

                    if (DataScaleClose.Count != 0)
                    {
                        foreach (var val in DataScaleClose)
                        {
                            Task<DataScaleContainerClose> task = PiditiService.CloseDataScale(urlclose_container, val, token, warehouse.ToString());
                            tasksClose.Add(task);
                        }
                        await Task.WhenAll(tasksClose);
                    }



                    if (tasksClose.Count != 0)
                    {
                        foreach (var valData in Data.Data)
                        {
                            var PartialError = tasksClose.FirstOrDefault(data => data.Result.ContainerId == valData.NoKoli  );

                            string partialErrorMessage = PartialError?.Result?.Message;

                            if (partialErrorMessage != null)
                            {
                                if (valData.IdStatus == 11 || valData.IdStatus == 14)
                                {
                                    if (partialErrorMessage.Contains("MSG"))
                                    {
                                        valData.IdStatus = 13;
                                        valData.Remark = "Closed";
                                    }
                                    else
                                    {
                                        valData.IdStatus = 14;
                                        valData.Remark = partialErrorMessage;
                                    }
                                }
                            }
                        }

                        await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>($"api/PiditiBR/UpdateDetailDataDCScale", Data);
                    }
                }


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
        public async Task<IActionResult> UpdateDetailDataDCScale(QueryModel<List<DataScale>> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>($"api/PiditiBR/UpdateDetailDataDCScale", Data);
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
                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiBR/UpdateItemName", data);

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
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<NoKoliData>>>($"api/PiditiBR/GetDataByNoKoli/{noKoli}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiBR/GetHistoryInitialWithStatusDownload/{initial}");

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
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC([FromHeader(Name = "Authorization")] string token, decimal itemNo, string initials, Int16 IdSite, string lottable2)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiBR/GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottable2}");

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
