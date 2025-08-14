using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.ImportTracking;
using SCDA.Models;
using static System.Net.WebRequestMethods;
using SCDA.Models.Stream;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SCDA.Services;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Reflection.Emit;

namespace SCDA.Controllers
{
    [Route("api/ImportTrackingDA")]
    [ApiController]
    public class ImportTrackingController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        ImportTrackingService ImportTrackingService = new ImportTrackingService();

        public ImportTrackingController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPage");
        }


        #region Insert

        [HttpPost("InsertImportHeader")]
        public async Task<IActionResult> InsertImportHeader(QueryModel<ImportDataV2> data)
        {
            ResultModel<QueryModel<ImportDataV2>> res = new ResultModel<QueryModel<ImportDataV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.InsertImportHeader(data, DAService.ListToDataTable<ImportDetailV2>(data.Data.ImportDetail, data.userEmail,
                    data.userAction, data.userActionDate, "ImportDetailType"), _conString);
                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportPIHeader")]
        public async Task<IActionResult> InsertImportPIHeader(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                DataTable ImportPIDetaildata = DAService.ListToDataTable<ImportPIDetailV2>(data.Data.ImportPIDetail, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPIContainerdata = DAService.ListToDataTable<ImportPIContainerV2>(data.Data.ImportPIContainer, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPOHeaderdata = DAService.ListToDataTable<ImportPOHeaderV2>(data.Data.ImportPOHeader, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPODetaildata = DAService.ListToDataTable<ImportPODetailV2>(data.Data.ImportPODetail, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPOSourceOtherInformationdata = DAService.ListToDataTable<ImportPOSourceOtherInformationV2>(data.Data.ImportPOSourceOtherInformation, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");

                bool val = ImportTrackingService.InsertImportPIHeader(data, ImportPIDetaildata, ImportPIContainerdata, ImportPOHeaderdata, ImportPODetaildata, ImportPOSourceOtherInformationdata, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportPIHeaderNew")]
        public async Task<IActionResult> InsertImportPIHeaderNew(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                DataTable ImportPIDetaildata = DAService.ListToDataTable<ImportPIDetailV2>(data.Data.ImportPIDetail, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPIOtherCostdata = DAService.ListToDataTable<ImportPIOtherCostV2>(data.Data.ImportPIOtherCost, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPOHeaderdata = DAService.ListToDataTable<ImportPOHeaderV2>(data.Data.ImportPOHeader, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");
                DataTable ImportPODetaildata = DAService.ListToDataTable<ImportPODetailV2>(data.Data.ImportPODetail, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");

                bool val = ImportTrackingService.InsertImportPIHeaderNew(data, ImportPIDetaildata, ImportPIOtherCostdata, ImportPOHeaderdata, ImportPODetaildata, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportPODetail")]
        public async Task<IActionResult> InsertImportPODetail(QueryModel<ImportPODataV2> data)
        {
            ResultModel<QueryModel<ImportPODataV2>> res = new ResultModel<QueryModel<ImportPODataV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                DataTable ImportPODetaildata = DAService.ListToDataTable<ImportPODetailV2>(data.Data.ImportPODetail, data.userEmail, data.userAction, data.userActionDate, "ImportDetailType");

                bool val = ImportTrackingService.InsertImportPODetail(data, ImportPODetaildata, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportPIHeaderETA")]
        public async Task<IActionResult> InsertImportPIHeaderETA(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.InsertImportPIHeaderETA(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportPIHeaderETD")]
        public async Task<IActionResult> InsertImportPIHeaderETD(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.InsertImportPIHeaderETD(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportPIDetail")]
        public async Task<IActionResult> InsertImportPIDetail(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.InsertImportPIDetail(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("InsertImportAnalisa")]
        public async Task<IActionResult> InsertImportAnalisa(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.InsertImportAnalisa(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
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

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        #endregion

        #region Get

        [HttpPost("GetImportMasterVendor")]
        public async Task<IActionResult> GetImportMasterVendor(QueryModel<MasterVendorV2> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.GetImportMasterVendor(data.Data.IdVendor, _conString);
                if (val == true)
                {
                    res.Data = val;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = val;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("GetImportMasterSite")]
        public async Task<IActionResult> GetImportMasterSite(QueryModel<MasterSiteV2> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.GetImportMasterSite(data.Data.IdSite, _conString);
                if (val == true)
                {
                    res.Data = val;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = val;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("GetImportMasterCategory")]
        public async Task<IActionResult> GetImportMasterCategory(QueryModel<MasterCategoryV2> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.GetImportMasterCategory(data.Data.IdCategory, _conString);
                if (val == true)
                {
                    res.Data = val;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = val;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("GetImportMasterItem")]
        public async Task<IActionResult> GetImportMasterItem(QueryModel<MasterItemV2> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.GetImportMasterItem(data.Data.IdItem, _conString);
                if (val == true)
                {
                    res.Data = val;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = val;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Insert Data";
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

        [HttpPost("GetImportHeader")]
        public async Task<IActionResult> GetImportHeader(QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportDataV2>> res = new ResultModel<List<ImportDataV2>>();
            List<ImportDataV2> Data = new List<ImportDataV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportHeader(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataV2 tmp = new ImportDataV2();
                        tmp.ImportHeader.Id = Convert.ToInt32(dt["Id"]);
                        tmp.ImportHeader.IdCode = dt["IdCode"].ToString();
                        tmp.ImportFile.Id = Convert.ToInt32(dt["IdFile"]);
                        tmp.ImportFile.FileName = dt["FileName"].ToString();
                        tmp.ImportFile.FilePath = dt["FilePath"].ToString();
                        tmp.ImportHeader.SiteName = dt["SiteName"].ToString();
                        tmp.ImportHeader.IdVendor = dt["IdVendor"].ToString();
                        tmp.ImportHeader.VendorName = dt["VendorName"].ToString();
                        tmp.ImportHeader.PlanETA = dt["PlanETA"].ToString();
                        tmp.ImportHeader.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.ImportHeader.StatusName = dt["StatusName"].ToString();

                        Data.Add(tmp);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportHeaderTotalRow")]
        public async Task<IActionResult> GetImportHeaderTotalRow(QueryModel<ImportDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportHeaderTotalRow(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportHeaderById")]
        public async Task<IActionResult> GetImportHeaderById(QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();
            ImportHeaderV2 Data = new ImportHeaderV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportHeaderById(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderV2 tmp = new ImportHeaderV2();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdVendor = dt["IdVendor"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.IdSite = dt["IdSite"].ToString();
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.PlanETA = dt["PlanETA"].ToString();
                        tmp.DP = DateTime.TryParse(dt["PlanETA"].ToString(), out DateTime parsedDP) ? parsedDP : DateTime.MinValue;
                        tmp.Payment = DateTime.TryParse(dt["Payment"].ToString(), out DateTime parsedPayment) ? parsedPayment : DateTime.MinValue;
                        Data = tmp;

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportHeaderByIdCode")]
        public async Task<IActionResult> GetImportHeaderByIdCode(QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();
            ImportHeaderV2 Data = new ImportHeaderV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportHeaderByIdCode(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderV2 tmp = new ImportHeaderV2();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdVendor = dt["IdVendor"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.IdSite = dt["IdSite"].ToString();
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.PlanETA = dt["PlanETA"].ToString();
                        tmp.DP = DateTime.TryParse(dt["PlanETA"].ToString(), out DateTime parsedDP) ? parsedDP : DateTime.MinValue;
                        tmp.Payment = DateTime.TryParse(dt["Payment"].ToString(), out DateTime parsedPayment) ? parsedPayment : DateTime.MinValue;
                        Data = tmp;

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportHeaderTracking")]
        public async Task<IActionResult> GetImportHeaderTracking(QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportTrackingV2>> res = new ResultModel<List<ImportTrackingV2>>();
            List<ImportTrackingV2> Data = new List<ImportTrackingV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportHeaderTracking(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTrackingV2 tmp = new ImportTrackingV2();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.remark = dt["remark"].ToString();
                        tmp.ProcessDate = Convert.ToDateTime(dt["AuditDateTime"]);
                        tmp.ProcessBy = dt["AuditUsername"].ToString();

                        Data.Add(tmp);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportDetail")]
        public async Task<IActionResult> GetImportDetail(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            ImportDataV2 Data = new ImportDataV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportDetail(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderV2 tmp = new ImportHeaderV2();
                        tmp.Id = Convert.ToInt32(dt["IdImportHeader"].ToString());
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = dt["IdSite"].ToString();
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.PlanETA = dt["PlanETA"].ToString();

                        ImportDetailV2 tmpDetail = new ImportDetailV2();
                        tmpDetail.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmpDetail.IdCategory = dt["IdCategory"].ToString();
                        tmpDetail.CategoryName = dt["CategoryName"].ToString();
                        tmpDetail.IdItem = dt["IdItem"].ToString();
                        tmpDetail.ItemName = dt["ItemName"].ToString();
                        tmpDetail.ItemMasterBrand = dt["ItemMasterBrand"].ToString();
                        tmpDetail.UOM = dt["UOM"].ToString();
                        tmpDetail.Qty = Convert.ToDecimal(dt["Qty"].ToString());
                        tmpDetail.QtyRevisi = Convert.ToDecimal(dt["QtyRevisi"].ToString());
                        tmpDetail.IdStatus = Convert.ToInt32(dt["IdStatusDetail"].ToString());
                        tmpDetail.StatusName = dt["StatusNameDetail"].ToString();

                        Data.ImportHeader = tmp;
                        Data.ImportDetail.Add(tmpDetail);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportDetailByIdCode")]
        public async Task<IActionResult> GetImportDetailByIdCode(QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();
            ImportDataV2 Data = new ImportDataV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportDetailByIdCode(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderV2 tmp = new ImportHeaderV2();
                        tmp.Id = Convert.ToInt32(dt["IdImportPIHeader"].ToString());
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.IdSite = dt["IdSite"].ToString();
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.PlanETA = dt["PlanETA"].ToString();
                        tmp.IdVendor = dt["IdVendor"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();

                        ImportDetailV2 tmpDetail = new ImportDetailV2();
                        tmpDetail.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmpDetail.IdCategory = dt["IdCategory"].ToString();
                        tmpDetail.CategoryName = dt["CategoryName"].ToString();
                        tmpDetail.IdItem = dt["IdItem"].ToString();
                        tmpDetail.ItemName = dt["ItemName"].ToString();
                        tmpDetail.ItemMasterBrand = dt["ItemMasterBrand"].ToString();
                        tmpDetail.UOM = dt["UOM"].ToString();
                        tmpDetail.Qty = Convert.ToDecimal(dt["Qty"].ToString());
                        tmpDetail.IdStatus = Convert.ToInt32(dt["IdStatusDetail"].ToString());
                        tmpDetail.StatusName = dt["StatusNameDetail"].ToString();

                        Data.ImportHeader = tmp;
                        Data.ImportDetail.Add(tmpDetail);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIContainer")]
        public async Task<IActionResult> GetImportPIContainer(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<ImportPIContainerV2> res = new ResultModel<ImportPIContainerV2>();
            ImportPIContainerV2 Data = new ImportPIContainerV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIContainer(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIContainerV2 tmp = new ImportPIContainerV2();
                        tmp.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"].ToString());
                        tmp.Sizes = Convert.ToInt32(dt["Sizes"].ToString());
                        tmp.Total = Convert.ToInt32(dt["Total"].ToString());
                        tmp.Type = dt["Type"].ToString();

                        Data = tmp;
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIDetail")]
        public async Task<IActionResult> GetImportPIDetail(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<List<ImportPIDetailV2>> res = new ResultModel<List<ImportPIDetailV2>>();
            List<ImportPIDetailV2> Data = new List<ImportPIDetailV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIDetail(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIDetailV2 tmp = new ImportPIDetailV2();
                        tmp.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"].ToString());
                        tmp.IdItem = dt["IdItem"]?.ToString() ?? tmp.IdItem;
                        tmp.ItemName = dt["ItemName"]?.ToString() ?? tmp.ItemName;
                        tmp.Size = dt["Size"].ToString();
                        tmp.UOM = dt["UOM"].ToString();
                        tmp.HSCode = dt["HSCode"].ToString();
                        tmp.UnitPrice = decimal.TryParse(dt["UnitPrice"].ToString(), out decimal unitPrice) ? unitPrice : tmp.UnitPrice;
                        tmp.CartonBox = decimal.TryParse(dt["CartonBox"].ToString(), out decimal cartonBox) ? cartonBox : tmp.CartonBox;
                        tmp.PcsBox = decimal.TryParse(dt["PcsBox"].ToString(), out decimal pcsBox) ? pcsBox : tmp.PcsBox;
                        tmp.SqmBox = decimal.TryParse(dt["SqmBox"].ToString(), out decimal sqmBox) ? sqmBox : tmp.SqmBox;
                        tmp.Qty = decimal.TryParse(dt["Qty"].ToString(), out decimal qty) ? qty : tmp.Qty;
                        tmp.NetWeight = decimal.TryParse(dt["NetWeight"].ToString(), out decimal netWeight) ? netWeight : tmp.NetWeight;
                        tmp.GrossWeight = decimal.TryParse(dt["GrossWeight"].ToString(), out decimal grossWeight) ? grossWeight : tmp.GrossWeight;
                        tmp.TotalNetWeight = decimal.TryParse(dt["TotalNetWeight"].ToString(), out decimal totalNetWeight) ? totalNetWeight : tmp.TotalNetWeight;
                        tmp.TotalGrossWeight = decimal.TryParse(dt["TotalGrossWeight"].ToString(), out decimal totalGrossWeight) ? totalGrossWeight : tmp.TotalGrossWeight;
                        tmp.TotalPcs = decimal.TryParse(dt["TotalPcs"].ToString(), out decimal totalPcs) ? totalPcs : tmp.TotalPcs;
                        tmp.TotalSqm = decimal.TryParse(dt["TotalSqm"].ToString(), out decimal totalSqm) ? totalSqm : tmp.TotalSqm;
                        tmp.Amount = decimal.TryParse(dt["Amount"].ToString(), out decimal amount) ? amount : tmp.Amount;

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeader")]
        public async Task<IActionResult> GetImportPIHeader(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();
            List<ImportPIDataV2> Data = new List<ImportPIDataV2>();
            DataTable HeaderData = new DataTable();
            DataTable HeaderDataHeader = new DataTable();
            DataTable ETD = new DataTable();
            DataTable ETA = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeader(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIDataV2 tmp = new ImportPIDataV2();
                        tmp = new ImportPIDataV2();
                        tmp.ImportPIHeader.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmp.ImportPIHeader.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.ImportPIHeader.Type = dt["Type"] != DBNull.Value ? Convert.ToInt32(dt["Type"].ToString()) : 0;
                        tmp.ImportPIHeader.IdCurrency = dt["IdCurrency"] != DBNull.Value ? Convert.ToInt32(dt["IdCurrency"].ToString()) : 0;
                        tmp.ImportPIHeader.InvoiceNumber = dt["InvoiceNumber"] != DBNull.Value ? dt["InvoiceNumber"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.ImportPIHeader.InvoiceDate = dt["InvoiceDate"] != DBNull.Value ? dt["InvoiceDate"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.ImportPIHeader.IdCode = dt["IdCode"].ToString();
                        tmp.ImportPIHeader.IdVendor = dt["IdVendor"].ToString();
                        tmp.ImportPIHeader.VendorName = dt["VendorName"].ToString();
                        tmp.ImportPIHeader.IdSite = dt["IdSite"].ToString();
                        tmp.ImportPIHeader.SiteName = dt["SiteName"].ToString();
                        tmp.ImportPIHeader.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.ImportPIHeader.PlanETA = dt["PlanETA"] != DBNull.Value ? dt["PlanETA"]?.ToString() ?? string.Empty : string.Empty;

                        ImportPIDetailV2 tmp7 = new ImportPIDetailV2();
                        tmp7.CategoryName = dt["CategoryName"].ToString();
                        tmp.ImportPIDetail.Add(tmp7);

                        ImportPIHeaderETDV2 tmp8 = new ImportPIHeaderETDV2();
                        tmp8.IdImportPIHeader = tmp.ImportPIHeader.Id;
                        ETD = ImportTrackingService.GetImportPIHeaderETD(_conString, tmp8);
                        foreach (DataRow etdRow in ETD.Rows)
                        {
                            ImportPIHeaderETDV2 DataDetail = new ImportPIHeaderETDV2();

                            DataDetail.Id = etdRow["Id"] != DBNull.Value ? Convert.ToInt32(etdRow["Id"].ToString()) : 0;
                            DataDetail.IdImportPIHeader = etdRow["IdImportPIHeader"] != DBNull.Value ? Convert.ToInt32(etdRow["IdImportPIHeader"].ToString()) : 0;
                            DataDetail.ValueDate = etdRow["ValueDate"] != DBNull.Value ? Convert.ToDateTime(etdRow["ValueDate"].ToString()) : DateTime.MinValue;
                            DataDetail.AuditUsername = etdRow["AuditUsername"] != DBNull.Value ? etdRow["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.AuditDateTime = etdRow["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(etdRow["AuditDateTime"].ToString()) : DateTime.MinValue;
                            tmp.ImportPIHeaderETD.Add(DataDetail);
                        }

                        ImportPIHeaderETDV2 tmp9 = new ImportPIHeaderETDV2();
                        tmp9.IdImportPIHeader = tmp.ImportPIHeader.Id;
                        ETA = ImportTrackingService.GetImportPIHeaderETA(_conString, tmp9);
                        foreach (DataRow etaRow in ETA.Rows)
                        {
                            ImportPIHeaderETDV2 DataDetail = new ImportPIHeaderETDV2();

                            DataDetail.Id = etaRow["Id"] != DBNull.Value ? Convert.ToInt32(etaRow["Id"].ToString()) : 0;
                            DataDetail.IdImportPIHeader = etaRow["IdImportPIHeader"] != DBNull.Value ? Convert.ToInt32(etaRow["IdImportPIHeader"].ToString()) : 0;
                            DataDetail.ValueDate = etaRow["ValueDate"] != DBNull.Value ? Convert.ToDateTime(etaRow["ValueDate"].ToString()) : DateTime.MinValue;
                            DataDetail.AuditUsername = etaRow["AuditUsername"] != DBNull.Value ? etaRow["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.AuditDateTime = etaRow["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(etaRow["AuditDateTime"].ToString()) : DateTime.MinValue;

                            tmp.ImportPIHeaderETA.Add(DataDetail);
                        }

                        Data.Add(tmp);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeaderTotalRow")]
        public async Task<IActionResult> GetImportPIHeaderTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderTotalRow(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeaderById")]
        public async Task<IActionResult> GetImportPIHeaderById(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();
            ImportPIDataV2 Data = new ImportPIDataV2();

            DataTable HeaderData = new DataTable();
            DataTable Detail = new DataTable();
            DataTable Total = new DataTable();
            DataTable Remark = new DataTable();
            DataTable Seller = new DataTable();
            DataTable Container = new DataTable();
            DataTable File = new DataTable();
            DataTable Header = new DataTable();
            DataTable ETD = new DataTable();
            DataTable ETA = new DataTable();
            DataTable Suggest = new DataTable();
            DataTable Analisa = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderById(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {

                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIHeaderV2 tmp = new ImportPIHeaderV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString() ?? string.Empty;
                        tmp.IdVendor = dt["IdVendor"].ToString() ?? string.Empty;
                        tmp.VendorName = dt["VendorName"].ToString() ?? string.Empty;
                        tmp.IdSite = dt["IdSite"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.Type = dt["Type"] != DBNull.Value ? Convert.ToInt32(dt["Type"].ToString()) : 0;
                        tmp.IdCurrency = dt["IdCurrency"] != DBNull.Value ? Convert.ToInt32(dt["IdCurrency"].ToString()) : 0;
                        tmp.InvoiceNumber = dt["InvoiceNumber"] != DBNull.Value ? dt["InvoiceNumber"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.InvoiceDate = dt["InvoiceDate"] != DBNull.Value ? dt["InvoiceDate"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.SellerTelp = dt["SellerTelp"] != DBNull.Value ? dt["SellerTelp"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.SellerSalesPerson = dt["SellerSalesPerson"] != DBNull.Value ? dt["SellerSalesPerson"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.DP = dt["DP"] != DBNull.Value ? Convert.ToDateTime(dt["DP"]) : DateTime.MinValue;
                        tmp.Payment = dt["Payment"] != DBNull.Value ? Convert.ToDateTime(dt["Payment"]) : DateTime.MinValue;
                        tmp.PlanETA = dt["PlanETA"] != DBNull.Value ? dt["PlanETA"]?.ToString() ?? string.Empty : string.Empty;


                        Data.ImportPIHeader = tmp;
                    }

                    List<Task> tasks = new List<Task>();

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIDetailV2 tmp2 = new ImportPIDetailV2();
                        tmp2.IdImportPIHeader = data.Data.Id;
                        Detail = ImportTrackingService.GetImportPIDetail(_conString, tmp2);
                        foreach (DataRow dt in Detail.Rows)
                        {
                            ImportPIDetailV2 DataDetail = new ImportPIDetailV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.IdItem = dt["IdItem"].ToString();
                            DataDetail.ItemName = dt["ItemName"].ToString();
                            DataDetail.Size = dt["Size"] != DBNull.Value ? dt["Size"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.UOM = dt["UOM"] != DBNull.Value ? dt["UOM"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.HSCode = dt["HSCode"] != DBNull.Value ? dt["HSCode"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.UnitPrice = dt["UnitPrice"] != DBNull.Value ? Convert.ToDecimal(dt["UnitPrice"].ToString()) : 0;
                            DataDetail.CartonBox = dt["CartonBox"] != DBNull.Value ? Convert.ToDecimal(dt["CartonBox"].ToString()) : 0;
                            DataDetail.PcsBox = dt["PcsBox"] != DBNull.Value ? Convert.ToDecimal(dt["PcsBox"].ToString()) : 0;
                            DataDetail.SqmBox = dt["SqmBox"] != DBNull.Value ? Convert.ToDecimal(dt["SqmBox"].ToString()) : 0;
                            DataDetail.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"].ToString()) : 0;
                            DataDetail.NetWeight = dt["NetWeight"] != DBNull.Value ? Convert.ToDecimal(dt["NetWeight"].ToString()) : 0;
                            DataDetail.GrossWeight = dt["GrossWeight"] != DBNull.Value ? Convert.ToDecimal(dt["GrossWeight"].ToString()) : 0;
                            DataDetail.TotalNetWeight = dt["TotalNetWeight"] != DBNull.Value ? Convert.ToDecimal(dt["TotalNetWeight"].ToString()) : 0;
                            DataDetail.TotalGrossWeight = dt["TotalGrossWeight"] != DBNull.Value ? Convert.ToDecimal(dt["TotalGrossWeight"].ToString()) : 0;
                            DataDetail.TotalPcs = dt["TotalPcs"] != DBNull.Value ? Convert.ToDecimal(dt["TotalPcs"].ToString()) : 0;
                            DataDetail.TotalSqm = dt["TotalSqm"] != DBNull.Value ? Convert.ToDecimal(dt["TotalSqm"].ToString()) : 0;
                            DataDetail.Amount = dt["Amount"] != DBNull.Value ? Convert.ToDecimal(dt["Amount"].ToString()) : 0;
                            DataDetail.IdCategory = dt["IdCategory"] != DBNull.Value ? dt["IdCategory"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.CategoryName = dt["CategoryName"] != DBNull.Value ? dt["CategoryName"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.ItemMasterBrand = dt["ItemMasterBrand"] != DBNull.Value ? dt["ItemMasterBrand"]?.ToString() ?? string.Empty : string.Empty;
                            Data.ImportPIDetail.Add(DataDetail);
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIOtherCostV2 tmpOtherCost = new ImportPIOtherCostV2();
                        tmpOtherCost.IdImportPIHeader = data.Data.Id;
                        Detail = ImportTrackingService.GetImportPIOtherCost(_conString, tmpOtherCost);
                        foreach (DataRow dt in Detail.Rows)
                        {
                            ImportPIOtherCostV2 DataDetail = new ImportPIOtherCostV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.ValueName = dt["ValueName"] != DBNull.Value ? dt["ValueName"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.ValueCost = dt["ValueCost"] != DBNull.Value ? Convert.ToDecimal(dt["ValueCost"].ToString()) : 0;
                            DataDetail.PrintTotalPIAmount = dt["PrintTotalPIAmount"] != DBNull.Value ? Convert.ToBoolean(dt["PrintTotalPIAmount"].ToString()) : false;
                            DataDetail.PrintText = dt["PrintText"] != DBNull.Value ? dt["PrintText"]?.ToString() ?? string.Empty : string.Empty;
                            Data.ImportPIOtherCost.Add(DataDetail);
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIHeaderTotalV2 tmpOtherTotal = new ImportPIHeaderTotalV2();
                        tmpOtherTotal.IdImportPIHeader = data.Data.Id;
                        Total = ImportTrackingService.GetImportPIHeaderTotal(_conString, tmpOtherTotal);
                        foreach (DataRow dt in Total.Rows)
                        {
                            ImportPIHeaderTotalV2 DataDetail = new ImportPIHeaderTotalV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.SumUOM = dt["SumUOM"] != DBNull.Value ? Convert.ToDecimal(dt["SumUOM"].ToString()) : 0;
                            DataDetail.SumQty = dt["SumQty"] != DBNull.Value ? Convert.ToDecimal(dt["SumQty"].ToString()) : 0;
                            DataDetail.SumSize = dt["SumSize"] != DBNull.Value ? Convert.ToDecimal(dt["SumSize"].ToString()) : 0;
                            DataDetail.SumUnitPrice = dt["SumUnitPrice"] != DBNull.Value ? Convert.ToDecimal(dt["SumUnitPrice"].ToString()) : 0;
                            DataDetail.SumPcsBox = dt["SumPcsBox"] != DBNull.Value ? Convert.ToDecimal(dt["SumPcsBox"].ToString()) : 0;
                            DataDetail.SumSqmBox = dt["SumSqmBox"] != DBNull.Value ? Convert.ToDecimal(dt["SumSqmBox"].ToString()) : 0;
                            DataDetail.SumBox = dt["SumBox"] != DBNull.Value ? Convert.ToDecimal(dt["SumBox"].ToString()) : 0;
                            DataDetail.SumNetWeight = dt["SumNetWeight"] != DBNull.Value ? Convert.ToDecimal(dt["SumNetWeight"].ToString()) : 0;
                            DataDetail.SumGrossWeight = dt["SumGrossWeight"] != DBNull.Value ? Convert.ToDecimal(dt["SumGrossWeight"].ToString()) : 0;
                            DataDetail.SumTotalPcs = dt["SumTotalPcs"] != DBNull.Value ? Convert.ToDecimal(dt["SumTotalPcs"].ToString()) : 0;
                            DataDetail.SumTotalSqm = dt["SumTotalSqm"] != DBNull.Value ? Convert.ToDecimal(dt["SumTotalSqm"].ToString()) : 0;
                            DataDetail.SumTotalNetWeight = dt["SumTotalNetWeight"] != DBNull.Value ? Convert.ToDecimal(dt["SumTotalNetWeight"].ToString()) : 0;
                            DataDetail.SumTotalGrossWeight = dt["SumTotalGrossWeight"] != DBNull.Value ? Convert.ToDecimal(dt["SumTotalGrossWeight"].ToString()) : 0;
                            DataDetail.SumTotalAmount = dt["SumTotalAmount"] != DBNull.Value ? Convert.ToDecimal(dt["SumTotalAmount"].ToString()) : 0;
                            DataDetail.SumGrandTotal = dt["SumGrandTotal"] != DBNull.Value ? Convert.ToDecimal(dt["SumGrandTotal"].ToString()) : 0;
                            Data.ImportPIHeaderTotal = DataDetail;
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIRemarksV2 tmp3 = new ImportPIRemarksV2();
                        tmp3.IdImportPIHeader = data.Data.Id;
                        Remark = ImportTrackingService.GetImportPIRemarks(_conString, tmp3);
                        foreach (DataRow dt in Remark.Rows)
                        {
                            ImportPIRemarksV2 DataDetail = new ImportPIRemarksV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.Incoterm = dt["Incoterm"] != DBNull.Value ? dt["Incoterm"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.TermOfPayment = dt["TermOfPayment"] != DBNull.Value ? dt["TermOfPayment"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.PortOfLoading = dt["PortOfLoading"] != DBNull.Value ? dt["PortOfLoading"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.Destination = dt["Destination"] != DBNull.Value ? dt["Destination"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.DeliveryTime = dt["DeliveryTime"] != DBNull.Value ? dt["DeliveryTime"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.PartialShipment = dt["PartialShipment"] != DBNull.Value ? dt["PartialShipment"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.Transhipment = dt["Transhipment"] != DBNull.Value ? dt["Transhipment"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.BrandMarks = dt["BrandMarks"] != DBNull.Value ? dt["BrandMarks"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.EBSCIC = dt["EBSCIC"] != DBNull.Value ? dt["EBSCIC"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.Notes = dt["Notes"] != DBNull.Value ? dt["Notes"]?.ToString() ?? string.Empty : string.Empty;
                            Data.ImportPIRemarks = DataDetail;
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPISellerBankV2 tmp4 = new ImportPISellerBankV2();
                        tmp4.IdImportPIHeader = data.Data.Id;
                        Seller = ImportTrackingService.GetImportPISellerBank(_conString, tmp4);
                        foreach (DataRow dt in Seller.Rows)
                        {
                            ImportPISellerBankV2 DataDetail = new ImportPISellerBankV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.Beneficiary = dt["Beneficiary"] != DBNull.Value ? dt["Beneficiary"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.Address = dt["Address"] != DBNull.Value ? dt["Address"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.Bank = dt["Bank"] != DBNull.Value ? dt["Bank"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.BankAddress = dt["BankAddress"] != DBNull.Value ? dt["BankAddress"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.BillTo = dt["BillTo"] != DBNull.Value ? dt["BillTo"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.AccountNo = dt["AccountNo"] != DBNull.Value ? dt["AccountNo"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.SwiftCode = dt["SwiftCode"] != DBNull.Value ? dt["SwiftCode"]?.ToString() ?? string.Empty : string.Empty;
                            Data.ImportPISellerBank = DataDetail;
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIContainerV2 tmp5 = new ImportPIContainerV2();
                        tmp5.IdImportPIHeader = data.Data.Id;
                        Container = ImportTrackingService.GetImportPIContainer(_conString, tmp5);
                        foreach (DataRow dt in Container.Rows)
                        {
                            ImportPIContainerV2 DataDetail = new ImportPIContainerV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.Sizes = dt["Sizes"] != DBNull.Value ? Convert.ToInt32(dt["Sizes"].ToString()) : 0;
                            DataDetail.Total = dt["Total"] != DBNull.Value ? Convert.ToInt32(dt["Total"].ToString()) : 0;
                            DataDetail.Type = dt["Type"] != DBNull.Value ? dt["Type"]?.ToString() ?? string.Empty : string.Empty;
                            Data.ImportPIContainer.Add(DataDetail);
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIHeaderFileV2 tmp6 = new ImportPIHeaderFileV2();
                        tmp6.IdImportPIHeader = data.Data.Id;
                        File = ImportTrackingService.GetImportPIHeaderFile(_conString, tmp6);
                        foreach (DataRow dt in File.Rows)
                        {
                            ImportPIHeaderFileV2 DataDetail = new ImportPIHeaderFileV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.FileName = dt["FileName"].ToString();
                            DataDetail.FileType = dt["FileType"].ToString();
                            DataDetail.FilePath = dt["FilePath"].ToString();
                            Data.ImportPIHeaderFile = DataDetail;
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIHeaderETDV2 tmp8 = new ImportPIHeaderETDV2();
                        tmp8.IdImportPIHeader = Data.ImportPIHeader.Id;
                        ETD = ImportTrackingService.GetImportPIHeaderETD(_conString, tmp8);
                        foreach (DataRow dt in ETD.Rows)
                        {
                            ImportPIHeaderETDV2 DataDetail = new ImportPIHeaderETDV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.ValueDate = Convert.ToDateTime(dt["ValueDate"]);
                            DataDetail.AuditUsername = dt["AuditUsername"].ToString();
                            DataDetail.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                            Data.ImportPIHeaderETD.Add(DataDetail);
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIHeaderETDV2 tmp9 = new ImportPIHeaderETDV2();
                        tmp9.IdImportPIHeader = Data.ImportPIHeader.Id;
                        ETA = ImportTrackingService.GetImportPIHeaderETA(_conString, tmp9);
                        foreach (DataRow dt in ETA.Rows)
                        {
                            ImportPIHeaderETDV2 DataDetail = new ImportPIHeaderETDV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.ValueDate = Convert.ToDateTime(dt["ValueDate"]);
                            DataDetail.AuditUsername = dt["AuditUsername"].ToString();
                            DataDetail.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                            Data.ImportPIHeaderETA.Add(DataDetail);
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIHeaderFileV2 tmp10 = new ImportPIHeaderFileV2();
                        tmp10.IdImportPIHeader = data.Data.Id;
                        Suggest = ImportTrackingService.GetImportSuggestFile(_conString, tmp10);
                        foreach (DataRow dt in Suggest.Rows)
                        {
                            ImportPIHeaderFileV2 DataDetail = new ImportPIHeaderFileV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.FileName = dt["FileName"].ToString();
                            DataDetail.FileType = dt["FileType"].ToString();
                            DataDetail.FilePath = dt["FilePath"].ToString();
                            Data.ImportSuggestFile = DataDetail;
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPIHeaderFileV2 tmp11 = new ImportPIHeaderFileV2();
                        tmp11.IdImportPIHeader = data.Data.Id;
                        Analisa = ImportTrackingService.GetImportAnalisaFile(_conString, tmp11);
                        foreach (DataRow dt in Analisa.Rows)
                        {
                            ImportPIHeaderFileV2 DataDetail = new ImportPIHeaderFileV2();

                            DataDetail.Id = Convert.ToInt32(dt["Id"]);
                            DataDetail.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                            DataDetail.FileName = dt["FileName"].ToString();
                            DataDetail.FileType = dt["FileType"].ToString();
                            DataDetail.FilePath = dt["FilePath"].ToString();
                            Data.ImportAnalisaFile.Add(DataDetail);
                        }
                    }));


                    await Task.WhenAll(tasks);


                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeaderFile")]
        public async Task<IActionResult> GetImportPIHeaderFile(QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<ImportPIHeaderFileV2> res = new ResultModel<ImportPIHeaderFileV2>();
            ImportPIHeaderFileV2 Data = new ImportPIHeaderFileV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderFile(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIHeaderFileV2 tmp = new ImportPIHeaderFileV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.FileName = dt["FileName"].ToString();
                        tmp.FileType = dt["FileType"].ToString();
                        tmp.FilePath = dt["FilePath"].ToString();
                        tmp.Extension = dt["Extension"].ToString();
                        tmp.Size = Convert.ToInt32(dt["Size"]);

                        Data = tmp;
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeaderTracking")]
        public async Task<IActionResult> GetImportPIHeaderTracking(QueryModel<ImportPIHeaderTrackingV2> data)
        {
            ResultModel<List<ImportPIHeaderTrackingV2>> res = new ResultModel<List<ImportPIHeaderTrackingV2>>();
            List<ImportPIHeaderTrackingV2> Data = new List<ImportPIHeaderTrackingV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderTracking(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIHeaderTrackingV2 tmp = new ImportPIHeaderTrackingV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.Remark = dt["Remark"].ToString();
                        tmp.AuditUsername = dt["AuditUsername"].ToString();
                        tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"].ToString());

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIRemarks")]
        public async Task<IActionResult> GetImportPIRemarks(QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<ImportPIRemarksV2> res = new ResultModel<ImportPIRemarksV2>();
            ImportPIRemarksV2 Data = new ImportPIRemarksV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIRemarks(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIRemarksV2 tmp = new ImportPIRemarksV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.Incoterm = dt["Incoterm"].ToString();
                        tmp.TermOfPayment = dt["TermOfPayment"].ToString();
                        tmp.PortOfLoading = dt["PortOfLoading"].ToString();
                        tmp.Destination = dt["Destination"].ToString();
                        tmp.DeliveryTime = dt["DeliveryTime"].ToString();
                        tmp.PartialShipment = dt["PartialShipment"].ToString();
                        tmp.Transhipment = dt["Transhipment"].ToString();
                        tmp.BrandMarks = dt["BrandMarks"].ToString();
                        tmp.EBSCIC = dt["EBSCIC"].ToString();

                        Data = tmp;
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPISellerBank")]
        public async Task<IActionResult> GetImportPISellerBank(QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<ImportPISellerBankV2> res = new ResultModel<ImportPISellerBankV2>();
            ImportPISellerBankV2 Data = new ImportPISellerBankV2();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPISellerBank(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPISellerBankV2 tmp = new ImportPISellerBankV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.Beneficiary = dt["Beneficiary"].ToString();
                        tmp.Address = dt["Address"].ToString();
                        tmp.Bank = dt["Bank"].ToString();
                        tmp.BankAddress = dt["BankAddress"].ToString();
                        tmp.BillTo = dt["BillTo"].ToString();
                        tmp.AccountNo = dt["AccountNo"].ToString();
                        tmp.SwiftCode = dt["SwiftCode"].ToString();

                        Data = tmp;
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterCurrency")]
        public async Task<IActionResult> GetImportMasterCurrency()
        {
            ResultModel<List<ImportMasterCurrencyV2>> res = new ResultModel<List<ImportMasterCurrencyV2>>();
            List<ImportMasterCurrencyV2> Data = new List<ImportMasterCurrencyV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterCurrency(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterCurrencyV2 tmp = new ImportMasterCurrencyV2();

                        tmp.IdCurrency = Convert.ToInt32(dt["IdCurrency"]);
                        tmp.CurrencyName = dt["CurrencyName"].ToString();
                        tmp.Kurs = Convert.ToDecimal(dt["Kurs"].ToString());

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterStatus")]
        public async Task<IActionResult> GetImportMasterStatus()
        {
            ResultModel<List<ImportMasterStatusV2>> res = new ResultModel<List<ImportMasterStatusV2>>();
            List<ImportMasterStatusV2> Data = new List<ImportMasterStatusV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterStatus(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterStatusV2 tmp = new ImportMasterStatusV2();

                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.Description = dt["Description"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportMasterCost")]
        public async Task<IActionResult> GetImportMasterCost(QueryModel<MasterCostV2> data)
        {
            ResultModel<List<MasterCostV2>> res = new ResultModel<List<MasterCostV2>>();
            List<MasterCostV2> Data = new List<MasterCostV2>();

            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterCost(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        MasterCostV2 tmp = new MasterCostV2();

                        tmp.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmp.IdArea = Convert.ToInt32(dt["IdArea"].ToString());
                        tmp.IdCurrency = Convert.ToInt32(dt["IdCurrency"].ToString());
                        tmp.TypeContainer = Convert.ToInt32(dt["TypeContainer"].ToString());
                        tmp.CostName = dt["CostName"].ToString();
                        tmp.CostValue = Convert.ToDecimal(dt["CostValue"].ToString());

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPOHeaderByIdPI")]
        public async Task<IActionResult> GetImportPOHeaderByIdPI(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<List<ImportPOHeaderV2>> res = new ResultModel<List<ImportPOHeaderV2>>();
            List<ImportPOHeaderV2> Data = new List<ImportPOHeaderV2>();

            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPOHeaderByIdPI(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPOHeaderV2 tmp = new ImportPOHeaderV2();

                        tmp.Id = dt["Id"].ToString();
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.DocumentNo = dt["DocumentNo"].ToString();
                        tmp.Store = dt["Store"].ToString();
                        tmp.CategoryCode = dt["CategoryCode"].ToString();
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPOHeaderById")]
        public async Task<IActionResult> GetImportPOHeaderById(QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<ImportPODataV2> res = new ResultModel<ImportPODataV2>();
            ImportPODataV2 Data = new ImportPODataV2();

            DataTable HeaderData = new DataTable();
            DataTable Detail = new DataTable();
            DataTable ImportPOSourceOtherInformation = new DataTable();
            DataTable ImportPOCost = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPOHeaderById(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPOHeaderV2 tmp = new ImportPOHeaderV2();

                        tmp.Id = dt["Id"].ToString();
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.DocumentNo = dt["DocumentNo"].ToString();
                        tmp.Store = dt["Store"].ToString();
                        tmp.SourceofSupplied = dt["SourceofSupplied"].ToString();
                        tmp.CategoryCode = dt["CategoryCode"].ToString();
                        tmp.Notes = dt["Notes"].ToString();

                        Data.ImportPOHeader = tmp;
                    }


                    List<Task> tasks = new List<Task>();

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPOHeaderV2 tmp2 = new ImportPOHeaderV2();
                        tmp2.Id = data.Data.Id;
                        Detail = ImportTrackingService.GetImportPODetailById(_conString, tmp2);
                        foreach (DataRow dt in Detail.Rows)
                        {
                            ImportPODetailV2 DataDetail = new ImportPODetailV2();

                            DataDetail.LineNo = Convert.ToInt32(dt["LineNo"]);
                            DataDetail.LineType = Convert.ToInt32(dt["LineType"]);
                            DataDetail.Id = dt["Id"].ToString();
                            DataDetail.ItemNo = dt["ItemNo"].ToString();
                            DataDetail.Quantity = Convert.ToDecimal(dt["Quantity"].ToString());
                            DataDetail.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString();
                            DataDetail.Price = dt["Price"] != DBNull.Value ? Convert.ToDecimal(dt["Price"].ToString()) : 0;
                            DataDetail.Description = dt["Description"].ToString();
                            DataDetail.ExcludePrint = Convert.ToBoolean(dt["ExcludePrint"]);

                            Data.ImportPODetail.Add(DataDetail);
                        }
                    }));

                    tasks.Add(Task.Run(() =>
                    {
                        ImportPOHeaderV2 tmp4 = new ImportPOHeaderV2();
                        tmp4.Id = data.Data.Id;
                        ImportPOSourceOtherInformation = ImportTrackingService.GetImportPOSourceOtherInformationById(_conString, tmp4);
                        foreach (DataRow dt in ImportPOSourceOtherInformation.Rows)
                        {
                            ImportPOSourceOtherInformationV2 DataDetail = new ImportPOSourceOtherInformationV2();

                            DataDetail.Id = dt["Id"].ToString();
                            DataDetail.PaymentMethodCode = dt["PaymentMethodCode"] != DBNull.Value ? dt["PaymentMethodCode"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.CurrencyType = dt["CurrencyType"] != DBNull.Value ? Convert.ToInt32(dt["CurrencyType"].ToString()) : 0;
                            DataDetail.CurrencyValue = dt["CurrencyValue"] != DBNull.Value ? Convert.ToDecimal(dt["CurrencyValue"].ToString()) : 0;
                            DataDetail.ProformaInvoice = dt["ProformaInvoice"] != DBNull.Value ? dt["ProformaInvoice"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.PaymentMethodDescription = dt["PaymentMethodDescription"] != DBNull.Value ? dt["PaymentMethodDescription"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.PortId = dt["PortId"] != DBNull.Value ? dt["PortId"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.TotalParty = dt["TotalParty"] != DBNull.Value ? dt["TotalParty"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.DeliveryTime = dt["DeliveryTime"] != DBNull.Value ? dt["DeliveryTime"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.IncoTerm = dt["IncoTerm"] != DBNull.Value ? dt["IncoTerm"]?.ToString() ?? string.Empty : string.Empty;

                            Data.ImportPOSourceOtherInformation = DataDetail;
                        }
                    }));

                    await Task.WhenAll(tasks);

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeaderETA")]
        public async Task<IActionResult> GetImportPIHeaderETA(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();
            List<ImportPIHeaderETDV2> Data = new List<ImportPIHeaderETDV2>();

            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderETA(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIHeaderETDV2 tmp = new ImportPIHeaderETDV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.ValueDate = Convert.ToDateTime(dt["ValueDate"]);

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPIHeaderETD")]
        public async Task<IActionResult> GetImportPIHeaderETD(QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();
            List<ImportPIHeaderETDV2> Data = new List<ImportPIHeaderETDV2>();

            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderETD(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIHeaderETDV2 tmp = new ImportPIHeaderETDV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp.ValueDate = Convert.ToDateTime(dt["ValueDate"]);

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportPOOutstanding")]
        public async Task<IActionResult> GetImportPOOutstanding()
        {
            ResultModel<PurchaseHeaderRoot> res = new ResultModel<PurchaseHeaderRoot>();
            PurchaseHeaderRoot Data = new PurchaseHeaderRoot();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPOOutstanding(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        PurchaseHeader PurchaseHeader = new PurchaseHeader();
                        PurchaseHeader.No = dt["DocumentNo"].ToString();

                        Data.PurchaseHeader.Add(PurchaseHeader);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPOReceiving")]
        public async Task<IActionResult> GetImportPOReceiving(QueryModel<ImportPOReceivingV2> data)
        {
            ResultModel<List<ImportPOReceivingV2>> res = new ResultModel<List<ImportPOReceivingV2>>();
            List<ImportPOReceivingV2> Data = new List<ImportPOReceivingV2>();

            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPOReceiving(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPOReceivingV2 tmp = new ImportPOReceivingV2();

                        tmp.Identity = Convert.ToInt32(dt["Identity"]);
                        tmp.Id = dt["Id"].ToString();
                        tmp.No = dt["No"].ToString();
                        tmp.PostingDate = dt["PostingDate"].ToString();
                        tmp.Status = dt["Status"].ToString();
                        tmp.ReceivingNo = dt["ReceivingNo"].ToString();
                        tmp.ReceivingDate = dt["ReceivingDate"].ToString();
                        tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"].ToString());

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportPIExport")]
        public async Task<IActionResult> GetImportPIExport()
        {
            ResultModel<List<ImportPIExportV2>> res = new ResultModel<List<ImportPIExportV2>>();
            List<ImportPIExportV2> Data = new List<ImportPIExportV2>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIExport(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIExportV2 PurchaseHeader = new ImportPIExportV2();
                        PurchaseHeader.Id = dt["Id"] != DBNull.Value ? Convert.ToInt32(dt["Id"].ToString()) : 0;
                        PurchaseHeader.IdCode = dt["IdCode"] != DBNull.Value ? dt["IdCode"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SiteName = dt["SiteName"] != DBNull.Value ? dt["SiteName"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.VendorName = dt["VendorName"] != DBNull.Value ? dt["VendorName"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.PlanETA = dt["PlanETA"] != DBNull.Value ? dt["PlanETA"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"].ToString()) : 0;
                        PurchaseHeader.StatusName = dt["StatusName"] != DBNull.Value ? dt["StatusName"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.InvoiceNumber = dt["InvoiceNumber"] != DBNull.Value ? dt["InvoiceNumber"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.InvoiceDate = dt["InvoiceDate"] != DBNull.Value ? dt["InvoiceDate"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Incoterm = dt["Incoterm"] != DBNull.Value ? dt["Incoterm"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SizeContainer = dt["SizeContainer"] != DBNull.Value ? Convert.ToInt32(dt["SizeContainer"].ToString()) : 0;
                        PurchaseHeader.TotalContainer = dt["TotalContainer"] != DBNull.Value ? Convert.ToInt32(dt["TotalContainer"].ToString()) : 0;
                        PurchaseHeader.ContainerType = dt["ContainerType"] != DBNull.Value ? dt["ContainerType"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.EBSCIC = dt["EBSCIC"] != DBNull.Value ? dt["EBSCIC"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.DeliveryTime = dt["DeliveryTime"] != DBNull.Value ? dt["DeliveryTime"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.TermOfPayment = dt["TermOfPayment"] != DBNull.Value ? dt["TermOfPayment"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.PortOfLoading = dt["PortOfLoading"] != DBNull.Value ? dt["PortOfLoading"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Destination = dt["Destination"] != DBNull.Value ? dt["Destination"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.ETD = dt["ETD"] != DBNull.Value ? Convert.ToDateTime(dt["ETD"].ToString()) : null;
                        PurchaseHeader.ETA = dt["ETA"] != DBNull.Value ? Convert.ToDateTime(dt["ETA"].ToString()) : null;
                        PurchaseHeader.DP = dt["DP"] != DBNull.Value ? Convert.ToDateTime(dt["DP"].ToString()) : null;
                        PurchaseHeader.Payment = dt["Payment"] != DBNull.Value ? Convert.ToDateTime(dt["Payment"].ToString()) : null;
                        PurchaseHeader.StartDate = dt["StartDate"] != DBNull.Value ? Convert.ToDateTime(dt["StartDate"].ToString()) : null;
                        PurchaseHeader.LastDate = dt["LastDate"] != DBNull.Value ? Convert.ToDateTime(dt["LastDate"].ToString()) : null;
                        PurchaseHeader.TotalDays = dt["TotalDays"] != DBNull.Value ? Convert.ToInt32(dt["TotalDays"].ToString()) : 0;

                        Data.Add(PurchaseHeader);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterDestination")]
        public async Task<IActionResult> GetImportMasterDestination()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            List<ImportMasterDestinationV2> Data = new List<ImportMasterDestinationV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterDestination(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterDestinationV2 tmp = new ImportMasterDestinationV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.Value = dt["Value"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterIncoTerm")]
        public async Task<IActionResult> GetImportMasterIncoTerm()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            List<ImportMasterDestinationV2> Data = new List<ImportMasterDestinationV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterIncoTerm(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterDestinationV2 tmp = new ImportMasterDestinationV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.Value = dt["Value"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterLoading")]
        public async Task<IActionResult> GetImportMasterLoading()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            List<ImportMasterDestinationV2> Data = new List<ImportMasterDestinationV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterLoading(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterDestinationV2 tmp = new ImportMasterDestinationV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.Value = dt["Value"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterTOP")]
        public async Task<IActionResult> GetImportMasterTOP()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            List<ImportMasterDestinationV2> Data = new List<ImportMasterDestinationV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterTOP(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterDestinationV2 tmp = new ImportMasterDestinationV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.Value = dt["Value"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportMasterEBSCIC")]
        public async Task<IActionResult> GetImportMasterEBSCIC()
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();
            List<ImportMasterDestinationV2> Data = new List<ImportMasterDestinationV2>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportMasterEBSCIC(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMasterDestinationV2 tmp = new ImportMasterDestinationV2();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.Value = dt["Value"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportPIExportCost")]
        public async Task<IActionResult> GetImportPIExportCost()
        {
            ResultModel<List<ImportPIExportCostV2>> res = new ResultModel<List<ImportPIExportCostV2>>();
            List<ImportPIExportCostV2> Data = new List<ImportPIExportCostV2>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIExportCost(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIExportCostV2 PurchaseHeader = new ImportPIExportCostV2();

                        PurchaseHeader.IdCode = dt["IdCode"] != DBNull.Value ? dt["IdCode"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SiteName = dt["SiteName"] != DBNull.Value ? dt["SiteName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.VendorName = dt["VendorName"] != DBNull.Value ? dt["VendorName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.CategoryName = dt["CategoryName"] != DBNull.Value ? dt["CategoryName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.MasterBrand = dt["MasterBrand"] != DBNull.Value ? dt["MasterBrand"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.CategoryNameMasterBrand = dt["CategoryNameMasterBrand"] != DBNull.Value ? dt["CategoryNameMasterBrand"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Currency = dt["Currency"] != DBNull.Value ? dt["Currency"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.InvoiceNumber = dt["InvoiceNumber"] != DBNull.Value ? dt["InvoiceNumber"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.InvoiceAmount = dt["InvoiceAmount"] != DBNull.Value ? dt["InvoiceAmount"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.OtherPICost = dt["OtherPICost"] != DBNull.Value ? Convert.ToDecimal(dt["OtherPICost"]) : 0;
                        PurchaseHeader.Incoterm = dt["Incoterm"] != DBNull.Value ? dt["Incoterm"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SizeContainer = dt["SizeContainer"] != DBNull.Value ? dt["SizeContainer"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.TotalContainer = dt["TotalContainer"] != DBNull.Value ? Convert.ToDecimal(dt["TotalContainer"]) : 0;
                        PurchaseHeader.ContainerType = dt["ContainerType"] != DBNull.Value ? dt["ContainerType"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.EBSCIC = dt["EBSCIC"] != DBNull.Value ? dt["EBSCIC"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.DeliveryTime = dt["DeliveryTime"] != DBNull.Value ? dt["DeliveryTime"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.TermOfPayment = dt["TermOfPayment"] != DBNull.Value ? dt["TermOfPayment"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.PortOfLoading = dt["PortOfLoading"] != DBNull.Value ? dt["PortOfLoading"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Destination = dt["Destination"] != DBNull.Value ? dt["Destination"].ToString() ?? string.Empty : string.Empty;

                        Data.Add(PurchaseHeader);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportPIExportOutstanding")]
        public async Task<IActionResult> GetImportPIExportOutstanding()
        {
            ResultModel<List<ImportPIExportOutstandingV2>> res = new ResultModel<List<ImportPIExportOutstandingV2>>();
            List<ImportPIExportOutstandingV2> Data = new List<ImportPIExportOutstandingV2>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIExportOutstanding(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIExportOutstandingV2 PurchaseHeader = new ImportPIExportOutstandingV2();

                        PurchaseHeader.IdCode = dt["IdCode"] != DBNull.Value ? dt["IdCode"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.IdVendor = dt["IdVendor"] != DBNull.Value ? dt["IdVendor"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.VendorName = dt["VendorName"] != DBNull.Value ? dt["VendorName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.IdSite = dt["IdSite"] != DBNull.Value ? dt["IdSite"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SiteName = dt["SiteName"] != DBNull.Value ? dt["SiteName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.StatusName = dt["StatusName"] != DBNull.Value ? dt["StatusName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.PlanETA = dt["PlanETA"] != DBNull.Value ? dt["PlanETA"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.CategoryName = dt["CategoryName"] != DBNull.Value ? dt["CategoryName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.ItemMasterBrand = dt["ItemMasterBrand"] != DBNull.Value ? dt["ItemMasterBrand"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.IdItem = dt["IdItem"] != DBNull.Value ? dt["IdItem"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.ItemName = dt["IdItem"] != DBNull.Value ? dt["ItemName"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.UOM = dt["UOM"] != DBNull.Value ? dt["UOM"].ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"].ToString()) : 0;

                        Data.Add(PurchaseHeader);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportPOCost")]
        public async Task<IActionResult> GetImportPOCost(QueryModel<ImportPOCost_2_V2> data)
        {
            ResultModel<List<ImportPOCost_2_V2>> res = new ResultModel<List<ImportPOCost_2_V2>>();
            List<ImportPOCost_2_V2> Data = new List<ImportPOCost_2_V2>();

            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPOCost(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPOCost_2_V2 tmp = new ImportPOCost_2_V2();

                        tmp.CostName = dt["CostName"].ToString();
                        tmp.CostValue = Convert.ToDecimal(dt["CostValue"]);

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportProgress")]
        public async Task<IActionResult> GetImportProgress(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIExportV2>> res = new ResultModel<List<ImportPIExportV2>>();
            List<ImportPIExportV2> Data = new List<ImportPIExportV2>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportProgress(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIExportV2 PurchaseHeader = new ImportPIExportV2();
                        PurchaseHeader.Id = dt["Id"] != DBNull.Value ? Convert.ToInt32(dt["Id"].ToString()) : 0;
                        PurchaseHeader.IdCode = dt["IdCode"] != DBNull.Value ? dt["IdCode"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SiteName = dt["SiteName"] != DBNull.Value ? dt["SiteName"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.VendorName = dt["VendorName"] != DBNull.Value ? dt["VendorName"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.PlanETA = dt["PlanETA"] != DBNull.Value ? dt["PlanETA"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"].ToString()) : 0;
                        PurchaseHeader.StatusName = dt["StatusName"] != DBNull.Value ? dt["StatusName"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.InvoiceNumber = dt["InvoiceNumber"] != DBNull.Value ? dt["InvoiceNumber"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.InvoiceDate = dt["InvoiceDate"] != DBNull.Value ? dt["InvoiceDate"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Incoterm = dt["Incoterm"] != DBNull.Value ? dt["Incoterm"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.SizeContainer = dt["SizeContainer"] != DBNull.Value ? Convert.ToInt32(dt["SizeContainer"].ToString()) : 0;
                        PurchaseHeader.TotalContainer = dt["TotalContainer"] != DBNull.Value ? Convert.ToInt32(dt["TotalContainer"].ToString()) : 0;
                        PurchaseHeader.ContainerType = dt["ContainerType"] != DBNull.Value ? dt["ContainerType"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.EBSCIC = dt["EBSCIC"] != DBNull.Value ? dt["EBSCIC"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.DeliveryTime = dt["DeliveryTime"] != DBNull.Value ? dt["DeliveryTime"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.TermOfPayment = dt["TermOfPayment"] != DBNull.Value ? dt["TermOfPayment"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.PortOfLoading = dt["PortOfLoading"] != DBNull.Value ? dt["PortOfLoading"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.Destination = dt["Destination"] != DBNull.Value ? dt["Destination"]?.ToString() ?? string.Empty : string.Empty;
                        PurchaseHeader.ETD = dt["ETD"] != DBNull.Value ? Convert.ToDateTime(dt["ETD"].ToString()) : null;
                        PurchaseHeader.ETA = dt["ETA"] != DBNull.Value ? Convert.ToDateTime(dt["ETA"].ToString()) : null;
                        PurchaseHeader.DP = dt["DP"] != DBNull.Value ? Convert.ToDateTime(dt["DP"].ToString()) : null;
                        PurchaseHeader.Payment = dt["Payment"] != DBNull.Value ? Convert.ToDateTime(dt["Payment"].ToString()) : null;


                        Data.Add(PurchaseHeader);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetImportProgressTotalRow")]
        public async Task<IActionResult> GetImportProgressTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportProgressTotalRow(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        ///////////// NEW //////////////////////////


        [HttpPost("GetImportPIHeaderIdStatusTotalRow")]
        public async Task<IActionResult> GetImportPIHeaderIdStatusTotalRow(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderIdStatusTotalRow(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListData = Convert.ToInt32(dt["NumberRows"]);
                    }

                    res.Data = ListData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("GetImportPIHeaderIdStatus")]
        public async Task<IActionResult> GetImportPIHeaderIdStatus(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();
            List<ImportPIDataV2> Data = new List<ImportPIDataV2>();
            DataTable HeaderData = new DataTable();
            DataTable HeaderDataHeader = new DataTable();
            DataTable ETD = new DataTable();
            DataTable ETA = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetImportPIHeaderIdStatus(_conString, data.Data, _RowsOfPage);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportPIDataV2 tmp = new ImportPIDataV2();
                        tmp = new ImportPIDataV2();
                        tmp.ImportPIHeader.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmp.ImportPIHeader.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.ImportPIHeader.Type = dt["Type"] != DBNull.Value ? Convert.ToInt32(dt["Type"].ToString()) : 0;
                        tmp.ImportPIHeader.IdCurrency = dt["IdCurrency"] != DBNull.Value ? Convert.ToInt32(dt["IdCurrency"].ToString()) : 0;
                        tmp.ImportPIHeader.InvoiceNumber = dt["InvoiceNumber"] != DBNull.Value ? dt["InvoiceNumber"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.ImportPIHeader.InvoiceDate = dt["InvoiceDate"] != DBNull.Value ? dt["InvoiceDate"]?.ToString() ?? string.Empty : string.Empty;
                        tmp.ImportPIHeader.IdCode = dt["IdCode"].ToString();
                        tmp.ImportPIHeader.IdVendor = dt["IdVendor"].ToString();
                        tmp.ImportPIHeader.VendorName = dt["VendorName"].ToString();
                        tmp.ImportPIHeader.IdSite = dt["IdSite"].ToString();
                        tmp.ImportPIHeader.SiteName = dt["SiteName"].ToString();
                        tmp.ImportPIHeader.IdStatus = Convert.ToInt32(dt["IdStatus"].ToString());
                        tmp.ImportPIHeader.PlanETA = dt["PlanETA"] != DBNull.Value ? dt["PlanETA"]?.ToString() ?? string.Empty : string.Empty;

                        ImportPIDetailV2 tmp7 = new ImportPIDetailV2();
                        tmp7.CategoryName = dt["CategoryName"].ToString();
                        tmp.ImportPIDetail.Add(tmp7);

                        ImportPIHeaderETDV2 tmp8 = new ImportPIHeaderETDV2();
                        tmp8.IdImportPIHeader = tmp.ImportPIHeader.Id;
                        ETD = ImportTrackingService.GetImportPIHeaderETD(_conString, tmp8);
                        foreach (DataRow etdRow in ETD.Rows)
                        {
                            ImportPIHeaderETDV2 DataDetail = new ImportPIHeaderETDV2();

                            DataDetail.Id = etdRow["Id"] != DBNull.Value ? Convert.ToInt32(etdRow["Id"].ToString()) : 0;
                            DataDetail.IdImportPIHeader = etdRow["IdImportPIHeader"] != DBNull.Value ? Convert.ToInt32(etdRow["IdImportPIHeader"].ToString()) : 0;
                            DataDetail.ValueDate = etdRow["ValueDate"] != DBNull.Value ? Convert.ToDateTime(etdRow["ValueDate"].ToString()) : DateTime.MinValue;
                            DataDetail.AuditUsername = etdRow["AuditUsername"] != DBNull.Value ? etdRow["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.AuditDateTime = etdRow["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(etdRow["AuditDateTime"].ToString()) : DateTime.MinValue;
                            tmp.ImportPIHeaderETD.Add(DataDetail);
                        }

                        ImportPIHeaderETDV2 tmp9 = new ImportPIHeaderETDV2();
                        tmp9.IdImportPIHeader = tmp.ImportPIHeader.Id;
                        ETA = ImportTrackingService.GetImportPIHeaderETA(_conString, tmp9);
                        foreach (DataRow etaRow in ETA.Rows)
                        {
                            ImportPIHeaderETDV2 DataDetail = new ImportPIHeaderETDV2();

                            DataDetail.Id = etaRow["Id"] != DBNull.Value ? Convert.ToInt32(etaRow["Id"].ToString()) : 0;
                            DataDetail.IdImportPIHeader = etaRow["IdImportPIHeader"] != DBNull.Value ? Convert.ToInt32(etaRow["IdImportPIHeader"].ToString()) : 0;
                            DataDetail.ValueDate = etaRow["ValueDate"] != DBNull.Value ? Convert.ToDateTime(etaRow["ValueDate"].ToString()) : DateTime.MinValue;
                            DataDetail.AuditUsername = etaRow["AuditUsername"] != DBNull.Value ? etaRow["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                            DataDetail.AuditDateTime = etaRow["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(etaRow["AuditDateTime"].ToString()) : DateTime.MinValue;

                            tmp.ImportPIHeaderETA.Add(DataDetail);
                        }

                        Data.Add(tmp);

                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpGet("GetYear")]
        public async Task<IActionResult> GetYear()
        {
            ResultModel<List<Year>> res = new ResultModel<List<Year>>();
            List<Year> Data = new List<Year>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = ImportTrackingService.GetYear(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Year tmp = new Year();

                       
                        tmp.Years = dt["Year"].ToString();

                        Data.Add(tmp);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }



        [HttpPost("GetImportPIExportDownload")]
        public async Task<IActionResult> GetImportPIExportDownload(QueryModel<ImportPIDataDownloadV2> data)
        {
            var res = new ResultModel<List<ImportPIDataDownloadV2>>();
            IActionResult actionResult;
            var Data = new List<ImportPIDataDownloadV2>();

            try
            {
                // Ambil data.Data karena service butuh model langsung, bukan QueryModel
                DataTable HeaderData = ImportTrackingService.GetImportPIExportDownload(_conString, data.Data);

                if (HeaderData.Rows.Count > 0)
                {
                    // Buat satu paket header+detail
                    var pack = new ImportPIDataDownloadV2
                    {
                        ImportPIHeaderDownloadDetail = new List<DataFull>()
                    };

                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        var tmp = new DataFull
                        {
                            Id = dt["Id"]?.ToString(),
                            IdCode = dt["IdCode"]?.ToString(),
                            SiteName = dt["SiteName"]?.ToString(),
                            VendorName = dt["VendorName"]?.ToString(),
                            PlanETA = dt["PlanETA"]?.ToString(),
                            IdStatus = dt["IdStatus"]?.ToString(),
                            StatusName = dt["StatusName"]?.ToString(),
                            InvoiceNumber = dt["InvoiceNumber"]?.ToString(),
                            InvoiceDate = dt["InvoiceDate"]?.ToString(),
                            Incoterm = dt["Incoterm"]?.ToString(),
                            SizeContainer = dt["SizeContainer"]?.ToString(),
                            TotalContainer = dt["TotalContainer"]?.ToString(),
                            ContainerType = dt["ContainerType"]?.ToString(),
                            EBSCIC = dt["EBSCIC"]?.ToString(),
                            DeliveryTime = dt["DeliveryTime"]?.ToString(),
                            TermOfPayment = dt["TermOfPayment"]?.ToString(),
                            PortOfLoading = dt["PortOfLoading"]?.ToString(),
                            Destination = dt["Destination"]?.ToString(),
                            IdItem = dt["IdItem"]?.ToString(),
                            ItemName = dt["ItemName"]?.ToString(),
                            Qty = dt["Qty"].ToString(),
                            UnitPrice = dt["UnitPrice"]?.ToString(),
                            ETD = dt["ETD"]?.ToString(),
                            ETA = dt["ETA"]?.ToString(),
                            DP = dt["DP"]?.ToString(),
                            Payment = dt["Payment"]?.ToString(),
                            StartDate = dt["StartDate"]?.ToString(),
                            LastDate = dt["LastDate"]?.ToString(),
                            TotalDays = dt["TotalDays"]?.ToString(),
                            CategoryName = dt["CategoryName"]?.ToString()
                        };

                        pack.ImportPIHeaderDownloadDetail.Add(tmp);
                    }

                    Data.Add(pack);
                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = string.Empty;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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

        [HttpPost("UpdateImportPIHeaderStatus")]
        public async Task<IActionResult> UpdateImportPIHeaderStatus(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIHeaderStatus(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIHeaderPayment")]
        public async Task<IActionResult> UpdateImportPIHeaderPayment(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIHeaderPayment(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIHeaderDP")]
        public async Task<IActionResult> UpdateImportPIHeaderDP(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIHeaderDP(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPOStatus")]
        public async Task<IActionResult> UpdateImportPOStatus(QueryModel<PurchaseHeaderRoot> data)
        {
            ResultModel<PurchaseHeaderRoot> res = new ResultModel<PurchaseHeaderRoot>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPOStatus(data, DAService.ListToDataTable<PurchaseHeader>(data.Data.PurchaseHeader, data.userEmail,
                    data.userAction, data.userActionDate, "V2ImportNoPOType"), _conString);

                if (val == true)
                {
                    res.Data = data.Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data.Data;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPOReceiving")]
        public async Task<IActionResult> UpdateImportPOReceiving(QueryModel<PurchaseOrderReceivingRoot> data)
        {
            ResultModel<PurchaseOrderReceivingRoot> res = new ResultModel<PurchaseOrderReceivingRoot>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPOReceiving(data, DAService.ListToDataTable<PurchaseOrderReceiving>(data.Data.PurchaseOrderReceiving, data.userEmail,
                    data.userAction, data.userActionDate, "V2ImportPOReceivingType"), _conString);

                if (val == true)
                {
                    res.Data = data.Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data.Data;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIHeaderNew")]
        public async Task<IActionResult> UpdateImportPIHeaderNew(QueryModel<ImportPIDataV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();
            IActionResult actionResult = null;

            try
            {
                DataTable val1 = DAService.ListToDataTable<ImportPIDetailV2>(data.Data.ImportPIDetail, data.userEmail, data.userAction, data.userActionDate, "V2ImportPOReceivingType");
                DataTable val2 = DAService.ListToDataTable<ImportPIContainerV2>(data.Data.ImportPIContainer, data.userEmail, data.userAction, data.userActionDate, "V2ImportPOReceivingType");
                DataTable val3 = DAService.ListToDataTable<ImportPIOtherCostV2>(data.Data.ImportPIOtherCost, data.userEmail, data.userAction, data.userActionDate, "V2ImportPOReceivingType");

                bool val = ImportTrackingService.UpdateImportPIHeaderNew(data, val1, val3, val2, _conString);

                if (val == true)
                {
                    res.Data = data.Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data.Data;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIDetailStatus")]
        public async Task<IActionResult> UpdateImportPIDetailStatus(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIDetailStatus(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIDetail")]
        public async Task<IActionResult> UpdateImportPIDetail(QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIDetail(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPODetailCost")]
        public async Task<IActionResult> UpdateImportPODetailCost(QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPODetailCost(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPODetailCostStatus")]
        public async Task<IActionResult> UpdateImportPODetailCostStatus(QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPODetailCostStatus(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPISellerBank")]
        public async Task<IActionResult> UpdateImportPISellerBank(QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<QueryModel<ImportPISellerBankV2>> res = new ResultModel<QueryModel<ImportPISellerBankV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPISellerBank(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIRemarks")]
        public async Task<IActionResult> UpdateImportPIRemarks(QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<QueryModel<ImportPIRemarksV2>> res = new ResultModel<QueryModel<ImportPIRemarksV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIRemarks(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIContainer")]
        public async Task<IActionResult> UpdateImportPIContainer(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIContainer(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIHeaderOther")]
        public async Task<IActionResult> UpdateImportPIHeaderOther(QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIHeaderOther(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIContainerStatus")]
        public async Task<IActionResult> UpdateImportPIContainerStatus(QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIContainerStatus(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIOtherCost")]
        public async Task<IActionResult> UpdateImportPIOtherCost(QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIOtherCost(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPIOtherCostStatus")]
        public async Task<IActionResult> UpdateImportPIOtherCostStatus(QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPIOtherCostStatus(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateImportPONotes")]
        public async Task<IActionResult> UpdateImportPONotes(QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPOHeaderV2>> res = new ResultModel<QueryModel<ImportPOHeaderV2>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ImportTrackingService.UpdateImportPONotes(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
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

        #region Delete

        [HttpPost("DeleteImportAnalisaFile")]
        public async Task<IActionResult> DeleteImportAnalisaFile(QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderFileV2>> res = new ResultModel<QueryModel<ImportPIHeaderFileV2>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = true; 
                    //ImportTrackingService.DeleteImportAnalisaFile(data, _conString);

                if (val == true)
                {
                    res.Data = data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = data;
                    res.isSuccess = false;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Failed Update Data";
                }
            }
            catch (Exception ex)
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
