using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.Monitoring;
using System.Net.Http.Json;
using System.Xml.Linq;

namespace SCFacade.Controllers
{
    [Route("api/MonitoringFacade")]
    [Authorize]
    [ApiController]
    public class MonitoringFacadeController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        string Audience;
        string Issuer;
        string IssuerSigningKey;

        public MonitoringFacadeController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR"));
            Audience = config.GetValue<string>("Auth:Audience");
            Issuer = config.GetValue<string>("Auth:Issuer");
            IssuerSigningKey = config.GetValue<string>("Auth:IssuerSigningKey");
        }
        [HttpGet("testing/{id}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> testing(string id)
        {
            IActionResult actionResult = null;
            ResultModel<string> res = new ResultModel<string>();
            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<string>>($"api/MonitoringBR/testing/{id}");
                if (result.isSuccess)
                {
                    res.Data = result.Data;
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

        [HttpPost("UploadIC")]
        public async Task<IActionResult> UploadIC(QueryModel<UploadICReq>File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UploadICReq>>("api/MonitoringBR/UploadIC", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateMD")]
        public async Task<IActionResult> UpdateMD(QueryModel<UpdateMDReq> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateMDReq>>("api/MonitoringBR/UpdateMD", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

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

        [HttpPost("UpdateIC")]
        public async Task<IActionResult> UpdateIC(QueryModel<UpdateMDReq> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateMDReq>>("api/MonitoringBR/UpdateIC", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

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

        [HttpPost("GetHeader")]
        public async Task<IActionResult> GetHeader(QueryModel<string> PQuet)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<Header>> res = new ResultModel<List<Header>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>("api/MonitoringBR/GetHeader", PQuet);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<Header>>>();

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

        [HttpPost("GetHeaderV1")]
        public async Task<IActionResult> GetHeaderV1(QueryModel<string> PQuet)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<HeaderV1>> res = new ResultModel<List<HeaderV1>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>("api/MonitoringBR/GetHeaderV1", PQuet);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HeaderV1>>>();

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

        [HttpPost("GetHeaderComplete")]
        public async Task<IActionResult> GetHeaderComplete(QueryModel<string> PQuet)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<HeaderComplete>> res = new ResultModel<List<HeaderComplete>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>("api/MonitoringBR/GetHeaderComplete", PQuet);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HeaderComplete>>>();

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

        [HttpPost("GetDetail")]
        public async Task<IActionResult> GetDetail(QueryModel<Id> PQuet)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<Detail>> res = new ResultModel<List<Detail>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>("api/MonitoringBR/GetDetail", PQuet);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<Detail>>>();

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

        [HttpPost("GetProcess")]
        public async Task<IActionResult> GetProcess(QueryModel<Id> PQuet)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<GetProcess>> res = new ResultModel<List<GetProcess>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>("api/MonitoringBR/GetProcess", PQuet);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetProcess>>>();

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

        [HttpGet("GetMasterStatus")]
        public async Task<IActionResult> GetMasterStatus()
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<GetMasterStatus>> res = new ResultModel<List<GetMasterStatus>>();
            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetMasterStatus>>>("api/MonitoringBR/GetMasterStatus");
                var respBody = result;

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

        [HttpGet("GetMasterGroup")]
        public async Task<IActionResult> GetMasterGroup()
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<GetMasterGroup>> res = new ResultModel<List<GetMasterGroup>>();
            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetMasterGroup>>>("api/MonitoringBR/GetMasterGroup");
                var respBody = result;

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

        [HttpGet("GetMasterEmail")]
        public async Task<IActionResult> GetMasterEmail()
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<List<GetMasterEmail>> res = new ResultModel<List<GetMasterEmail>>();
            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetMasterEmail>>>("api/MonitoringBR/GetMasterEmail");
                var respBody = result;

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

        [HttpPost("DownloadUpdateTemplate")]
        public async Task<IActionResult> DownloadUpdateTemplate(QueryModel<Id> PQuet)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>("api/MonitoringBR/DownloadUpdateTemplate", PQuet);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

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

        [HttpPost("UpdateICbyId")]
        public async Task<IActionResult> UpdateICbyId(QueryModel<Detail> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Detail>>("api/MonitoringBR/UpdateICbyId", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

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

        [HttpPost("UpdateMDbyId")]
        public async Task<IActionResult> UpdateMDbyId(QueryModel<Detail> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Detail>>("api/MonitoringBR/UpdateMDbyId", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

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
        
        [HttpPost("RejectbyId")]
        public async Task<IActionResult> RejectbyId(QueryModel<Detail> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Detail>>("api/MonitoringBR/RejectbyId", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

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

        [HttpPost("TrigerRead")]
        public async Task<IActionResult> TrigerRead(QueryModel<Header> File)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Header>>("api/MonitoringBR/TrigerRead", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetReader")]
        public async Task<IActionResult> GetReader(QueryModel<Header> File)
        {
            IActionResult actionResult = null;
            ResultModel<List<ReadMonitoring>> res = new ResultModel<List<ReadMonitoring>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Header>>("api/MonitoringBR/GetReader", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReadMonitoring>>>();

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

        [HttpPost("GetReaderByIdHead")]
        public async Task<IActionResult> GetReaderByIdHead(QueryModel<Id> File)
        {
            IActionResult actionResult = null;
            ResultModel<List< ReadMonitoring >> res = new ResultModel<List< ReadMonitoring>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>("api/MonitoringBR/GetReaderByIdHead", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReadMonitoring>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetTempKosong")]
        public async Task<IActionResult> GetTempKosong(QueryModel<string> File)
        {
            IActionResult actionResult = null;
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>("api/MonitoringBR/GetTempKosong", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
        
        [HttpPost("GetDownloadSummary")]
        public async Task<IActionResult> GetDownloadSummary(QueryModel<ReqDS> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReqDS>>("api/MonitoringBR/GetDownloadSummary", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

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

        [HttpPost("GetMasterFeedback")]
        public async Task<IActionResult> GetMasterFeedback(QueryModel<Id> File)
        {
            IActionResult actionResult = null;
            ResultModel<List<MasterFeedback>> res = new ResultModel<List<MasterFeedback>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>("api/MonitoringBR/GetMasterFeedback", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<MasterFeedback>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("DownloadReportSummarybyDate")]
        public async Task<IActionResult> DownloadReportSummarybyDate(QueryModel<ReqDS> File)
        {
            IActionResult actionResult = null; //api/MonitoringBR
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReqDS>>("api/MonitoringBR/DownloadReportSummarybyDate", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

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
    }
}
