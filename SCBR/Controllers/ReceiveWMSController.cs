using Microsoft.AspNetCore.Mvc;
using System.Data;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.ReceiveWMS;
using SCBR.Models.Stream;
using SCBR.Services;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel;
using System.Drawing;
using AspNetCore.Reporting;
using System.Text;

namespace SCBR.Controllers
{
    [Route("api/ReceiveWMSBR")]
    [ApiController]
    public class ReceiveWMSController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;

        ReceiveWMSService ReceiveWMSService = new ReceiveWMSService();

        public ReceiveWMSController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:CrossDock:UploadFilePath");
        }

        #region Get

        [HttpPost("GetReceiveWMSHeaderStatus")]
        public async Task<IActionResult> GetReceiveWMSHeaderStatus(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSHeader>>>();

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

        [HttpPost("GetReceiveWMSHeaderPage")]
        public async Task<IActionResult> GetReceiveWMSHeaderPage(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSHeaderPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSHeader>>>();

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

        [HttpPost("GetReceiveWMSHeaderPageTotal")]
        public async Task<IActionResult> GetReceiveWMSHeaderPageTotal(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSHeaderPageTotal", data);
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

        [HttpPost("GetReceiveWMSSCALETrailerIdPage")]
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPage(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSTrailer>> res = new ResultModel<List<ReceiveWMSTrailer>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSDA/GetReceiveWMSSCALETrailerIdPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSTrailer>>>();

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

        [HttpPost("GetReceiveWMSSCALETrailerIdPageTotal")]
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPageTotal(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSDA/GetReceiveWMSSCALETrailerIdPageTotal", data);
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

        [HttpPost("GetReceiveWMSHeader")]
        public async Task<IActionResult> GetReceiveWMSHeader(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();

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

        [HttpPost("GetReceiveWMSChecker")]
        public async Task<IActionResult> GetReceiveWMSChecker(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSChecker", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

                if (respBody.Data != null)
                {
                    foreach (var val in respBody.Data)
                    {
                        if (val.LicencePlate != string.Empty)
                        {
                            val.QRCode = ReceiveWMSService.GenerateQRCode(val.LicencePlate);
                        }

                    }
                }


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

        [HttpPost("GetReceiveWMSDetail")]
        public async Task<IActionResult> GetReceiveWMSDetail(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSDetail>> res = new ResultModel<List<ReceiveWMSDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSDetail>>>();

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

        [HttpPost("GetReceiveWMSStatus")]
        public async Task<IActionResult> GetReceiveWMSStatus(QueryModel<string> data)
        {
            ResultModel<List<ReceiveWMSStatus>> res = new ResultModel<List<ReceiveWMSStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSDA/GetReceiveWMSStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSStatus>>>();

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

        [HttpPost("GetReceiveWMSBarcode")]
        public async Task<IActionResult> GetReceiveWMSBarcode(QueryModel<ReceiveWMSMasterItem> data)
        {
            ResultModel<List<ReceiveWMSMasterItem>> res = new ResultModel<List<ReceiveWMSMasterItem>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSMasterItem>>($"api/ReceiveWMSDA/GetReceiveWMSBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSMasterItem>>>();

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

        [HttpPost("GetReceiveWMSHeaderByTrailerId")]
        public async Task<IActionResult> GetReceiveWMSHeaderByTrailerId(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSHeaderByTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();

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

        [HttpPost("GetReceiveWMSCheckerByUser")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUser(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/GetReceiveWMSCheckerByUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSCheckerByUserPage")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPage(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSDA/GetReceiveWMSCheckerByUserPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSCheckerByUserPageTotal")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPageTotal(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSDA/GetReceiveWMSCheckerByUserPageTotal", data);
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



        [HttpPost("GetReceiveWMSCheckLicencePlate")]
        public async Task<IActionResult> GetReceiveWMSCheckLicencePlate(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/GetReceiveWMSCheckLicencePlate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        [HttpPost("GetReceiveWMSSCALE")]
        public async Task<IActionResult> GetReceiveWMSSCALE(QueryModel<ReceiveWMSScaleData> data)
        {
            ResultModel<List<ReceiveWMSScaleData>> res = new ResultModel<List<ReceiveWMSScaleData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSScaleData>>($"api/ReceiveWMSDA/GetReceiveWMSSCALE", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSScaleData>>>();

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

        [HttpPost("GetReceiveWMSCheckTrailerId")]
        public async Task<IActionResult> GetReceiveWMSCheckTrailerId(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSCheckTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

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
                    res.Data = false;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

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

        [HttpPost("GetReceiveWMSDetailDownload")]
        public async Task<IActionResult> GetReceiveWMSDetailDownload(QueryModel<ReceiveWMSDetailDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                QueryModel<string> tmpData = new();
                tmpData.Data = string.Empty;

                var resultStatus = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSDA/GetReceiveWMSStatus", tmpData);
                var respBodyStatus = await resultStatus.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSStatus>>>();


                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSDetailDownload>>($"api/ReceiveWMSDA/GetReceiveWMSDetailDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSDetailDownload>>>();


                byte[] DataStream = await ReceiveWMSService.GetReceiveWMSDetailDownload(respBody.Data, respBodyStatus.Data);

                if (respBody.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpPost("GetReceiveWMSCheckerDownload")]
        public async Task<IActionResult> GetReceiveWMSCheckerDownload(QueryModel<ReceiveWMSCheckerDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                QueryModel<string> tmpData = new();
                tmpData.Data = string.Empty;

                var resultStatus = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMSDA/GetReceiveWMSStatus", tmpData);
                var respBodyStatus = await resultStatus.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSStatus>>>();

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSCheckerDownload>>($"api/ReceiveWMSDA/GetReceiveWMSCheckerDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSCheckerDownload>>>();

                byte[] DataStream = await ReceiveWMSService.GetReceiveWMSCheckerDownload(respBody.Data, respBodyStatus.Data);

                if (respBody.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpPost("GetReceiveWMSTemplateUploadTrailer")]
        public async Task<IActionResult> GetReceiveWMSTemplateUploadTrailer(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                QueryModel<string> tmpData = new();
                tmpData.Data = string.Empty;

                byte[] DataStream = await ReceiveWMSService.GetReceiveWMSTemplateUploadTrailer();
             
                res.Data = DataStream;

                res.isSuccess = true;
                res.ErrorCode = "0";
                res.ErrorMessage = string.Empty;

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

        [HttpPost("GetReceiveWMSTemplateUOM")]
        public async Task<IActionResult> GetReceiveWMSTemplateUOM(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                QueryModel<string> tmpData = new();
                tmpData.Data = string.Empty;

                byte[] DataStream = await ReceiveWMSService.GetReceiveWMSTemplateUOM();

                res.Data = DataStream;

                res.isSuccess = true;
                res.ErrorCode = "0";
                res.ErrorMessage = string.Empty;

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

        [HttpPost("GetReceiveWMSSCALEItemUOMNewPage")]
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPage(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSDA/GetReceiveWMSSCALEItemUOMNewPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSItemUOM>>>();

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

        [HttpPost("GetReceiveWMSSCALEItemUOMNewPageTotal")]
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPageTotal(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSDA/GetReceiveWMSSCALEItemUOMNewPageTotal", data);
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

        [HttpPost("ReceiveWMSSCALEItemUOMUpdatePage")]
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePage(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSDA/ReceiveWMSSCALEItemUOMUpdatePage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSItemUOM>>>();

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

        [HttpPost("ReceiveWMSSCALEItemUOMUpdatePageTotal")]
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePageTotal(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSDA/ReceiveWMSSCALEItemUOMUpdatePageTotal", data);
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

        [HttpPost("ReceiveWMSGetReportLPN")]
        public async Task<IActionResult> ReceiveWMSGetReportLPN(QueryModel<ReceiveWMSHeader> data)
        {

            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            ReceiveWMSHeader Header = new ReceiveWMSHeader();
            List<ReceiveWMSChecker> Checker = new();

            try
            {
                var resultHeader = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSHeader", data);
                var respBodyHeader = await resultHeader.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();
                if (respBodyHeader?.Data != null)
                {
                    Header = respBodyHeader.Data;
                }

                var resultChecker = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/GetReceiveWMSChecker", data);
                var respBodyChecker = await resultChecker.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();
                if (respBodyChecker?.Data != null)
                {
                    Checker = respBodyChecker.Data;
                }

                DataTable dt = new System.Data.DataTable();
                dt.Columns.Add("LicensePlate");
                dt.Columns.Add("ItemNo");
                dt.Columns.Add("ItemName");
                dt.Columns.Add("TrailerId");
                dt.Columns.Add("ReceiptDate");
                dt.Columns.Add("QRCode", typeof(byte[]));
                dt.Columns.Add("WarehouseName");
                dt.Columns.Add("Qty");
                dt.Columns.Add("Lottable");


                if (data.Data.TrailerId == string.Empty)
                {
                    foreach (var valChecker in Checker)
                    {
                        if (valChecker.Status == 4)
                        {
                            DataRow dr = dt.NewRow();

                            dr["LicensePlate"] = valChecker.LicencePlate ?? "";
                            dr["ItemNo"] = valChecker.ItemNo ?? "";
                            dr["ItemName"] = valChecker.ItemName ?? "";
                            dr["TrailerId"] = Header.TrailerId ?? "";
                            dr["ReceiptDate"] = valChecker.AuditDateTime.ToString("dd MMMM yyyy");
                            dr["QRCode"] = ReceiveWMSService.GenerateQRCode2(valChecker.LicencePlate ?? "");
                            dr["WarehouseName"] = Header.WarehouseName ?? "";
                            dr["Qty"] = valChecker.Qty.ToString() ?? "";
                            dr["Lottable"] = valChecker.Lottable.ToString() ?? "";
                            dt.Rows.Add(dr);
                        }
                    }
                }
                else
                {
                    var valLicensePlate = Checker.Where(x => x.LicencePlate == data.Data.TrailerId).FirstOrDefault();

                    DataRow dr = dt.NewRow();

                    dr["LicensePlate"] = valLicensePlate.LicencePlate ?? "";
                    dr["ItemNo"] = valLicensePlate.ItemNo ?? "";
                    dr["ItemName"] = valLicensePlate.ItemName ?? "";
                    dr["TrailerId"] = Header.TrailerId ?? "";
                    dr["ReceiptDate"] = valLicensePlate.AuditDateTime.ToString("dd MMMM yyyy");
                    dr["QRCode"] = ReceiveWMSService.GenerateQRCode2(valLicensePlate.LicencePlate ?? "");
                    dr["WarehouseName"] = Header.WarehouseName ?? "";
                    dr["Qty"] = valLicensePlate.Qty.ToString() ?? "";
                    dr["Lottable"] = valLicensePlate.Lottable.ToString() ?? "";
                    dt.Rows.Add(dr);
                }



                string mimeType = string.Empty;
                int extension = 1;

                var reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "ReceiveWMSLicensePlate.rdlc");
                if (!System.IO.File.Exists(reportPath))
                {
                    return NotFound($"Report file not found: {reportPath}");
                }

                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                var parameters = new Dictionary<string, string>();
                var localReport = new LocalReport(reportPath);
                localReport.AddDataSource("ReceiveWMSChecker", dt);
                var result = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);


                res.Data = result.MainStream.ToArray();
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = string.Empty;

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

        [HttpPost("ReceiveWMSGetReportLPNChecker")]
        public async Task<IActionResult> ReceiveWMSGetReportLPNChecker(QueryModel<ReceiveWMSChecker> data)
        {

            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;


            try
            {
                DataTable dt = new System.Data.DataTable();
                dt.Columns.Add("LicensePlate");
                dt.Columns.Add("ItemNo");
                dt.Columns.Add("ItemName");
                dt.Columns.Add("TrailerId");
                dt.Columns.Add("ReceiptDate");
                dt.Columns.Add("QRCode", typeof(byte[]));
                dt.Columns.Add("WarehouseName");
                dt.Columns.Add("Qty");
                dt.Columns.Add("Lottable");

                DataRow dr = dt.NewRow();
                dr["LicensePlate"] = data.Data.LicencePlate ?? "";
                dr["ItemNo"] = data.Data.ItemNo ?? "";
                dr["ItemName"] = data.Data.ItemName ?? "";
                dr["TrailerId"] = data.Data.TrailerId ?? "";
                dr["ReceiptDate"] = data.Data.AuditDateTime.ToString("dd MMMM yyyy");
                dr["QRCode"] = ReceiveWMSService.GenerateQRCode2(data.Data.LicencePlate ?? "");
                dr["WarehouseName"] = data.userAction ?? "";
                dr["Qty"] = data.Data.Qty.ToString("N2") ?? "";
                dr["Lottable"] = data.Data.Lottable.ToString() ?? "";
                dt.Rows.Add(dr);

                string mimeType = string.Empty;
                int extension = 1;

                var reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "ReceiveWMSLicensePlate.rdlc");
                if (!System.IO.File.Exists(reportPath))
                {
                    return NotFound($"Report file not found: {reportPath}");
                }

                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                var parameters = new Dictionary<string, string>();
                var localReport = new LocalReport(reportPath);
                localReport.AddDataSource("ReceiveWMSChecker", dt);
                var result = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);


                res.Data = result.MainStream.ToArray();
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = string.Empty;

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

        #region Insert

        [HttpPost("InsertReceiveWMSChecker")]
        public async Task<IActionResult> InsertReceiveWMSChecker(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/InsertReceiveWMSChecker", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("InsertReceiveWMSHeaderAndDetail")]
        public async Task<IActionResult> InsertReceiveWMSHeaderAndDetail(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/InsertReceiveWMSHeaderAndDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("InsertReceiveWMSDetail")]
        public async Task<IActionResult> InsertReceiveWMSDetail(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/InsertReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("InsertReceiveWMSSCALETracking")]
        public async Task<IActionResult> InsertReceiveWMSSCALETracking(QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new ResultModel<QueryModel<ReceiveWMSGeneralModel>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSDA/InsertReceiveWMSSCALETracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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

        [HttpPost("InsertReceiveWMSSCALETrailerId")]
        public async Task<IActionResult> InsertReceiveWMSSCALETrailerId(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<QueryModel<ReceiveWMSTrailerData>> res = new ResultModel<QueryModel<ReceiveWMSTrailerData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMSDA/InsertReceiveWMSSCALETrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSTrailerData>>>();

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

        [HttpPost("InsertReceiveWMSSCALEItemUOMNew")]
        public async Task<IActionResult> InsertReceiveWMSSCALEItemUOMNew(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<QueryModel<ReceiveWMSItemUOMData>> res = new ResultModel<QueryModel<ReceiveWMSItemUOMData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSDA/InsertReceiveWMSSCALEItemUOMNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSItemUOMData>>>();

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

        [HttpPost("InsertReceiveWMSSCALEItemUOMUpdate")]
        public async Task<IActionResult> InsertReceiveWMSSCALEItemUOMUpdate(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<QueryModel<ReceiveWMSItemUOMData>> res = new ResultModel<QueryModel<ReceiveWMSItemUOMData>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMSDA/InsertReceiveWMSSCALEItemUOMUpdate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSItemUOMData>>>();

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

        [HttpPost("UpdateReceiveWMSCheckerStatus")]
        public async Task<IActionResult> UpdateReceiveWMSCheckerStatus(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/UpdateReceiveWMSCheckerStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("UpdateReceiveWMSHeaderStatus")]
        public async Task<IActionResult> UpdateReceiveWMSHeaderStatus(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeader>> res = new ResultModel<QueryModel<ReceiveWMSHeader>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMSDA/UpdateReceiveWMSHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeader>>>();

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

        [HttpPost("UpdateReceiveWMSDetail")]
        public async Task<IActionResult> UpdateReceiveWMSDetail(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/UpdateReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("UpdateReceiveWMSDetailStatus")]
        public async Task<IActionResult> UpdateReceiveWMSDetailStatus(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMSDA/UpdateReceiveWMSDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        [HttpPost("UpdateReceiveWMSSCALEStatus")]
        public async Task<IActionResult> UpdateReceiveWMSSCALEStatus(QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new ResultModel<QueryModel<ReceiveWMSGeneralModel>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSDA/UpdateReceiveWMSSCALEStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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

        [HttpPost("UpdateReceiveWMSSCALE")]
        public async Task<IActionResult> UpdateReceiveWMSSCALE(QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new ResultModel<QueryModel<ReceiveWMSGeneralModel>>();
            IActionResult actionResult = null;

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMSDA/UpdateReceiveWMSSCALE", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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


    }
}
