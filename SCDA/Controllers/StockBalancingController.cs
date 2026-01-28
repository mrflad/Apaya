using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.StockBalancing;
using SCDA.Models;
using System.Data;
using SCDA.Services;

namespace SCDA.Controllers
{
    [Route("api/StockBalancingDA")]
    [ApiController]
    public class StockBalancingController : Controller
    {

        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        StockBalancingService StockBalancingService = new StockBalancingService();

        public StockBalancingController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCPBI");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageStockBalancing");
        }

        #region Get

        [HttpPost("StockBalancingGetUIHeader")]
        public async Task<IActionResult> StockBalancingGetUIHeader(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<List<StockBalancingHeader>> res = new ResultModel<List<StockBalancingHeader>>();
            List<StockBalancingHeader> Data = new List<StockBalancingHeader>();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIHeader(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingHeader tmp = new StockBalancingHeader();

                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.RepsysDate = dt["RepsysDate"] != DBNull.Value ? Convert.ToDateTime(dt["RepsysDate"]) : DateTime.MinValue;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.TRNo = dt["TRNo"].ToString() ?? string.Empty;
                        tmp.Status = Convert.ToInt32(dt["Status"]);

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

        [HttpPost("StockBalancingGetUIHeaderTotalRow")]
        public async Task<IActionResult> StockBalancingGetUIHeaderTotalRow(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = StockBalancingService.StockBalancingGetUIHeaderTotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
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

        [HttpPost("StockBalancingGetUIMasterItem")]
        public async Task<IActionResult> StockBalancingGetUIMasterItem(QueryModel<StockBalancingMasterItem> data)
        {
            ResultModel<List<StockBalancingMasterItem>> res = new ResultModel<List<StockBalancingMasterItem>>();
            List<StockBalancingMasterItem> Data = new List<StockBalancingMasterItem>();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIMasterItem(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingMasterItem tmp = new StockBalancingMasterItem();

                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;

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

        [HttpPost("StockBalancingGetUIMasterItemTotalRow")]
        public async Task<IActionResult> StockBalancingGetUIMasterItemTotalRow(QueryModel<StockBalancingMasterItem> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = StockBalancingService.StockBalancingGetUIMasterItemTotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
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

        [HttpPost("StockBalancingGetUIHeaderById")]
        public async Task<IActionResult> StockBalancingGetUIHeaderById(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<StockBalancingHeader> res = new ResultModel<StockBalancingHeader>();
            StockBalancingHeader Data = new StockBalancingHeader();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIHeaderById(data.Data, _conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingHeader tmp = new StockBalancingHeader();

                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.RepsysDate = dt["RepsysDate"] != DBNull.Value ? Convert.ToDateTime(dt["RepsysDate"]) : DateTime.MinValue;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.TRNo = dt["TRNo"].ToString() ?? string.Empty;
                        tmp.Status = Convert.ToInt32(dt["Status"]);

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
        [HttpPost("StockBalancingGetRepsysTotalRowDate")]
        public async Task<IActionResult> StockBalancingGetRepsysTotalRowDate(QueryModel<StockBalancingHeader> data)
        {
            ResultModel<StockBalancingHeader> res = new ResultModel<StockBalancingHeader>();
            StockBalancingHeader Data = new StockBalancingHeader();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetRepsysTotalRowDate(data.Data, _conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingHeader tmp = new StockBalancingHeader();

                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["TotalRow"]);
                        tmp.RepsysDate = dt["Date"] != DBNull.Value ? Convert.ToDateTime(dt["Date"]) : DateTime.MinValue;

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

        [HttpPost("StockBalancingGetUIDetailByHeaderId")]
        public async Task<IActionResult> StockBalancingGetUIDetailByHeaderId(QueryModel<StockBalancingDetail> data)
        {
            ResultModel<List<StockBalancingDetail>> res = new ResultModel<List<StockBalancingDetail>>();
            List<StockBalancingDetail> Data = new List<StockBalancingDetail>();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIDetailByHeaderId(data.Data, _conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingDetail tmp = new StockBalancingDetail();

                        tmp.StockBalancingDetailId = Convert.ToInt32(dt["StockBalancingDetailId"]);
                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0;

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

        [HttpPost("StockBalancingGetUIDownload")]
        public async Task<IActionResult> StockBalancingGetUIDownload(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingDownload>> res = new ResultModel<List<StockBalancingDownload>>();
            List<StockBalancingDownload> Data = new List<StockBalancingDownload>();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIDownload(_conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingDownload tmp = new StockBalancingDownload();

                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.RepsysDate = dt["RepsysDate"] != DBNull.Value ? Convert.ToDateTime(dt["RepsysDate"]) : DateTime.MinValue;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.TRNo = dt["TRNo"].ToString() ?? string.Empty;
                        tmp.Status = Convert.ToInt32(dt["Status"]);
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) : 0;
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

        [HttpPost("StockBalancingGetUIDownloadMasterItem")]
        public async Task<IActionResult> StockBalancingGetUIDownloadMasterItem(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingMasterItem>> res = new ResultModel<List<StockBalancingMasterItem>>();
            List<StockBalancingMasterItem> Data = new List<StockBalancingMasterItem>();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIDownloadMasterItem(_conString);
                if (TmpData.Rows.Count > 0)
                {
                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingMasterItem tmp = new StockBalancingMasterItem();

                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"].ToString() ?? string.Empty;
                        tmp.UOM = dt["UOM"].ToString() ?? string.Empty;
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


        #endregion


        #region V2

        #region Insert

        [HttpPost("StockBalancingV2InsertData")]
        public async Task<IActionResult> StockBalancingV2InsertData(QueryModel<StockBalancingV2Param> data)
        {
            ResultModel<QueryModel<StockBalancingV2Param>> res = new ResultModel<QueryModel<StockBalancingV2Param>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = StockBalancingService.ListToDataTable<StockBalancingV2Item>(data.Data.StockBalancingV2Item, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = StockBalancingService.StockBalancingV2InsertData(data, GetData, _conString);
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

        [HttpPost("StockBalancingV2InsertTRTracking")]
        public async Task<IActionResult> StockBalancingV2InsertTRTracking(QueryModel<List<StockBalancingTRTracking>> data)
        {
            ResultModel<QueryModel<List<StockBalancingTRTracking>>> res = new();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = StockBalancingService.ListToDataTable<StockBalancingTRTracking>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = StockBalancingService.StockBalancingV2InsertTRTracking(GetData, _conString);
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

        [HttpPost("StockBalancingV2GetHeader")]
        public async Task<IActionResult> StockBalancingV2GetHeader(QueryModel<StockBalancingV2Header> data)
        {
            ResultModel<List<StockBalancingV2Header>> res = new ResultModel<List<StockBalancingV2Header>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<StockBalancingV2Header> Data = new List<StockBalancingV2Header>();

            try
            {
                HeaderData = StockBalancingService.StockBalancingV2GetHeader(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StockBalancingV2Header tmp = new StockBalancingV2Header();
                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.RepsysDate = Convert.ToDateTime(dt["RepsysDate"]);
                        tmp.CategoryCode = dt["CategoryCode"].ToString();
                        tmp.CategoryName = dt["CategoryName"].ToString();
                        tmp.AuditUsername = dt["AuditUsername"].ToString();
                        tmp.AuditDatetime = Convert.ToDateTime(dt["AuditDatetime"]);
                        tmp.AuditActivity = dt["AuditActivity"].ToString();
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

        [HttpPost("StockBalancingV2GetHeaderTotalRow")]
        public async Task<IActionResult> StockBalancingV2GetHeaderTotalRow(QueryModel<StockBalancingV2Header> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = StockBalancingService.StockBalancingV2GetHeaderTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("StockBalancingV2GetHeaderStoreData")]
        public async Task<IActionResult> StockBalancingV2GetHeaderStoreData(QueryModel<StockBalancingV2HeaderStore> data)
        {
            ResultModel<StockBalancingV2HeaderStoreData> res = new ResultModel<StockBalancingV2HeaderStoreData>();
            DataTable HeaderData = new DataTable();
            DataTable DetailData = new DataTable();
            IActionResult actionResult = null;
            StockBalancingV2HeaderStoreData Data = new();

            try
            {
                HeaderData = StockBalancingService.StockBalancingV2GetHeaderStore(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StockBalancingV2HeaderStore tmp = new StockBalancingV2HeaderStore();
                        tmp.HeaderStoreId = Convert.ToInt32(dt["HeaderStoreId"]);
                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.TRNo = dt["TRNo"].ToString();
                        tmp.Status = Convert.ToInt32(dt["Status"]);
                        tmp.AuditUsername = dt["AuditUsername"].ToString();
                        tmp.AuditDatetime = Convert.ToDateTime(dt["AuditDatetime"]);
                        tmp.AuditActivity = dt["AuditActivity"].ToString();
                        Data.StockBalancingV2HeaderStore.Add(tmp);

                        StockBalancingV2HeaderStoreDetail tmpDetail = new();
                        tmpDetail.HeaderStoreId = tmp.HeaderStoreId;
                        DetailData = StockBalancingService.StockBalancingV2GetHeaderStoreDetail(_conString, tmpDetail);
                        foreach (DataRow dt2 in DetailData.Rows)
                        {

                            StockBalancingV2HeaderStoreDetail tmpValDetail = new StockBalancingV2HeaderStoreDetail();
                            tmpValDetail.DetailStoreId = Convert.ToInt32(dt2["DetailStoreId"]);
                            tmpValDetail.HeaderStoreId = Convert.ToInt32(dt2["HeaderStoreId"]);
                            tmpValDetail.ItemNo = dt2["ItemNo"].ToString();
                            tmpValDetail.ItemName = dt2["ItemName"].ToString();
                            tmpValDetail.UOM = dt2["UOM"].ToString();
                            tmpValDetail.Qty = Convert.ToDecimal(dt2["Qty"]);
                            tmpValDetail.AuditUsername = dt2["AuditUsername"].ToString();
                            tmpValDetail.AuditDatetime = Convert.ToDateTime(dt2["AuditDatetime"]);
                            tmpValDetail.AuditActivity = dt2["AuditActivity"].ToString();
                            Data.StockBalancingV2HeaderStoreDetail.Add(tmpValDetail);
                        }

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

        [HttpPost("StockBalancingGetUIDateRepsys")]
        public async Task<IActionResult> StockBalancingGetUIDateRepsys(QueryModel<string> data)
        {
            ResultModel<StockBalancingV2Header> res = new ResultModel<StockBalancingV2Header>();
            StockBalancingV2Header Data = new StockBalancingV2Header();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIDateRepsys(_conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingV2Header tmp = new StockBalancingV2Header();


                        tmp.RepsysDate = dt["Date"] != DBNull.Value ? Convert.ToDateTime(dt["Date"]) : DateTime.MinValue;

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

        [HttpPost("StockBalancingGetUIOrderDayRepsys")]
        public async Task<IActionResult> StockBalancingGetUIOrderDayRepsys(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingV2Param>> res = new();
            List<StockBalancingV2Param> Data = new();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUIOrderDayRepsys(_conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingV2Param tmp = new StockBalancingV2Param();
                        tmp.OrderDay = dt["OrderDay"].ToString();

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

        [HttpPost("StockBalancingGetUISiteRepsys")]
        public async Task<IActionResult> StockBalancingGetUISiteRepsys(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingV2HeaderStore>> res = new();
            List<StockBalancingV2HeaderStore> Data = new();
            DataTable TmpData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpData = StockBalancingService.StockBalancingGetUISiteRepsys(_conString);
                if (TmpData.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpData.Rows)
                    {
                        StockBalancingV2HeaderStore tmp = new StockBalancingV2HeaderStore();
                        tmp.FromSiteId = dt["SiteNo"].ToString();
                        tmp.FromSiteName = dt["SiteName"].ToString();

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

        [HttpPost("StockBalancingV2GetHeaderById")]
        public async Task<IActionResult> StockBalancingV2GetHeaderById(QueryModel<StockBalancingV2Header> data)
        {
            ResultModel<StockBalancingV2Header> res = new ResultModel<StockBalancingV2Header>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            StockBalancingV2Header Data = new StockBalancingV2Header();

            try
            {
                HeaderData = StockBalancingService.StockBalancingV2GetHeaderById(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StockBalancingV2Header tmp = new StockBalancingV2Header();
                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.RepsysDate = Convert.ToDateTime(dt["RepsysDate"]);
                        tmp.CategoryCode = dt["CategoryCode"].ToString();
                        tmp.CategoryName = dt["CategoryName"].ToString();
                        tmp.AuditUsername = dt["AuditUsername"].ToString();
                        tmp.AuditDatetime = Convert.ToDateTime(dt["AuditDatetime"]);
                        tmp.AuditActivity = dt["AuditActivity"].ToString();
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

        [HttpPost("StockBalancingV2GetHeaderStoreStatus")]
        public async Task<IActionResult> StockBalancingV2GetHeaderStoreStatus(QueryModel<List<StockBalancingV2HeaderStore>> data)
        {
            ResultModel<List<StockBalancingV2HeaderStore>> res = new ResultModel<List<StockBalancingV2HeaderStore>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<StockBalancingV2HeaderStore> Data = new List<StockBalancingV2HeaderStore>();

            try
            {
                DataTable GetData = StockBalancingService.ListToDataTable<StockBalancingV2HeaderStore>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");

                HeaderData = StockBalancingService.StockBalancingV2GetHeaderStoreStatus(_conString, GetData);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StockBalancingV2HeaderStore tmp = new StockBalancingV2HeaderStore();
                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.HeaderStoreId = Convert.ToInt32(dt["HeaderStoreId"]);
                        tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.Status = Convert.ToInt32(dt["Status"]);
                        tmp.TRNo = dt["TRNo"].ToString();
                        tmp.AuditUsername = dt["AuditUsername"].ToString();
                        tmp.AuditDatetime = Convert.ToDateTime(dt["AuditDatetime"]);
                        tmp.AuditActivity = dt["AuditActivity"].ToString();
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

        [HttpPost("StockBalancingGetV2DownloadData")]
        public async Task<IActionResult> StockBalancingGetV2DownloadData(QueryModel<string> data)
        {
            ResultModel<List<StockBalancingV2Download>> res = new ResultModel<List<StockBalancingV2Download>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<StockBalancingV2Download> Data = new List<StockBalancingV2Download>();

            try
            {

                HeaderData = StockBalancingService.StockBalancingGetV2DownloadData(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StockBalancingV2Download tmp = new StockBalancingV2Download();
                        tmp.StockBalancingHeaderId = Convert.ToInt32(dt["StockBalancingHeaderId"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.RepsysDate = Convert.ToDateTime(dt["RepsysDate"]);
                        tmp.CategoryCode = dt["CategoryCode"].ToString();
                        tmp.CategoryName = dt["CategoryName"].ToString();
                        tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.TRNo = dt["TRNo"].ToString();
                        tmp.Status = Convert.ToInt32(dt["Status"]);
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.ItemName = dt["ItemName"].ToString();
                        tmp.UOM = dt["UOM"].ToString();
                        tmp.Qty = Convert.ToDecimal(dt["Qty"]);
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


        [HttpPost("StockBalancingGetV2TRTracking")]
        public async Task<IActionResult> StockBalancingGetV2TRTracking(QueryModel<StockBalancingTRTracking> data)
        {
            ResultModel<List<StockBalancingTRTracking>> res = new ResultModel<List<StockBalancingTRTracking>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<StockBalancingTRTracking> Data = new List<StockBalancingTRTracking>();

            try
            {

                HeaderData = StockBalancingService.StockBalancingGetV2TRTracking(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        StockBalancingTRTracking tmp = new StockBalancingTRTracking();
                        tmp.DocumentNo = dt["DocumentNo"].ToString();
                        tmp.SentRequest = dt["SentRequest"].ToString();
                        tmp.RespondRequest = dt["RespondRequest"].ToString();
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

        #endregion

        #region Update

        [HttpPost("StockBalancingV2UpdateHeaderStoreStatus")]
        public async Task<IActionResult> StockBalancingV2UpdateHeaderStoreStatus(QueryModel<List<StockBalancingV2HeaderStore>> data)
        {
            ResultModel<List<StockBalancingV2HeaderStore>> res = new();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = StockBalancingService.ListToDataTable<StockBalancingV2HeaderStore>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = StockBalancingService.StockBalancingV2UpdateHeaderStoreStatus(data.userEmail, GetData, _conString);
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

        #endregion

    }
}
