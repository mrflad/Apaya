using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.PurchaseImport;
using SCDA.Models;
using static System.Net.WebRequestMethods;
using SCDA.Models.Stream;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SCDA.Services;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace SCDA.Controllers
{
    [Route("api/DA")]
    [ApiController]
    public class SCDAController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        DAService DAService = new DAService();

        public SCDAController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPage");
        }

        [HttpPost("InsImport")]
        public async Task<IActionResult> InsImport(QueryModel<ImportData> data)
        {
            ResultModel<QueryModel<ImportData>> res = new ResultModel<QueryModel<ImportData>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertImport(data, DAService.ListToDataTable<ImportDetail>(data.Data.ImportDetail, data.userEmail,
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

        [HttpPost("InsertSupplierSignature")]
        public async Task<IActionResult> InsertSupplierSignature(QueryModel<ImportDataSupplierSignature> data)
        {
            ResultModel<QueryModel<ImportDataSupplierSignature>> res = new ResultModel<QueryModel<ImportDataSupplierSignature>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertVendorSignature(data, _conString);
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

        [HttpPost("InsertUserSignature")]
        public async Task<IActionResult> InsertUserSignature(QueryModel<ImportDataUserSignature> data)
        {
            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertUserSignature(data, _conString);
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

        [HttpPost("InsImportPI")]
        public async Task<IActionResult> InsImportPI(QueryModel<ImportDataPI> data)
        {
            ResultModel<QueryModel<ImportDataPI>> res = new ResultModel<QueryModel<ImportDataPI>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertImportPI(data, DAService.ListToDataTable<ImportDetailPI>(data.Data.ImportDetailPI, data.userEmail,
                    data.userAction, data.userActionDate, "ImportDetailPI"), _conString);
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

        [HttpPost("InsImportPO")]
        public async Task<IActionResult> InsImportPO(QueryModel<ImportDataPO> data)
        {
            ResultModel<QueryModel<ImportDataPO>> res = new ResultModel<QueryModel<ImportDataPO>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertImportPO(data, DAService.ListToDataTable<ImportDetailPO>(data.Data.ImportDetailPO, data.userEmail,
                    data.userAction, data.userActionDate, "ImportDetailPO"), DAService.ListToDataTable<ImportDetailPOGL>(data.Data.ImportDetailPOGL, data.userEmail,
                    data.userAction, data.userActionDate, "ImportDetailPOGL"), _conString);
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

        [HttpPost("InsertImportCustomClearance")]
        public async Task<IActionResult> InsertImportCustomClearance(QueryModel<ImportDataCustomClearance> data)
        {
            ResultModel<QueryModel<ImportDataCustomClearance>> res = new ResultModel<QueryModel<ImportDataCustomClearance>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertImportCustomClearance(data, DAService.ListToDataTable<ImportDetailCustomClearance>(data.Data.ImportDetail, data.userEmail,
                    data.userAction, data.userActionDate, "ImportDetailCustomClearance"), _conString);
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

        [HttpPost("InsertImportDP")]
        public async Task<IActionResult> InsertImportDP(QueryModel<ImportDownPayment> data)
        {
            ResultModel<QueryModel<ImportDownPayment>> res = new ResultModel<QueryModel<ImportDownPayment>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertImportDP(data, _conString);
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

        [HttpPost("InsertImportBalance")]
        public async Task<IActionResult> InsertImportBalance(QueryModel<ImportBalance> data)
        {
            ResultModel<QueryModel<ImportBalance>> res = new ResultModel<QueryModel<ImportBalance>>();
            List<int> listInt = new List<int>();
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.InsertImportBalance(data, _conString);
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

        [HttpGet("GetImportHeader/{status}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportHeader(string status, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeader>> res = new ResultModel<List<ImportHeader>>();
            List<ImportHeader> ListData = new List<ImportHeader>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportHeader(status, _conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeader temp1 = new ImportHeader();

                        temp1.Id = Convert.ToInt32(dt["Id"]);
                        temp1.IdCode = dt["IdCode"].ToString();
                        temp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        temp1.FileName = dt["FileName"].ToString();
                        temp1.FilePath = dt["FilePath"].ToString();
                        temp1.CategoryName = dt["CategoryName"].ToString();
                        temp1.IdVendor = dt["IdVendor"].ToString();
                        temp1.VendorName = dt["VendorName"].ToString();
                        temp1.SiteName = dt["SiteName"].ToString();
                        temp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        temp1.StatusName = dt["StatusName"].ToString();
                        temp1.TotalQtyPO = Convert.ToDecimal(dt["TotalQtyPO"]);
                        temp1.TotalCBM = Convert.ToDecimal(dt["TotalCubage"]);
                        temp1.PlanETA = dt["PlanETA"].ToString();
                        temp1.SumbitFinanceDate = (dt["DP"] != DBNull.Value) ? Convert.ToDateTime(dt["DP"]) : DateTime.MinValue;
                        temp1.Payment = (dt["Payment"] != DBNull.Value) ? Convert.ToDateTime(dt["Payment"]) : DateTime.MinValue;
                        temp1.ETA = (dt["ETA"] != DBNull.Value) ? Convert.ToDateTime(dt["ETA"]) : DateTime.MinValue;
                        temp1.ETD = (dt["ETD"] != DBNull.Value) ? Convert.ToDateTime(dt["ETD"]) : DateTime.MinValue;
                        temp1.Note = dt["Note"].ToString();
                        temp1.InvoiceNumber = (dt["InvoiceNumber"] != DBNull.Value) ? dt["InvoiceNumber"].ToString() : string.Empty;
                        temp1.PONumber = (dt["PONumber"] != DBNull.Value) ? dt["PONumber"].ToString() : string.Empty;

                        ListData.Add(temp1);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportTotalRow(status, _conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportPITotalRow(status, _conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportPOTotalRow(status, _conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportDataProgress> ListData = new List<ImportDataProgress>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;


            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportProgress(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataProgress temp1 = new ImportDataProgress();

                        temp1.ImportHeaders.Id = Convert.ToInt32(dt["Id"]);
                        temp1.ImportHeaders.IdCode = dt["IdCode"].ToString();
                        temp1.ImportHeaders.SiteName = dt["SiteName"].ToString();
                        temp1.ImportHeaders.CategoryName = dt["CategoryName"].ToString();
                        temp1.ImportHeaders.VendorName = dt["VendorName"].ToString();
                        temp1.ImportHeaders.Status = Convert.ToInt32(dt["IdStatus"]);
                        temp1.ImportHeaders.StatusName = dt["StatusName"].ToString();
                        temp1.ImportHeaders.SumbitFinanceDate = (dt["DP"] != DBNull.Value) ? Convert.ToDateTime(dt["DP"]) : DateTime.MinValue;
                        temp1.ImportHeaders.Payment = (dt["Payment"] != DBNull.Value) ? Convert.ToDateTime(dt["Payment"]) : DateTime.MinValue;
                        temp1.ImportHeaders.ETD = (dt["ETD"] != DBNull.Value) ? Convert.ToDateTime(dt["ETD"]) : DateTime.MinValue;
                        temp1.ImportHeaders.ETA = (dt["ETA"] != DBNull.Value) ? Convert.ToDateTime(dt["ETA"]) : DateTime.MinValue;
                        temp1.ImportHeaders.Note = dt["Note"].ToString();
                        temp1.ImportHeadersPI.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        temp1.ImportHeadersPI.InvoiceDate = (dt["InvoiceDate"] != DBNull.Value) ? Convert.ToDateTime(dt["InvoiceDate"]) : DateTime.MinValue;
                        temp1.ImportHeadersPO.PONumber = dt["PONumber"].ToString();
                        //temp1.ImportHeadersPO.FunctionName = dt["FunctionName"].ToString();
                        temp1.ImportHeadersPO.PODate = (dt["PODate"] != DBNull.Value) ? Convert.ToDateTime(dt["PODate"]) : DateTime.MinValue;
                        temp1.ImportPIRemarks.TOP = dt["TermOfPayment"].ToString();
                        temp1.ImportPIRemarks.PortOfLoading = dt["PortOfLoading"].ToString();
                        temp1.ImportPIRemarks.Destination = dt["Destination"].ToString();
                        temp1.ReceiveDCDate = (dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                        temp1.ImportPIRemarks.Incoterm = dt["Incoterm"].ToString();
                        temp1.ImportPIRemarks.TotalParty = dt["TotalParty"].ToString();
                        temp1.ImportPIRemarks.EBSCIC = dt["EBSCIC"].ToString();
                        temp1.ImportPIRemarks.DeliveryTime = dt["DeliveryTime"].ToString();

                        ListData.Add(temp1);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportProgressTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            DataTable HeaderData = new DataTable();
            ImportData FileData = new ImportData();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportDetail(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetail Detail = new ImportDetail();
                        ImportHeader Header = new ImportHeader();

                        Detail.Id = Convert.ToInt32(dt["Id"]);

                        Header.IdCode = dt["IdCode"].ToString();
                        Header.Id = Convert.ToInt32(dt["IdImportHeader"]);
                        Header.SiteName = dt["SiteName"].ToString();
                        Header.CategoryName = dt["CategoryName"].ToString();
                        Header.Status = Convert.ToInt32(dt["IdStatus"]);
                        Header.PlanETA = dt["PlanETA"].ToString();
                        Detail.IdItem = dt["IdItem"].ToString();
                        Detail.ItemName = dt["ItemName"].ToString();
                        Header.VendorName = dt["VendorName"].ToString();
                        Detail.ItemMasterBrand = dt["ItemMasterBrand"].ToString();
                        Detail.UOM = dt["UOM"].ToString();
                        Detail.QtyPO = Convert.ToDecimal(dt["QtyPO"]);
                        Detail.QtyRevise = Convert.ToDecimal(dt["QtyRevise"]);
                        Detail.MaxStock = Convert.ToDecimal(dt["MaxStock"]);
                        Detail.StockOnHand = Convert.ToDecimal(dt["StockOnHand"]);
                        Detail.OutstandingPO = Convert.ToDecimal(dt["OutstandingPO"]);
                        Detail.OutstandingTO = Convert.ToDecimal(dt["OutstandingTO"]);
                        Detail.Cubage = Convert.ToDecimal(dt["Cubage"]);

                        FileData.ImportDetail.Add(Detail);
                        FileData.ImportHeaders = Header;

                    }

                    res.Data = FileData;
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

        [HttpGet("GetImportDetailByIdCode/{id}")]
        public async Task<IActionResult> GetImportDetailByIdCode(string id)
        {
            ResultModel<ImportData> res = new ResultModel<ImportData>();
            DataTable HeaderData = new DataTable();
            ImportData FileData = new ImportData();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportDetailByIdCode(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetail Detail = new ImportDetail();
                        ImportHeader Header = new ImportHeader();

                        Header.Id = Convert.ToInt32(dt["IdImportHeader"]);
                        Header.IdCode = dt["IdCode"].ToString();
                        Header.SiteName = dt["SiteName"].ToString();
                        Header.CategoryName = dt["CategoryName"].ToString();
                        Header.VendorName = dt["VendorName"].ToString();
                        Header.Status = Convert.ToInt32(dt["IdStatus"]);

                        Detail.Id = Convert.ToInt32(dt["Id"]);
                        Detail.IdItem = dt["IdItem"].ToString();
                        Detail.ItemName = dt["ItemName"].ToString();
                        Detail.UOM = dt["UOM"].ToString();
                        Detail.QtyPO = Convert.ToInt32(dt["QtyPO"]);

                        FileData.ImportDetail.Add(Detail);
                        FileData.ImportHeaders = Header;

                    }

                    res.Data = FileData;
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

        [HttpGet("GetImportDetailPIByIdCode/{id}/{IdCode}")]
        public async Task<IActionResult> GetImportDetailPIByIdCode(string id, string IdCode)
        {
            ResultModel<ImportDataPI> res = new ResultModel<ImportDataPI>();
            DataTable HeaderData = new DataTable();
            ImportDataPI FileData = new ImportDataPI();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportDetailPIByIdCode(id, IdCode, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetailPI Detail = new ImportDetailPI();
                        ImportHeaderPI Header = new ImportHeaderPI();

                        Header.Id = Convert.ToInt32(dt["IdImportPIHeader"]);
                        Header.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        Detail.Id = Convert.ToInt32(dt["Id"]);
                        Detail.IdItem = dt["IdItem"].ToString();
                        Detail.ItemName = dt["ItemName"].ToString();
                        Detail.Qty = Convert.ToInt32(dt["Qty"]);

                        FileData.ImportDetailPI.Add(Detail);
                        FileData.ImportHeadersPI = Header;

                    }

                    res.Data = FileData;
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

        [HttpPost("EditImportHeaderStatus")]
        public async Task<IActionResult> EditImportHeaderStatus(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderStatus(data, _conString);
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

        [HttpPost("EditImportHeaderStatusDP")]
        public async Task<IActionResult> EditImportHeaderStatusDP(QueryModel<ImportDownPayment> data)
        {
            ResultModel<QueryModel<ImportDownPayment>> res = new ResultModel<QueryModel<ImportDownPayment>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderStatusDP(data, _conString);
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

        [HttpPost("EditImportHeaderStatusCustomClearance")]
        public async Task<IActionResult> EditImportHeaderStatusCustomClearance(QueryModel<ImportCustomClearance> data)
        {
            ResultModel<QueryModel<ImportCustomClearance>> res = new ResultModel<QueryModel<ImportCustomClearance>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderStatusCustomClearance(data, _conString);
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

        [HttpPost("EditImportHeaderStatusBalanace")]
        public async Task<IActionResult> EditImportHeaderStatusBalanace(QueryModel<ImportBalance> data)
        {
            ResultModel<QueryModel<ImportBalance>> res = new ResultModel<QueryModel<ImportBalance>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderStatusBalance(data, _conString);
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

        [HttpPost("EditImportHeaderFinanceDate")]
        public async Task<IActionResult> EditImportHeaderFinanceDate(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderFinanceDate(data, _conString);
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

        [HttpPost("EditImportHeaderPayment")]
        public async Task<IActionResult> EditImportHeaderPayment(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderPayment(data, _conString);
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

        [HttpPost("EditImportHeaderETDETA")]
        public async Task<IActionResult> EditImportHeaderETDETA(QueryModel<ImportHeader> data)
        {
            ResultModel<QueryModel<ImportHeader>> res = new ResultModel<QueryModel<ImportHeader>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderETDETA(data, _conString);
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

        [HttpGet("GetItemCubage/{id}")]
        public async Task<IActionResult> GetItemCubage(string id)
        {
            ResultModel<decimal> res = new ResultModel<decimal>();
            decimal GetData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetItemCubage(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetData = Convert.ToDecimal(dt["Cubage"]);
                    }

                    res.Data = GetData;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = 0;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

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
            DataTable HeaderData = new DataTable();
            List<ImportTracking> Data = new List<ImportTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportTracking(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTracking Track = new ImportTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["IdCode"].ToString();
                        Track.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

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

        [HttpGet("GetImportTrackingPI/{id}")]
        public async Task<IActionResult> GetImportTrackingPI(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            DataTable HeaderData = new DataTable();
            List<ImportTracking> Data = new List<ImportTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportTrackingPI(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTracking Track = new ImportTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["InvoiceNumber"].ToString();
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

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

        [HttpGet("GetImportTrackingPO/{id}")]
        public async Task<IActionResult> GetImportTrackingPO(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            DataTable HeaderData = new DataTable();
            List<ImportTracking> Data = new List<ImportTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportTrackingPO(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTracking Track = new ImportTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["PONumber"].ToString();
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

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

        [HttpGet("GetImportTrackingDP/{id}")]
        public async Task<IActionResult> GetImportTrackingDP(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            DataTable HeaderData = new DataTable();
            List<ImportTracking> Data = new List<ImportTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportTrackingDP(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTracking Track = new ImportTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["InvoiceNumber"].ToString();
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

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

        [HttpGet("GetImportTrackingBalance/{id}")]
        public async Task<IActionResult> GetImportTrackingBalance(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            DataTable HeaderData = new DataTable();
            List<ImportTracking> Data = new List<ImportTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportTrackingBalance(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTracking Track = new ImportTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["InvoiceNumber"].ToString();
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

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

        [HttpGet("GetImportTrackingClearance/{id}")]
        public async Task<IActionResult> GetImportTrackingClearance(string id)
        {
            ResultModel<List<ImportTracking>> res = new ResultModel<List<ImportTracking>>();
            DataTable HeaderData = new DataTable();
            List<ImportTracking> Data = new List<ImportTracking>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportTrackingClearance(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportTracking Track = new ImportTracking();

                        Track.Id = Convert.ToInt32(dt["Id"]);
                        Track.IdCode = dt["InvoiceNumber"].ToString();
                        Track.StatusName = dt["StatusName"].ToString();
                        Track.ProcessDate = (DateTime)dt["AuditDateTime"];
                        Track.ProcessBy = dt["AuditUsername"].ToString();
                        Track.remark = dt["Remark"].ToString();
                        Data.Add(Track);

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

        [HttpGet("GetImportDashboard")]
        public async Task<IActionResult> GetImportDashboard()
        {
            ResultModel<ImportDashboard> res = new ResultModel<ImportDashboard>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            ImportDashboard Data = new ImportDashboard();

            try
            {
                HeaderData = DAService.GetImportDashboard(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Data.TotalDocument = Convert.ToInt32(dt["TotalDocument"]);
                        Data.TotalNew = Convert.ToInt32(dt["TotalNew"]);
                        Data.TotalApprove = Convert.ToInt32(dt["TotalApprove"]);
                        Data.TotalRejectIC = Convert.ToInt32(dt["TotalRejectIC"]);
                        Data.TotalReviseMD = Convert.ToInt32(dt["TotalReviseMD"]);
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

        [HttpGet("CheckVendor/{id}")]
        public async Task<IActionResult> CheckVendor(string id)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            bool result = false;
            IActionResult actionResult = null;


            try
            {
                result = DAService.CheckVendor(id, _conString);
                if (result == true)
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = result;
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
            bool result = false;
            IActionResult actionResult = null;


            try
            {
                result = DAService.CheckCategory(id, _conString);
                if (result == true)
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = result;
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
            bool result = false;
            IActionResult actionResult = null;


            try
            {
                result = DAService.CheckSite(id, _conString);
                if (result == true)
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = result;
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
            bool result = false;
            IActionResult actionResult = null;


            try
            {
                result = DAService.CheckItem(id, _conString);
                if (result == true)
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = result;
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
                bool val = DAService.EditQtyRevise(data, _conString);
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

        [HttpGet("GetImportQuotation/{id}")]
        public async Task<IActionResult> GetImportQuotation(string id)
        {
            ResultModel<ImportQuotation> res = new ResultModel<ImportQuotation>();
            DataTable HeaderData = new DataTable();
            ImportQuotation FileData = new ImportQuotation();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportQuotation(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetail Detail = new ImportDetail();
                        ImportHeader Header = new ImportHeader();

                        Detail.Id = Convert.ToInt32(dt["Id"]);
                        Header.VendorName = dt["VendorName"].ToString();
                        Header.IdCode = dt["IdCode"].ToString();
                        Detail.IdItem = dt["IdItem"].ToString();
                        Detail.ItemName = dt["ItemName"].ToString();
                        Detail.UOM = dt["UOM"].ToString();
                        Detail.QtyPO = Convert.ToDecimal(dt["Qty"]);

                        FileData.ImportDetail.Add(Detail);
                        FileData.ImportHeaders = Header;
                        FileData.Address = dt["Address"].ToString();
                        FileData.NoTelp = dt["NoTelp"].ToString();
                    }

                    res.Data = FileData;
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

        [HttpGet("GetImportUploadPO/{id}")]
        public async Task<IActionResult> GetImportUploadPO(string id)
        {
            ResultModel<List<ImportUploadPO>> res = new ResultModel<List<ImportUploadPO>>();
            List<ImportUploadPO> Data = new List<ImportUploadPO>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportUploadPO(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportUploadPO Detail = new ImportUploadPO();

                        Detail.IdItem = dt["IdItem"].ToString();
                        Detail.Qty = Convert.ToInt32(dt["Qty"]);
                        Detail.UOM = dt["UOM"].ToString();
                        Detail.Price = Convert.ToDecimal(dt["Price"]);

                        Data.Add(Detail);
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
            ResultModel<List<string>> res = new ResultModel<List<string>>();
            DataTable HeaderData = new DataTable();
            List<string> FileData = new List<string>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterIncoTerm(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Value = dt["Value"].ToString();
                        FileData.Add(Detail.Value);
                    }

                    res.Data = FileData;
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
            ResultModel<List<string>> res = new ResultModel<List<string>>();
            DataTable HeaderData = new DataTable();
            List<string> FileData = new List<string>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterDestination(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Value = dt["Value"].ToString();
                        FileData.Add(Detail.Value);
                    }

                    res.Data = FileData;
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
            ResultModel<List<string>> res = new ResultModel<List<string>>();
            DataTable HeaderData = new DataTable();
            List<string> FileData = new List<string>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterEBSCIC(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Value = dt["Value"].ToString();
                        FileData.Add(Detail.Value);
                    }

                    res.Data = FileData;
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
            ResultModel<List<string>> res = new ResultModel<List<string>>();
            DataTable HeaderData = new DataTable();
            List<string> FileData = new List<string>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterLoading(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Value = dt["Value"].ToString();
                        FileData.Add(Detail.Value);
                    }

                    res.Data = FileData;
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

        [HttpGet("GetImportMasterShipment")]
        public async Task<IActionResult> GetImportMasterShipment()
        {
            ResultModel<List<string>> res = new ResultModel<List<string>>();
            DataTable HeaderData = new DataTable();
            List<string> FileData = new List<string>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterShipment(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Value = dt["Value"].ToString();
                        FileData.Add(Detail.Value);
                    }

                    res.Data = FileData;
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
            ResultModel<List<string>> res = new ResultModel<List<string>>();
            DataTable HeaderData = new DataTable();
            List<string> FileData = new List<string>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterTOP(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Value = dt["Value"].ToString();
                        FileData.Add(Detail.Value);
                    }

                    res.Data = FileData;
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

        [HttpGet("GetImportMasterCustomClearance")]
        public async Task<IActionResult> GetImportMasterCustomClearance()
        {
            ResultModel<List<ImportMaster>> res = new ResultModel<List<ImportMaster>>();
            DataTable HeaderData = new DataTable();
            List<ImportMaster> FileData = new List<ImportMaster>();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportMasterCustomClearance(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportMaster Detail = new ImportMaster();
                        Detail.Id = Convert.ToInt32(dt["Id"]);
                        Detail.Value = dt["ClearanceName"].ToString();
                        FileData.Add(Detail);
                    }

                    res.Data = FileData;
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

        [HttpGet("GetImportPIHeader/{id}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportPIHeader(string id, string PageNumber,string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            List<ImportHeaderPI> HeaderPI = new List<ImportHeaderPI>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportPIHeader(id, _conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPI tmp1 = new ImportHeaderPI();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        tmp1.FileName = dt["FileName"].ToString();
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.IdVendor = dt["IdVendor"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp1.InvoiceDate = Convert.ToDateTime(dt["InvoiceDate"]);
                        tmp1.GrandTotal = Convert.ToDecimal(dt["GrandTotal"]);
                        tmp1.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp1.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp1.RowMD1 = dt["RowMD1"].ToString();
                        tmp1.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp1.RowMD2 = dt["RowMD2"].ToString();
                        tmp1.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp1.RowMD3 = dt["RowMD3"].ToString();
                        tmp1.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp1.TotalAmount = Convert.ToDecimal(dt["TotalAmount"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPI.Add(tmp1);

                    }

                    res.Data = HeaderPI;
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

        [HttpGet("GetImportOutstandingBalance/{Type}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingBalance(string Type, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            List<ImportHeaderPI> HeaderPI = new List<ImportHeaderPI>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportOutstandingBalance(Type, _conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPI tmp1 = new ImportHeaderPI();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        tmp1.FileName = dt["FileName"].ToString();
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.IdVendor = dt["IdVendor"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.InvoiceDate = Convert.ToDateTime(dt["InvoiceDate"]);
                        tmp1.GrandTotal = Convert.ToDecimal(dt["GrandTotal"]);
                        tmp1.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp1.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp1.RowMD1 = dt["RowMD1"].ToString();
                        tmp1.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp1.RowMD2 = dt["RowMD2"].ToString();
                        tmp1.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp1.RowMD3 = dt["RowMD3"].ToString();
                        tmp1.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp1.TotalAmount = Convert.ToDecimal(dt["TotalAmount"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPI.Add(tmp1);

                    }

                    res.Data = HeaderPI;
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

        [HttpGet("GetImportOutstandingBalanceTotalRow/{Type}/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingBalanceTotalRow(string Type, string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportOutstandingBalanceTotalRow(Type, _conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportHeaderPI> HeaderPI = new List<ImportHeaderPI>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportOutstandingClearance(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPI tmp1 = new ImportHeaderPI();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        tmp1.FileName = dt["FileName"].ToString();
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.IdVendor = dt["IdVendor"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.InvoiceDate = Convert.ToDateTime(dt["InvoiceDate"]);
                        tmp1.GrandTotal = Convert.ToDecimal(dt["GrandTotal"]);
                        tmp1.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp1.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp1.RowMD1 = dt["RowMD1"].ToString();
                        tmp1.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp1.RowMD2 = dt["RowMD2"].ToString();
                        tmp1.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp1.RowMD3 = dt["RowMD3"].ToString();
                        tmp1.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp1.TotalAmount = Convert.ToDecimal(dt["TotalAmount"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPI.Add(tmp1);

                    }

                    res.Data = HeaderPI;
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

        [HttpGet("GetImportOutstandingClearanceTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingClearanceTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportOutstandingClearanceTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportHeaderPI> HeaderPI = new List<ImportHeaderPI>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportOutstandingDownPayment(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPI tmp1 = new ImportHeaderPI();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        tmp1.FileName = dt["FileName"].ToString();
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.IdVendor = dt["IdVendor"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.InvoiceDate = Convert.ToDateTime(dt["InvoiceDate"]);
                        tmp1.GrandTotal = Convert.ToDecimal(dt["GrandTotal"]);
                        tmp1.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp1.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp1.RowMD1 = dt["RowMD1"].ToString();
                        tmp1.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp1.RowMD2 = dt["RowMD2"].ToString();
                        tmp1.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp1.RowMD3 = dt["RowMD3"].ToString();
                        tmp1.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp1.TotalAmount = Convert.ToDecimal(dt["TotalAmount"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPI.Add(tmp1);

                    }

                    res.Data = HeaderPI;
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

        [HttpGet("GetImportOutstandingDownPaymentTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportOutstandingDownPaymentTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportOutstandingDownPaymentTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportDownPayment> DP = new List<ImportDownPayment>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportDP(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDownPayment tmp1 = new ImportDownPayment();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp1.IdCode = dt["IdCode"].ToString();
                        
                        tmp1.PINumber = dt["InvoiceNumber"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.IdVendor = dt["IdVendor"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.NoGL = Convert.ToInt32(dt["NoGL"]);
                        tmp1.GLDate = Convert.ToDateTime(dt["GLDate"]);
                        tmp1.PIValue = Convert.ToDecimal(dt["PIValue"]);
                        tmp1.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp1.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp1.RowMD1 = dt["RowMD1"].ToString();
                        tmp1.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp1.RowMD2 = dt["RowMD2"].ToString();
                        tmp1.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp1.RowMD3 = dt["RowMD3"].ToString();
                        tmp1.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp1.DPValue = Convert.ToDecimal(dt["DPValue"]);
                        tmp1.Kurs = Convert.ToDecimal(dt["Kurs"]);
                        tmp1.DPValueIDR = Convert.ToDecimal(dt["DPValueIDR"]);
                        tmp1.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        DP.Add(tmp1);

                    }

                    res.Data = DP;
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

        [HttpGet("GetImportDPTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportDPTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportDPTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportCustomClearance> Clearance = new List<ImportCustomClearance>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportClearanceHeader(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {

                        ImportCustomClearance Header = new ImportCustomClearance();

                        Header.Id = Convert.ToInt32(dt["Id"]);
                        Header.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        Header.IdCode = dt["IdCode"].ToString();

                        Header.PINumber = dt["InvoiceNumber"].ToString();
                        Header.PONumber = dt["PONumber"].ToString();
                        Header.IdVendor = dt["IdVendor"].ToString();
                        Header.VendorName = dt["VendorName"].ToString();
                        Header.Type = Convert.ToInt32(dt["Type"]);
                        Header.Kurs = Convert.ToDecimal(dt["Kurs"]);
                        Header.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        Header.StatusName = dt["StatusName"].ToString();

                        Clearance.Add(Header);

                    }

                    res.Data = Clearance;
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

        [HttpGet("GetImportClearanceHeaderTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportClearanceHeaderTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportClearanceHeaderTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpGet("GetImportClearanceDetail/{Id}")]
        public async Task<IActionResult> GetImportClearanceDetail(string Id)
        {
            ResultModel<ImportDataCustomClearance> res = new ResultModel<ImportDataCustomClearance>();
            ImportDataCustomClearance Clearance = new ImportDataCustomClearance();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetImportClearanceDetail(Id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetailCustomClearance Detail = new ImportDetailCustomClearance();
                        ImportCustomClearance Header = new ImportCustomClearance();

                        Header.Id = Convert.ToInt32(dt["Id"]);
                        Header.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        Header.IdCode = dt["IdCode"].ToString();

                        Header.PINumber = dt["InvoiceNumber"].ToString();
                        Header.PONumber = dt["PONumber"].ToString();
                        Header.IdVendor = dt["IdVendor"].ToString();
                        Header.VendorName = dt["VendorName"].ToString();
                        Header.Type = Convert.ToInt32(dt["Type"]);
                        Header.Kurs = Convert.ToDecimal(dt["Kurs"]);

                        Detail.MasterCustomClearanceName = dt["MasterCustomClearanceName"].ToString();
                        Detail.NoGL = Convert.ToInt32(dt["NoGL"]);
                        Detail.GLDate = Convert.ToDateTime(dt["GLDate"]);
                        Detail.Value = Convert.ToDecimal(dt["Value"]);

                        Clearance.ImportHeaders = Header;
                        Clearance.ImportDetail.Add(Detail);

                    }

                    res.Data = Clearance;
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

        [HttpGet("GetImportBalance/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportBalance(string PageNumber, string Filter)
        {
            ResultModel<List<ImportBalance>> res = new ResultModel<List<ImportBalance>>();
            List<ImportBalance> DP = new List<ImportBalance>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportBalance(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportBalance tmp1 = new ImportBalance();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.PINumber = dt["InvoiceNumber"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.IdVendor = dt["IdVendor"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.Type = Convert.ToInt32(dt["Type"]);
                        tmp1.NoGL = Convert.ToInt32(dt["NoGL"]);
                        tmp1.GLDate = Convert.ToDateTime(dt["GLDate"]);
                        tmp1.PIValue = Convert.ToDecimal(dt["PIValue"]);
                        tmp1.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp1.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp1.RowMD1 = dt["RowMD1"].ToString();
                        tmp1.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp1.RowMD2 = dt["RowMD2"].ToString();
                        tmp1.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp1.RowMD3 = dt["RowMD3"].ToString();
                        tmp1.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp1.DPValue = Convert.ToDecimal(dt["DPValue"]);
                        tmp1.Kurs = Convert.ToDecimal(dt["Kurs"]);
                        tmp1.BalanceValue = Convert.ToDecimal(dt["BalanceValue"]);
                        tmp1.BalanceValueIDR = Convert.ToDecimal(dt["BalanceValueIDR"]);
                        tmp1.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        DP.Add(tmp1);

                    }

                    res.Data = DP;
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

        [HttpGet("GetImportBalanceTotalRow/{Filter}")]
        public async Task<IActionResult> GetImportBalanceTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportBalanceTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            ImportDownPayment DP = new ImportDownPayment();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetImportTotalDP(id,_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        DP.DPValue = Convert.ToDecimal(dt["DPValue"]);
                    }

                    res.Data = DP;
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

        [HttpGet("GetImportPOHeader/{id}/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetImportPOHeader(string id, string PageNumber, string Filter)
        {
            ResultModel<List<ImportHeaderPO>> res = new ResultModel<List<ImportHeaderPO>>();
            List<ImportHeaderPO> HeaderPO = new List<ImportHeaderPO>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetImportPOHeader(id, _conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPO tmp1 = new ImportHeaderPO();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        tmp1.FileName = dt["FileName"].ToString();
                        tmp1.IdFileImage1 = Convert.ToInt32(dt["IdFileImage1"]);
                        tmp1.FileNameImage1 = dt["FileNameImage1"].ToString();
                        tmp1.IdFileImage2 = Convert.ToInt32(dt["IdFileImage2"]);
                        tmp1.FileNameImage2 = dt["FileNameImage2"].ToString();
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.PODate = Convert.ToDateTime(dt["PODate"]);
                        tmp1.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp1.TotalQtyPO = Convert.ToDecimal(dt["TotalQtyPO"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPO.Add(tmp1);
                    }

                    res.Data = HeaderPO;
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

        [HttpGet("GetImportPIDetail/{id}")]
        public async Task<IActionResult> GetImportPIDetail(string id)
        {
            ResultModel<ImportDataPI> res = new ResultModel<ImportDataPI>();
            ImportDataPI Data = new ImportDataPI();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetImportPIDetail(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetailPI tmp1 = new ImportDetailPI();
                        ImportHeaderPI tmp2 = new ImportHeaderPI();
                        ImportPIRemarks tmp3 = new ImportPIRemarks();
                        ImportPISellerBank tmp4 = new ImportPISellerBank();

                        tmp1.Id = Convert.ToInt32(dt["IDPIDetail"]);
                        tmp1.IdPIHeader = Convert.ToInt32(dt["IdPIHeader"]);
                        tmp1.IdItem = dt["IdItem"].ToString();
                        tmp1.ItemName = dt["ItemName"].ToString();
                        tmp1.Size = dt.IsNull("Size") ? string.Empty : dt["Size"].ToString();
                        tmp1.UOM = dt.IsNull("UOM") ? string.Empty : dt["UOM"].ToString();
                        tmp1.HSCode = dt["HSCode"].ToString();
                        tmp1.UnitPrice = Convert.ToDecimal(dt["UnitPrice"]);
                        tmp1.PcsBox = dt.IsNull("PcsBox") ? 0 : Convert.ToDecimal(dt["PcsBox"]);
                        tmp1.SqmBox = dt.IsNull("SqmBox") ? 0 : Convert.ToDecimal(dt["SqmBox"]);
                        tmp1.CartonBox = dt.IsNull("CartonBox") ? 0 : Convert.ToDecimal(dt["CartonBox"]);
                        tmp1.Qty = Convert.ToDecimal(dt["Qty"]);
                        tmp1.NetWeight = Convert.ToDecimal(dt["NetWeight"]);
                        tmp1.GrossWeight = Convert.ToDecimal(dt["GrossWeight"]);
                        tmp1.TotalPcs = dt.IsNull("TotalPcs") ? 0 : Convert.ToDecimal(dt["TotalPcs"]);
                        tmp1.TotalSqm = dt.IsNull("TotalSqm") ? 0 : Convert.ToDecimal(dt["TotalSqm"]);
                        tmp1.TotalNetWeight = dt.IsNull("DetailTotalNetWeight") ? 0 : Convert.ToDecimal(dt["DetailTotalNetWeight"]);
                        tmp1.TotalGrossWeight = dt.IsNull("DetailTotalGrossWeight") ? 0 : Convert.ToDecimal(dt["DetailTotalGrossWeight"]);
                        tmp1.Amount = Convert.ToDecimal(dt["Amount"]);

                        tmp2.Id = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp2.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp2.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp2.Type = Convert.ToInt32(dt["Type"]);
                        tmp2.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp2.InvoiceDate = Convert.ToDateTime(dt["InvoiceDate"]);
                        tmp2.SellerTelp = dt["SellerTelp"].ToString();
                        tmp2.SellerSalesPerson = dt["SellerSalesPerson"].ToString();
                        tmp2.FreightCost = Convert.ToDecimal(dt["FreightCost"]);
                        tmp2.InsuranceCost = Convert.ToDecimal(dt["InsuranceCost"]);
                        tmp2.TotalBoxes = Convert.ToDecimal(dt["TotalBoxes"]);
                        tmp2.TotalNetWeight = Convert.ToDecimal(dt["TotalNetWeight"]);
                        tmp2.TotalGrossWeight = Convert.ToDecimal(dt["TotalGrossWeight"]);
                        tmp2.TotalPcs = Convert.ToDecimal(dt["GrandTotalPcs"]);
                        tmp2.TotalSqm = Convert.ToDecimal(dt["GrandTotalSqm"]);
                        tmp2.TotalAmount = Convert.ToDecimal(dt["TotalAmount"]);
                        tmp2.RowMD1 = dt["RowMD1"].ToString();
                        tmp2.RowMD1Value = Convert.ToDecimal(dt["RowMD1Value"]);
                        tmp2.RowMD2 = dt["RowMD2"].ToString();
                        tmp2.RowMD2Value = Convert.ToDecimal(dt["RowMD2Value"]);
                        tmp2.RowMD3 = dt["RowMD3"].ToString();
                        tmp2.RowMD3Value = Convert.ToDecimal(dt["RowMD3Value"]);
                        tmp2.GrandTotal = Convert.ToDecimal(dt["GrandTotal"]);

                        tmp3.Incoterm = dt["Incoterm"].ToString();
                        tmp3.PortOfLoading = dt["PortOfLoading"].ToString();
                        tmp3.TOP = dt["TermOfPayment"].ToString();
                        tmp3.Destination = dt["Destination"].ToString();
                        tmp3.TotalParty = dt["TotalParty"].ToString();
                        tmp3.DeliveryTime = dt["DeliveryTime"].ToString();
                        tmp3.PartialShipment = dt["PartialShipment"].ToString();
                        tmp3.Transhipment = dt["Transhipment"].ToString();
                        tmp3.BrandMarks = dt["BrandMarks"].ToString();
                        tmp3.EBSCIC = dt["EBSCIC"].ToString();

                        tmp4.Beneficiary = dt["Beneficiary"].ToString();
                        tmp4.Address = dt["Address"].ToString();
                        tmp4.Bank = dt["Bank"].ToString();
                        tmp4.BankAddress = dt["BankAddress"].ToString();
                        tmp4.BillTo = dt["BillTo"].ToString();
                        tmp4.AccountNo = dt["AccountNo"].ToString();
                        tmp4.SwiftCode = dt["SwiftCode"].ToString();

                        tmp2.VendorName = dt["VendorName"].ToString();
                        tmp2.VendorAddress = dt["VendorAddress"].ToString();
                        tmp2.IdCode = dt["IdCode"].ToString();

                        //tmp1.QtyIC = Convert.ToInt32(dt["QTYIC"]);

                        Data.ImportDetailPI.Add(tmp1);
                        Data.ImportHeadersPI = tmp2;
                        Data.ImportPIRemarks = tmp3;
                        Data.ImportPISellerBank = tmp4;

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

        [HttpGet("GetImportPODetail/{id}")]
        public async Task<IActionResult> GetImportPODetail(string id)
        {
            ResultModel<ImportDataPO> res = new ResultModel<ImportDataPO>();
            ImportDataPO Data = new ImportDataPO();
            DataTable HeaderData = new DataTable();
            DataTable HeaderDataGL = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetImportPODetail(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDetailPO tmp1 = new ImportDetailPO();
                        ImportHeaderPO tmp2 = new ImportHeaderPO();

                        tmp1.Id = Convert.ToInt32(dt["IDPODetail"]);
                        tmp1.IdPOHeader = Convert.ToInt32(dt["IdImportPOHeader"]);
                        tmp1.IdItem = dt["IdItem"].ToString();
                        tmp1.ItemName = dt["ItemName"].ToString();
                        tmp1.Qty = Convert.ToDecimal(dt["Qty"]);
                        tmp1.UOM = dt["UOM"].ToString();
                        tmp1.UnitPrice = Convert.ToDecimal(dt["UnitPrice"]);
                        tmp1.Amount = Convert.ToDecimal(dt["Amount"]);
                        tmp1.DirectUnitCost = Convert.ToDecimal(dt["DirectUnitCost"]);
                        tmp1.VAT = dt["VAT"].ToString();
                        tmp1.AmountExclVAT = Convert.ToDecimal(dt["AmountExclVAT"]);

                        tmp2.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp2.IdImportPIHeader = Convert.ToInt32(dt["IdImportPIHeader"]);
                        tmp2.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp2.PONumber = dt["PONumber"].ToString();
                        tmp2.PODate = Convert.ToDateTime(dt["PODate"]);
                        tmp2.IdVendor = dt["IdVendor"].ToString();
                        tmp2.VendorName = dt["VendorName"].ToString();
                        tmp2.IdSite = Convert.ToInt32(dt["IdSite"].ToString());
                        tmp2.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp2.IdCode = dt["IdCode"].ToString();

                        Data.ImportDetailPO.Add(tmp1);
                        Data.ImportHeadersPO = tmp2;
                    }

                }


                HeaderDataGL = DAService.GetImportPODetailGL(id, _conString);
                if (HeaderDataGL.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderDataGL.Rows)
                    {
                        ImportDetailPOGL tmp3 = new ImportDetailPOGL();

                        tmp3.Id = Convert.ToInt32(dt["IDPODetail"]);
                        tmp3.IdPOHeader = Convert.ToInt32(dt["IdImportPOHeader"]);
                        tmp3.IdItem = dt["IdItem"].ToString();
                        tmp3.ItemName = dt["ItemName"].ToString();
                        tmp3.Qty = Convert.ToDecimal(dt["Qty"]);
                        tmp3.UnitPrice = Convert.ToDecimal(dt["UnitPrice"]);
                        tmp3.Amount = Convert.ToDecimal(dt["Amount"]);
                        tmp3.DirectUnitCost = Convert.ToDecimal(dt["DirectUnitCost"]);
                        tmp3.VAT = dt["VAT"].ToString();
                        tmp3.AmountExclVAT = Convert.ToDecimal(dt["AmountExclVAT"]);

                        Data.ImportDetailPOGL.Add(tmp3);
                    }
                }

                if (Data != null)
                {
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

        [HttpPost("EditImportHeaderStatusPI")]
        public async Task<IActionResult> EditImportHeaderStatusPI(QueryModel<ImportHeaderPI> data)
        {
            ResultModel<QueryModel<ImportHeaderPI>> res = new ResultModel<QueryModel<ImportHeaderPI>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderStatusPI(data, _conString);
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

        [HttpPost("EditImportHeaderStatusPO")]
        public async Task<IActionResult> EditImportHeaderStatusPO(QueryModel<ImportHeaderPO> data)
        {
            ResultModel<QueryModel<ImportHeaderPO>> res = new ResultModel<QueryModel<ImportHeaderPO>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditImportHeaderStatusPO(data, _conString);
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

        [HttpGet("GetImportPIHeaderStatus/{id}")]
        public async Task<IActionResult> GetImportPIHeaderStatus(string id)
        {
            ResultModel<List<ImportHeaderPI>> res = new ResultModel<List<ImportHeaderPI>>();
            List<ImportHeaderPI> HeaderPI = new List<ImportHeaderPI>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetImportPIHeaderStatus(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPI tmp1 = new ImportHeaderPI();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"]);
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        tmp1.InvoiceDate = Convert.ToDateTime(dt["InvoiceDate"]);
                        tmp1.GrandTotal = Convert.ToDecimal(dt["GrandTotal"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPI.Add(tmp1);

                    }

                    res.Data = HeaderPI;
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

        [HttpGet("GetImportPOHeaderStatus/{id}")]
        public async Task<IActionResult> GetImportPOHeaderStatus(string id)
        {
            ResultModel<List<ImportHeaderPO>> res = new ResultModel<List<ImportHeaderPO>>();
            List<ImportHeaderPO> HeaderPO = new List<ImportHeaderPO>();
            DataTable HeaderData = new DataTable();

            IActionResult actionResult = null;

            try
            {
                HeaderData = DAService.GetImportPOHeaderStatus(id, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportHeaderPO tmp1 = new ImportHeaderPO();

                        tmp1.Id = Convert.ToInt32(dt["Id"]);
                        tmp1.IdImportHeader = Convert.ToInt32(dt["IdImportHeader"]);
                        tmp1.IdCode = dt["IdCode"].ToString();
                        tmp1.IdFile = Convert.ToInt32(dt["IdFile"].ToString());
                        tmp1.IdFileImage1 = Convert.ToInt32(dt["IdFileImage1"].ToString());
                        tmp1.IdFileImage2 = Convert.ToInt32(dt["IdFileImage2"].ToString());
                        tmp1.VendorName = dt["VendorName"].ToString();
                        tmp1.PONumber = dt["PONumber"].ToString();
                        tmp1.PODate = Convert.ToDateTime(dt["PODate"]);
                        tmp1.Status = Convert.ToInt32(dt["IdStatus"]);
                        tmp1.StatusName = dt["StatusName"].ToString();
                        HeaderPO.Add(tmp1);

                    }

                    res.Data = HeaderPO;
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

        [HttpGet("GetImportFile/{FileName}")]
        public async Task<IActionResult> GetImportFile(string FileName)
        {
            ResultModel<List<StreamData>> res = new ResultModel<List<StreamData>>();
            List<StreamData> ListData = new List<StreamData>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportFile(FileName, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StreamData temp1 = new StreamData();

                        temp1.fileName = dt["FileName"].ToString();
                        temp1.fileType = dt["FileType"].ToString();
                        temp1.fileSize = Convert.ToInt64(dt["Size"]);

                        ListData.Add(temp1);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<StreamData> ListData = new List<StreamData>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportPIFile(FileName, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StreamData temp1 = new StreamData();

                        temp1.fileName = dt["FileName"].ToString();
                        temp1.fileType = dt["FileType"].ToString();
                        temp1.fileSize = Convert.ToInt64(dt["Size"]);

                        ListData.Add(temp1);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<StreamData> ListData = new List<StreamData>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportPOFile(FileName, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StreamData temp1 = new StreamData();

                        temp1.fileName = dt["FileName"].ToString();
                        temp1.fileType = dt["FileType"].ToString();
                        temp1.fileSize = Convert.ToInt64(dt["Size"]);

                        ListData.Add(temp1);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            StreamData Data = new StreamData();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                HeaderData = DAService.GetImportFileById(IdFile, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Data.fileName = dt["FileName"].ToString();
                        Data.fileType = dt["FileType"].ToString();
                        Data.filePath = dt["FilePath"].ToString();
                        Data.fileSize = Convert.ToInt64(dt["Size"]);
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

        [HttpGet("GetImportFilePIById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePIById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            StreamData Data = new StreamData();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                HeaderData = DAService.GetImportFilePIById(IdFile, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Data.fileName = dt["FileName"].ToString();
                        Data.fileType = dt["FileType"].ToString();
                        Data.filePath = dt["FilePath"].ToString();
                        Data.fileSize = Convert.ToInt64(dt["Size"]);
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

        [HttpGet("GetImportFilePOById/{IdFile}")]
        public async Task<IActionResult> GetImportFilePOById(string IdFile)
        {
            ResultModel<StreamData> res = new ResultModel<StreamData>();
            StreamData Data = new StreamData();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                HeaderData = DAService.GetImportFilePOById(IdFile, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        Data.fileName = dt["FileName"].ToString();
                        Data.fileType = dt["FileType"].ToString();
                        Data.filePath = dt["FilePath"].ToString();
                        Data.fileSize = Convert.ToInt64(dt["Size"]);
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

        [HttpGet("GetVendorSignature/{PageNumber}/{Filter}")]
        public async Task<IActionResult> GetVendorSignature(string PageNumber, string Filter)
        {
            ResultModel<List<ImportDataSupplierSignature>> res = new ResultModel<List<ImportDataSupplierSignature>>();
            List<ImportDataSupplierSignature> Data = new List<ImportDataSupplierSignature>();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetVendorSignature(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataSupplierSignature tmpdata = new ImportDataSupplierSignature();

                        tmpdata.Id = Convert.ToInt32(dt["Id"]);
                        tmpdata.Stream.fileName = dt["FileName"].ToString();
                        tmpdata.Stream.fileType = dt["FileType"].ToString();
                        tmpdata.Stream.filePath = dt["FilePath"].ToString();
                        tmpdata.IdVendor = dt["IdVendor"].ToString();
                        tmpdata.VendorName = dt["VendorName"].ToString();
                        tmpdata.PICName = dt["PICName"].ToString();

                        Data.Add(tmpdata);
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

        [HttpGet("GetVendorSignatureTotalRow/{Filter}")]
        public async Task<IActionResult> GetVendorSignatureTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetVendorSignatureTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportDataUserSignature> Data = new List<ImportDataUserSignature>();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetUserSignature(_conString, PageNumber, _RowsOfPage, Filter);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataUserSignature tmpdata = new ImportDataUserSignature();

                        tmpdata.Id = Convert.ToInt32(dt["Id"]);
                        tmpdata.Stream.fileName = dt["FileName"].ToString();
                        tmpdata.Stream.fileType = dt["FileType"].ToString();
                        tmpdata.Stream.filePath = dt["FilePath"].ToString();
                        tmpdata.Username = dt["Username"].ToString();
                        Data.Add(tmpdata);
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

        [HttpGet("GetUserSignatureTotalRow/{Filter}")]
        public async Task<IActionResult> GetUserSignatureTotalRow(string Filter)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                if (Filter == "|*|")
                {
                    Filter = "";
                }
                HeaderData = DAService.GetUserSignatureTotalRow(_conString, _RowsOfPage, Filter);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
            List<ImportDataSupplierSignature> Data = new List<ImportDataSupplierSignature>();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                HeaderData = DAService.GetVendorSignatureById(IdVendor, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataSupplierSignature tmpdata = new ImportDataSupplierSignature();

                        tmpdata.Id = Convert.ToInt32(dt["Id"]);
                        tmpdata.Stream.fileName = dt["FileName"].ToString();
                        tmpdata.Stream.fileType = dt["FileType"].ToString();
                        tmpdata.Stream.filePath = dt["FilePath"].ToString();
                        tmpdata.IdVendor = dt["IdVendor"].ToString();
                        tmpdata.VendorName = dt["VendorName"].ToString();
                        tmpdata.PICName = dt["PICName"].ToString();

                        Data.Add(tmpdata);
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

        [HttpGet("GetUserSignatureById/{Username}")]
        public async Task<IActionResult> GetUserSignatureById(string Username)
        {
            ResultModel<List<ImportDataUserSignature>> res = new ResultModel<List<ImportDataUserSignature>>();
            List<ImportDataUserSignature> Data = new List<ImportDataUserSignature>();
            DataTable HeaderData = new DataTable();
            IActionResult? actionResult = null;


            try
            {
                HeaderData = DAService.GetUserSignatureById(Username, _conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataUserSignature tmpdata = new ImportDataUserSignature();

                        tmpdata.Id = Convert.ToInt32(dt["Id"]);
                        tmpdata.Stream.fileName = dt["FileName"].ToString();
                        tmpdata.Stream.fileType = dt["FileType"].ToString();
                        tmpdata.Stream.filePath = dt["FilePath"].ToString();
                        tmpdata.Username = dt["Username"].ToString();

                        Data.Add(tmpdata);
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

        [HttpPost("EditMasterVendorSignature")]
        public async Task<IActionResult> EditMasterVendorSignature(QueryModel<ImportDataSupplierSignature> data)
        {
            ResultModel<QueryModel<ImportDataSupplierSignature>> res = new ResultModel<QueryModel<ImportDataSupplierSignature>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditMasterVendorSignature(data, _conString);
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

        [HttpPost("EditMasterUserSignature")]
        public async Task<IActionResult> EditMasterUserSignature(QueryModel<ImportDataUserSignature> data)
        {
            ResultModel<QueryModel<ImportDataUserSignature>> res = new ResultModel<QueryModel<ImportDataUserSignature>>();
            List<int> listInt = new List<int>();
            DataTable IdHeader = new DataTable("Id");
            IActionResult actionResult = null;

            try
            {
                bool val = DAService.EditMasterUserSignature(data, _conString);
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

        [HttpGet("GetImportProgressExport/{idCategory}")]
        public async Task<IActionResult> GetImportProgressExport(string idCategory)
        {
            ResultModel<List<ImportDataProgress>> res = new ResultModel<List<ImportDataProgress>>();
            List<ImportDataProgress> ListData = new List<ImportDataProgress>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;


            try
            {
                HeaderData = DAService.GetImportProgressExport(_conString, idCategory);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ImportDataProgress temp1 = new ImportDataProgress();

                        temp1.ImportHeaders.Id = Convert.ToInt32(dt["Id"]);
                        temp1.ImportHeaders.IdCode = dt["IdCode"].ToString();
                        temp1.ImportHeaders.SiteName = dt["SiteName"].ToString();
                        temp1.ImportHeaders.CategoryName = dt["CategoryName"].ToString();
                        temp1.ImportHeaders.VendorName = dt["VendorName"].ToString();
                        temp1.ImportHeaders.Status = Convert.ToInt32(dt["IdStatus"]);
                        temp1.ImportHeaders.StatusName = dt["StatusName"].ToString();
                        temp1.ImportHeaders.SumbitFinanceDate = (dt["DP"] != DBNull.Value) ? Convert.ToDateTime(dt["DP"]) : DateTime.MinValue;
                        temp1.ImportHeaders.Payment = (dt["Payment"] != DBNull.Value) ? Convert.ToDateTime(dt["Payment"]) : DateTime.MinValue;
                        temp1.ImportHeaders.PlanETA = (dt["PlanETA"] != DBNull.Value) ? dt["PlanETA"].ToString() : string.Empty;
                        temp1.ImportHeaders.ETD = (dt["ETD"] != DBNull.Value) ? Convert.ToDateTime(dt["ETD"]) : DateTime.MinValue;
                        temp1.ImportHeaders.ETA = (dt["ETA"] != DBNull.Value) ? Convert.ToDateTime(dt["ETA"]) : DateTime.MinValue;
                        temp1.ImportHeaders.Note = dt["Note"].ToString();
                        temp1.ImportHeadersPI.InvoiceNumber = dt["InvoiceNumber"].ToString();
                        temp1.ImportHeadersPI.InvoiceDate = (dt["InvoiceDate"] != DBNull.Value) ? Convert.ToDateTime(dt["InvoiceDate"]) : DateTime.MinValue;
                        temp1.ImportHeadersPO.PONumber = dt["PONumber"].ToString();
                        temp1.ImportHeadersPO.PODate = (dt["PODate"] != DBNull.Value) ? Convert.ToDateTime(dt["PODate"]) : DateTime.MinValue;
                        temp1.ImportPIRemarks.TOP = dt["TermOfPayment"].ToString();
                        temp1.ImportPIRemarks.PortOfLoading = dt["PortOfLoading"].ToString();
                        temp1.ImportPIRemarks.Destination = dt["Destination"].ToString();
                        temp1.ReceiveDCDate = (dt["ReceiveDCDate"] != DBNull.Value) ? Convert.ToDateTime(dt["ReceiveDCDate"]) : DateTime.MinValue;
                        temp1.ImportPIRemarks.Incoterm = dt["Incoterm"].ToString();
                        temp1.ImportPIRemarks.TotalParty = dt["TotalParty"].ToString();
                        temp1.ImportPIRemarks.EBSCIC = dt["EBSCIC"].ToString();
                        temp1.ImportPIRemarks.DeliveryTime = dt["DeliveryTime"].ToString();
                        temp1.StartDate = (dt["StartDate"] != DBNull.Value) ? Convert.ToDateTime(dt["StartDate"]) : DateTime.MinValue;
                        temp1.LastDate = (dt["LastDate"] != DBNull.Value) ? Convert.ToDateTime(dt["LastDate"]) : DateTime.MinValue;
                        temp1.TotalDays = (dt["TotalDays"] != DBNull.Value) ? Convert.ToInt32(dt["TotalDays"]) : 0;

                        ListData.Add(temp1);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
