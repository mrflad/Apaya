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




        [HttpPost("GetHeaderPicklist")]
        public async Task<IActionResult> GetHeaderPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistModel> data)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiFACADE/GetHeaderPicklist", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiFACADE/GetHeaderPicklistALL", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiFACADE/GetHeaderPicklistToko", data);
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

        [HttpPost("GetDetailDataByItemNoAndWaveNumber")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber([FromHeader(Name = "Authorization")] string token, QueryModel<DetailDataDataDC> data)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiFACADE/GetDetailDataByItemNoAndWaveNumber", data);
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
        //public async Task<IActionResult> GetDetailPicklist(decimal idHeaderPicklist)
        //{
        //    ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/FACADE/GetDetailPicklist/{idHeaderPicklist}");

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
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiFACADE/GetHeaderDataDC/{departureSite}");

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
        //public async Task<IActionResult> GetDetailDataDC(decimal idHeaderDataDc)
        //{
        //    ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/PiditiFACADE/GetDetailDataDC/{idHeaderDataDc}");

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
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiFACADE/GetHeaderDataToko/{departureSite}");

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
        //public async Task<IActionResult> GetDetailDataToko(decimal idHeaderDataToko)
        //{
        //    ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiFACADE/GetDetailDataToko/{idHeaderDataToko}");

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiFACADE/GetItemDetailsByBarcode", data);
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

        //[HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{IdSite}")]
        //public async Task<IActionResult> GetItemLottable2ByBarcode([FromHeader(Name = "Authorization")] string token, Int64 barcode, string initials, Int32 IdSite)
        //{
        //    ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiFACADE/GetItemLottable2ByBarcode/{barcode}/{initials}/{IdSite}");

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NokoliModel>>($"api/PiditiFACADE/GetItemDetailsByBarcodess", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsTokoModel>>($"api/PiditiFACADE/GetItemDetailsToko", data);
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
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiFACADE/GetItemDetailsTokoLott/{barcode}/{noKoli}");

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiFACADE/GetReconciledDC", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiFACADE/GetDataByWaveNumber", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataTokoModel>>($"api/PiditiFACADE/GetDataByWaveNumbertoko", data);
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

        [HttpPost("GetReconciledDCHeader")]
        public async Task<IActionResult> GetReconciledDCHeader([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledDCGet> data)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiFACADE/GetReconciledDCHeader", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledTokoGet>>($"api/PiditiFACADE/GetReconciledTokoHeader", data);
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

        [HttpPost("GetInitialByIdHeaderPicklist")]
        public async Task<IActionResult> GetInitialByIdHeaderPicklist([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiFACADE/GetInitialByIdHeaderPicklist", data);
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

        [HttpPost("GetHistoryEditPicklistByDetailId")]
        public async Task<IActionResult> GetHistoryEditPicklistByDetailId([FromHeader(Name = "Authorization")] string token, QueryModel<ReconciledDCModel> data)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiFACADE/GetHistoryEditPicklistByDetailId", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiFACADE/GetHistoryRejectPicklistByDetailId", data);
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

        [HttpPost("GetDataByInitialAndItemNo")]
        public async Task<IActionResult> GetDataByInitialAndItemNo([FromHeader(Name = "Authorization")] string token, QueryModel<DataByInitialAndItemNoModel> data)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataByInitialAndItemNoModel>>($"api/PiditiFACADE/GetDataByInitialAndItemNo", data);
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


        [HttpPost("GetDataSJKoli")]
        public async Task<IActionResult> GetDataSJKoli([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiFACADE/GetDataSJKoli", data);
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
        [HttpPost("GetHistoryInitialWithStatus")]
        public async Task<IActionResult> GetHistoryInitialWithStatus([FromHeader(Name = "Authorization")] string token, QueryModel<KoliDataModel> data)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiFACADE/GetHistoryInitialWithStatus", data);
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

        [HttpPost("GetItemByItemNoMasterItem")]
        public async Task<IActionResult> GetItemByItemNoMasterItem([FromHeader(Name = "Authorization")] string token, QueryModel<ItemModel> data)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemModel>>($"api/PiditiFACADE/GetItemByItemNoMasterItem", data);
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


        [HttpPost("UpdateInternalShimpentScale")]
        public async Task<IActionResult> UpdateInternalShimpentScale([FromHeader(Name = "Authorization")] string token, QueryModel<DataScale> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiFACADE/UpdateInternalShimpentScale", Data);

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
        [HttpPost("GetDataByNoKoli")]
        public async Task<IActionResult> GetDataByNoKoli([FromHeader(Name = "Authorization")] string token, QueryModel<NoKoliDataModel> data)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoKoliDataModel>>($"api/PiditiFACADE/GetDataByNoKoli", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiFACADE/GetHistoryInitialWithStatusDownload", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiFACADE/GetDetailDataByItemNoAndWaveNumberDC", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiFACADE/GetWavenumberDC", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<RejectWaveNumberDCModel>>("api/PiditiFACADE/RejectWaveNumberDCALL", data);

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoSuggest>>($"api/PiditiFACADE/GetDataSugestBarangRusakToko", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsert>>("api/PiditiFACADE/InsertSugestBarangRusakToko", File);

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
       
        [HttpPost("GetHeaderBarangBermasalahDC")]
        public async Task<IActionResult> GetHeaderBarangBermasalahDC([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiFACADE/GetHeaderBarangBermasalahDC", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiFACADE/GetDetailSuggestBarangRusak", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiFACADE/GetDetailSuggestBarangRusakDC", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBADownload>>($"api/PiditiFACADE/GetDetailSuggestBarangRusakDownload", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailBarangRusakTokoInsert>>("api/PiditiFACADE/InsertBarangRusakToko", File);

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
        [HttpPost("SugestBarangRusakTokoPerItem")]
        public async Task<IActionResult> SugestBarangRusakTokoPerItem([FromHeader(Name = "Authorization")] string token, QueryModel<DataByBarangRusakTokoPeritem> data)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoPeritem>>($"api/PiditiFACADE/SugestBarangRusakTokoPerItem", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiFACADE/UpdateReadBarangRusakDC", File);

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
        public async Task<IActionResult> SendDocumentData(
         [FromHeader(Name = "Authorization")] string token,
         [FromQuery] string initial,
         [FromBody] List<Document> data)
            {
                ResultModel<Root> res = new ResultModel<Root>();
                IActionResult actionResult = null;

                try
                {
                    _http.DefaultRequestHeaders.Clear();
                    _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                    // Sertakan initial di query string
                    var response = await _http.PostAsJsonAsync($"api/PiditiFACADE/SendDocumentData?initial={initial}", data);
                    var result = await response.Content.ReadFromJsonAsync<ResultModel<Root>>();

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
                        res.Data = result.Data;
                        res.isSuccess = result.isSuccess;
                        res.ErrorCode = result.ErrorCode;
                        res.ErrorMessage = result.ErrorMessage;
                        actionResult = BadRequest(res);
                    }
                }
                catch (Exception ex)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Bad request ToFacade Controller: " + ex.Message;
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AddOnModelInsert>>($"api/PiditiFACADE/GetDataByBarcode", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan>>("api/PiditiFACADE/InsertHeaderAndDetailDataTokoPicklistTampungan", File);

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
        [HttpPost("UpdateShipmentIDToko")]
        public async Task<IActionResult> UpdateShipmentIDToko([FromHeader(Name = "Authorization")] string token, QueryModel<EditItemName> data)
        {

            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiFACADE/UpdateShipmentIDToko", data);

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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<AllHeaderDetailTrackingSendTR>>("api/PiditiFACADE/SendDataTR", File);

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
        [HttpPost("InsertTrackingUser")]
        public async Task<IActionResult> InsertTrackingUser([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetaiTrackingUserInsert> File)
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

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetaiTrackingUserInsert>>("api/PiditiFACADE/InsertTrackingUser", File);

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

        [HttpPost("GetDetailTrackingUser")]
        public async Task<IActionResult> GetDetailTrackingUser([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiFACADE/GetDetailTrackingUser", data);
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
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailDataBarsakToko>>>($"api/PiditiFACADE/GetDetailDataBarsakToko/{tosideid}/{initials}/{itemNo}");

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ApprovedStatusDC>>("api/PiditiFACADE/UpdateApprovedBarangRusakDC", File);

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiFACADE/GetTotalPagesForPicklistToko", data);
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

      

     

        [HttpPost("GetItemDetailsByNoBANya")]
        public async Task<IActionResult> GetItemDetailsByNoBANya([FromHeader(Name = "Authorization")] string token, QueryModel<NoBaModel> data)
        {
            ResultModel<List<ItemNoBA>> res = new ResultModel<List<ItemNoBA>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoBaModel>>($"api/PiditiFACADE/GetItemDetailsByNoBANya", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiFACADE/GetTotalPagesForSuggestBarangRusakDC", data);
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
       
        //[HttpGet("GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}")]
        //public async Task<IActionResult> GetTotalPagesForPicklistDC(string toSiteId, Int32 pageSize, [FromHeader(Name = "Authorization")] string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiFACADE/GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}");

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
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiFACADE/GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}");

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

        

        [HttpPost("GetHeaderTrackingUserDC")]
        public async Task<IActionResult> GetHeaderTrackingUserDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiFACADE/GetHeaderTrackingUserDC", data);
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

        [HttpPost("GetDetailTrackingUserDC")]
        public async Task<IActionResult> GetDetailTrackingUserDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiFACADE/GetDetailTrackingUserDC", data);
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

        [HttpPost("TrackingUser")]
        public async Task<IActionResult> TrackingUser([FromHeader(Name = "Authorization")] string token, QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiFACADE/TrackingUser", data);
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

        //[HttpGet("GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}")]
        //public async Task<IActionResult> GetTotalPagesForTrackingUserTokoNoSearch(string toSiteId, Int32 pageSize, [FromHeader(Name = "Authorization")] string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiFACADE/GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}");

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
        //    IActionResult actionResult = null;

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiFACADE/GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}");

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
       
        [HttpPost("GetHeaderSuggestBarsakTokoReport")]
        public async Task<IActionResult> GetHeaderSuggestBarsakTokoReport([FromHeader(Name = "Authorization")] string token, QueryModel<BAReportParam> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParam>>($"api/PiditiFACADE/GetHeaderSuggestBarsakTokoReport", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateTRTracking>>("api/PiditiFACADE/UpdateTRStatus", File);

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>("api/PiditiFACADE/UpdateRejectItemBarangRusak", data);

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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiFACADE/GetHeaderBarangBermasalah", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>("api/PiditiFACADE/UpdateCancelAllBA", data);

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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>("api/PiditiFACADE/InsertHeaderDetailEditBarangRusak", File);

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

        [HttpPost("GetDetailHistoryEditBarangRusak")]
        public async Task<IActionResult> GetDetailHistoryEditBarangRusak([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiFACADE/GetDetailHistoryEditBarangRusak", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>("api/PiditiFACADE/SentDataRevisiBarangRusak", data);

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
        public async Task<IActionResult> GetHeaderBarangBermasalahDCSummary([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiFACADE/GetHeaderBarangBermasalahDCSummary", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailSuggestBarangBermasalahPerItem>>($"api/PiditiFACADE/CancelBarangRusakGetData", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>("api/PiditiFACADE/InsertEditBarangBermasalahReject", File);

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
        [HttpPost("GetDetailHistoryEditBarangRusakDC")]
        public async Task<IActionResult> GetDetailHistoryEditBarangRusakDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiFACADE/GetDetailHistoryEditBarangRusakDC", data);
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
        public async Task<IActionResult> RequestReportingServiceTransferRequest([FromHeader(Name = "Authorization")] string token, QueryModel<GetReportingService> data)
        {
            ResultModel<List<TransferRequestStatusDetailModel>> res = new ResultModel<List<TransferRequestStatusDetailModel>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                // Single POST call with bundled NoBA
                var result = await _http.PostAsJsonAsync<QueryModel<GetReportingService>>($"api/PiditiFACADE/RequestReportingServiceTransferRequest", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<TransferRequestStatusDetailModel>>>();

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

        [HttpPost("GetTotalPagesForHeaderSuggestBarsakToko")]
        public async Task<IActionResult> GetTotalPagesForHeaderSuggestBarsakToko([FromHeader(Name = "Authorization")] string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiFACADE/GetTotalPagesForHeaderSuggestBarsakToko", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiFACADE/GetDetailHistoryRejectBarangRusak", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiFACADE/GetTotalPagesForHeaderPicklistToko", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiFACADE/GetHeaderPicklistTokoSummary", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiFACADE/GetTotalPagesForHeaderPicklistTokoSummary", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiFACADE/GetHeaderSuggestBarsakDCSummaryTotalRow", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataNoKoliModel>>($"api/PiditiFACADE/GetDataIdApproved", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetItemoNoAddItem>>($"api/PiditiFACADE/GetDataTambahItemToko", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<InsertAddItemBarangRusakToko>>("api/PiditiFACADE/InsertAddItemBarangRusak", File);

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


        [HttpPost("GetDatCheckerDC")]
        public async Task<IActionResult> GetDatCheckerDC([FromHeader(Name = "Authorization")] string token, QueryModel<GetDataCheckerDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiFACADE/GetDatCheckerDC", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<CheckHeaderDetailDataDCModel>>("api/PiditiFACADE/CheckItemPicklist", File);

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

        [HttpPost("GetBarangRusakReportDC")]
        public async Task<IActionResult> GetBarangRusakReportDC([FromHeader(Name = "Authorization")] string token, QueryModel<BAReportParamDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParamDC>>($"api/PiditiFACADE/GetBarangRusakReportDC", data);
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
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            IActionResult actionResult = null;
            bool dataError = false;
            object lockObject = new object();
            ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<AGetNoBAExistingInsert>>("api/PiditiFACADE/AGetNoBAExisting", File);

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
        [HttpPost("CancelAllBA")]
        public async Task<IActionResult> CancelAllBA([FromHeader(Name = "Authorization")] string token, QueryModel<CancelBeritaAcara> data)
        {

            ResultModel<QueryModel<CancelBeritaAcara>> res = new ResultModel<QueryModel<CancelBeritaAcara>>();
            IActionResult actionResult = null;


            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                var result = await _http.PostAsJsonAsync<QueryModel<CancelBeritaAcara>>("api/PiditiFACADE/CancelAllBA", data);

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
        ////////////////////////////////////////////////////// NEW ////////////////////////////////////////////////////////////////////

        [HttpPost("GetItemDetailsByInitialAddItem")]
        public async Task<IActionResult> GetItemDetailsByInitialAddItem([FromHeader(Name = "Authorization")] string token, QueryModel<ItemDetailsModel> data)
        {
            ResultModel<List<AItemDetailsAddNoKoli>> res = new ResultModel<List<AItemDetailsAddNoKoli>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiFACADE/GetItemDetailsByInitialAddItem", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiFACADE/GetDataScaleDC", data);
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

        [HttpPost("GetNoBA")]
        public async Task<IActionResult> GetNoBA([FromHeader(Name = "Authorization")] string token, QueryModel<ANoBAParam> data)
        {
            ResultModel<List<ANoBA>> res = new ResultModel<List<ANoBA>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ANoBAParam>>($"api/PiditiFACADE/GetNoBA", data);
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


        [HttpPost("GetDataDetailNoBA")]
        public async Task<IActionResult> GetDataDetailNoBA([FromHeader(Name = "Authorization")] string token, QueryModel<ADetailNoBAParam> data)
        {
            ResultModel<List<ADetailNoBA>> res = new ResultModel<List<ADetailNoBA>>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ADetailNoBAParam>>($"api/PiditiFACADE/GetDataDetailNoBA", data);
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
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                // Sertakan initial di query string
                var response = await _http.PostAsJsonAsync($"api/PiditiFACADE/SendAutoTR", data);
                var result = await response.Content.ReadFromJsonAsync<ResultModel<Root>>();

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
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller: " + ex.Message;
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiFACADE/GetDetailAutoTRItem", data);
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

        [HttpPost("SendAutoTRAgain")]
        public async Task<IActionResult> SendAutoTRAgain(
      [FromHeader(Name = "Authorization")] string token,

      [FromBody] List<Document> data)
        {
            ResultModel<Root> res = new ResultModel<Root>();
            IActionResult actionResult = null;

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

                // Sertakan initial di query string
                var response = await _http.PostAsJsonAsync($"api/PiditiFACADE/SendAutoTRAgain", data);
                var result = await response.Content.ReadFromJsonAsync<ResultModel<Root>>();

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
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "Bad request ToFacade Controller: " + ex.Message;
                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        //[HttpPost("InsertSugestBarangRusakTokoAutoTR")]
        //public async Task<IActionResult> InsertSugestBarangRusakTokoAutoTR([FromHeader(Name = "Authorization")] string token, QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> File)
        //{
        //    ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

        //    IActionResult actionResult = null;
        //    bool dataError = false;
        //    object lockObject = new object();
        //    ReturnMessageInsertDC dataresult = new ReturnMessageInsertDC();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"{token}");

        //        var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>("api/PiditiFACADE/InsertSugestBarangRusakTokoAutoTR", File);

        //        var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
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
        //        res.ErrorMessage = "Bad request ToFacade Controller";
        //        actionResult = BadRequest(res);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>($"api/PiditiFACADE/InsertSugestBarangRusakTokoAutoTR", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiFACADE/GetReportSentTR", data);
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
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"{token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiFACADE/GetDetailSuggestBarangRusakAutoTR", data);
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
