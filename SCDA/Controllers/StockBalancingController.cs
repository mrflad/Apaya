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
                        tmp.Qty = dt["Qty"] != DBNull.Value ? Convert.ToDecimal(dt["Qty"]) :0;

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
                TmpData = StockBalancingService.StockBalancingGetUIDownload( _conString);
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

    }
}
