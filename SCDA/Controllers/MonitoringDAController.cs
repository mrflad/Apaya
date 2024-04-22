using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.Monitoring;
using SCDA.Services;
using System.Data;

namespace SCDA.Controllers
{
    [Route("api/MonitoringDA")]
    [ApiController]
    public class MonitoringDAController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        MonitoringDAService MonitoringDAService = new MonitoringDAService();

        public MonitoringDAController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
        }
        [HttpGet("testing/{id}")]
        public async Task<IActionResult> testing(string id)
        {
            ResultModel<string> res = new ResultModel<string>();
            IActionResult actionResult = null;

            string a = "a";
            try
            {
                res.Data = a;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = true;
                res.ErrorCode = "01";
                res.ErrorMessage = "Fetch Empty";
                actionResult = Ok(res);
            }
            return actionResult;
        }

        [HttpPost("UploadIC")]
        public async Task<IActionResult> UploadIC(QueryModel<UploadICReq> data)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message cek = new Message();
            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.UploadIC(data,
                    MonitoringDAService.ListToDataTable<Detail>(data.Data.Details, data.userEmail, data.userAction, data.userActionDate, "@Detail"),
                    MonitoringDAService.ListToDataTable<FileMonitoring>(data.Data.FileMonitorings, data.userEmail, data.userAction, data.userActionDate, "@File"), 
                    _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    Message mes = new Message();
                    mes.Messages = row["MESSAGE"].ToString();
                    cek = mes;
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("UpdateMD")]
        public async Task<IActionResult> UpdateMD(QueryModel<UpdateMDReq> data)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message cek = new Message();
            try
            {
                
                bool DetailData = MonitoringDAService.UpdateMD(data,
                    MonitoringDAService.ListToDataTable<Detail>(data.Data.Details, data.userEmail, data.userAction, data.userActionDate, "@Detail"),
                    MonitoringDAService.ListToDataTable<FileMonitoringDetail>(data.Data.FileMonitoringDetails, data.userEmail, data.userAction, data.userActionDate, "@File"),
                    _conString);
                if (DetailData == true)
                {
                    cek.Messages = "Berhasil Update";
                    res.Data = cek;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";
                    actionResult = Ok(res);
                }
                else
                {
                    cek.Messages = "Gagal Update";
                    res.Data = cek;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
                }
                
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("UpdateIC")]
        public async Task<IActionResult> UpdateIC(QueryModel<UpdateMDReq> data)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message cek = new Message();
            try
            {

                bool DetailData = MonitoringDAService.UpdateIC(data,
                    MonitoringDAService.ListToDataTable<Detail>(data.Data.Details, data.userEmail, data.userAction, data.userActionDate, "@Detail"),
                    MonitoringDAService.ListToDataTable<FileMonitoringDetail>(data.Data.FileMonitoringDetails, data.userEmail, data.userAction, data.userActionDate, "@File"),
                    _conString);
                if (DetailData == true)
                {
                    cek.Messages = "Berhasil Update";
                    res.Data = cek;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";
                    actionResult = Ok(res);
                }
                else
                {
                    cek.Messages = "Gagal Update";
                    res.Data = cek;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("GetHeader")]
        public async Task<IActionResult> GetHeader(QueryModel<string> PQuet)
        {
            IActionResult actionResult = null;
            ResultModel<List<Header>> res = new ResultModel<List<Header>>();
            List<Header> cek = new List<Header>();
            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetHeader(PQuet, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    Header mes = new Header();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdCode = row["IdCode"].ToString();
                    mes.Email = row["Email"].ToString();
                    mes.EmailTo = row["EmailTo"].ToString();
                    mes.StatusRead = Convert.ToInt32(row["StatusRead"]);
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("GetHeaderV1")]
        public async Task<IActionResult> GetHeaderV1(QueryModel<string> PQuet)
        {
            IActionResult actionResult = null;
            ResultModel<List<HeaderV1>> res = new ResultModel<List<HeaderV1>>();
            List<HeaderV1> cek = new List<HeaderV1>();
            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetHeaderV1(PQuet, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    HeaderV1 mes = new HeaderV1();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdCode = row["IdCode"].ToString();
                    mes.Email = row["Email"].ToString();
                    mes.EmailTo = row["EmailTo"].ToString();
                    mes.StatusRead = Convert.ToInt32(row["StatusRead"]);
                    mes.New = Convert.ToInt32(row["New"]);
                    mes.Feedback = Convert.ToInt32(row["FeedbackMD"]);
                    mes.FeedbackIc = Convert.ToInt32(row["FeedbackIc"]);
                    mes.AuditDatetime = Convert.ToDateTime(row["AuditDateTime"]);
                    mes.Status = row["STATUS"].ToString();
                    mes.Category = row["Groups"].ToString();
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("GetHeaderComplete")]
        public async Task<IActionResult> GetHeaderComplete(QueryModel<string> PQuet)
        {
            IActionResult actionResult = null;
            ResultModel<List<HeaderComplete>> res = new ResultModel<List<HeaderComplete>>();
            List<HeaderComplete> cek = new List<HeaderComplete>();
            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetHeader(PQuet, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    HeaderComplete mes = new HeaderComplete();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdCode = row["IdCode"].ToString();
                    mes.Email = row["Email"].ToString();
                    mes.EmailTo = row["EmailTo"].ToString();
                    mes.StatusRead = Convert.ToInt32(row["StatusRead"]);
                    mes.AuditDatetime = Convert.ToDateTime(row["AuditDateTime"]);
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("GetDetail")]
        public async Task<IActionResult> GetDetail(QueryModel<Id> PQuet)
        {
            IActionResult actionResult = null;
            ResultModel<List<Detail>> res = new ResultModel<List<Detail>>();
            List<Detail> cek = new List<Detail>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetDetail(PQuet, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    Detail mes = new Detail();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdHeaderMonitoring = Convert.ToInt32(row["IdHeaderMonitoring"]);
                    mes.SiteCode = Convert.ToInt32(row["SiteCode"]);
                    mes.SiteName = row["SiteName"].ToString();
                    mes.Category = row["Category"].ToString();
                    mes.MasterBrand = row["MasterBrand"].ToString();
                    mes.ItemCode = row["ItemCode"].ToString();
                    mes.Description = row["Description"].ToString();
                    mes.Quantity = Convert.ToDecimal(row["Quantity"]);
                    mes.Value = Convert.ToDecimal(row["Value"]);
                    mes.Groups = row["Groups"].ToString();
                    mes.RemarkFromIC = row["RemarkFromIC"].ToString();
                    mes.Feedback = row["Feedback"].ToString();
                    mes.FeedbackIC = row["FeedbackIC"].ToString();
                    mes.IdStatus = Convert.ToInt32(row["IdStatus"]);
                    mes.Reason = row["Reason"].ToString();
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }

        [HttpPost("GetProcess")]
        public async Task<IActionResult> GetProcess(QueryModel<Id> PQuet)
        {
            IActionResult actionResult = null;
            ResultModel<List<GetProcess>> res = new ResultModel<List<GetProcess>>();
            List<GetProcess> cek = new List<GetProcess>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetProcess(PQuet, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    GetProcess mes = new GetProcess();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdDetailMonitoring = Convert.ToInt32(row["IdDetailMonitoring"]);
                    mes.IdStatus = Convert.ToInt32(row["IdStatus"]);
                    mes.Remark = row["Remark"].ToString();
                    mes.AuditUsername = row["AuditUsername"].ToString();
                    mes.AuditDatetime = Convert.ToDateTime(row["AuditDatetime"]);
                    mes.AuditActivity = Convert.ToChar(row["AuditActivity"]);
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }

        [HttpGet("GetMasterStatus")]
        public async Task<IActionResult> GetMasterStatus()
        {
            IActionResult actionResult = null;
            ResultModel<List<GetMasterStatus>> res = new ResultModel<List<GetMasterStatus>>();
            List<GetMasterStatus> cek = new List<GetMasterStatus>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetMasterStatus(_conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    GetMasterStatus mes = new GetMasterStatus();
                    mes.IdStatus = Convert.ToInt32(row["IdStatus"]);
                    mes.StatusName = row["StatusName"].ToString();
                    mes.AuditUsername = row["AuditUsername"].ToString();
                    mes.AuditDatetime = Convert.ToDateTime(row["AuditDatetime"]);
                    mes.AuditActivity = Convert.ToChar(row["AuditActivity"]);
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }

        [HttpGet("GetMasterGroup")]
        public async Task<IActionResult> GetMasterGroup()
        {
            IActionResult actionResult = null;
            ResultModel<List<GetMasterGroup>> res = new ResultModel<List<GetMasterGroup>>();
            List<GetMasterGroup> cek = new List<GetMasterGroup>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetMasterGroup(_conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    GetMasterGroup mes = new GetMasterGroup();
                    mes.Id = Convert.ToInt32(row["Id"]);
                    mes.Description = row["Description"].ToString();
                    mes.AuditUsername = row["AuditUsername"].ToString();
                    mes.AuditDatetime = Convert.ToDateTime(row["AuditDatetime"]);
                    mes.AuditActivity = Convert.ToChar(row["AuditActivity"]);
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }

        [HttpGet("GetMasterEmail")]
        public async Task<IActionResult> GetMasterEmail()
        {
            IActionResult actionResult = null;
            ResultModel<List<GetMasterEmail>> res = new ResultModel<List<GetMasterEmail>>();
            List<GetMasterEmail> cek = new List<GetMasterEmail>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.GetMasterEmail(_conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    GetMasterEmail mes = new GetMasterEmail();
                    mes.Id = Convert.ToInt32(row["Id"]);
                    mes.Name = row["Name"].ToString();
                    mes.EmailName = row["EmailName"].ToString();
                    mes.CategoryName = row["CategoryName"].ToString();
                    mes.DivisionName = row["DivisionName"].ToString();
                    mes.AuditUsername = row["AuditUsername"].ToString();
                    mes.AuditDatetime = Convert.ToDateTime(row["AuditDatetime"]);
                    mes.AuditActivity = Convert.ToChar(row["AuditActivity"]);
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }

        [HttpPost("DownloadUpdateTemplate")]
        public async Task<IActionResult> DownloadUpdateTemplate(QueryModel<Id> PQuet)
        {
            IActionResult actionResult = null;
            ResultModel<List<DetailTemplate>> res = new ResultModel<List<DetailTemplate>>();
            List<DetailTemplate> cek = new List<DetailTemplate>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.DownloadUpdateTemplate(PQuet, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    DetailTemplate mes = new DetailTemplate();
                    mes.IdCode = row["IdCode"].ToString();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdHeaderMonitoring = Convert.ToInt32(row["IdHeaderMonitoring"]);
                    mes.SiteCode = Convert.ToInt32(row["SiteCode"]);
                    mes.SiteName = row["SiteName"].ToString();
                    mes.Category = row["Category"].ToString();
                    mes.MasterBrand = row["MasterBrand"].ToString();
                    mes.ItemCode = row["ItemCode"].ToString();
                    mes.Description = row["Description"].ToString();
                    mes.Quantity = Convert.ToDecimal(row["Quantity"]);
                    mes.Value = Convert.ToDecimal(row["Value"]);
                    mes.Groups = row["Groups"].ToString();
                    mes.RemarkFromIC = row["RemarkFromIC"].ToString();
                    mes.Feedback = row["Feedback"].ToString();
                    mes.FeedbackIC = row["FeedbackIC"].ToString();
                    mes.IdStatus = Convert.ToInt32(row["IdStatus"]);
                    mes.Reason = row["Reason"].ToString();
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }

        [HttpPost("UpdateICbyId")]
        public async Task<IActionResult> UpdateICbyId(QueryModel<Detail> data)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message cek = new Message();
            try
            {

                bool DetailData = MonitoringDAService.UpdateICbyId(data, _conString);
                if (DetailData == true)
                {
                    cek.Messages = "Berhasil Update";
                    res.Data = cek;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";
                    actionResult = Ok(res);
                }
                else
                {
                    cek.Messages = "Gagal Update";
                    res.Data = cek;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("UpdateMDbyId")]
        public async Task<IActionResult> UpdateMDbyId(QueryModel<Detail> data)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message cek = new Message();
            try
            {

                bool DetailData = MonitoringDAService.UpdateMDbyId(data, _conString);
                if (DetailData == true)
                {
                    cek.Messages = "Berhasil Update";
                    res.Data = cek;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";
                    actionResult = Ok(res);
                }
                else
                {
                    cek.Messages = "Gagal Update";
                    res.Data = cek;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("RejectbyId")]
        public async Task<IActionResult> RejectbyId(QueryModel<Detail> data)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message cek = new Message();
            try
            {

                bool DetailData = MonitoringDAService.RejectbyId(data, _conString);
                if (DetailData == true)
                {
                    cek.Messages = "Berhasil Update";
                    res.Data = cek;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";
                    actionResult = Ok(res);
                }
                else
                {
                    cek.Messages = "Gagal Update";
                    res.Data = cek;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("TrigerRead")]
        public async Task<IActionResult> TrigerRead(QueryModel<Header> req)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            Message x = new Message();
            try
            {
                DataTable fd = new DataTable();
                fd = MonitoringDAService.TrigerRead(req,_conString);
                foreach (DataRow row in fd.Rows)
                {
                    Message g = new Message();
                    g.Messages = row["MESSAGE"].ToString();
                    x = g;
                }
                res.Data = x;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult= BadRequest();
            }

            return actionResult;
        }

        [HttpPost("GetReader")]
        public async Task <IActionResult> GetReader(QueryModel<Header> data)
        {
            ResultModel<List<ReadMonitoring>> res = new ResultModel<List<ReadMonitoring>>();
            res.Data = new List<ReadMonitoring>();
            IActionResult actionResult = null;
            try
            {
                DataTable dt = new DataTable();
                dt = MonitoringDAService.GetReader(_conString);
                foreach (DataRow row in dt.Rows)
                {
                    ReadMonitoring rm = new ReadMonitoring();
                    rm.Id = Convert.ToInt32(row["Id"]);
                    rm.IdHeaderMonitoring = Convert.ToInt32(row["IdHeaderMonitoring"]);
                    rm.Name = row["Name"].ToString();
                    rm.ReadDate = Convert.ToDateTime(row["ReadDate"]);
                    res.Data.Add(rm);
                }
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("GetReaderByIdHead")]
        public async Task<IActionResult> GetReaderByIdHead(QueryModel<Id> data)
        {
            IActionResult actionResult = null;
            ResultModel<List<ReadMonitoring>> res = new ResultModel<List<ReadMonitoring>>();
            res.Data = new List<ReadMonitoring>();
            try
            {
                DataTable dt = new DataTable();
                dt = MonitoringDAService.GetReaderByIdHead(data,_conString);
                foreach (DataRow h in dt.Rows)
                {
                    ReadMonitoring d = new ReadMonitoring();
                    d.Id = Convert.ToInt32(h["Id"]);
                    d.IdHeaderMonitoring = Convert.ToInt32(h["IdHeaderMonitoring"]);
                    d.Name = h["Name"].ToString();
                    d.ReadDate = Convert.ToDateTime(h["ReadDate"]);
                    res.Data.Add(d);
                }
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }
            return actionResult;
        }

        [HttpPost("GetDownloadSummary")]
        public async Task<IActionResult> GetDownloadSummary(QueryModel<ReqDS> data)
        {
            IActionResult actionResult = null;
            ResultModel<List<RespDS>> res = new ResultModel<List<RespDS>>();
            res.Data = new List<RespDS>();
            try
            {
                DataTable dt = new DataTable();
                dt = MonitoringDAService.GetDownloadSummary(data,_conString);
                foreach (DataRow row in dt.Rows)
                {
                    RespDS rm = new RespDS();

                    rm.IdCode       = row["IdCode"].ToString();
                    rm.Id           = Convert.ToInt32(row["Id"]);
                    rm.IdHeader     = Convert.ToInt32(row["IdHeaderMonitoring"]);
                    rm.SiteCode     = Convert.ToInt32(row["SiteCode"]);
                    rm.SiteName     = row["SiteName"].ToString();
                    rm.Category     = row["Category"].ToString();
                    rm.MasterBrand  = row["MasterBrand"].ToString();
                    rm.ItemCode     = row["ItemCode"].ToString();
                    rm.Description  = row["Description"].ToString();
                    rm.Quantity     = Convert.ToDecimal(row["Quantity"]);
                    rm.Value        = Convert.ToDecimal(row["Value"]);
                    rm.Groups       = row["Groups"].ToString();
                    rm.RemarkFromIC  = row["RemarkFromIC"].ToString();
                    rm.Feedback     = row["Feedback"].ToString();
                    rm.FeedbackIC   = row["FeedbackIC"].ToString();
                    rm.IdStatus     = Convert.ToInt32(row["IdStatus"]);
                    rm.Reason       = row["Reason"].ToString();
                    rm.EditStatus  = Convert.ToInt32(row["EditStatus"]);
                    rm.Remark       = row["Remark"].ToString() ;
                    rm.Editor       = row["Editor"].ToString();
                    rm.EditTime     = Convert.ToDateTime(row["EditTime"]); ;
                    res.Data.Add(rm);
                }
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetMasterFeedback")]
        public async Task<IActionResult> GetMasterFeedback(QueryModel<Id> data)
        {
            IActionResult actionResult = null;
            ResultModel<List<MasterFeedback>> res = new ResultModel<List<MasterFeedback>>();
            res.Data = new List<MasterFeedback>();
            try
            {
                DataTable dt = new DataTable();
                dt = MonitoringDAService.GetMasterFeedback(data, _conString);
                foreach (DataRow dr in dt.Rows)
                {
                    MasterFeedback r = new MasterFeedback();
                    r.Id = Convert.ToInt32(dr["Id"]);
                    r.Description = dr["Description"].ToString();
                    res.Data.Add(r);
                }
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch(Exception ex)
            {
                res = null; actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("DownloadReportSummarybyDate")]
        public async Task<IActionResult> DownloadReportSummarybyDate(QueryModel<ReqDS> data)
        {
            IActionResult actionResult = null;
            ResultModel<List<DetailTemplate>> res = new ResultModel<List<DetailTemplate>>();
            List<DetailTemplate> cek = new List<DetailTemplate>();

            try
            {
                DataTable DetailData = new DataTable();
                DetailData = MonitoringDAService.DownloadReportSummarybyDate(data, _conString);
                foreach (DataRow row in DetailData.Rows)
                {
                    DetailTemplate mes = new DetailTemplate();
                    mes.IdCode = row["IdCode"].ToString();
                    mes.Id = Convert.ToInt32(row["Id"].ToString());
                    mes.IdHeaderMonitoring = Convert.ToInt32(row["IdHeaderMonitoring"]);
                    mes.SiteCode = Convert.ToInt32(row["SiteCode"]);
                    mes.SiteName = row["SiteName"].ToString();
                    mes.Category = row["Category"].ToString();
                    mes.MasterBrand = row["MasterBrand"].ToString();
                    mes.ItemCode = row["ItemCode"].ToString();
                    mes.Description = row["Description"].ToString();
                    mes.Quantity = Convert.ToDecimal(row["Quantity"]);
                    mes.Value = Convert.ToDecimal(row["Value"]);
                    mes.Groups = row["Groups"].ToString();
                    mes.RemarkFromIC = row["RemarkFromIC"].ToString();
                    mes.Feedback = row["Feedback"].ToString();
                    mes.FeedbackIC = row["FeedbackIC"].ToString();
                    mes.IdStatus = Convert.ToInt32(row["IdStatus"]);
                    mes.Reason = row["Reason"].ToString();
                    cek.Add(mes);
                }
                res.Data = cek;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res = null;
                actionResult = BadRequest();
            }

            return actionResult;
        }
    }
}
