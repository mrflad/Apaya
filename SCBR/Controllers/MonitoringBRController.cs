using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.Monitoring;
using SCBR.Services;
using System.Data;
using System.Net.Http.Json;

namespace SCBR.Controllers
{
    [Route("api/MonitoringBR")]
    [ApiController]
    public class MonitoringBRController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        string PassEmail = string.Empty;
        string Emailnya = string.Empty;
        string FilePath = string.Empty;
        string LinkDirect = string.Empty;

        MonitoringBRService MonitoringBrService = new MonitoringBRService();

        public MonitoringBRController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PassEmail = config.GetValue<string>("File:EmailCredential:Passemail");
            Emailnya = config.GetValue<string>("File:EmailCredential:Emailnya");
            FilePath = config.GetValue<string>("File:Monitoring:UploadFilePath");
            LinkDirect = config.GetValue<string>("File:Monitoring:LinkDirect");
        }

        [HttpGet("testing/{id}")]
        public async Task<IActionResult> testing(string id)
        {
            IActionResult actionResult = null;
            ResultModel<string> res = new ResultModel<string>();
            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<string>>($"api/MonitoringDA/testing/{id}");

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        [HttpPost("UploadIC")]
        public async Task<IActionResult> UploadIC(QueryModel<UploadICReq> File)
        {
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            QueryModel<string?> reqheader = new QueryModel<string?>();
            List<FileMonitoring> ggList = new List<FileMonitoring>();
            FileMonitoring gList = new FileMonitoring();
            Header headerCode = new Header();
            QueryModel<Id> PQuet = new QueryModel<Id>();

            string babayaga = "G";
            reqheader.Data = babayaga;
            try
            {
                #region COP
                //string senmes =  MonitoringBRService.SendMailV2(1,File.Data.to,File.Data.Headers.Email,"",PassEmail,Emailnya,"");
                //if (senmes.Contains("Berhasil"))
                //{
                //    FileMonitoring gg = new FileMonitoring();
                //    string rand = MonitoringBRService.Random(8);
                //    string date = DateTime.Now.ToString("yyyyMMdd");
                //    foreach (var a in File.Data.FileMonitorings)
                //    {
                //        FileMonitoring df = new FileMonitoring();
                //        df = a;
                //        df.FileName = string.Concat("ICU"+date+"_"+rand+df.Extention);
                //        gg = df;
                //    }

                //    string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                //    datePath = datePath.Replace("/","\\");
                //    string FullFolderPaths = Path.Combine(FilePath, datePath);
                //    string FullPaths = Path.Combine(FullFolderPaths, gg.FileName);
                //    if (!Directory.Exists(FullFolderPaths))
                //    {
                //        Directory.CreateDirectory(FullFolderPaths);
                //    }
                //    int fileCounter = 1;
                //    string fileExtension = Path.GetExtension(gg.Extention);

                //    while (System.IO.File.Exists(FullPaths))
                //    {
                //        gg.FileName = $"{gg.FileName} ({fileCounter}){fileExtension}";
                //        FullPaths = Path.Combine(FullFolderPaths, gg.FileName);
                //        fileCounter++;
                //    }
                //    gg.FilePath = FullFolderPaths;
                //    Tuple<string, long> resultx = MonitoringBrService.SaveFile(FilePath, File.Data.Data, gg.FileName);



                //    var result = await _http.PostAsJsonAsync<QueryModel<UploadICReq>>($"api/MonitoringDA/UploadIC", File);

                //    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();
                //    res.Data = respBody.Data;
                //    res.isSuccess = respBody.isSuccess;
                //    res.ErrorCode = respBody.ErrorCode;
                //    res.ErrorMessage = respBody.ErrorMessage;

                //    actionResult = Ok(res);
                //}
                //else
                //{
                //    res.Data = null;
                //    res.isSuccess = false;
                //    res.ErrorCode = "99";
                //    res.ErrorMessage = "Gagal kirim Email Notif";

                //    actionResult = BadRequest(res);
                //}
#endregion

                var result = await _http.PostAsJsonAsync<QueryModel<UploadICReq>>($"api/MonitoringDA/UploadIC", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();
                if(respBody.isSuccess)
                {
                    var s = await _http.PostAsJsonAsync<QueryModel<string?>>($"api/MonitoringDA/GetHeader", reqheader);
                    var resps = await s.Content.ReadFromJsonAsync<ResultModel<List<Header>>>();
                    headerCode = resps.Data.LastOrDefault();

                    PQuet.Data = new Id();
                    PQuet.Data.Ids = headerCode.Id;
                    PQuet.Data.IdStatz = 0;
                    var t = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/DownloadUpdateTemplate", PQuet);
                    var respt = await t.Content.ReadFromJsonAsync<ResultModel<List<DetailTemplate>>>();
                    QueryModel<Header> querymodel = new QueryModel<Header>();
                    querymodel.Data = headerCode;
                    byte[] Datastream = new byte [0];
                    Datastream = await MonitoringBrService.ExportProgressAttach(MonitoringBrService.ConvertToDataTable(respt.Data), querymodel);

                    FileMonitoring gg = new FileMonitoring();
                    string rand = MonitoringBRService.Random(8);
                    string date = DateTime.Now.ToString("yyyyMMdd");
                    foreach (var a in File.Data.FileMonitorings)
                    {
                        FileMonitoring df = new FileMonitoring();
                        df = a;
                        df.FileName = string.Concat("ICU" + date + "_" + rand + df.Extention);
                        gg = df;
                    }

                    string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                    datePath = datePath.Replace("/", "\\");
                    string FullFolderPaths = Path.Combine(FilePath, datePath);
                    string FullPaths = Path.Combine(FullFolderPaths, gg.FileName);
                    if (!Directory.Exists(FullFolderPaths))
                    {
                        Directory.CreateDirectory(FullFolderPaths);
                    }
                    int fileCounter = 1;
                    string fileExtension = Path.GetExtension(gg.Extention);
                    while (System.IO.File.Exists(FullPaths))
                    {
                        gg.FileName = $"{gg.FileName} ({fileCounter}){fileExtension}";
                        FullPaths = Path.Combine(FullFolderPaths, gg.FileName);
                        fileCounter++;
                    }
                    gg.FilePath = FullFolderPaths;
                    foreach (var d in File.Data.Details)
                    {
                        FileMonitoring o = new FileMonitoring();
                        o.IdHeaderMonitoring = d.Id;
                        o.FileName = gg.FileName;
                        o.FileType = gg.FileType;
                        o.FilePath = gg.FilePath;
                        o.Extention = gg.Extention;
                        o.Size = gg.Size;
                        gList= o;
                    }
                    ggList.Add(gList);
                    File.Data.FileMonitorings = ggList;


                    Tuple<string, long> resultx = MonitoringBrService.SaveFile(FilePath, File.Data.Data, gg.FileName);
                    string attachexcelpath = string.Concat(FullFolderPaths +"/"+resultx.Item1);
                    string IdEncode = MonitoringBRService.Base64Encode(headerCode.Id.ToString());
                    string link = string.Concat(LinkDirect + IdEncode);

                    DataTable gt = new DataTable();
                    string senmes =  MonitoringBRService.SendMailV2(1,File.Data.to,File.Data.Headers.Email,link,PassEmail,Emailnya,headerCode.IdCode, attachexcelpath);
                    
                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "Gagal kirim Email Notif";

                    actionResult = BadRequest(res);
                }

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
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                FileMonitoringDetail gg = new FileMonitoringDetail();
                List<FileMonitoringDetail> ggList = new List<FileMonitoringDetail>();  
                string rand = MonitoringBRService.Random(8);
                string date = DateTime.Now.ToString("yyyyMMdd");
                foreach (var a in File.Data.FileMonitoringDetails)
                {
                    FileMonitoringDetail df = new FileMonitoringDetail();
                    df = a;
                    df.Extention = Path.GetExtension(df.FileName);
                    df.FileName = string.Concat(Path.GetFileNameWithoutExtension(df.FileName)+"_UMD" + date + "_" + rand + df.Extention);
                    gg = df;
                }

                string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                datePath = datePath.Replace("/", "\\");
                string FullFolderPaths = Path.Combine(FilePath, datePath);
                string FullPaths = Path.Combine(FullFolderPaths, gg.FileName);

                if (!Directory.Exists(FullFolderPaths))
                {
                    Directory.CreateDirectory(FullFolderPaths);
                }
                int fileCounter = 1;
                string fileExtension = Path.GetExtension(gg.Extention);
                while (System.IO.File.Exists(FullPaths))
                {
                    gg.FileName = $"{gg.FileName} ({fileCounter}){fileExtension}";
                    FullPaths = Path.Combine(FullFolderPaths, gg.FileName);
                    fileCounter++;
                }
                gg.FilePath = FullFolderPaths;
                foreach (var d in File.Data.Details)
                {
                    FileMonitoringDetail s = new FileMonitoringDetail();
                    s.IdDetailMonitoring = d.Id ;
                    s.FileName = gg.FileName ;
                    s.FileType = gg.FileType ;
                    s.FilePath =gg.FilePath ;
                    s.Extention = gg.Extention ;
                    s.Size = gg.Size ;
                    ggList.Add(s);
                }
                File.Data.FileMonitoringDetails = ggList;

                
                Tuple<string, long> resultx = MonitoringBrService.SaveFile(FilePath, File.Data.fileContent, gg.FileName);

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateMDReq>>($"api/MonitoringDA/UpdateMD", File);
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
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                FileMonitoringDetail gg = new FileMonitoringDetail();
                List<FileMonitoringDetail> ggList = new List<FileMonitoringDetail>();
                string rand = MonitoringBRService.Random(8);
                string date = DateTime.Now.ToString("yyyyMMdd");
                foreach (var a in File.Data.FileMonitoringDetails)
                {
                    FileMonitoringDetail df = new FileMonitoringDetail();
                    df = a;
                    df.FileName = string.Concat(Path.GetFileNameWithoutExtension(df.FileName) + "_UIC" + date + "_" + rand + df.Extention);
                    gg = df;
                }

                string datePath = DateTime.Now.ToString("yyyy/MM/dd");
                datePath = datePath.Replace("/", "\\");
                string FullFolderPaths = Path.Combine(FilePath, datePath);
                string FullPaths = Path.Combine(FullFolderPaths, gg.FileName);

                if (!Directory.Exists(FullFolderPaths))
                {
                    Directory.CreateDirectory(FullFolderPaths);
                }
                int fileCounter = 1;
                string fileExtension = Path.GetExtension(gg.Extention);
                while (System.IO.File.Exists(FullPaths))
                {
                    gg.FileName = $"{gg.FileName} ({fileCounter}){fileExtension}";
                    FullPaths = Path.Combine(FullFolderPaths, gg.FileName);
                    fileCounter++;
                }
                gg.FilePath = FullFolderPaths;
                foreach (var d in File.Data.Details)
                {
                    FileMonitoringDetail s = new FileMonitoringDetail();
                    s.IdDetailMonitoring = d.Id;
                    s.FileName = gg.FileName;
                    s.FileType = gg.FileType;
                    s.FilePath = gg.FilePath;
                    s.Extention = gg.Extention;
                    s.Size = gg.Size;
                    ggList.Add(s);
                }
                File.Data.FileMonitoringDetails = ggList;


                Tuple<string, long> resultx = MonitoringBrService.SaveFile(FilePath, File.Data.fileContent, gg.FileName);

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateMDReq>>($"api/MonitoringDA/UpdateIC", File);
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
            IActionResult actionResult = null;
            ResultModel<List<Header>> res = new ResultModel<List<Header>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/MonitoringDA/GetHeader", PQuet);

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
            IActionResult actionResult = null;
            ResultModel<List<HeaderV1>> res = new ResultModel<List<HeaderV1>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/MonitoringDA/GetHeaderV1", PQuet);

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
            IActionResult actionResult = null;
            ResultModel<List<HeaderComplete>> res = new ResultModel<List<HeaderComplete>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/MonitoringDA/GetHeaderComplete", PQuet);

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
            IActionResult actionResult = null;
            ResultModel<List<Detail>> res = new ResultModel<List<Detail>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetDetail", PQuet);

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
            IActionResult actionResult = null;
            ResultModel<List<GetProcess>> res = new ResultModel<List<GetProcess>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetProcess", PQuet);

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
            IActionResult actionResult = null;
            ResultModel<List<GetMasterStatus>> res = new ResultModel<List<GetMasterStatus>>();
            try
            {
                //var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetProcess", PQuet);
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetMasterStatus>>>($"api/MonitoringDA/GetMasterStatus");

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
            IActionResult actionResult = null;
            ResultModel<List<GetMasterGroup>> res = new ResultModel<List<GetMasterGroup>>();
            try
            {
                //var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetProcess", PQuet);
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetMasterGroup>>>($"api/MonitoringDA/GetMasterGroup");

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
            IActionResult actionResult = null;
            ResultModel<List<GetMasterEmail>> res = new ResultModel<List<GetMasterEmail>>();
            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetMasterEmail>>>($"api/MonitoringDA/GetMasterEmail");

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
            IActionResult actionResult = null;
            ResultModel<List<DetailTemplate>> data = new ResultModel<List<DetailTemplate>>();
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            QueryModel<string> PQuetHEAD = new QueryModel<string>();
            string a = "Allahuakbar";
            PQuetHEAD.Data = a;
           
            Header isiheadernya = new Header(); 
            try
            {
                string IDCODE ="";
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/DownloadUpdateTemplate", PQuet);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTemplate>>>();
                foreach (var f in respBody.Data)
                {
                    IDCODE = f.IdCode;
                }
                var resheader = await _http.PostAsJsonAsync<QueryModel<string>>($"api/MonitoringDA/GetHeader", PQuetHEAD);
                var respheaderBody = await resheader.Content.ReadFromJsonAsync<ResultModel<List<Header>>>();
                
                isiheadernya = respheaderBody.Data.FirstOrDefault( e => e.IdCode == IDCODE);
                QueryModel<Header> querymodel = new QueryModel<Header>();
                querymodel.Data = isiheadernya;

                byte[] Datastream = await MonitoringBrService.ExportProgress(MonitoringBrService.ConvertToDataTable(respBody.Data), querymodel, _http);

                res.Data = Datastream;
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
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                //var ressendmail = MonitoringBRService.SendMailV2(1,"","","", PassEmail, Emailnya,File.Data.ItemCode);
      
                var result = await _http.PostAsJsonAsync<QueryModel<Detail>>($"api/MonitoringDA/UpdateICbyId", File);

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
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Detail>>($"api/MonitoringDA/UpdateMDbyId", File);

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
            IActionResult actionResult = null;
            ResultModel<Message> res = new ResultModel<Message>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Detail>>($"api/MonitoringDA/RejectbyId", File);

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

        [HttpPost("Template")]
        public async Task<IActionResult> Template()
        {
            IActionResult actionResult = null;
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            DataTable dt = new DataTable();
            QueryModel<Header> header = new QueryModel<Header>();
            header.Data = new Header();

            try
            {
                byte[] datastream = await MonitoringBrService.ExportProgress(dt,header,_http);
                res.Data = datastream;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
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
                var result = await _http.PostAsJsonAsync<QueryModel<Header>>($"api/MonitoringDA/TrigerRead", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Message>>();
                res.Data = respBody.Data;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";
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

        [HttpPost("GetReader")]
        public async Task<IActionResult> GetReader(QueryModel<Header> File)
        {
            IActionResult actionResult = null;
            ResultModel<List<ReadMonitoring>> res = new ResultModel<List<ReadMonitoring>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Header>>($"api/MonitoringDA/GetReader", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReadMonitoring>>>();
                res.Data = respBody.Data;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";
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
            ResultModel<List<ReadMonitoring>> res = new ResultModel<List<ReadMonitoring>>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetReaderByIdHead", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReadMonitoring>>>();
                res.Data = respBody.Data;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";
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

        [HttpPost("GetTempKosong")]
        public async Task<IActionResult> GetTempKosong(QueryModel<string?> File)
        {
            IActionResult actionResult = null;
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            string sender = File.userEmail;
            string date = File.userActionDate.ToString("dd/MM/yyyy");

            try
            {
                byte[] Datastream = await MonitoringBrService.TempKosong(sender, File.Data, date);
                res.Data = Datastream;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";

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
            IActionResult actionResult = null;
            ResultModel<List<RespDS>> ress = new ResultModel<List<RespDS>>();
            ResultModel <byte[] > res = new ResultModel<byte[]>();
            DataTable j = new DataTable();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReqDS>>($"api/MonitoringDA/GetDownloadSummary", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<RespDS>>>();
                byte[] DataStream =  await MonitoringBrService.ExportProgressSummary((MonitoringBrService.ConvertToDataTableSummary(respBody.Data)), File.Data);
                res.Data = DataStream;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";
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
                var result = await _http.PostAsJsonAsync<QueryModel<Id>>($"api/MonitoringDA/GetMasterFeedback", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<MasterFeedback>>>();

                res.Data = respBody.Data;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "Ok";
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
            IActionResult actionResult = null;
            ResultModel<List<DetailTemplate>> data = new ResultModel<List<DetailTemplate>>();
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            Header isiheadernya = new Header();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReqDS>>($"api/MonitoringDA/DownloadReportSummarybyDate", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailTemplate>>>();
                

                byte[] Datastream = await MonitoringBrService.ExportProgressSummaryDetail((MonitoringBrService.ConvertToDataTable(respBody.Data)),File.Data);

                res.Data = Datastream;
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
