using ClosedXML.Excel;
using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.Piditi;
using SCFacade.Services;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Collections.Concurrent;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using static SCFacade.Controllers.CrossDockController;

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
        private string APIIT = string.Empty;
        private string UserName = string.Empty;
        private string Password = string.Empty;

        private string ApplicationId = string.Empty;

        private string ReportServiceTransferRequestStatusDetail = string.Empty;
        private string _Days = string.Empty;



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
            APIIT = config.GetValue<string>("ConnectionStrings:ITAPI");
            UserName = config.GetValue<string>("RequestToken:userName");
            Password = config.GetValue<string>("RequestToken:password");
            ApplicationId = config.GetValue<string>("RequestToken:fromApplicationId");

            ReportServiceTransferRequestStatusDetail = config.GetValue<string>("BaseUri:ReportServiceTransferRequestStatusDetail");
            _Days = config.GetValue<string>("days:daysreporting");

        }




        [HttpPost("GetHeaderPicklist")]
        public async Task<IActionResult> GetHeaderPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistModel> data)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiBR/GetHeaderPicklist", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>();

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

        [HttpPost("GetHeaderPicklistALL")]
        public async Task<IActionResult> GetHeaderPicklistALL([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiBR/GetHeaderPicklistALL", data);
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



        [HttpPost("GetHeaderPicklistToko")]
        public async Task<IActionResult> GetHeaderPicklistToko([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiBR/GetHeaderPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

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
        //tes

        [HttpPost("GetDetailDataByItemNoAndWaveNumber")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber([FromHeader(Name = "Authorization")] string token, QueryModel<DetailDataDataDC> data)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiBR/GetDetailDataByItemNoAndWaveNumber", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailData>>>();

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
        //[HttpGet("GetDetailPicklist/{idHeaderPicklist}")]
        //public async Task<IActionResult> GetDetailPicklist(int idHeaderPicklist)
        //{
        //    ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/PiditiBR/GetDetailPicklist/{idHeaderPicklist}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetHeaderDataDC/{departureSite}")]
        //public async Task<IActionResult> GetHeaderDataDC(decimal departureSite)
        //{
        //    ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiBR/GetHeaderDataDC/{departureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetDetailDataDC/{idHeaderDataDc}")]
        //public async Task<IActionResult> GetDetailDataDC(int idHeaderDataDc)
        //{
        //    ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiBR/GetDetailDataDC/{idHeaderDataDc}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetHeaderDataToko/{departureSite}")]
        //public async Task<IActionResult> GetHeaderDataToko(decimal departureSite)
        //{
        //    ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiBR/GetHeaderDataToko/{departureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetDetailDataToko/{idHeaderDataToko}")]
        //public async Task<IActionResult> GetDetailDataToko(int idHeaderDataToko)
        //{
        //    ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiBR/GetDetailDataToko/{idHeaderDataToko}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("GetItemDetailsByBarcode")]
        public async Task<IActionResult> GetItemDetailsByBarcode([FromHeader(Name = "Authorization")] string token, QueryModel<ItemDetailsModel> data)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiBR/GetItemDetailsByBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetails>>>();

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


        //[HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}")]
        //public async Task<IActionResult> GetItemLottable2ByBarcode([FromHeader(Name = "Authorization")] string token, Int64 barcode, string initials, int DepartureSite)
        //{
        //    ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiBR/GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        [HttpPost("GetItemDetailsByBarcodess")]
        public async Task<IActionResult> GetItemDetailsByBarcodess([FromHeader(Name = "Authorization")] string token, QueryModel<NokoliModel> data)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NokoliModel>>($"api/PiditiBR/GetItemDetailsByBarcodess", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetails>>>();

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

        [HttpPost("GetItemDetailsToko")]
        public async Task<IActionResult> GetItemDetailsToko([FromHeader(Name = "Authorization")] string token, QueryModel<ItemDetailsTokoModel> data)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsTokoModel>>($"api/PiditiBR/GetItemDetailsToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetailsToko>>>();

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


        //[HttpGet("GetItemDetailsTokoLott/{barcode}/{noKoli}")]
        //public async Task<IActionResult> GetItemDetailsTokoLott([FromHeader(Name = "Authorization")] string token, Int64 barcode, string noKoli)
        //{
        //    ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiBR/GetItemDetailsTokoLott/{barcode}/{noKoli}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        [HttpPost("GetReconciledDC")]
        public async Task<IActionResult> GetReconciledDC([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiBR/GetReconciledDC", data);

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

        [HttpPost("GetDataByWaveNumber")]
        public async Task<IActionResult> GetDataByWaveNumber([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiBR/GetDataByWaveNumber", data);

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

        [HttpPost("GetDataByWaveNumbertoko")]
        public async Task<IActionResult> GetDataByWaveNumbertoko([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataTokoModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataTokoModel>>($"api/PiditiBR/GetDataByWaveNumbertoko", data);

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


        [HttpPost("GetReconciledDCHeader")]
        public async Task<IActionResult> GetReconciledDCHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledDCGet> data)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiBR/GetReconciledDCHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledDC>>>();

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

        [HttpPost("GetReconciledTokoHeader")]
        public async Task<IActionResult> GetReconciledTokoHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledTokoGet> data)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledTokoGet>>($"api/PiditiBR/GetReconciledTokoHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>();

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
                            //if (!line.Contains("PACKING REPORT (SCALE)") && !line.Contains("Printed By : MITRA10HO") && !line.Contains("ReportTitle") && !line.Contains("WAVE_NUMBER") && !line.Contains("INTERNAL_SHIPMENT_NUMBER") && !line.Contains("TO_SITE_ID") && !line.Contains("TO_SITE_NAME") && !line.Contains("ITEM") && !line.Contains("DESCRIPTION") && !line.Contains("LOTTABLE_2") && !line.Contains("TOTAL_QTY") && line.Trim() != "")
                            if (!line.Contains("ReportTitle") && !line.Contains("Printed By : MITRA10HO") && !line.Contains("PACKING REPORT (SCALE)") && !line.Contains("WAVE_NUMBER|LINE_NUMBER|") && line.Trim() != "")
                            {
                                string[] ct = line.Split('|');
                                LoadData dd = new LoadData();
                                dd.WAVE_NUMBER = ct[0];
                                dd.LINENUMBER = ct[1];
                                dd.INTERNAL_SHIPMENT_LINE_NUMBER = ct[2];
                                dd.INTERNAL_SHIPMENT_NUMBER = ct[3];
                                dd.SHIPMENTID = ct[4];
                                dd.TYPETR = ct[5];
                                dd.TRAILING_STS = ct[7];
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

        [HttpPost("GetInitialByIdHeaderPicklist")]
        public async Task<IActionResult> GetInitialByIdHeaderPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiBR/GetInitialByIdHeaderPicklist", data);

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

        [HttpPost("GetHistoryEditPicklistByDetailId")]
        public async Task<IActionResult> GetHistoryEditPicklistByDetailId([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledDCModel> data)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiBR/GetHistoryEditPicklistByDetailId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>();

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


        [HttpPost("GetHistoryRejectPicklistByDetailId")]
        public async Task<IActionResult> GetHistoryRejectPicklistByDetailId([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledDCModel> data)
        {
            ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiBR/GetHistoryRejectPicklistByDetailId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>();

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

        [HttpPost("GetDataByInitialAndItemNo")]
        public async Task<IActionResult> GetDataByInitialAndItemNo([FromHeader(Name = "Authorization")] string token, QueryModel<DataByInitialAndItemNoModel> data)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataByInitialAndItemNoModel>>($"api/PiditiBR/GetDataByInitialAndItemNo", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>();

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



        [HttpPost("GetDataSJKoli")]
        public async Task<IActionResult> GetDataSJKoli([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiBR/GetDataSJKoli", data);

                var respBody = await result.Content.ReadFromJsonAsync <ResultModel<byte[]>> ();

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

        [HttpPost("GetHistoryInitialWithStatus")]
        public async Task<IActionResult> GetHistoryInitialWithStatus([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiBR/GetHistoryInitialWithStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>();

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

        [HttpPost("GetItemByItemNoMasterItem")]
        public async Task<IActionResult> GetItemByItemNoMasterItem([FromHeader(Name = "Authorization")] string token, QueryModel<ItemModel> data)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemModel>>($"api/PiditiBR/GetItemByItemNoMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<Item>>>();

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

        [HttpPost("UpdateInternalShimpentScale")]
        public async Task<IActionResult> UpdateInternalShimpentScale(QueryModel<DataScale> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiBR/UpdateInternalShimpentScale", Data);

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
        [HttpPost("GetDataByNoKoli")]
        public async Task<IActionResult> GetDataByNoKoli([FromHeader(Name = "Authorization")] string token, QueryModel<NoKoliDataModel> data)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoKoliDataModel>>($"api/PiditiBR/GetDataByNoKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoKoliData>>>();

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
        [HttpPost("GetHistoryInitialWithStatusDownload")]
        public async Task<IActionResult> GetHistoryInitialWithStatusDownload([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiBR/GetHistoryInitialWithStatusDownload", data);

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
        [HttpPost("GetDetailDataByItemNoAndWaveNumberDC")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC([FromHeader(Name = "Authorization")] string token, QueryModel<DetailDataDataDC> data)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiBR/GetDetailDataByItemNoAndWaveNumberDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailData>>>();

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
        [HttpPost("GetWavenumberDC")]
        public async Task<IActionResult> GetWavenumberDC([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledDCGet> data)
        {
            ResultModel<List<GetWavenumberDC>> res = new ResultModel<List<GetWavenumberDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiBR/GetWavenumberDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetWavenumberDC>>>();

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
        [HttpPost("RejectWaveNumberDCALL")]
        public async Task<IActionResult> RejectWaveNumberDCALL([FromHeader(Name = "Authorization")] string token, QueryModel<RejectWaveNumberDCModel> data)
        {

            ResultModel<QueryModel<RejectWaveNumberDCModel>> res = new ResultModel<QueryModel<RejectWaveNumberDCModel>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<RejectWaveNumberDCModel>>("api/PiditiBR/RejectWaveNumberDCALL", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectWaveNumberDCModel>>>();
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

        [HttpPost("GetDataSugestBarangRusakToko")]
        public async Task<IActionResult> GetDataSugestBarangRusakToko([FromHeader(Name = "Authorization")] string token, QueryModel<DataByBarangRusakTokoSuggest> data)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoSuggest>>($"api/PiditiBR/GetDataSugestBarangRusakToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SugestBarangRusakToko>>>();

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
        [HttpPost("InsertSugestBarangRusakToko")]
        public async Task<IActionResult> InsertSugestBarangRusakToko([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailSuggestBarangRusakInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsert>>("api/PiditiBR/InsertSugestBarangRusakToko", File);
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
      
        [HttpPost("GetHeaderBarangBermasalahDC")]
        public async Task<IActionResult> GetHeaderBarangBermasalahDC([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiBR/GetHeaderBarangBermasalahDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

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
        [HttpPost("GetDetailSuggestBarangRusak")]
        public async Task<IActionResult> GetDetailSuggestBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiBR/GetDetailSuggestBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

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



        [HttpPost("GetDetailSuggestBarangRusakDC")]
        public async Task<IActionResult> GetDetailSuggestBarangRusakDC([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiBR/GetDetailSuggestBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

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

        [HttpPost("GetDetailSuggestBarangRusakDownload")]
        public async Task<IActionResult> GetDetailSuggestBarangRusakDownload([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBADownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBADownload>>($"api/PiditiBR/GetDetailSuggestBarangRusakDownload", data);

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
        [HttpPost("InsertBarangRusakToko")]
        public async Task<IActionResult> InsertBarangRusakToko([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailBarangRusakTokoInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailBarangRusakTokoInsert>>("api/PiditiBR/InsertBarangRusakToko", File);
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
        [HttpPost("SugestBarangRusakTokoPerItem")]
        public async Task<IActionResult> SugestBarangRusakTokoPerItem([FromHeader(Name = "Authorization")] string token, QueryModel<DataByBarangRusakTokoPeritem> data)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoPeritem>>($"api/PiditiBR/SugestBarangRusakTokoPerItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SugestBarangRusakToko>>>();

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
        [HttpPost("UpdateReadBarangRusakDC")]
        public async Task<IActionResult> UpdateReadBarangRusakDC([FromHeader(Name = "Authorization")] string token, QueryModel<AllApprovedModelcs> File)
        {

            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiBR/UpdateReadBarangRusakDC", File);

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
        [HttpPost("SendDocumentData")]
        public async Task<IActionResult> SendDocumentData([FromHeader(Name = "Authorization")] string token, [FromQuery] string initial, [FromBody] List<Document> data)
        {
            // Buat objek ResultModel untuk mengembalikan hasil
            ResultModel<Root> res = new ResultModel<Root>();
            IActionResult actionResult;

            string tol;
            ReqTokenItRespModel resTok = new ReqTokenItRespModel();
            ReqTokenItModel reqTok = new ReqTokenItModel();

            reqTok.Username = UserName.ToString();
            reqTok.Password = Password.ToString();
            reqTok.CompanyId = 1;
            reqTok.LocationId = "";
            reqTok.FromApplicationId = ApplicationId.ToString();
            reqTok.FromApplicationSession = "";
            reqTok.ipClient = "";
            reqTok.macAddress = "";

            // Mendapatkan token untuk API internal
            using (var httprequesttoken = new HttpClient())
            {
                httprequesttoken.BaseAddress = new Uri(APIIT);
                httprequesttoken.DefaultRequestHeaders.Clear();

                var requesttoken = await httprequesttoken.PostAsJsonAsync<ReqTokenItModel>("Api/Login/AuthenticatebyUserNamePassword", reqTok);
                var responserequesttoken = await requesttoken.Content.ReadAsStringAsync();

                string json = responserequesttoken.ToString();
                resTok = JsonConvert.DeserializeObject<ReqTokenItRespModel>(json);
                tol = resTok.Token;
            }

            try
            {
                List<Root> temporaryResponse = new List<Root>(); // Tempat untuk menampung respon sementara
                List<AHeaderTrackingSendTRStatusTypeModel> headerList = new List<AHeaderTrackingSendTRStatusTypeModel>();
                List<ADetailTrackingSendTRStatusTypeModelInsert> detailList = new List<ADetailTrackingSendTRStatusTypeModelInsert>();
                List<AInsertDetailTrackingUser> detailtrackingList = new List<AInsertDetailTrackingUser>();
                List<ApprovedStatusDC> parameternyaupdateList = new List<ApprovedStatusDC>();

                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(APIIT);
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {tol}");

                    foreach (var item in data)
                    {
                        // Buat objek Document tanpa ShipmentId
                        var sanitizedItem = new Document
                        {
                            Id = item.Id,
                            DocumentNo = item.DocumentNo,
                            Store = item.Store,
                            SourceId = item.SourceId,
                            SourceofSupplied = item.SourceofSupplied,
                            CategoryCode = item.CategoryCode,
                            ExternalDocumentNo = item.ExternalDocumentNo,
                            IsXDock = item.IsXDock,
                            SourceofSuppliedType = item.SourceofSuppliedType,
                            SourceLines = item.SourceLines.Select(line => new SourceLine
                            {
                                LineType = line.LineType,
                                ItemNo = line.ItemNo,
                                Quantity = line.Quantity,
                                UnitofMeasureCode = line.UnitofMeasureCode,
                                ItemBonus = line.ItemBonus,
                                LotNo = line.LotNo
                            }).ToList()
                        };

                        // Kirim setiap item ke SynctoBridgePOTR tanpa ShipmentId
                        var result = await httpClient.PostAsJsonAsync("api/Bridge/SynctoBridgePOTR", new List<Document> { sanitizedItem });

                        // Baca respon dari API dan tambahkan ke daftar sementara
                        var respBody = await result.Content.ReadFromJsonAsync<Root>();
                        if (respBody != null)
                        {
                            temporaryResponse.Add(respBody);

                            // Buat header
                            var header = new AHeaderTrackingSendTRStatusTypeModel
                            {
                                ToSiteId = item.SourceLines.FirstOrDefault()?.storenya ?? string.Empty,
                                NomorBA = item.ExternalDocumentNo.Substring(0, item.ExternalDocumentNo.Length - 3),
                                Comment = item.SourceLines.FirstOrDefault()?.Commentnya ?? string.Empty,
                                DepartureSite = item.SourceLines.FirstOrDefault()?.Asalnya ?? string.Empty,
                                uName = item.SourceLines.FirstOrDefault()?.username ?? string.Empty
                            };
                            headerList.Add(header);

                            // Tentukan status kirim
                            string statusSend = (respBody.Data?.TR?.Data?.Any(tr => tr.ErrorResult != null && tr.ErrorResult.ErrorCode != "00") == true) ||
                                                (respBody.ErrorResult != null && respBody.ErrorResult.ErrorCode != "00")
                                                ? "False"
                                                : "True";

                            // Buat detail
                            // Buat detail
                            var detail = new ADetailTrackingSendTRStatusTypeModelInsert
                            {
                                JsonIsiData = JsonConvert.SerializeObject(new List<Document> { sanitizedItem }),
                                StatusSend = JsonConvert.SerializeObject(respBody)
                            };
                            detailList.Add(detail);


                            // Buat detail tracking user
                            var detailtracking = new AInsertDetailTrackingUser
                            {
                                ItemNo = item.SourceLines.FirstOrDefault()?.ItemNo ?? string.Empty,
                                TotalQty = item.SourceLines.FirstOrDefault()?.Quantity ?? 0,
                                Lottable2 = item.SourceLines.FirstOrDefault()?.LotNo ?? string.Empty,
                                sourceofSupplied = item.SourceofSupplied ?? string.Empty,
                                store = item.Store ?? string.Empty,
                                uom = item.SourceLines.FirstOrDefault()?.UnitofMeasureCode ?? string.Empty,
                                NoBA = item.ExternalDocumentNo.ToString(),
                                StatusSend = statusSend,
                                ShipmentId = item.SourceLines.FirstOrDefault()?.ShipmentId ?? string.Empty

                            };
                            detailtrackingList.Add(detailtracking);
                        }
                    }
                }

                // Buat objek untuk dikirimkan ke API berikutnya
                var allHeaderDetailTrackingSendTR = new AllHeaderDetailTrackingSendTR
                {
                    HeaderTrackingSend = headerList.FirstOrDefault(),
                    DetailTrackingSend = detailList,
                    DetailTrackingUserInsert = detailtrackingList
                };

                // Kirimkan data ke "api/PiditiBR/SendDataTR"
                QueryModel<AllHeaderDetailTrackingSendTR> DatanyaIni = new QueryModel<AllHeaderDetailTrackingSendTR>
                {
                    Data = allHeaderDetailTrackingSendTR
                   
                };
                var re = await _http.PostAsJsonAsync<QueryModel<AllHeaderDetailTrackingSendTR>>("api/PiditiBR/SendDataTR", DatanyaIni);

                



                // Periksa apakah ada ErrorCode != "00"
                bool hasError = temporaryResponse.Any(resp =>
                    (resp?.Data?.TR?.Data?.Any(tr => tr.ErrorResult != null && tr.ErrorResult.ErrorCode != "00") == true) ||
                    (resp?.ErrorResult != null && resp.ErrorResult.ErrorCode != "00"));

                if (!hasError)
                {
                    res.isSuccess = true;
                    res.Data = temporaryResponse.FirstOrDefault();
                    actionResult = Ok(res);
                    


                }
                else
                {
                    res.isSuccess = false;
                    res.Data = temporaryResponse.FirstOrDefault();
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.isSuccess = false;
                res.Data = null;
                res.ErrorCode = "99";
                res.ErrorMessage = $"Exception occurred in Facade: {ex.Message}";
                actionResult = BadRequest(res);
            }

            return actionResult;
        }


        [HttpPost("GetDataByBarcode")]
        public async Task<IActionResult> GetDataByBarcode([FromHeader(Name = "Authorization")] string token, QueryModel<AddOnModelInsert> data)
        {
            ResultModel<List<AddOn>> res = new ResultModel<List<AddOn>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AddOnModelInsert>>($"api/PiditiBR/GetDataByBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AddOn>>>();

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
        [HttpPost("InsertHeaderAndDetailDataTokoPicklistTampungan")]
        public async Task<IActionResult> InsertHeaderAndDetailDataTokoPicklistTampungan([FromHeader(Name = "Authorization")] string token, QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan>>("api/PiditiBR/InsertHeaderAndDetailDataTokoPicklistTampungan", File);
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
        [HttpPost("UpdateShipmentIDToko")]
        public async Task<IActionResult> UpdateShipmentIDToko([FromHeader(Name = "Authorization")] string token, QueryModel<EditItemName> data)
        {

            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiBR/UpdateShipmentIDToko", data);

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

        [HttpPost("SendDataTR")]
        public async Task<IActionResult> SendDataTR([FromHeader(Name = "Authorization")] string token, QueryModel<AllHeaderDetailTrackingSendTR> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<AllHeaderDetailTrackingSendTR>>("api/PiditiBR/SendDataTR", File);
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

        [HttpPost("InsertTrackingUser")]
        public async Task<IActionResult> InsertTrackingUser([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetaiTrackingUserInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetaiTrackingUserInsert>>("api/PiditiBR/InsertTrackingUser", File);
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

        [HttpPost("GetDetailTrackingUserModel")]
        public async Task<IActionResult> GetDetailTrackingUserModel([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiBR/GetDetailTrackingUserModel", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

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
        //[HttpGet("GetDetailDataBarsakToko/{tosideid}/{initials}/{itemNo}")]
        //public async Task<IActionResult> GetDetailDataBarsakToko([FromHeader(Name = "Authorization")] string token, Int32 tosideid, string initials, string itemNo)
        //{
        //    ResultModel<List<DetailDataBarsakToko>> res = new ResultModel<List<DetailDataBarsakToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailDataBarsakToko>>>($"api/PiditiBR/GetDetailDataBarsakToko/{tosideid}/{initials}/{itemNo}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("UpdateApprovedBarangRusakDC")]
        public async Task<IActionResult> UpdateApprovedBarangRusakDC([FromHeader(Name = "Authorization")] string token, QueryModel<ApprovedStatusDC> File)
        {

            ResultModel<QueryModel<ApprovedStatusDC>> res = new ResultModel<QueryModel<ApprovedStatusDC>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ApprovedStatusDC>>("api/PiditiBR/UpdateApprovedBarangRusakDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ApprovedStatusDC>>>();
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

        [HttpPost("GetTotalPagesForPicklistToko")]
        public async Task<IActionResult> GetTotalPagesForPicklistToko([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiBR/GetTotalPagesForPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>();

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

        [HttpPost("GetTotalPagesForPicklistTokoSearch")]
        public async Task<IActionResult> GetTotalPagesForPicklistTokoSearch([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModelSearch> data)
        {
            ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiBR/GetTotalPagesForPicklistTokoSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>();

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
        [HttpPost("GetHeaderPicklistTokoSearch")]
        public async Task<IActionResult> GetHeaderPicklistTokoSearch([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModelSearch> data)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiBR/GetHeaderPicklistTokoSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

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

        [HttpPost("GetItemDetailsByNoBANya")]
        public async Task<IActionResult> GetItemDetailsByNoBANya([FromHeader(Name = "Authorization")] string token, QueryModel<NoBaModel> data)
        {
            ResultModel<List<ItemNoBA>> res = new ResultModel<List<ItemNoBA>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoBaModel>>($"api/PiditiBR/GetItemDetailsByNoBANya", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemNoBA>>>();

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

        [HttpPost("GetTotalPagesForSuggestBarangRusakDC")]
        public async Task<IActionResult> GetTotalPagesForSuggestBarangRusakDC([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiBR/GetTotalPagesForSuggestBarangRusakDC", data);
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
        //[HttpPost("GetHeaderSuggestBarangRusakDCSearch")]
        //public async Task<IActionResult> GetHeaderSuggestBarangRusakDCSearch([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModelSearch> data)
        //{
        //    ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiBR/GetHeaderSuggestBarangRusakDCSearch", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //            actionResult = Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }
        //    return actionResult;
        //}

        [HttpPost("TrackingUser")]
        public async Task<IActionResult> TrackingUser([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiBR/TrackingUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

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

        [HttpPost("GetHeaderTrackingUserDCSearch")]
        public async Task<IActionResult> GetHeaderTrackingUserDCSearch([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModelSearch> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiBR/GetHeaderTrackingUserDCSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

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

        //[HttpGet("GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}")]
        //public async Task<IActionResult> GetTotalPagesForPicklistDC(string toSiteId, Int32 pageSize, [FromHeader(Name = "Authorization")] string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiBR/GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}")]
        //public async Task<IActionResult> GetTotalPagesForPicklistDCSearch(string toSiteId, Int32 pageSize, string initial, [FromHeader(Name = "Authorization")] string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiBR/GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("GetDetailTrackingUserDC")]
        public async Task<IActionResult> GetDetailTrackingUserDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiBR/GetDetailTrackingUserDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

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


        [HttpPost("GetDetailTrackingUser")]
        public async Task<IActionResult> GetDetailTrackingUser([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiBR/GetDetailTrackingUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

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

        //[HttpGet("GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}")]
        //public async Task<IActionResult> GetTotalPagesForTrackingUserTokoNoSearch(string toSiteId, Int32 pageSize, [FromHeader(Name = "Authorization")] string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiBR/GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}")]
        //public async Task<IActionResult> GetTotalPagesForTrackingUserTokoSearch(string toSiteId, Int32 pageSize, string initial, [FromHeader(Name = "Authorization")] string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiBR/GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        [HttpPost("GetHeaderTrackingUserSearch")]
        public async Task<IActionResult> GetHeaderTrackingUserSearch([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModelSearch> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiBR/GetHeaderTrackingUserSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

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
        [HttpPost("GetHeaderTrackingUserDC")]
        public async Task<IActionResult> GetHeaderTrackingUserDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiBR/GetHeaderTrackingUserDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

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

        [HttpPost("GetHeaderSuggestBarsakTokoReport")]
        public async Task<IActionResult> GetHeaderSuggestBarsakTokoReport([FromHeader(Name = "Authorization")] string token, QueryModel<BAReportParam> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParam>>($"api/PiditiBR/GetHeaderSuggestBarsakTokoReport", data);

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
        [HttpPost("UpdateTRStatus")]
        public async Task<IActionResult> UpdateTRStatus([FromHeader(Name = "Authorization")] string token, QueryModel<UpdateTRTracking> File)
        {

            ResultModel<QueryModel<UpdateTRTracking>> res = new ResultModel<QueryModel<UpdateTRTracking>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateTRTracking>>("api/PiditiBR/UpdateTRStatus", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateTRTracking>>>();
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

        [HttpPost("UpdateRejectItemBarangRusak")]
        public async Task<IActionResult> UpdateRejectItemBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<RejectItemSuggestBarangRusakDC> data)
        {

            ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>("api/PiditiBR/UpdateRejectItemBarangRusak", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>>();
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
        [HttpPost("GetHeaderBarangBermasalah")]
        public async Task<IActionResult> GetHeaderBarangBermasalah([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiBR/GetHeaderBarangBermasalah", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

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
        [HttpPost("UpdateCancelAllBA")]
        public async Task<IActionResult> UpdateCancelAllBA([FromHeader(Name = "Authorization")] string token, QueryModel<RejectItemSuggestBarangRusakDC> data)
        {

            ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>("api/PiditiBR/UpdateCancelAllBA", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>>();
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

        [HttpPost("InsertHeaderDetailEditBarangRusak")]
        public async Task<IActionResult> InsertHeaderDetailEditBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<InsertHeaderEditBarangRusakModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>("api/PiditiBR/InsertHeaderDetailEditBarangRusak", File);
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

        [HttpPost("GetDetailHistoryEditBarangRusak")]
        public async Task<IActionResult> GetDetailHistoryEditBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiBR/GetDetailHistoryEditBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailHistoryEditBarangRusakModel>>>();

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

        [HttpPost("SentDataRevisiBarangRusak")]
        public async Task<IActionResult> SentDataRevisiBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailHistoryEdit> data)
        {

            ResultModel<QueryModel<GetDetailHistoryEdit>> res = new ResultModel<QueryModel<GetDetailHistoryEdit>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>("api/PiditiBR/SentDataRevisiBarangRusak", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<GetDetailHistoryEdit>>>();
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

        [HttpPost("GetHeaderBarangBermasalahDCSummary")]
        public async Task<IActionResult> GetHeaderBarangBermasalahDCSummary(QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiBR/GetHeaderBarangBermasalahDCSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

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
        [HttpPost("CancelBarangRusakGetData")]
        public async Task<IActionResult> CancelBarangRusakGetData([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailSuggestBarangBermasalahPerItem> data)
        {
            ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailSuggestBarangBermasalahPerItem>>($"api/PiditiBR/CancelBarangRusakGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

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

        [HttpPost("InsertEditBarangBermasalahReject")]
        public async Task<IActionResult> InsertEditBarangBermasalahReject([FromHeader(Name = "Authorization")] string token, QueryModel<InsertHeaderEditBarangRusakModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>("api/PiditiBR/InsertEditBarangBermasalahReject", File);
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

        [HttpPost("GetDetailHistoryEditBarangRusakDC")]
        public async Task<IActionResult> GetDetailHistoryEditBarangRusakDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiBR/GetDetailHistoryEditBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailHistoryEditBarangRusakModel>>>();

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





        [HttpPost("RequestReportingServiceTransferRequest")]
        public async Task<IActionResult> RequestReportingServiceTransferRequest(QueryModel<GetReportingService> data)
        {
            ResultModel<List<FixKirimTransferRequestStatusDetailModel>> res = new ResultModel<List<FixKirimTransferRequestStatusDetailModel>>();
            bool isSuccess = true;
            int tmpVal = 7;

            List<TransferRequestStatusDetailModel> daataVal = new List<TransferRequestStatusDetailModel>();
            List<string> externalDocumentNos = new List<string>(); // Ganti DataTable menjadi List<string>
            string DateNow = data.Data.Date;
            string DateNowMinus = Convert.ToDateTime(DateNow).AddDays(Convert.ToInt32(_Days)).ToString("yyyy-MM-dd");

            string url = ReportServiceTransferRequestStatusDetail + DateNow + "&EndDate=" + DateNowMinus + "&FromSiteId=" + data.Data.FromSideId + "&ToSiteId=" + data.Data.ToSideID + "&" + data.Data.Category + "&rs:Format=EXCELOPENXML";

            try
            {
                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(stream))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions { GraphicEngine = NoGraphicsEngine.Instance };
                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet(1);


                            while (!string.IsNullOrEmpty(worksheet.Cell("A" + tmpVal).Value.ToString()))
                            {
                                try
                                {
                                    TransferRequestStatusDetailModel dd = new TransferRequestStatusDetailModel
                                    {
                                        OriginalTRNo = worksheet.Cell("A" + tmpVal).Value.ToString(),
                                        TransferFromCode = worksheet.Cell("B" + tmpVal).Value.ToString(),
                                        TransferFromName = worksheet.Cell("C" + tmpVal).Value.ToString(),
                                        TransferToCode = worksheet.Cell("D" + tmpVal).Value.ToString(),
                                        TransferToName = worksheet.Cell("E" + tmpVal).Value.ToString(),
                                        TransferToAddress = worksheet.Cell("F" + tmpVal).Value.ToString(),
                                        TransferToAddress2 = worksheet.Cell("G" + tmpVal).Value.ToString(),
                                        TransferToContact = worksheet.Cell("H" + tmpVal).Value.ToString(),
                                        Createdby = worksheet.Cell("I" + tmpVal).Value.ToString(),
                                        MasterBrandName = worksheet.Cell("J" + tmpVal).Value.ToString(),
                                        BrandName = worksheet.Cell("K" + tmpVal).Value.ToString(),
                                        ItemCategory = worksheet.Cell("L" + tmpVal).Value.ToString(),
                                        Expired = worksheet.Cell("M" + tmpVal).Value.ToString(),
                                        Status = worksheet.Cell("N" + tmpVal).Value.ToString(),
                                        ItemCode = worksheet.Cell("O" + tmpVal).Value.ToString(),
                                        ItemName = worksheet.Cell("P" + tmpVal).Value.ToString(),
                                        TransferToNPNo = worksheet.Cell("Q" + tmpVal).Value.ToString(),
                                        TransferToReceiptNo = worksheet.Cell("R" + tmpVal).Value.ToString(),
                                        SentRequestDate = worksheet.Cell("S" + tmpVal).Value.ToString(),
                                        SentRequestTime = worksheet.Cell("T" + tmpVal).Value.ToString(),
                                        RequestDeliveryDate = worksheet.Cell("U" + tmpVal).Value.ToString(),
                                        TRQuantity = worksheet.Cell("V" + tmpVal).Value.ToString(),
                                        TONo = worksheet.Cell("W" + tmpVal).Value.ToString(),
                                        TOPostingDate = worksheet.Cell("X" + tmpVal).Value.ToString(),
                                        ShippingTime = worksheet.Cell("Y" + tmpVal).Value.ToString(),
                                        TOQuantity = worksheet.Cell("Z" + tmpVal).Value.ToString(),
                                        TINo = worksheet.Cell("AA" + tmpVal).Value.ToString(),
                                        TIPostingDate = worksheet.Cell("AB" + tmpVal).Value.ToString(),
                                        ReceivingTime = worksheet.Cell("AC" + tmpVal).Value.ToString(),
                                        TIQuantity = worksheet.Cell("AD" + tmpVal).Value.ToString(),
                                        OutstandingTOQty = worksheet.Cell("AE" + tmpVal).Value.ToString(),
                                        TRComment = worksheet.Cell("AF" + tmpVal).Value.ToString(),
                                        GenerateBy = worksheet.Cell("AG" + tmpVal).Value.ToString(),
                                        CustStore = worksheet.Cell("AH" + tmpVal).Value.ToString(),
                                        LocalImport = worksheet.Cell("AI" + tmpVal).Value.ToString(),
                                        DepartureDate = worksheet.Cell("AJ" + tmpVal).Value.ToString(),
                                        RFQNo = worksheet.Cell("AK" + tmpVal).Value.ToString(),
                                        ConfirmedICBy = worksheet.Cell("AL" + tmpVal).Value.ToString(),
                                        ItemABCDClass = worksheet.Cell("AM" + tmpVal).Value.ToString(),
                                        Assortment = worksheet.Cell("AN" + tmpVal).Value.ToString(),
                                        UMURTR = worksheet.Cell("AO" + tmpVal).Value.ToString(),
                                        TOSTOREDAY = worksheet.Cell("AP" + tmpVal).Value.ToString(),
                                        ServiceDAY = worksheet.Cell("AQ" + tmpVal).Value.ToString(),
                                        REGION = worksheet.Cell("AR" + tmpVal).Value.ToString(),
                                        ExternalDocumentNo = worksheet.Cell("AS" + tmpVal).Value.ToString()
                                    };

                                    daataVal.Add(dd);
                                    externalDocumentNos.Add(dd.ExternalDocumentNo); // Tambahkan ke List<string>
                                    tmpVal++;
                                }
                                catch (Exception ex)
                                {
                                    res.isSuccess = false;
                                    res.ErrorCode = "99";
                                    res.ErrorMessage = ex.Message;
                                    isSuccess = false;
                                }


                            }

                            // Cek apakah data.Data.NoBA mengandung koma atau hanya satu elemen
                            List<string> noBAs;
                            if (data.Data.NoBA.Contains(","))
                            {
                                noBAs = data.Data.NoBA.Split(',').Select(no => no.Trim()).ToList();
                            }
                            else
                            {
                                noBAs = new List<string> { data.Data.NoBA.Trim() };
                            }

                            // Lakukan pengecekan terhadap semua item di externalDocumentNos untuk noBAs
                            while (noBAs.Count > 0)
                            {
                                bool isDataValid = PiditiService.CheckTransferRequestStatusDetail(externalDocumentNos, noBAs);

                                if (isDataValid)
                                {
                                    // Kirim data hanya untuk item yang cocok
                                    foreach (var dd in daataVal.Where(d => noBAs.Contains(d.ExternalDocumentNo)))
                                    {
                                        var fixKirimItem = new FixKirimTransferRequestStatusDetailModel
                                        {
                                            OriginalTRNo = dd.OriginalTRNo,
                                            TransferFromCode = dd.TransferFromCode,
                                            TransferFromName = dd.TransferFromName,
                                            TransferToCode = dd.TransferToCode,
                                            TransferToName = dd.TransferToName,
                                            TransferToAddress = dd.TransferToAddress,
                                            TransferToAddress2 = dd.TransferToAddress2,
                                            TransferToContact = dd.TransferToContact,
                                            Createdby = dd.Createdby,
                                            MasterBrandName = dd.MasterBrandName,
                                            BrandName = dd.BrandName,
                                            ItemCategory = dd.ItemCategory,
                                            Expired = dd.Expired,
                                            Status = dd.Status,
                                            ItemCode = dd.ItemCode,
                                            ItemName = dd.ItemName,
                                            TransferToNPNo = dd.TransferToNPNo,
                                            TransferToReceiptNo = dd.TransferToReceiptNo,
                                            SentRequestDate = dd.SentRequestDate,
                                            SentRequestTime = dd.SentRequestTime,
                                            RequestDeliveryDate = dd.RequestDeliveryDate,
                                            TRQuantity = dd.TRQuantity,
                                            TONo = dd.TONo,
                                            TOPostingDate = dd.TOPostingDate,
                                            ShippingTime = dd.ShippingTime,
                                            TOQuantity = dd.TOQuantity,
                                            TINo = dd.TINo,
                                            TIPostingDate = dd.TIPostingDate,
                                            ReceivingTime = dd.ReceivingTime,
                                            TIQuantity = dd.TIQuantity,
                                            OutstandingTOQty = dd.OutstandingTOQty,
                                            TRComment = dd.TRComment,
                                            GenerateBy = dd.GenerateBy,
                                            CustStore = dd.CustStore,
                                            LocalImport = dd.LocalImport,
                                            DepartureDate = dd.DepartureDate,
                                            RFQNo = dd.RFQNo,
                                            ConfirmedICBy = dd.ConfirmedICBy,
                                            ItemABCDClass = dd.ItemABCDClass,
                                            Assortment = dd.Assortment,
                                            UMURTR = dd.UMURTR,
                                            TOSTOREDAY = dd.TOSTOREDAY,
                                            ServiceDAY = dd.ServiceDAY,
                                            REGION = dd.REGION,
                                            ExternalDocumentNo = dd.ExternalDocumentNo
                                        };

                                        var insertModel = new InsertTransferRequestStatusDetail
                                        {
                                            GetReportingServiceModel = data.Data,
                                            FixKirimTransferRequestStatusDetailNya = new List<FixKirimTransferRequestStatusDetailModel> { fixKirimItem }
                                        };

                                        var resulttes = await _http.PostAsJsonAsync<QueryModel<InsertTransferRequestStatusDetail>>(
                                            $"api/PiditiBR/InsertTransferRequestStatusDetail",
                                            new QueryModel<InsertTransferRequestStatusDetail> { Data = insertModel });

                                        if (!resulttes.IsSuccessStatusCode || !(await resulttes.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>()).isSuccess)
                                        {
                                            isSuccess = false;
                                            break;
                                        }

                                        // Hapus elemen yang sudah diproses dari noBAs
                                        noBAs.Remove(dd.ExternalDocumentNo);
                                    }
                                }
                                else
                                {
                                    // Jika tidak ada data valid, keluar dari loop
                                    break;
                                }
                            }
                        }
                    }
                }
                else
                {
                    isSuccess = false;
                }
            }
            catch (Exception ex)
            {
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                isSuccess = false;
            }

            return isSuccess
                ? Ok(new { isSuccess = true, message = "Process completed successfully" })
                : BadRequest(new { isSuccess = false, message = "Process failed" });
        }





        [HttpPost("GetTotalPagesForHeaderSuggestBarsakToko")]
        public async Task<IActionResult> GetTotalPagesForHeaderSuggestBarsakToko([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiBR/GetTotalPagesForHeaderSuggestBarsakToko", data);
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


        [HttpPost("GetDetailHistoryRejectBarangRusak")]
        public async Task<IActionResult> GetDetailHistoryRejectBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<ADetailRejectBarangRusak>> res = new ResultModel<List<ADetailRejectBarangRusak>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiBR/GetDetailHistoryRejectBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailRejectBarangRusak>>>();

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
        [HttpPost("GetTotalPagesForHeaderPicklistToko")]
        public async Task<IActionResult> GetTotalPagesForHeaderPicklistToko([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiBR/GetTotalPagesForHeaderPicklistToko", data);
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
        [HttpPost("GetHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiBR/GetHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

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
        [HttpPost("GetTotalPagesForHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetTotalPagesForHeaderPicklistTokoSummary([FromHeader(Name = "Authorization")] string token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiBR/GetTotalPagesForHeaderPicklistTokoSummary", data);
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
        [HttpPost("GetHeaderSuggestBarsakDCSummaryTotalRow")]
        public async Task<IActionResult> GetHeaderSuggestBarsakDCSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiBR/GetHeaderSuggestBarsakDCSummaryTotalRow", data);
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

        [HttpPost("GetDataIdApproved")]
        public async Task<IActionResult> GetDataIdApproved([FromHeader(Name = "Authorization")] string token, QueryModel<DataNoKoliModel> data)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataNoKoliModel>>($"api/PiditiBR/GetDataIdApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataNoKoli>>>();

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


        [HttpPost("GetDataTambahItemToko")]
        public async Task<IActionResult> GetDataTambahItemToko([FromHeader(Name = "Authorization")] string token, QueryModel<GetItemoNoAddItem> data)
        {
            ResultModel<List<PiditiAddItem>> res = new ResultModel<List<PiditiAddItem>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetItemoNoAddItem>>($"api/PiditiBR/GetDataTambahItemToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PiditiAddItem>>>();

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


        [HttpPost("InsertAddItemBarangRusak")]
        public async Task<IActionResult> InsertAddItemBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<InsertAddItemBarangRusakToko> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<InsertAddItemBarangRusakToko>>("api/PiditiBR/InsertAddItemBarangRusak", File);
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


        [HttpPost("GetDatCheckerDC")]
        public async Task<IActionResult> GetDatCheckerDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataCheckerDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiBR/GetDatCheckerDC", data);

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
        [HttpPost("CheckItemPicklist")]
        public async Task<IActionResult> CheckItemPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<CheckHeaderDetailDataDCModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                var re = await _http.PostAsJsonAsync<QueryModel<CheckHeaderDetailDataDCModel>>("api/PiditiBR/CheckItemPicklist", File);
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

        [HttpPost("GetBarangRusakReportDC")]
        public async Task<IActionResult> GetBarangRusakReportDC([FromHeader(Name = "Authorization")] string token, QueryModel<BAReportParamDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParamDC>>($"api/PiditiBR/GetBarangRusakReportDC", data);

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


        [HttpPost("AGetNoBAExisting")]
        public async Task<IActionResult> AGetNoBAExisting([FromHeader(Name = "Authorization")] string token, QueryModel<AGetNoBAExistingInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var re = await _http.PostAsJsonAsync<QueryModel<AGetNoBAExistingInsert>>("api/PiditiBR/AGetNoBAExisting", File);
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

        [HttpPost("CancelAllBA")]
        public async Task<IActionResult> CancelAllBA([FromHeader(Name = "Authorization")] string token, QueryModel<CancelBeritaAcara> data)
        {

            ResultModel<QueryModel<CancelBeritaAcara>> res = new ResultModel<QueryModel<CancelBeritaAcara>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CancelBeritaAcara>>("api/PiditiBR/CancelAllBA", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CancelBeritaAcara>>>();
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
        //////////////////////////////////////////////// NEW //////////////////////////////////////////////

        [HttpPost("GetItemDetailsByInitialAddItem")]
        public async Task<IActionResult> GetItemDetailsByInitialAddItem([FromHeader(Name = "Authorization")] string token, QueryModel<ItemDetailsModel> data)
        {
            ResultModel<List<AItemDetailsAddNoKoli>> res = new ResultModel<List<AItemDetailsAddNoKoli>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiBR/GetItemDetailsByInitialAddItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AItemDetailsAddNoKoli>>>();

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
        [HttpPost("GetDataScaleDC")]
        public async Task<IActionResult> GetDataScaleDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataCheckerDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiBR/GetDataScaleDC", data);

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

        [HttpPost("GetDataDetailNoBA")]
        public async Task<IActionResult> GetDataDetailNoBA([FromHeader(Name = "Authorization")] string token, QueryModel<ADetailNoBAParam> data)
        {
            ResultModel<List<ADetailNoBA>> res = new ResultModel<List<ADetailNoBA>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ADetailNoBAParam>>($"api/PiditiBR/GetDataDetailNoBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailNoBA>>>();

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

        [HttpPost("SendAutoTR")]
        public async Task<IActionResult> SendAutoTR(
              [FromHeader(Name = "Authorization")] string token,
              [FromBody] List<Document> data)
        {
            ResultModel<Root> res = new ResultModel<Root>();
            IActionResult actionResult;

            // -------------------------------------------------
            // 1. Ambil token untuk API internal
            // -------------------------------------------------
            ReqTokenItModel reqTok = new ReqTokenItModel
            {
                Username = UserName,
                Password = Password,
                CompanyId = 1,
                LocationId = string.Empty,
                FromApplicationId = ApplicationId,
                FromApplicationSession = string.Empty,
                ipClient = string.Empty,
                macAddress = string.Empty
            };

            string internalToken;
            using (var httprequesttoken = new HttpClient())
            {
                httprequesttoken.BaseAddress = new Uri(APIIT);
                var requesttoken = await httprequesttoken
                    .PostAsJsonAsync("Api/Login/AuthenticatebyUserNamePassword", reqTok);

                var json = await requesttoken.Content.ReadAsStringAsync();
                var resTok = JsonConvert.DeserializeObject<ReqTokenItRespModel>(json);
                internalToken = resTok?.Token ?? string.Empty;
            }

            // -------------------------------------------------
            // 2. Proses tiap dokumen
            // -------------------------------------------------
            List<Root> temporaryResponse = new();
            List<AParameterAutoTR> parameterAutoTRList = new();
            List<ATrackingSendTRSelisihType> trackingSendList = new();
            List<ADetailInsertAutoTRType> detailInsertList = new();

            try
            {
                using var httpClient = new HttpClient { BaseAddress = new Uri(APIIT) };
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {internalToken}");

                foreach (var item in data)
                {
                    // ------ 2a. Sanitise data sebelum kirim ke Bridge ------
                    var sanitizedItem = new Document
                    {
                        Id = item.Id,
                        DocumentNo = item.DocumentNo,
                        Store = item.Store,
                        SourceId = item.SourceId,
                        SourceofSupplied = item.SourceofSupplied,
                        CategoryCode = item.CategoryCode,
                        ExternalDocumentNo = item.ExternalDocumentNo,
                        IsXDock = item.IsXDock,
                        SourceofSuppliedType = item.SourceofSuppliedType,
                        Notes = item.ExternalDocumentNo,
                        SourceLines = item.SourceLines.Select(line => new SourceLine
                        {
                            LineType = line.LineType,
                            ItemNo = line.ItemNo,
                            Quantity = line.Quantity,
                            UnitofMeasureCode = line.UnitofMeasureCode,
                            ItemBonus = line.ItemBonus,
                            LotNo = line.LotNo
                        }).ToList()
                    };

                    // ------ 2b. Kirim ke Bridge dan baca respons ------
                    var result = await httpClient
                        .PostAsJsonAsync("api/Bridge/SynctoBridgePOTR", new[] { sanitizedItem });

                    var respBody = await result.Content.ReadFromJsonAsync<Root>();
                    if (respBody == null) continue;

                    temporaryResponse.Add(respBody);

                    bool isOk = IsAllErrorCode(respBody);
                    int idStatus = isOk ? 11 : 12;   // status per dokumen
                    string statusSend = isOk ? "1" : "0";

                    // ------ 2c. HEADER PARAMETER ------
                    var header = new AParameterAutoTR
                    {
                        ToSiteId = item.SourceLines.FirstOrDefault()?.Asalnya ?? string.Empty,
                        NomorBA = item.SourceLines.FirstOrDefault()?.BaSistem ?? string.Empty,
                        DepartureSite = item.SourceLines.FirstOrDefault()?.storenya ?? string.Empty,
                        IdStatus = idStatus,
                        Initial = item.SourceLines.FirstOrDefault()?.Initial ?? string.Empty,

                        uName = item.SourceLines.FirstOrDefault()?.username ?? string.Empty
                    };
                    parameterAutoTRList.Add(header);

                    // ------ 2d. TRACKING & DETAIL ------
                    foreach (var line in item.SourceLines)
                    {
                        trackingSendList.Add(new ATrackingSendTRSelisihType
                        {
                            JsonIsiData = JsonConvert.SerializeObject(new[] { sanitizedItem }),
                            StatusSend = JsonConvert.SerializeObject(respBody)

                        });

                        detailInsertList.Add(new ADetailInsertAutoTRType
                        {
                            ShipmentId = line.ShipmentId,
                            ItemNo = line.ItemNo,

                            Lottable = line.LotNo,
                            UOM = line.UOM,
                            TotalQty = line.Quantity,

                            NoBASistem = line.BANew,
                            StatusSend = statusSend,
                            sourceofSupplied = line.Asalnya,
                            store = line.storenya





                        });
                    }
                }


                var finalHeader = parameterAutoTRList.FirstOrDefault();
                if (finalHeader != null)
                {
                    finalHeader.IdStatus = parameterAutoTRList.Any(h => h.IdStatus == 11) ? 11 : 12;
                }

                var allHeaderDetailTrackingSendTR = new AllParameterInsertAutoTR
                {
                    ParameterAutoTR = finalHeader,       // <- single object
                    TrackingSendTRSelisihType = trackingSendList,
                    DetailInsertAutoTRType = detailInsertList
                };

                var payload = new QueryModel<AllParameterInsertAutoTR>
                {
                    Data = allHeaderDetailTrackingSendTR
                };

                await _http.PostAsJsonAsync("api/PiditiBR/InsertValueAutoTR", payload);

                bool hasError = temporaryResponse.Any(resp =>
                    (resp?.Data?.TR?.Data?.Any(tr => tr.ErrorResult != null &&
                                                     tr.ErrorResult.ErrorCode != "00") == true) ||
                     (resp?.ErrorResult != null && resp.ErrorResult.ErrorCode != "00"));

                if (!hasError)
                {
                    res.isSuccess = true;
                    res.Data = temporaryResponse.FirstOrDefault();
                    actionResult = Ok(res);
                }
                else
                {
                    res.isSuccess = false;
                    res.Data = temporaryResponse.FirstOrDefault();
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.isSuccess = false;
                res.Data = null;
                res.ErrorCode = "99";
                res.ErrorMessage = $"Exception occurred in Facade: {ex.Message}";
                actionResult = BadRequest(res);
            }

            return actionResult;
        }


        [HttpPost("SendAutoTRAgain")]
        public async Task<IActionResult> SendAutoTRAgain(
               [FromHeader(Name = "Authorization")] string token,
               [FromBody] List<Document> data)
        {
            ResultModel<Root> res = new ResultModel<Root>();
            IActionResult actionResult;

            // -------------------------------------------------
            // 1. Ambil token untuk API internal
            // -------------------------------------------------
            ReqTokenItModel reqTok = new ReqTokenItModel
            {
                Username = UserName,
                Password = Password,
                CompanyId = 1,
                LocationId = string.Empty,
                FromApplicationId = ApplicationId,
                FromApplicationSession = string.Empty,
                ipClient = string.Empty,
                macAddress = string.Empty
            };

            string internalToken;
            using (var httprequesttoken = new HttpClient())
            {
                httprequesttoken.BaseAddress = new Uri(APIIT);
                var requesttoken = await httprequesttoken
                    .PostAsJsonAsync("Api/Login/AuthenticatebyUserNamePassword", reqTok);

                var json = await requesttoken.Content.ReadAsStringAsync();
                var resTok = JsonConvert.DeserializeObject<ReqTokenItRespModel>(json);
                internalToken = resTok?.Token ?? string.Empty;
            }

            // -------------------------------------------------
            // 2. Proses tiap dokumen
            // -------------------------------------------------
            List<Root> temporaryResponse = new();
            List<AParameterAutoTR> parameterAutoTRList = new();
            List<ATrackingSendTRSelisihType> trackingSendList = new();
            List<ADetailInsertAutoTRType> detailInsertList = new();

            try
            {
                using var httpClient = new HttpClient { BaseAddress = new Uri(APIIT) };
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {internalToken}");


                foreach (var item in data)
                {
                    // ------ 2a. Sanitise data sebelum kirim ke Bridge ------
                    var sanitizedItem = new Document
                    {
                        Id = item.Id,
                        DocumentNo = item.DocumentNo,
                        Store = item.Store,
                        SourceId = item.SourceId,
                        SourceofSupplied = item.SourceofSupplied,
                        CategoryCode = item.CategoryCode,
                        ExternalDocumentNo = item.ExternalDocumentNo,
                        IsXDock = item.IsXDock,
                        SourceofSuppliedType = item.SourceofSuppliedType,
                        Notes = item.ExternalDocumentNo,
                        SourceLines = item.SourceLines.Select(line => new SourceLine
                        {
                            LineType = line.LineType,
                            ItemNo = line.ItemNo,
                            Quantity = line.Quantity,
                            UnitofMeasureCode = line.UnitofMeasureCode,
                            ItemBonus = line.ItemBonus,
                            LotNo = line.LotNo
                        }).ToList()
                    };
                    var jsonContent = JsonConvert.SerializeObject(sanitizedItem);

                    // ------ 2b. Kirim ke Bridge dan baca respons ------
                    var result = await httpClient
                        .PostAsJsonAsync("api/Bridge/SynctoBridgePOTR", new[] { sanitizedItem });
                    sanitizedItem.ToString();

                    var respBody = await result.Content.ReadFromJsonAsync<Root>();
                    if (respBody == null) continue;

                    temporaryResponse.Add(respBody);

                    bool isOk = IsAllErrorCode(respBody);
                    int idStatus = isOk ? 11 : 12;   // status per dokumen
                    string statusSend = isOk ? "1" : "0";

                    // ------ 2c. HEADER PARAMETER ------
                    var header = new AParameterAutoTR
                    {
                        ToSiteId = item.SourceLines.FirstOrDefault()?.Asalnya ?? string.Empty,
                        NomorBA = item.SourceLines.FirstOrDefault()?.BaSistem ?? string.Empty,
                        DepartureSite = item.SourceLines.FirstOrDefault()?.storenya ?? string.Empty,
                        IdStatus = Convert.ToInt32(statusSend),
                        Initial = item.SourceLines.FirstOrDefault()?.Initial ?? string.Empty,

                        uName = item.SourceLines.FirstOrDefault()?.username ?? string.Empty
                    };
                    parameterAutoTRList.Add(header);

                    // ------ 2d. TRACKING & DETAIL ------
                    foreach (var line in item.SourceLines)
                    {
                        trackingSendList.Add(new ATrackingSendTRSelisihType
                        {
                            JsonIsiData = JsonConvert.SerializeObject(new[] { sanitizedItem }),
                            StatusSend = JsonConvert.SerializeObject(respBody)

                        });

                        detailInsertList.Add(new ADetailInsertAutoTRType
                        {
                            ShipmentId = line.ShipmentId,
                            ItemNo = line.ItemNo,

                            Lottable = line.LotNo,
                            UOM = line.UOM,
                            TotalQty = line.Quantity,

                            NoBASistem = line.BANew,
                            StatusSend = statusSend,
                            sourceofSupplied = line.Asalnya,
                            store = line.storenya





                        });
                    }
                }


                var finalHeader = parameterAutoTRList.FirstOrDefault();


                var allHeaderDetailTrackingSendTR = new AllParameterInsertAutoTR
                {
                    ParameterAutoTR = finalHeader,       // <- single object
                    TrackingSendTRSelisihType = trackingSendList,
                    DetailInsertAutoTRType = detailInsertList
                };

                var payload = new QueryModel<AllParameterInsertAutoTR>
                {
                    Data = allHeaderDetailTrackingSendTR
                };

                await _http.PostAsJsonAsync("api/PiditiBR/UpdateTrackingSendTRAuto", payload);

                bool hasError = temporaryResponse.Any(resp =>
                    (resp?.Data?.TR?.Data?.Any(tr => tr.ErrorResult != null &&
                                                     tr.ErrorResult.ErrorCode != "00") == true) ||
                     (resp?.ErrorResult != null && resp.ErrorResult.ErrorCode != "00"));

                if (!hasError)
                {
                    res.isSuccess = true;
                    res.Data = temporaryResponse.FirstOrDefault();
                    actionResult = Ok(res);
                }
                else
                {
                    res.isSuccess = false;
                    res.Data = temporaryResponse.FirstOrDefault();
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.isSuccess = false;
                res.Data = null;
                res.ErrorCode = "99";
                res.ErrorMessage = $"Exception occurred in Facade: {ex.Message}";
                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        private bool IsAllErrorCode(Root root)
        {
            if (root == null) return false;

            // -------- ROOT --------
            if (root.ErrorResult?.ErrorCode != "00" || !string.IsNullOrEmpty(root.ErrorResult?.ErrorMessage))
                return false;

            // -------- PO --------
            if (root.Data?.PO?.ErrorResult?.ErrorCode != "00" || !string.IsNullOrEmpty(root.Data.PO?.ErrorResult?.ErrorMessage))
                return false;

            if (root.Data.PO?.Data != null)
            {
                foreach (dynamic poItem in root.Data.PO.Data)
                {
                    if (poItem?.ErrorResult?.ErrorCode != "00" || !string.IsNullOrEmpty(poItem?.ErrorResult?.ErrorMessage))
                        return false;
                }
            }

            // -------- TR --------
            if (root.Data?.TR?.ErrorResult?.ErrorCode != "00" || !string.IsNullOrEmpty(root.Data.TR?.ErrorResult?.ErrorMessage))
                return false;

            if (root.Data.TR?.Data != null)
            {
                foreach (var trItem in root.Data.TR.Data)
                {
                    if (trItem?.ErrorResult?.ErrorCode != "00" || !string.IsNullOrEmpty(trItem?.ErrorResult?.ErrorMessage))
                        return false;
                }
            }

            return true; // semua lolos
        }
        [HttpPost("GetNoBA")]
        public async Task<IActionResult> GetNoBA([FromHeader(Name = "Authorization")] string token, QueryModel<ANoBAParam> data)
        {
            ResultModel<List<ANoBA>> res = new ResultModel<List<ANoBA>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ANoBAParam>>($"api/PiditiBR/GetNoBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ANoBA>>>();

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

        [HttpPost("GetDetailAutoTRItem")]
        public async Task<IActionResult> GetDetailAutoTRItem([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<ADetailItemAutoTR>> res = new ResultModel<List<ADetailItemAutoTR>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiBR/GetDetailAutoTRItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailItemAutoTR>>>();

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


        //[HttpPost("InsertSugestBarangRusakTokoAutoTR")]
        //public async Task<IActionResult> InsertSugestBarangRusakTokoAutoTR([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> File)
        //{
        //    IActionResult actionResult = null;
        //    ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

        //    try
        //    {

        //        var re = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>("api/PiditiBR/InsertSugestBarangRusakTokoAutoTR", File);
        //        var result = await re.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //    }


        //    return actionResult;
        //}



        [HttpPost("InsertSugestBarangRusakTokoAutoTR")]
        public async Task<IActionResult> InsertSugestBarangRusakTokoAutoTR([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> data)
        {
            ResultModel<List<DetailDataInsertReturn>> res = new ResultModel<List<DetailDataInsertReturn>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>($"api/PiditiBR/InsertSugestBarangRusakTokoAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataInsertReturn>>>();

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


        [HttpPost("GetReportSentTR")]
        public async Task<IActionResult> GetReportSentTR([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<AGetReportSentTRList>> res = new ResultModel<List<AGetReportSentTRList>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiBR/GetReportSentTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AGetReportSentTRList>>>();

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


        [HttpPost("GetDetailSuggestBarangRusakAutoTR")]
        public async Task<IActionResult> GetDetailSuggestBarangRusakAutoTR([FromHeader(Name = "Authorization")] string token, QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<ADetailSuggestBarangRusakAutoTR>> res = new ResultModel<List<ADetailSuggestBarangRusakAutoTR>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiBR/GetDetailSuggestBarangRusakAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusakAutoTR>>>();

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
