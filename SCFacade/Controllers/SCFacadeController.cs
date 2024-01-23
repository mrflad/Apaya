using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models;
using SCFacade.Models.PurchaseImport;
using SCFacade.Models.DbModel;
using System.Net.Http.Json;
using SCFacade.Models.Stream;
using System.Threading.Tasks;
using SCFacade.Services;
using Microsoft.AspNetCore.Identity;
using System.Threading;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using System.Security.Claims;



namespace SCFacade.Controllers
{
    [Route("api/FACADE")]
    [Authorize]
    [ApiController]
    public class SCFacadeController : Controller
    {
        private readonly HttpClient _http;
        FacadeService FacadeServices = new FacadeService();


        public SCFacadeController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR"));
        }


        [HttpPost("InsImport")]
        public async Task<IActionResult> InsImport(QueryModel<ImportData> File)
        {
            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            IActionResult actionResult = null;
            bool dataError = false;
            string IDerror = string.Empty;
            object lockObject = new object();

            try
            {
                Task<bool> vendorResult = Task.Run(() => FacadeServices.CheckVendor(_http, File.Data.ImportHeaders.IdVendor));
                Task<bool> siteResult = Task.Run(() => FacadeServices.CheckSite(_http, File.Data.ImportHeaders.IdSite.ToString()));
                Task<bool> categoryResult = Task.Run(() => FacadeServices.CheckCategory(_http, File.Data.ImportHeaders.IdCategory.ToString()));

                await Task.WhenAll(vendorResult, siteResult, categoryResult);

                if (vendorResult.Result == true && siteResult.Result == true && categoryResult.Result == true)
                {
                    List<Task<Dictionary<string, bool>>> tasks = new List<Task<Dictionary<string, bool>>>();

                    foreach (var number in File.Data.ImportDetail)
                    {
                        Task<Dictionary<string,bool>> task = FacadeServices.CheckItem(_http, number.IdItem.ToString());
                        tasks.Add(task);
                    }
                    await Task.WhenAll(tasks);

                    foreach (var task in tasks)
                    {
                        Dictionary<string, bool> result = task.Result;
                        if (result.Count == 0)
                        {
                            IDerror = "";
                            dataError = true;
                            break;
                        }
                        foreach (var kvp in result)
                        {
                            if (kvp.Value == false)
                            {
                                IDerror = kvp.Key.ToString();
                                dataError = true;
                                break;
                            }
                        }
                    }

                    if (dataError == false)
                    {
                        var result = await _http.PostAsJsonAsync<QueryModel<ImportData>>("api/BR/InsImport", File);

                        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportData>>>();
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
                        res.ErrorCode = "01";
                        res.ErrorMessage =  "Item No " + IDerror + " not Found..!";
                        actionResult = Ok(res);
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Id Vendor, Id Site or Id Category not found..!";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            bool dataError = false;
            string IDerror = string.Empty;
            object lockObject = new object();

            try
            {
                List<Task<Dictionary<string, bool>>> tasks = new List<Task<Dictionary<string, bool>>>();

                foreach (var number in File.Data.ImportDetailPI)
                {
                    Task<Dictionary<string, bool>> task = FacadeServices.CheckItem(_http, number.IdItem.ToString());
                    tasks.Add(task);
                }
                await Task.WhenAll(tasks);

                foreach (var task in tasks)
                {
                    Dictionary<string, bool> resulttmp = task.Result;
                    foreach (var kvp in resulttmp)
                    {
                        if (kvp.Value == false)
                        {
                            IDerror = kvp.Key.ToString();
                            dataError = true;
                            break;
                        }
                    }
                }

                if (dataError == false)
                {
                    var result = await _http.PostAsJsonAsync<QueryModel<ImportDataPI>>("api/BR/InsImportPI", File);

                    var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataPI>>>();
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
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Item No " + IDerror + " not Found..!";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            bool dataError = false;
            string IDerror = string.Empty;
            object lockObject = new object();

            try
            {
                Task<bool> vendorResult = Task.Run(() => FacadeServices.CheckVendor(_http, File.Data.ImportHeadersPO.IdVendor));
                Task<bool> siteResult = Task.Run(() => FacadeServices.CheckSite(_http, File.Data.ImportHeadersPO.IdSite.ToString()));

                await Task.WhenAll(vendorResult, siteResult);

                if (vendorResult.Result == true && siteResult.Result == true)
                {
                    List<Task<Dictionary<string, bool>>> tasks = new List<Task<Dictionary<string, bool>>>();

                    foreach (var number in File.Data.ImportDetailPO)
                    {
                        if (number.IdItem.ToString().Length >= 9)
                        {
                            Task<Dictionary<string, bool>> task = FacadeServices.CheckItem(_http, number.IdItem.ToString());
                            tasks.Add(task);
                        }
                    }
                    await Task.WhenAll(tasks);

                    foreach (var task in tasks)
                    {
                        Dictionary<string, bool> resulttmp = task.Result;
                        foreach (var kvp in resulttmp)
                        {
                            if (kvp.Value == false)
                            {
                                IDerror = kvp.Key.ToString();
                                dataError = true;
                                break;
                            }
                        }
                    }

                    if (dataError == false)
                    {
                        var result = await _http.PostAsJsonAsync<QueryModel<ImportDataPO>>("api/BR/InsImportPO", File);

                        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataPO>>>();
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
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Item No " + IDerror + " not Found..!";
                        actionResult = Ok(res);
                    }
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Id Vendor, Id Site or Id Category not found..!";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDownPayment>>("api/BR/InsertImportDP", File);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataCustomClearance>>("api/BR/InsertImportCustomClearance", File);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportBalance>>("api/BR/InsertImportBalance", File);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataSupplierSignature>>("api/BR/InsertSupplierSignature", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataSupplierSignature>>>();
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

        [HttpPost("InsertUserSignature")]
        public async Task<IActionResult> InsertUserSignature(QueryModel<ImportDataUserSignature> File)
        {

            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataUserSignature>>("api/BR/InsertUserSignature", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataUserSignature>>>();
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

        [HttpGet("GetImportHeader/{status}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportHeader(string status, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeader>> res = new ResultModel<List<ImportHeader>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeader>>>($"api/BR/GetImportHeader/{status}/{PageNumber}/{Filter}");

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
        public async Task<IActionResult> GetImportTotalRow(string status , string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportTotalRow/{status}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportPITotalRow/{status}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportPOTotalRow/{status}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataProgress>>>($"api/BR/GetImportProgress/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportProgressTotalRow/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMaster>>>($"api/BR/GetImportMasterCustomClearance");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/BR/GetImportDetail/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportData>>($"api/BR/GetImportDetailByIdCode/{id}");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/BR/EditImportHeaderStatus", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDownPayment>>("api/BR/EditImportHeaderStatusDP", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportCustomClearance>>("api/BR/EditImportHeaderStatusCustomClearance", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportBalance>>("api/BR/EditImportHeaderStatusBalanace", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/BR/EditImportHeaderFinanceDate", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/BR/EditImportHeaderPayment", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeader>>("api/BR/EditImportHeaderETDETA", data);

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
                var result = await _http.GetFromJsonAsync<ResultModel<decimal>>($"api/BR/GetItemCubage/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/BR/GetImportTracking/{id}");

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
            ResultModel<ImportDashboard > res = new ResultModel<ImportDashboard>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDashboard>>($"api/BR/GetImportDashboard");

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
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/BR/QuotationNonCeramic/{id}");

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

        [HttpGet("QuotationCeramic/{id}")]
        public async Task<IActionResult> QuotationCeramic(string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/BR/QuotationCeramic/{id}");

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

        [HttpPost("EditQtyRevise")]
        public async Task<IActionResult> EditQtyRevise(QueryModel<ImportData> data)
        {

            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportData>>("api/BR/EditQtyRevise", data);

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDownPayment>>>($"api/BR/GetImportDP/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportDPTotalRow/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportCustomClearance>>>($"api/BR/GetImportClearanceHeader/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportClearanceHeaderTotalRow/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataCustomClearance>>($"api/BR/GetImportClearanceDetail/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportBalance>>>($"api/BR/GetImportBalance/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportBalanceTotalRow/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/BR/GetImportPIHeader/{id}/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/BR/GetImportOutstandingBalance/{Type}/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportOutstandingBalanceTotalRow/{Type}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/BR/GetImportOutstandingClearance/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportOutstandingClearanceTotalRow/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/BR/GetImportOutstandingDownPayment/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetImportOutstandingDownPaymentTotalRow/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDownPayment>>($"api/BR/GetImportTotalDP/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/BR/GetImportDetailPIByIdCode/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/BR/GetImportPOHeader/{id}/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPI>>($"api/BR/GetImportPIDetail/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<ImportDataPO>>($"api/BR/GetImportPODetail/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/BR/GetImportTrackingPI/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/BR/GetImportTrackingPO/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/BR/GetImportTrackingDP/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/BR/GetImportTrackingBalance/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportTracking>>>($"api/BR/GetImportTrackingClearance/{id}");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderPI>>("api/BR/EditImportHeaderStatusPI", data);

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderPO>>("api/BR/EditImportHeaderStatusPO", data);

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPI>>>($"api/BR/GetImportPIHeaderStatus/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportHeaderPO>>>($"api/BR/GetImportPOHeaderStatus/{id}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/BR/GetImportFile/{FileName}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/BR/GetImportPIFile/{FileName}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<List<StreamData>>>($"api/BR/GetImportPOFile/{FileName}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/BR/GetImportFileById/{IdFile}");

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

        [HttpGet("GetImportFilePIById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePIById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/BR/GetImportFilePIById/{IdFile}");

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

        [HttpGet("GetImportFilePOById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePOById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/BR/GetImportFilePOById/{IdFile}");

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

        [HttpGet("GetImportFilePIById/{IdFile}/{IdVendor}/{IdHeader}")]
        public async Task<IActionResult> GetImportFilePIById(string IdFile, string IdVendor, string IdHeader)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<StreamData>>($"api/BR/GetImportFilePIById/{IdFile}/{IdVendor}/{IdHeader}");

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

        [HttpGet("GetVendorSignature/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetVendorSignature(string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataSupplierSignature>> res = new ResultModel<List<ImportDataSupplierSignature>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/BR/GetVendorSignature/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetVendorSignatureTotalRow/{Filter}");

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataUserSignature>>>($"api/BR/GetUserSignature/{PageNumber}/{Filter}");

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
                var result = await _http.GetFromJsonAsync<ResultModel<int>>($"api/BR/GetUserSignatureTotalRow/{Filter}");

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportDataSupplierSignature>>>($"api/BR/GetVendorSignatureById/{IdVendor}");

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
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataSupplierSignature>>("api/BR/EditMasterVendorSignature", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataSupplierSignature>>>();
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

        [HttpPost("EditMasterUserSignature")]
        public async Task<IActionResult> EditMasterUserSignature(QueryModel<ImportDataUserSignature> data)
        {

            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            IActionResult actionResult = null;


            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataUserSignature>>("api/BR/EditMasterUserSignature", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataUserSignature>>>();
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

        [HttpGet("GetImportUploadPO/{id}")]
        public async Task<IActionResult> GetImportUploadPO(string id)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/BR/GetImportUploadPO/{id}");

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

        [HttpGet("GetImportProgressExport/{idCategory}")]
        public async Task<IActionResult> GetImportProgressExport(string idCategory)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/BR/GetImportProgressExport/{idCategory}");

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
