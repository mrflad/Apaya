using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.ReceiveWMS;
using SCDA.Models;
using System.Data;
using SCDA.Services;


namespace SCDA.Controllers
{
    [Route("api/ReceiveWMSDA")]
    [ApiController]
    public class ReceiveWMSController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        ReceiveWMSService ReceiveWMSService = new ReceiveWMSService();

        public ReceiveWMSController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageReceiveWMS");
        }


        #region Get

        [HttpPost("GetReceiveWMSHeaderStatus")]
        public async Task<IActionResult> GetReceiveWMSHeaderStatus(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            List<ReceiveWMSHeader> Data = new List<ReceiveWMSHeader>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSHeaderStatus(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSHeader tmp = new ReceiveWMSHeader();

                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.TrailerId = dt["TrailerId"].ToString() ?? string.Empty;
                        tmp.Warehouse = dt["Warehouse"].ToString() ?? string.Empty;
                        tmp.WarehouseName = dt["WarehouseName"].ToString() ?? string.Empty;
                        tmp.SourceId = dt["SourceId"].ToString() ?? string.Empty;
                        tmp.SourceName = dt["SourceName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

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

        [HttpPost("GetReceiveWMSHeaderPage")]
        public async Task<IActionResult> GetReceiveWMSHeaderPage(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();
            List<ReceiveWMSHeader> Data = new List<ReceiveWMSHeader>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSHeaderPage(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSHeader tmp = new ReceiveWMSHeader();

                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.TrailerId = dt["TrailerId"].ToString() ?? string.Empty;
                        tmp.Warehouse = dt["Warehouse"].ToString() ?? string.Empty;
                        tmp.WarehouseName = dt["WarehouseName"].ToString() ?? string.Empty;
                        tmp.SourceId = dt["SourceId"].ToString() ?? string.Empty;
                        tmp.SourceName = dt["SourceName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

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

        [HttpPost("GetReceiveWMSHeaderPageTotal")]
        public async Task<IActionResult> GetReceiveWMSHeaderPageTotal(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSHeaderPageTotal(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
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

        [HttpPost("GetReceiveWMSSCALETrailerIdPage")]
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPage(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSTrailer>> res = new ResultModel<List<ReceiveWMSTrailer>>();
            List<ReceiveWMSTrailer> Data = new List<ReceiveWMSTrailer>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSSCALETrailerIdPage(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSTrailer tmp = new ReceiveWMSTrailer();

                        tmp.ReceiveTrailerId = dt["ReceiveTrailerId"]?.ToString() ?? string.Empty;
                        tmp.Warehouse = dt["Warehouse"]?.ToString() ?? string.Empty;
                        tmp.TONo = dt["TONo"]?.ToString() ?? string.Empty;
                        tmp.LMNo = dt["LMNo"]?.ToString() ?? string.Empty;
                        tmp.TRNo = dt["TRNo"]?.ToString() ?? string.Empty;
                        tmp.GINo = dt["GINo"]?.ToString() ?? string.Empty;
                        tmp.InternalReceiptNo = dt["InternalReceiptNo"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptNo"]) : 0;
                        tmp.TrailerId = dt["TrailerId"]?.ToString() ?? string.Empty;
                        tmp.Remark = dt["Remark"]?.ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUserName = dt["AuditUserName"]?.ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"]?.ToString() ?? string.Empty;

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

        [HttpPost("GetReceiveWMSSCALETrailerIdPageTotal")]
        public async Task<IActionResult> GetReceiveWMSSCALETrailerIdPageTotal(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSSCALETrailerIdPageTotal(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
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

        [HttpPost("GetReceiveWMSHeader")]
        public async Task<IActionResult> GetReceiveWMSHeader(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            ReceiveWMSHeader Data = new ReceiveWMSHeader();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSHeader(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSHeader tmp = new ReceiveWMSHeader();

                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.TrailerId = dt["TrailerId"].ToString() ?? string.Empty;
                        tmp.Warehouse = dt["Warehouse"].ToString() ?? string.Empty;
                        tmp.WarehouseName = dt["WarehouseName"].ToString() ?? string.Empty;
                        tmp.SourceId = dt["SourceId"].ToString() ?? string.Empty;
                        tmp.SourceName = dt["SourceName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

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

        [HttpPost("GetReceiveWMSChecker")]
        public async Task<IActionResult> GetReceiveWMSChecker(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            List<ReceiveWMSChecker> Data = new List<ReceiveWMSChecker>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSChecker(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSChecker tmp = new ReceiveWMSChecker();

                        tmp.ReceiveCheckerHeaderId = dt["ReceiveCheckerHeaderId"].ToString() ?? string.Empty;
                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.InternalReceiptLineNumber = dt["InternalReceiptLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptLineNumber"]) : 0;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.ConvertedLocQty = dt["ConvertedLocQty"] != DBNull.Value ? Convert.ToDecimal(dt["ConvertedLocQty"]) : 0;
                        tmp.ConvertedLocUm = dt["ConvertedLocUm"].ToString() ?? string.Empty;
                        tmp.Lottable = dt["Lottable"].ToString() ?? string.Empty;
                        tmp.LotExpiration = dt["LotExpiration"].ToString() ?? string.Empty;
                        tmp.LicencePlate = dt["LicencePlate"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.DispositionCode = dt["DispositionCode"].ToString() ?? string.Empty;
                        tmp.DispositionCodeName = dt["DispositionCodeName"].ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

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

        [HttpPost("GetReceiveWMSDetail")]
        public async Task<IActionResult> GetReceiveWMSDetail(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSDetail>> res = new ResultModel<List<ReceiveWMSDetail>>();
            List<ReceiveWMSDetail> Data = new List<ReceiveWMSDetail>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSDetail(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSDetail tmp = new ReceiveWMSDetail();

                        tmp.ReceiveDetailId = dt["ReceiveDetailId"].ToString() ?? string.Empty;
                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.ReceiptId = dt["ReceiptId"].ToString() ?? string.Empty;
                        tmp.ReceiptType = dt["ReceiptType"].ToString() ?? string.Empty;
                        tmp.PurchaseOrderId = dt["PurchaseOrderId"].ToString() ?? string.Empty;
                        tmp.PurchaseOrderLineNumber = dt["PurchaseOrderLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["PurchaseOrderLineNumber"]) : 0;
                        tmp.InternalOrderLineNumber = dt["InternalOrderLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalOrderLineNumber"]) : 0;
                        tmp.InternalReceiptNumber = dt["InternalReceiptNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptNumber"]) : 0;
                        tmp.InternalReceiptLineNumber = dt["InternalReceiptLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptLineNumber"]) : 0;
                        tmp.ERPOrderLineNum = dt["ERPOrderLineNum"].ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.OriginalTotalQuantity = dt["OriginalTotalQuantity"] != DBNull.Value ? Convert.ToDecimal(dt["OriginalTotalQuantity"]) : 0;
                        tmp.TotalQty = dt["TotalQty"] != DBNull.Value ? Convert.ToDecimal(dt["TotalQty"]) : 0;
                        tmp.OpenQty = dt["OpenQty"] != DBNull.Value ? Convert.ToDecimal(dt["OpenQty"]) : 0;
                        tmp.ReceivedQty = dt["ReceivedQty"] != DBNull.Value ? Convert.ToDecimal(dt["ReceivedQty"]) : 0;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.LotControlled = dt["LotControlled"] != DBNull.Value ? Convert.ToBoolean(dt["LotControlled"]) : false;
                        tmp.Notes = dt["Notes"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.Remarks = dt["Remarks"].ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

                        tmp.UserDef1 = dt["UserDef1"].ToString() ?? string.Empty;
                        tmp.Length = dt["Length"] != DBNull.Value ? Convert.ToDecimal(dt["Length"]) : 0;
                        tmp.Width = dt["Width"] != DBNull.Value ? Convert.ToDecimal(dt["Width"]) : 0;
                        tmp.Height = dt["Height"] != DBNull.Value ? Convert.ToDecimal(dt["Height"]) : 0;
                        tmp.DimensionUm = dt["DimensionUm"].ToString() ?? string.Empty;
                        tmp.Volume = dt["Volume"] != DBNull.Value ? Convert.ToDecimal(dt["Volume"]) : 0;
                        tmp.TotalVolume = dt["TotalVolume"] != DBNull.Value ? Convert.ToDecimal(dt["TotalVolume"]) : 0;
                        tmp.Weight = dt["Weight"] != DBNull.Value ? Convert.ToDecimal(dt["Weight"]) : 0;
                        tmp.WeightUm = dt["WeightUm"].ToString() ?? string.Empty;
                        tmp.TotalWeight = dt["TotalWeight"] != DBNull.Value ? Convert.ToDecimal(dt["TotalWeight"]) : 0;
                        tmp.ItemCategory1 = dt["ItemCategory1"]?.ToString() ?? string.Empty;
                        tmp.ItemCategory2 = dt["ItemCategory2"]?.ToString() ?? string.Empty;
                        tmp.ItemCategory3 = dt["ItemCategory3"]?.ToString() ?? string.Empty;
                        tmp.ItemCategory4 = dt["ItemCategory4"]?.ToString() ?? string.Empty;
                        tmp.ItemCategory5 = dt["ItemCategory5"]?.ToString() ?? string.Empty;
                        tmp.ItemCategory6 = dt["ItemCategory6"]?.ToString() ?? string.Empty;
                        tmp.NoSuratJalan = dt["NoSuratJalan"]?.ToString() ?? string.Empty;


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

        [HttpPost("GetReceiveWMSStatus")]
        public async Task<IActionResult> GetReceiveWMSStatus(QueryModel<string> data)
        {
            ResultModel<List<ReceiveWMSStatus>> res = new ResultModel<List<ReceiveWMSStatus>>();
            List<ReceiveWMSStatus> Data = new List<ReceiveWMSStatus>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSStatus( _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSStatus tmp = new ReceiveWMSStatus();

                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.StatusName = dt["StatusName"].ToString() ?? string.Empty;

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

        [HttpPost("GetReceiveWMSBarcode")]
        public async Task<IActionResult> GetReceiveWMSBarcode(QueryModel<ReceiveWMSMasterItem> data)
        {
            ResultModel<List<ReceiveWMSMasterItem>> res = new ResultModel<List<ReceiveWMSMasterItem>>();
            List<ReceiveWMSMasterItem> Data = new List<ReceiveWMSMasterItem>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSBarcode(data.Data,_conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSMasterItem tmp = new ReceiveWMSMasterItem();

                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.Barcode = dt["Barcode"].ToString() ?? string.Empty;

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

        [HttpPost("GetReceiveWMSHeaderByTrailerId")]
        public async Task<IActionResult> GetReceiveWMSHeaderByTrailerId(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();
            ReceiveWMSHeader Data = new ReceiveWMSHeader();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSHeaderByTrailerId(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSHeader tmp = new ReceiveWMSHeader();

                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.TrailerId = dt["TrailerId"].ToString() ?? string.Empty;
                        tmp.Warehouse = dt["Warehouse"].ToString() ?? string.Empty;
                        tmp.WarehouseName = dt["WarehouseName"].ToString() ?? string.Empty;
                        tmp.SourceId = dt["SourceId"].ToString() ?? string.Empty;
                        tmp.SourceName = dt["SourceName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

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

        [HttpPost("GetReceiveWMSCheckerByUser")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUser(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            List<ReceiveWMSChecker> Data = new List<ReceiveWMSChecker>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSCheckerByUser(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSChecker tmp = new ReceiveWMSChecker();

                        tmp.ReceiveCheckerHeaderId = dt["ReceiveCheckerHeaderId"].ToString() ?? string.Empty;
                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.InternalReceiptLineNumber = dt["InternalReceiptLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptLineNumber"]) : 0;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.ConvertedLocQty = dt["ConvertedLocQty"] != DBNull.Value ? Convert.ToDecimal(dt["ConvertedLocQty"]) : 0;
                        tmp.ConvertedLocUm = dt["ConvertedLocUm"].ToString() ?? string.Empty;
                        tmp.Lottable = dt["Lottable"].ToString() ?? string.Empty;
                        tmp.LotExpiration = dt["LotExpiration"].ToString() ?? string.Empty;
                        tmp.LicencePlate = dt["LicencePlate"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.DispositionCode = dt["DispositionCode"].ToString() ?? string.Empty;
                        tmp.DispositionCodeName = dt["DispositionCodeName"].ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                        tmp.TrailerId = dt["TrailerId"].ToString() ?? string.Empty;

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

        [HttpPost("GetReceiveWMSCheckerByUserPage")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPage(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            List<ReceiveWMSChecker> Data = new List<ReceiveWMSChecker>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSCheckerByUserPage(data.Data, _conString, Convert.ToInt32(_RowsOfPage), data.userEmail);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSChecker tmp = new ReceiveWMSChecker();

                        tmp.ReceiveCheckerHeaderId = dt["ReceiveCheckerHeaderId"].ToString() ?? string.Empty;
                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.InternalReceiptLineNumber = dt["InternalReceiptLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptLineNumber"]) : 0;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.ConvertedLocQty = dt["ConvertedLocQty"] != DBNull.Value ? Convert.ToDecimal(dt["ConvertedLocQty"]) : 0;
                        tmp.ConvertedLocUm = dt["ConvertedLocUm"].ToString() ?? string.Empty;
                        tmp.Lottable = dt["Lottable"].ToString() ?? string.Empty;
                        tmp.LotExpiration = dt["LotExpiration"].ToString() ?? string.Empty;
                        tmp.LicencePlate = dt["LicencePlate"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.DispositionCode = dt["DispositionCode"].ToString() ?? string.Empty;
                        tmp.DispositionCodeName = dt["DispositionCodeName"].ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                        tmp.TrailerId = dt["TrailerId"].ToString() ?? string.Empty;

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

        [HttpPost("GetReceiveWMSCheckerByUserPageTotal")]
        public async Task<IActionResult> GetReceiveWMSCheckerByUserPageTotal(QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSCheckerByUserPageTotal(data.Data, _conString, Convert.ToInt32(_RowsOfPage), data.userEmail);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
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

        [HttpPost("GetReceiveWMSCheckLicencePlate")]
        public async Task<IActionResult> GetReceiveWMSCheckLicencePlate(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();
            List<ReceiveWMSChecker> Data = new List<ReceiveWMSChecker>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSCheckLicencePlate(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSChecker tmp = new ReceiveWMSChecker();

                        tmp.ReceiveCheckerHeaderId = dt["ReceiveCheckerHeaderId"].ToString() ?? string.Empty;
                        tmp.ReceiveHeaderId = dt["ReceiveHeaderId"].ToString() ?? string.Empty;
                        tmp.InternalReceiptLineNumber = dt["InternalReceiptLineNumber"] != DBNull.Value ? Convert.ToInt32(dt["InternalReceiptLineNumber"]) : 0;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.ConvertedLocQty = dt["ConvertedLocQty"] != DBNull.Value ? Convert.ToDecimal(dt["ConvertedLocQty"]) : 0;
                        tmp.ConvertedLocUm = dt["ConvertedLocUm"].ToString() ?? string.Empty;
                        tmp.Lottable = dt["Lottable"].ToString() ?? string.Empty;
                        tmp.LotExpiration = dt["LotExpiration"].ToString() ?? string.Empty;
                        tmp.LicencePlate = dt["LicencePlate"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.DispositionCode = dt["DispositionCode"].ToString() ?? string.Empty;
                        tmp.DispositionCodeName = dt["DispositionCodeName"].ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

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

        [HttpPost("GetReceiveWMSSCALE")]
        public async Task<IActionResult> GetReceiveWMSSCALE(QueryModel<ReceiveWMSScaleData> data)
        {
            ResultModel<List<ReceiveWMSScaleData>> res = new ResultModel<List<ReceiveWMSScaleData>>();
            List<ReceiveWMSScaleData> Data = new List<ReceiveWMSScaleData>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSSCALE(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow row in Tmp.Rows)
                    {
                        var item = new ReceiveWMSScaleData
                        {
                            ReceiveScaleId = row["ReceiveScaleId"]?.ToString() ?? string.Empty,
                            ReceiveHeaderId = row["ReceiveHeaderId"]?.ToString() ?? string.Empty,
                            InternalReceiptNumber = row["InternalReceiptNumber"] != DBNull.Value ? Convert.ToInt32(row["InternalReceiptNumber"]) : 0,
                            InternalReceiptLineNumber = row["InternalReceiptLineNumber"] != DBNull.Value ? Convert.ToInt32(row["InternalReceiptLineNumber"]) : 0,
                            ItemNo = row["ItemNo"]?.ToString() ?? string.Empty,
                            ItemName = row["ItemName"]?.ToString() ?? string.Empty,
                            Qty = row["Qty"] != DBNull.Value ? Convert.ToDecimal(row["Qty"]) : 0,
                            UOM = row["UOM"]?.ToString() ?? string.Empty,
                            ConvertedLocQty = row["ConvertedLocQty"] != DBNull.Value ? Convert.ToDecimal(row["ConvertedLocQty"]) : 0,
                            ConvertedLocUm = row["ConvertedLocUm"].ToString() ?? string.Empty,
                            Lottable = row["Lottable"]?.ToString() ?? string.Empty,
                            LotExpiration = row["LotExpiration"]?.ToString() ?? string.Empty,
                            LicencePlate = row["LicencePlate"]?.ToString() ?? string.Empty,
                            Status = row["Status"] != DBNull.Value ? Convert.ToInt32(row["Status"]) : 0,
                            Remark = row["Remark"]?.ToString() ?? string.Empty,
                            ReceivingPreferences = row["ReceivingPreferences"]?.ToString() ?? string.Empty,
                            InternalRecContainerNumbers = row["InternalRecContainerNumbers"] != DBNull.Value ? Convert.ToInt32(row["InternalRecContainerNumbers"]) : 0,
                            DispositionCode = row["DispositionCode"].ToString() ?? string.Empty,
                            DispositionCodeName = row["DispositionCodeName"].ToString() ?? string.Empty,
                            AuditUserName = row["AuditUserName"]?.ToString() ?? string.Empty,
                            AuditDateTime = row["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(row["AuditDateTime"]) : DateTime.MinValue,
                            AuditActivity = row["AuditActivity"]?.ToString() ?? string.Empty,
                        };

                        Data.Add(item);
                    }

                    res.Data = Data;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";
                    return Ok(res);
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

        [HttpPost("GetReceiveWMSCheckTrailerId")]
        public async Task<IActionResult> GetReceiveWMSCheckTrailerId(QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<bool> res = new ();
            bool result = false;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSCheckTrailerId(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        var intData = dt["Number"] != DBNull.Value ? Convert.ToInt32(dt["Number"]) : 0;
                        if (intData > 0)
                        {
                            result = true;
                        }
                        break;
                    }

                    res.Data = result;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = false;
                    res.isSuccess = true;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Fetch Empty";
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
            ResultModel<List<ReceiveWMSDetailDownload>> res = new ResultModel<List<ReceiveWMSDetailDownload>>();
            List<ReceiveWMSDetailDownload> Data = new List<ReceiveWMSDetailDownload>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSDetailDownload(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSDetailDownload tmp = new ReceiveWMSDetailDownload
                        {
                            TrailerId = dt["TrailerId"]?.ToString() ?? string.Empty,
                            Warehouse = dt["Warehouse"]?.ToString() ?? string.Empty,
                            WarehouseName = dt["WarehouseName"]?.ToString() ?? string.Empty,
                            SourceName = dt["SourceName"]?.ToString() ?? string.Empty,
                            StatusHeader = dt["StatusHeader"] != DBNull.Value ? Convert.ToInt32(dt["StatusHeader"]) : 0,

                            ReceiptId = dt["ReceiptId"]?.ToString() ?? string.Empty,
                            ReceiptType = dt["ReceiptType"]?.ToString() ?? string.Empty,
                            PurchaseOrderId = dt["PurchaseOrderId"]?.ToString() ?? string.Empty,
                            ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty,
                            ItemName = dt["ItemName"]?.ToString() ?? string.Empty,
                            OriginalTotalQuantity = dt["OriginalTotalQuantity"] != DBNull.Value ? Convert.ToDecimal(dt["OriginalTotalQuantity"]) : 0,
                            OpenQty = dt["OpenQty"] != DBNull.Value ? Convert.ToDecimal(dt["OpenQty"]) : 0,
                            UOM = dt["UOM"]?.ToString() ?? string.Empty,
                            LotControlled = dt["LotControlled"] != DBNull.Value ? Convert.ToBoolean(dt["LotControlled"]) : false,
                            Notes = dt["Notes"]?.ToString() ?? string.Empty,
                            StatusDetail = dt["StatusDetail"] != DBNull.Value ? Convert.ToInt32(dt["StatusDetail"]) : 0,
                            Remarks = dt["Remarks"]?.ToString() ?? string.Empty,
                            AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue,
                            AuditUsername = dt["AuditUsername"]?.ToString() ?? string.Empty,
                            NoSuratJalan = dt["NoSuratJalan"]?.ToString() ?? string.Empty,
                        };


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

        [HttpPost("GetReceiveWMSCheckerDownload")]
        public async Task<IActionResult> GetReceiveWMSCheckerDownload(QueryModel<ReceiveWMSCheckerDownload> data)
        {
            ResultModel<List<ReceiveWMSCheckerDownload>> res = new ResultModel<List<ReceiveWMSCheckerDownload>>();
            List<ReceiveWMSCheckerDownload> Data = new List<ReceiveWMSCheckerDownload>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSCheckerDownload(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSCheckerDownload tmp = new ReceiveWMSCheckerDownload
                        {
                            TrailerId = dt["TrailerId"]?.ToString() ?? string.Empty,
                            Warehouse = dt["Warehouse"]?.ToString() ?? string.Empty,
                            WarehouseName = dt["WarehouseName"]?.ToString() ?? string.Empty,
                            SourceName = dt["SourceName"]?.ToString() ?? string.Empty,
                            ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty,
                            ItemName = dt["ItemName"]?.ToString() ?? string.Empty,
                            Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0,
                            UOM = dt["UOM"]?.ToString() ?? string.Empty,
                            ConvertedLocQty = dt["ConvertedLocQty"] != DBNull.Value ? Convert.ToDecimal(dt["ConvertedLocQty"]) : 0,
                            ConvertedLocUm = dt["ConvertedLocUm"].ToString() ?? string.Empty,
                            Lottable = dt["Lottable"]?.ToString() ?? string.Empty,
                            LotExpiration = dt["LotExpiration"]?.ToString() ?? string.Empty,
                            LicencePlate = dt["LicencePlate"]?.ToString() ?? string.Empty,
                            Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0,
                            DispositionCode = dt["DispositionCode"]?.ToString() ?? string.Empty,
                            DispositionCodeName = dt["DispositionCodeName"]?.ToString() ?? string.Empty,
                            AuditUserName = dt["AuditUserName"]?.ToString() ?? string.Empty,
                            AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue,
                        };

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

        [HttpPost("GetReceiveWMSSCALEItemUOMNewPage")]
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPage(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            List<ReceiveWMSItemUOM> Data = new List<ReceiveWMSItemUOM>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSSCALEItemUOMNewPage(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSItemUOM tmp = new ReceiveWMSItemUOM();

                        tmp.ReceiveItemUOMNewId = dt["ReceiveItemUOMNewId"]?.ToString() ?? string.Empty;
                        tmp.SiteId = dt["SiteId"]?.ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"]?.ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"]?.ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty;
                        tmp.Description = dt["Description"]?.ToString() ?? string.Empty;
                        tmp.ItemId = dt["ItemId"] != DBNull.Value ? Convert.ToInt32(dt["ItemId"]) : 0;
                        tmp.QtyUm = dt["QtyUm"]?.ToString() ?? string.Empty;
                        tmp.ConvertionQty = dt["ConvertionQty"] != DBNull.Value ? Convert.ToInt32(dt["ConvertionQty"]) : 0;
                        tmp.Length = dt["Length"] != DBNull.Value ? Convert.ToInt32(dt["Length"]) : 0;
                        tmp.Width = dt["Width"] != DBNull.Value ? Convert.ToInt32(dt["Width"]) : 0;
                        tmp.Height = dt["Height"] != DBNull.Value ? Convert.ToInt32(dt["Height"]) : 0;
                        tmp.Weight = dt["Weight"] != DBNull.Value ? Convert.ToInt32(dt["Weight"]) : 0;
                        tmp.MovementClass = dt["MovementClass"]?.ToString() ?? string.Empty;
                        tmp.Sequence = dt["Sequence"] != DBNull.Value ? Convert.ToInt32(dt["Sequence"]) : 0;
                        tmp.TreatPercent = dt["TreatPercent"] != DBNull.Value ? Convert.ToInt32(dt["TreatPercent"]) : 0;
                        tmp.TreatLoose = dt["TreatLoose"] != DBNull.Value ? Convert.ToBoolean(dt["TreatLoose"]) : true;
                        tmp.DimensionUm = dt["DimensionUm"]?.ToString() ?? string.Empty;
                        tmp.WeightUm = dt["WeightUm"]?.ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.Remark = dt["Remark"]?.ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"]?.ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"]?.ToString() ?? string.Empty;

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

        [HttpPost("GetReceiveWMSSCALEItemUOMNewPageTotal")]
        public async Task<IActionResult> GetReceiveWMSSCALEItemUOMNewPageTotal(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.GetReceiveWMSSCALEItemUOMNewPageTotal(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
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

        [HttpPost("ReceiveWMSSCALEItemUOMUpdatePage")]
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePage(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();
            List<ReceiveWMSItemUOM> Data = new List<ReceiveWMSItemUOM>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.ReceiveWMSSCALEItemUOMUpdatePage(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        ReceiveWMSItemUOM tmp = new ReceiveWMSItemUOM();

                        tmp.ReceiveItemUOMNewId = dt["ReceiveItemUOMUpdateId"]?.ToString() ?? string.Empty;
                        tmp.SiteId = dt["SiteId"]?.ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"]?.ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"]?.ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty;
                        tmp.Description = dt["Description"]?.ToString() ?? string.Empty;
                        tmp.ItemId = dt["ItemId"] != DBNull.Value ? Convert.ToInt32(dt["ItemId"]) : 0;
                        tmp.QtyUm = dt["QtyUm"]?.ToString() ?? string.Empty;
                        tmp.ConvertionQty = dt["ConvertionQty"] != DBNull.Value ? Convert.ToInt32(dt["ConvertionQty"]) : 0;
                        tmp.Length = dt["Length"] != DBNull.Value ? Convert.ToInt32(dt["Length"]) : 0;
                        tmp.Width = dt["Width"] != DBNull.Value ? Convert.ToInt32(dt["Width"]) : 0;
                        tmp.Height = dt["Height"] != DBNull.Value ? Convert.ToInt32(dt["Height"]) : 0;
                        tmp.Weight = dt["Weight"] != DBNull.Value ? Convert.ToInt32(dt["Weight"]) : 0;
                        tmp.MovementClass = dt["MovementClass"]?.ToString() ?? string.Empty;
                        tmp.Sequence = dt["Sequence"] != DBNull.Value ? Convert.ToInt32(dt["Sequence"]) : 0;
                        tmp.TreatPercent = dt["TreatPercent"] != DBNull.Value ? Convert.ToInt32(dt["TreatPercent"]) : 0;
                        tmp.TreatLoose = dt["TreatLoose"] != DBNull.Value ? Convert.ToBoolean(dt["TreatLoose"]) : true;
                        tmp.DimensionUm = dt["DimensionUm"]?.ToString() ?? string.Empty;
                        tmp.WeightUm = dt["WeightUm"]?.ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.Remark = dt["Remark"]?.ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"]?.ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"]?.ToString() ?? string.Empty;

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

        [HttpPost("ReceiveWMSSCALEItemUOMUpdatePageTotal")]
        public async Task<IActionResult> ReceiveWMSSCALEItemUOMUpdatePageTotal(QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = ReceiveWMSService.ReceiveWMSSCALEItemUOMUpdatePageTotal(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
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

        #endregion

        #region Insert

        [HttpPost("InsertReceiveWMSChecker")]
        public async Task<IActionResult> InsertReceiveWMSChecker(QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ResultModel<QueryModel<ReceiveWMSHeaderDetail>>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;
            string Status = string.Empty;
            string Message = string.Empty;

            try
            {
                DataTable GetData = ReceiveWMSService.ListToDataTable<ReceiveWMSChecker>(data.Data.ReceiveWMSChecker, data.userEmail, data.userAction, data.userActionDate, "");
                Tmp = ReceiveWMSService.InsertReceiveWMSChecker(data.Data.ReceiveWMSHeader, GetData, _conString, data.userEmail);

                foreach (DataRow dt in Tmp.Rows)
                {
                    Status = dt["Status"]?.ToString() ?? string.Empty;
                    Message = dt["Message"]?.ToString() ?? string.Empty;
                }


                if (Status == "SUCCESS")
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
                    res.ErrorMessage = Message;

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable GetData = ReceiveWMSService.ListToDataTable<ReceiveWMSDetail>(data.Data.ReceiveWMSDetail, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ReceiveWMSService.InsertReceiveWMSHeaderAndDetail(data.Data.ReceiveWMSHeader, GetData, _conString, data.userEmail);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable GetData = ReceiveWMSService.ListToDataTable<ReceiveWMSDetail>(data.Data.ReceiveWMSDetail, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ReceiveWMSService.InsertReceiveWMSDetail(data.Data.ReceiveWMSHeader, data.Data.ReceiveWMSDetail.FirstOrDefault().InternalReceiptNumber, GetData, _conString, data.userEmail);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable Tracking = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSScaleTracking, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable Trackinglocate = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSScaleTrackingLocate, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable ScaleData = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleData>(data.Data.ReceiveWMSScaleData, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.InsertReceiveWMSSCALETracking(data.Data, Tracking, Trackinglocate, ScaleData, _conString);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable Tracking = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSScaleTracking, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable ScaleData = ReceiveWMSService.ListToDataTable<ReceiveWMSTrailer>(data.Data.ReceiveWMSTrailer, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.InsertReceiveWMSSCALETrailerId(data.Data.ReceiveWMSTrailer.FirstOrDefault(), ScaleData, Tracking, _conString);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable Tracking = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSScaleTracking, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable ScaleData = ReceiveWMSService.ListToDataTable<ReceiveWMSItemUOM>(data.Data.ReceiveWMSItemUOM, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.InsertReceiveWMSSCALEItemUOMNew(data.Data, ScaleData, Tracking, _conString);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable Tracking = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSScaleTracking, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable ScaleData = ReceiveWMSService.ListToDataTable<ReceiveWMSItemUOM>(data.Data.ReceiveWMSItemUOM, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.InsertReceiveWMSSCALEItemUOMUpdate(data.Data, ScaleData, Tracking, _conString);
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

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                bool val = ReceiveWMSService.UpdateReceiveWMSCheckerStatus(data.Data.ReceiveWMSHeader, data.Data.ReceiveWMSChecker.FirstOrDefault(), _conString, data.userEmail);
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
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                bool val = ReceiveWMSService.UpdateReceiveWMSHeaderStatus(data.Data, _conString, data.userEmail);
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
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable Tracking = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSDetailTracking, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.UpdateReceiveWMSDetail(data.Data, Tracking, _conString, data.userEmail);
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
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                DataTable Tracking = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleTracking>(data.Data.ReceiveWMSDetailTracking, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.UpdateReceiveWMSDetailStatus(data.Data, Tracking, _conString, data.userEmail);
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
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
                bool val = ReceiveWMSService.UpdateReceiveWMSSCALEStatus(data.Data, _conString, data.userEmail);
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
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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

                DataTable ScaleData = ReceiveWMSService.ListToDataTable<ReceiveWMSScaleData>(data.Data.ReceiveWMSScaleData, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = ReceiveWMSService.UpdateReceiveWMSSCALE(data.Data, ScaleData, _conString, data.userEmail);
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
                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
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
