using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using SCBR.Models.PurchaseImport;
using SCBR.Models;
using System.Text.RegularExpressions;
using SCBR.Models.DbModel;
using SCBR.Models.Stream;
using SCBR.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.IO;
using DocumentFormat.OpenXml.Office.CustomUI;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;

namespace SCBR.Controllers
{
    [Route("api/BR")]
    [ApiController]
    public class SCBRController : Controller
    {
        private readonly HttpClient _http;
        BRService BRService = new BRService();
        private string PathFolder;
        private string SupplierSignature;
        private string UserSignature;


        public SCBRController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:PurchaseImport:UploadImportPath");
            SupplierSignature= config.GetValue<string>("File:PurchaseImport:SupplierSignatureVendor");
            UserSignature = config.GetValue<string>("File:PurchaseImport:UserSignature");

        }

        [HttpPost("InsImport")]
        public async Task<IActionResult> InsImport(QueryModel<ImportData> File)
        {
            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            IActionResult actionResult = null;

            try
            {
                File.Data.Stream.filePath = BRService.getDateFolder() + "\\" + File.Data.Stream.fileName; 
                var result = await _http.PostAsJsonAsync<QueryModel<ImportData>>($"api/DA/InsImport", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportData>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                BRService.SaveFile(PathFolder, File.Data.Stream.fileContent, File.Data.Stream.fileName);
    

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

        [HttpPost("InsImportPI")]
        public async Task<IActionResult> InsImportPI(QueryModel<ImportDataPI> File)
        {
            ResultModel<QueryModel<ImportDataPI>> res = new ResultModel<QueryModel<ImportDataPI>>();
            IActionResult actionResult = null;

            try
            {
                File.Data.Stream1.filePath = BRService.getDateFolder() + "\\" + File.Data.Stream1.fileName;
                //File.Data.Stream2.filePath = BRService.getDateFolder() + "\\" + File.Data.Stream2.fileName;
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataPI>>($"api/DA/InsImportPI", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataPI>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                BRService.SaveFile(PathFolder, File.Data.Stream1.fileContent, File.Data.Stream1.fileName);
                //BRService.SaveFile(PathFolder, File.Data.Stream2.fileContent, File.Data.Stream2.fileName);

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

        [HttpPost("InsImportPO")]
        public async Task<IActionResult> InsImportPO(QueryModel<ImportDataPO> File)
        {
            ResultModel<QueryModel<ImportDataPO>> res = new ResultModel<QueryModel<ImportDataPO>>();
            IActionResult actionResult = null;

            try
            {
                var CheckIdCode = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/DA/GetImportDetailByIdCode/{File.Data.ImportHeadersPO.IdCode}");
                if (CheckIdCode.Data != null)
                {
                    var CheckInvoiceNumber = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/DA/GetImportDetailPIByIdCode/{File.Data.ImportHeadersPO.InvoiceNumber}/{File.Data.ImportHeadersPO.IdCode}");
                    if (CheckInvoiceNumber.Data != null)
                    {

                        var CheckPOStatus = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/DA/GetImportPOHeaderStatus/{CheckIdCode.Data.ImportHeaders.Id}");
                        if (CheckPOStatus.Data == null)
                        {
                            //var dataHeader = await _http.GetFromJsonAsync<ResultModel<List<ImportHeader>>>($"api/DA/GetImportHeader/2,8,12");
                            //if (dataHeader != null)
                            //{
                                int checkData = CheckIdCode.Data.ImportHeaders.Status;
                                if (checkData == 2 || checkData == 8 || checkData == 12)
                                {
                                    File.Data.ImportHeadersPO.IdImportHeader = CheckIdCode.Data.ImportHeaders.Id;
                                    File.Data.ImportHeadersPO.IdImportPIHeader = CheckInvoiceNumber.Data.ImportHeadersPI.Id;

                                    File.Data.Stream1.filePath = BRService.getDateFolder() + "\\" + File.Data.Stream1.fileName;
                                    File.Data.Stream2.filePath = BRService.getDateFolder() + "\\" + File.Data.Stream2.fileName;
                                    File.Data.Stream3.filePath = BRService.getDateFolder() + "\\" + File.Data.Stream3.fileName;

                                    var result = await _http.PostAsJsonAsync<QueryModel<ImportDataPO>>($"api/DA/InsImportPO", File);

                                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataPO>>>();
                                    res.Data = respBody.Data;
                                    res.isSuccess = respBody.isSuccess;
                                    res.ErrorCode = respBody.ErrorCode;
                                    res.ErrorMessage = respBody.ErrorMessage;

                                    BRService.SaveFile(PathFolder, File.Data.Stream1.fileContent, File.Data.Stream1.fileName);
                                    BRService.SaveFile(PathFolder, File.Data.Stream2.fileContent, File.Data.Stream2.fileName);
                                    BRService.SaveFile(PathFolder, File.Data.Stream3.fileContent, File.Data.Stream3.fileName);

                                    actionResult = Ok(res);
                                }
                                else
                                {
                                    res.Data = null;
                                    res.isSuccess = false;
                                    res.ErrorCode = "01";
                                    res.ErrorMessage = "Unable to upload with this ID system..!";

                                    actionResult = Ok(res);
                                }
                            //}
                            //else
                            //{
                            //    res.Data = null;
                            //    res.isSuccess = false;
                            //    res.ErrorCode = "01";
                            //    res.ErrorMessage = "Unable to upload with this ID system..!";

                            //    actionResult = Ok(res);
                            //}
                        }
                        else
                        {
                            res.Data = null;
                            res.isSuccess = false;
                            res.ErrorCode = "01";
                            res.ErrorMessage = "Purchase Order already exist with this Id System..!";

                            actionResult = Ok(res);
                        }
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Invoice Number Not Found..!";

                        actionResult = Ok(res);
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Id Sytem Not Found..!";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportDP")]
        public async Task<IActionResult> InsertImportDP(QueryModel<ImportDownPayment> File)
        {
            ResultModel<QueryModel<ImportDownPayment>> res = new ResultModel<QueryModel<ImportDownPayment>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDownPayment>>($"api/DA/InsertImportDP", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDownPayment>>>();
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

        [HttpPost("InsertImportCustomClearance")]
        public async Task<IActionResult> InsertImportCustomClearance(QueryModel<ImportDataCustomClearance> File)
        {
            ResultModel<QueryModel<ImportDataCustomClearance>> res = new ResultModel<QueryModel<ImportDataCustomClearance>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataCustomClearance>>($"api/DA/InsertImportCustomClearance", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataCustomClearance>>>();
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

        [HttpPost("InsertImportBalance")]
        public async Task<IActionResult> InsertImportBalance(QueryModel<ImportBalance> File)
        {
            ResultModel<QueryModel<ImportBalance>> res = new ResultModel<QueryModel<ImportBalance>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportBalance>>($"api/DA/InsertImportBalance", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportBalance>>>();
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

        [HttpPost("InsertSupplierSignature")]
        public async Task<IActionResult> InsertSupplierSignature(QueryModel<ImportDataSupplierSignature> File)
        {
            ResultModel<QueryModel<ImportDataSupplierSignature>> res = new ResultModel<QueryModel<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;

            try
            {
                File.Data.Stream.filePath = File.Data.IdVendor +@"\" + File.Data.Stream.fileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataSupplierSignature>>($"api/DA/InsertSupplierSignature", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataSupplierSignature>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                BRService.SaveFileSignatureVendor(File.Data.IdVendor, SupplierSignature, File.Data.Stream.fileContent, File.Data.Stream.fileName);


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

        [HttpPost("InsertUserSignature")]
        public async Task<IActionResult> InsertUserSignature(QueryModel<ImportDataUserSignature> File)
        {
            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            IActionResult actionResult = null;

            try
            {
                File.Data.Stream.filePath = File.Data.Username + @"\" + File.Data.Stream.fileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataUserSignature>>($"api/DA/InsertUserSignature", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataUserSignature>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                BRService.SaveFileSignatureVendor(File.Data.Username, UserSignature, File.Data.Stream.fileContent, File.Data.Stream.fileName);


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

        [HttpGet("GetImportHeader/{status}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportHeader(string status, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeader>> res = new ResultModel<List<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeader>>>($"api/DA/GetImportHeader/{status}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportTotalRow/{status}/{Filter}")]
        public async Task<IActionResult> GetImportTotalRow(string status, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportTotalRow/{status}/{Filter}");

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

        [HttpGet("GetImportPITotalRow/{status}/{Filter}")]
        public async Task<IActionResult> GetImportPITotalRow(string status, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportPITotalRow/{status}/{Filter}");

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

        [HttpGet("GetImportPOTotalRow/{status}/{Filter}")]
        public async Task<IActionResult> GetImportPOTotalRow(string status, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportPOTotalRow/{status}/{Filter}");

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

        [HttpGet("GetImportProgress/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportProgress(string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataProgress>> res = new ResultModel<List<ImportDataProgress>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataProgress>>>($"api/DA/GetImportProgress/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportProgressTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportProgressTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportProgressTotalRow/{Filter}");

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

        [HttpGet("GetImportMasterCustomClearance")]
        public async Task<IActionResult> GetImportMasterCustomClearance()
        {
            ResultModel<List<ImportMaster>> res = new ResultModel<List<ImportMaster>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMaster>>>($"api/DA/GetImportMasterCustomClearance");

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

        [HttpGet("GetImportDetail/{id}")]
        public async Task<IActionResult> GetImportDetail(string id)
        {
            ResultModel<ImportData> res = new ResultModel<ImportData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/DA/GetImportDetail/{id}");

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

        [HttpGet("GetImportDetailByIdCode/{id}")]
        public async Task<IActionResult> GetImportDetailByIdCode(string id)
        {
            ResultModel<ImportData> res = new ResultModel<ImportData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/DA/GetImportDetailByIdCode/{id}");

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

        [HttpPost("EditImportHeaderStatus")]
        public async Task<IActionResult> EditImportHeaderStatus(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>($"api/DA/EditImportHeaderStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpPost("EditImportHeaderStatusDP")]
        public async Task<IActionResult> EditImportHeaderStatusDP(QueryModel<ImportDownPayment> data)
        {
            ResultModel<QueryModel<ImportDownPayment>> res = new ResultModel<QueryModel<ImportDownPayment>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDownPayment>>($"api/DA/EditImportHeaderStatusDP", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDownPayment>>>();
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

        [HttpPost("EditImportHeaderStatusCustomClearance")]
        public async Task<IActionResult> EditImportHeaderStatusCustomClearance(QueryModel<ImportCustomClearance> data)
        {
            ResultModel<QueryModel<ImportCustomClearance>> res = new ResultModel<QueryModel<ImportCustomClearance>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportCustomClearance>>($"api/DA/EditImportHeaderStatusCustomClearance", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportCustomClearance>>>();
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

        [HttpPost("EditImportHeaderStatusBalanace")]
        public async Task<IActionResult> EditImportHeaderStatusBalanace(QueryModel<ImportBalance> data)
        {
            ResultModel<QueryModel<ImportBalance>> res = new ResultModel<QueryModel<ImportBalance>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportBalance>>($"api/DA/EditImportHeaderStatusBalanace", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportBalance>>>();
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

        [HttpPost("EditImportHeaderFinanceDate")]
        public async Task<IActionResult> EditImportHeaderFinanceDate(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>($"api/DA/EditImportHeaderFinanceDate", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpPost("EditImportHeaderPayment")]
        public async Task<IActionResult> EditImportHeaderPayment(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>($"api/DA/EditImportHeaderPayment", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpPost("EditImportHeaderETDETA")]
        public async Task<IActionResult> EditImportHeaderETDETA(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>($"api/DA/EditImportHeaderETDETA", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeader>>>();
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

        [HttpGet("GetItemCubage/{id}")]
        public async Task<IActionResult> GetItemCubage(string id)
        {
            ResultModel<decimal> res = new ResultModel<decimal>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<decimal>>($"api/DA/GetItemCubage/{id}");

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
                    res.Data = 0;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = 0;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportTracking/{id}")]
        public async Task<IActionResult> GetImportTracking(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTracking/{id}");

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

        [HttpGet("GetImportDashboard")]
        public async Task<IActionResult> GetImportDashboard()
        {
            ResultModel<ImportDashboard> res = new ResultModel<ImportDashboard>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDashboard>>($"api/DA/GetImportDashboard");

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

        [HttpGet("QuotationNonCeramic/{id}")]
        public async Task<IActionResult> QuotationNonCeramic(string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportQuotation>>($"api/DA/GetImportQuotation/{id}");

                byte[] DataStream = await BRService.QuotationNonCeramic(result.Data, _http);
               

                if (result.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpGet("QuotationCeramic/{id}")]
        public async Task<IActionResult> QuotationCeramic(string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportQuotation>>($"api/DA/GetImportQuotation/{id}");

                byte[] DataStream = await BRService.QuotationCeramic(result.Data, _http);


                if (result.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpGet("CheckVendor/{id}")]
        public async Task<IActionResult> CheckVendor(string id)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<bool>>($"api/DA/CheckVendor/{id}");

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
                    res.Data = false;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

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

        [HttpGet("CheckSite/{id}")]
        public async Task<IActionResult> CheckSite(string id)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<bool>>($"api/DA/CheckSite/{id}");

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
                    res.Data = false;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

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

        [HttpGet("CheckCategory/{id}")]
        public async Task<IActionResult> CheckCategory(string id)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<bool>>($"api/DA/CheckCategory/{id}");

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
                    res.Data = false;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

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

        [HttpGet("CheckItem/{id}")]
        public async Task<IActionResult> CheckItem(string id)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<bool>>($"api/DA/CheckItem/{id}");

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
                    res.Data = false;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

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

        [HttpPost("EditQtyRevise")]
        public async Task<IActionResult> EditQtyRevise(QueryModel<ImportData> data)
        {
            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportData>>($"api/DA/EditQtyRevise", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportData>>>();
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


        [HttpGet("GetImportDP/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportDP(string PageNumber, string Filter)
        {
            ResultModel<List<ImportDownPayment>> res = new ResultModel<List<ImportDownPayment>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDownPayment>>>($"api/DA/GetImportDP/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportDPTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportDPTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportDPTotalRow/{Filter}");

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

        [HttpGet("GetImportClearanceHeader/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportClearanceHeader(string PageNumber, string Filter)
        {
            ResultModel<List<ImportCustomClearance>> res = new ResultModel<List<ImportCustomClearance>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportCustomClearance>>>($"api/DA/GetImportClearanceHeader/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportClearanceHeaderTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportClearanceHeaderTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportClearanceHeaderTotalRow/{Filter}");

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

        [HttpGet("GetImportClearanceDetail/{id}")]
        public async Task<IActionResult> GetImportClearanceDetail(string id)
        {
            ResultModel<ImportDataCustomClearance> res = new ResultModel<ImportDataCustomClearance>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataCustomClearance>>($"api/DA/GetImportClearanceDetail/{id}");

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

        [HttpGet("GetImportBalance/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportBalance(string PageNumber, string Filter)
        {
            ResultModel<List<ImportBalance>> res = new ResultModel<List<ImportBalance>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportBalance>>>($"api/DA/GetImportBalance/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportBalanceTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportBalanceTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportBalanceTotalRow/{Filter}");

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

        [HttpGet("GetImportPIHeader/{id}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportPIHeader(string id, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/DA/GetImportPIHeader/{id}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingBalance/{Type}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingBalance(string Type, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/DA/GetImportOutstandingBalance/{Type}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingBalanceTotalRow/{Type}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingBalanceTotalRow(string Type, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportOutstandingBalanceTotalRow/{Type}/{Filter}");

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

        [HttpGet("GetImportOutstandingClearance/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingClearance(string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/DA/GetImportOutstandingClearance/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingClearanceTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingClearanceTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportOutstandingClearanceTotalRow/{Filter}");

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

        [HttpGet("GetImportOutstandingDownPayment/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingDownPayment(string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/DA/GetImportOutstandingDownPayment/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportOutstandingDownPaymentTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingDownPaymentTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetImportOutstandingDownPaymentTotalRow/{Filter}");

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

        [HttpGet("GetImportTotalDP/{id}")]
        public async Task<IActionResult> GetImportTotalDP(string id)
        {
            ResultModel<ImportDownPayment> res = new ResultModel<ImportDownPayment>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDownPayment>>($"api/DA/GetImportTotalDP/{id}");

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

        [HttpGet("GetImportDetailPIByIdCode/{id}")]
        public async Task<IActionResult> GetImportDetailPIByIdCode(string id)
        {
            ResultModel<ImportDataPI> res = new ResultModel<ImportDataPI>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/DA/GetImportDetailPIByIdCode/{id}");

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

        [HttpGet("GetImportPOHeader/{id}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportPOHeader(string id, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPO>> res = new ResultModel<List<ImportHeaderPO>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/DA/GetImportPOHeader/{id}/{PageNumber}/{Filter}");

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

        [HttpGet("GetImportPIDetail/{id}")]
        public async Task<IActionResult> GetImportPIDetail(string id)
        {
            ResultModel<ImportDataPI> res = new ResultModel<ImportDataPI>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/DA/GetImportPIDetail/{id}");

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

        [HttpGet("GetImportPODetail/{id}")]
        public async Task<IActionResult> GetImportPODetail(string id)
        {
            ResultModel<ImportDataPO> res = new ResultModel<ImportDataPO>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPO>>($"api/DA/GetImportPODetail/{id}");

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

        [HttpGet("GetImportTrackingPI/{id}")]
        public async Task<IActionResult> GetImportTrackingPI(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTrackingPI/{id}");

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

        [HttpGet("GetImportTrackingPO/{id}")]
        public async Task<IActionResult> GetImportTrackingPO(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTrackingPO/{id}");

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

        [HttpGet("GetImportTrackingDP/{id}")]
        public async Task<IActionResult> GetImportTrackingDP(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTrackingDP/{id}");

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

        [HttpGet("GetImportTrackingBalance/{id}")]
        public async Task<IActionResult> GetImportTrackingBalance(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTrackingBalance/{id}");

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


        [HttpGet("GetImportTrackingClearance/{id}")]
        public async Task<IActionResult> GetImportTrackingClearance(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTrackingClearance/{id}");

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

        [HttpPost("EditImportHeaderStatusPI")]
        public async Task<IActionResult> EditImportHeaderStatusPI(QueryModel<ImportHeaderPI> data)
        {
            ResultModel<QueryModel<ImportHeaderPI>> res = new ResultModel<QueryModel<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderPI>>($"api/DA/EditImportHeaderStatusPI", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeaderPI>>>();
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

        [HttpPost("EditImportHeaderStatusPO")]
        public async Task<IActionResult> EditImportHeaderStatusPO(QueryModel<ImportHeaderPO> data)
        {
            ResultModel<QueryModel<ImportHeaderPO>> res = new ResultModel<QueryModel<ImportHeaderPO>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderPO>>($"api/DA/EditImportHeaderStatusPO", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportHeaderPO>>>();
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

        [HttpGet("GetImportPIHeaderStatus/{id}")]
        public async Task<IActionResult> GetImportPIHeaderStatus(string id)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/DA/GetImportPIHeaderStatus/{id}");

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

        [HttpGet("GetImportPOHeaderStatus/{id}")]
        public async Task<IActionResult> GetImportPOHeaderStatus(string id)
        {
            ResultModel<List<ImportHeaderPO>> res = new ResultModel<List<ImportHeaderPO>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/DA/GetImportPOHeaderStatus/{id}");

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

        [HttpGet("GetImportFile/{FileName}")]
        public async Task<IActionResult> GetImportFile(string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/DA/GetImportFile/{FileName}");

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

        [HttpGet("GetImportPIFile/{FileName}")]
        public async Task<IActionResult> GetImportPIFile(string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/DA/GetImportPIFile/{FileName}");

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

        [HttpGet("GetImportPOFile/{FileName}")]
        public async Task<IActionResult> GetImportPOFile(string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/DA/GetImportPOFile/{FileName}");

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

        [HttpGet("GetImportFileById/{IdFile}")]
        public async Task<IActionResult> GetImportFileById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/DA/GetImportFileById/{IdFile}");
                if (result.Data != null)
                {
                    byte[] DataStream = BRService.DownloadFile(PathFolder + result.Data.filePath);

                    result.Data.fileContent = DataStream;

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

        [HttpGet("GetImportFilePIById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePIById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/DA/GetImportFilePIById/{IdFile}");
                if (result.Data != null)
                {
                    byte[] DataStream = BRService.DownloadFile(PathFolder + result.Data.filePath);

                    result.Data.fileContent = DataStream;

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

        [HttpGet("GetImportFilePOById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePOById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/DA/GetImportFilePOById/{IdFile}");
                if (result.Data != null)
                {
                    byte[] DataStream = BRService.DownloadFile(PathFolder + result.Data.filePath);

                    result.Data.fileContent = DataStream;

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

        [HttpGet("GetImportFilePIById/{IdFile}/{IdVendor}/{IdHeader}")]
        public async Task<IActionResult> GetImportFilePIById(string IdFile, string IdVendor, string IdHeader)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            ResultModel<List<ImportDataSupplierSignature>> resSignature = new ResultModel<List<ImportDataSupplierSignature>>();
            ResultModel<List<ImportDataUserSignature>> resSignatureBuyer = new ResultModel<List<ImportDataUserSignature>>();
            ResultModel<List<ImportDataUserSignature>> resSignatureManager = new ResultModel<List<ImportDataUserSignature>>();


            ImportTracking topManager = new ImportTracking();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/DA/GetImportFilePIById/{IdFile}");
                var resultSignature = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/DA/GetVendorSignatureById/{IdVendor}");

                var GetTracking = await  _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/DA/GetImportTracking/{IdHeader}");
                if (GetTracking.Data != null)
                {
                    ImportTracking topBuyer = GetTracking.Data.Where(item => item.IdStatus == 4).OrderBy(item => item.ProcessDate).FirstOrDefault();

                    topManager = GetTracking.Data.Where(item => item.IdStatus == 12).OrderBy(item => item.ProcessDate).FirstOrDefault();

                    resSignatureBuyer = await _http.GetFromJsonAsync<ResultModel<List<ImportDataUserSignature>>>($"api/DA/GetUserSignatureById/{topBuyer.ProcessBy}");

                    if (topManager != null)
                    {
                        resSignatureManager = await _http.GetFromJsonAsync<ResultModel<List<ImportDataUserSignature>>>($"api/DA/GetUserSignatureById/{topManager.ProcessBy}");
                    }


                    if (resultSignature.Data == null)
                    {
                        List<ImportDataSupplierSignature> tmpdata = new List<ImportDataSupplierSignature>();
                        ImportDataSupplierSignature data = new ImportDataSupplierSignature();
                        data.Stream.filePath = "";
                        data.PICName = "";
                        //SupplierSignature = "";
                        tmpdata.Add(data);
                        resultSignature.Data = tmpdata;
                    }


                    if (resSignatureBuyer.Data == null)
                    {
                        List <ImportDataUserSignature> tmpdata = new List <ImportDataUserSignature>();
                        ImportDataUserSignature data = new ImportDataUserSignature();
                        data.Stream.filePath = "";
                        data.Username = "";
                        data.Username = "";
                        //UserSignature = "";
                        tmpdata.Add(data);
                        resSignatureBuyer.Data = tmpdata;
                    }

                    if (resSignatureManager.Data == null)
                    {
                        List<ImportDataUserSignature> tmpdata = new List<ImportDataUserSignature>();
                        ImportDataUserSignature data = new ImportDataUserSignature();
                        data.Stream.filePath = "";
                        data.Username = "";
                        data.Username = "";
                        //UserSignature = "";
                        tmpdata.Add(data);
                        resSignatureManager.Data = tmpdata;
                    }

                }


                if (result.isSuccess && resultSignature.Data != null)
                {
                    if (topManager != null)
                    {
                        byte[] DataStream = BRService.DownloadFilePI(PathFolder + result.Data.filePath,
                            SupplierSignature , resultSignature.Data[0].Stream.filePath, UserSignature , resSignatureBuyer.Data[0].Stream.filePath, UserSignature , resSignatureManager.Data[0].Stream.filePath,
                            resultSignature.Data[0].PICName, resSignatureBuyer.Data[0].Username, resSignatureManager.Data[0].Username);
                                                result.Data.fileContent = DataStream;
                    }
                    else
                    {
                        byte[] DataStream = BRService.DownloadFilePI(PathFolder + result.Data.filePath,
                                SupplierSignature , resultSignature.Data[0].Stream.filePath, UserSignature , resSignatureBuyer.Data[0].Stream.filePath, "", "",
                                resultSignature.Data[0].PICName, resSignatureBuyer.Data[0].Username, "");
                        result.Data.fileContent = DataStream;
                    }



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

        [HttpGet("GetVendorSignature/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetVendorSignature(string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataSupplierSignature>> res = new ResultModel<List<ImportDataSupplierSignature>>();
            List<ImportDataSupplierSignature> tmpdata = new List<ImportDataSupplierSignature>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/DA/GetVendorSignature/{PageNumber}/{Filter}");

                foreach (var data in result.Data)
                {
                    byte[] DataStream = BRService.DownloadFile(SupplierSignature + data.Stream.filePath);
                    data.Stream.fileContent = DataStream;
                    tmpdata.Add(data);

                }

                result.Data = tmpdata;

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

        [HttpGet("GetVendorSignatureTotalRow/{Filter}")]
        public async Task<IActionResult> GetVendorSignatureTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetVendorSignatureTotalRow/{Filter}");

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

        [HttpGet("GetUserSignature/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetUserSignature(string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataUserSignature>> res = new ResultModel<List<ImportDataUserSignature>>();
            List<ImportDataUserSignature> tmpdata = new List<ImportDataUserSignature>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataUserSignature>>>($"api/DA/GetUserSignature/{PageNumber}/{Filter}");

                foreach (var data in result.Data)
                {
                    byte[] DataStream = BRService.DownloadFile(UserSignature + data.Stream.filePath);
                    data.Stream.fileContent = DataStream;
                    tmpdata.Add(data);

                }

                result.Data = tmpdata;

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

        [HttpGet("GetUserSignatureTotalRow/{Filter}")]
        public async Task<IActionResult> GetUserSignatureTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/DA/GetUserSignatureTotalRow/{Filter}");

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

        [HttpGet("GetVendorSignatureById/{IdVendor}")]
        public async Task<IActionResult> GetVendorSignatureById(string IdVendor)
        {
            ResultModel<List<ImportDataSupplierSignature>> res = new ResultModel<List<ImportDataSupplierSignature>>();
            List<ImportDataSupplierSignature> tmpdata = new List<ImportDataSupplierSignature>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/DA/GetVendorSignatureById/{IdVendor}");

                foreach (var data in result.Data)
                {
                    byte[] DataStream = BRService.DownloadFile(SupplierSignature + data.Stream.filePath);
                    data.Stream.fileContent = DataStream;
                    tmpdata.Add(data);

                }

                result.Data = tmpdata;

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

        [HttpPost("EditMasterVendorSignature")]
        public async Task<IActionResult> EditMasterVendorSignature(QueryModel<ImportDataSupplierSignature> data)
        {
            ResultModel<QueryModel<ImportDataSupplierSignature>> res = new ResultModel<QueryModel<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;

            try
            {
                data.Data.Stream.filePath = data.Data.IdVendor + @"\" + data.Data.Stream.fileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataSupplierSignature>>($"api/DA/EditMasterVendorSignature", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataSupplierSignature>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                BRService.SaveFileSignatureVendor(data.Data.IdVendor, SupplierSignature, data.Data.Stream.fileContent, data.Data.Stream.fileName);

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

        [HttpPost("EditMasterUserSignature")]
        public async Task<IActionResult> EditMasterUserSignature(QueryModel<ImportDataUserSignature> data)
        {
            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            IActionResult actionResult = null;

            try
            {
                data.Data.Stream.filePath = data.Data.Username + @"\" + data.Data.Stream.fileName;

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataUserSignature>>($"api/DA/EditMasterUserSignature", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataUserSignature>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                BRService.SaveFileSignatureVendor(data.Data.Username, UserSignature, data.Data.Stream.fileContent, data.Data.Stream.fileName);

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

        [HttpGet("GetImportUploadPO/{id}")]
        public async Task<IActionResult> GetImportUploadPO(string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportUploadPO>>>($"api/DA/GetImportUploadPO/{id}");

                byte[] DataStream = await BRService.ExportPO(result.Data);

                if (result.isSuccess)
                {
                    res.Data = DataStream;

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

        [HttpGet("GetImportProgressExport/{idCategory}")]
        public async Task<IActionResult> GetImportProgressExport(string idCategory)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataProgress>>>($"api/DA/GetImportProgressExport/{idCategory}");


                byte[] DataStream = await BRService.ExportProgress(result.Data);

                if (result.isSuccess)
                {
                    res.Data = DataStream;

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
