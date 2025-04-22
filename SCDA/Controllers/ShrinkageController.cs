using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.Shrinkage;
using SCDA.Models;
using System.Data;
using SCDA.Services;


namespace SCDA.Controllers
{
    [Route("api/ShrinkageDA")]
    [ApiController]
    public class ShrinkageController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        ShrinkageService ShrinkageService = new ShrinkageService();

        public ShrinkageController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCPBI");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageShrinkage");
        }

        #region Get

        [HttpPost("ShrinkageGetDCLog")]
        public async Task<IActionResult> ShrinkageGetDCLog(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            List<ShrinkageDCLog> Data = new List<ShrinkageDCLog>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetDCLog(_conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageDCLog tmp = new ShrinkageDCLog();

                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;
                        tmp.DCCode = dt["DCCode"].ToString() ?? string.Empty;
                        tmp.DCName = dt["DCName"].ToString() ?? string.Empty;
                        tmp.Region = dt["Region"].ToString() ?? string.Empty;
                        tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;
                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;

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

        [HttpPost("ShrinkageGetTarget")]
        public async Task<IActionResult> ShrinkageGetTarget(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            List<ShrinkageTarget> Data = new List<ShrinkageTarget>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetTarget(_conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageTarget tmp = new ShrinkageTarget();

                        tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;
                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;
                        tmp.TargetSales = dt["TargetSales"] != DBNull.Value ? Convert.ToDecimal(dt["TargetSales"]) : 0;
                        tmp.TargetKnownLossPercent = dt["TargetKnownLossPercent"] != DBNull.Value ? Convert.ToDecimal(dt["TargetKnownLossPercent"]) : 0;
                        tmp.TargetKnownLossValue = dt["TargetKnownLossValue"] != DBNull.Value ? Convert.ToDecimal(dt["TargetKnownLossValue"]) : 0;
                        tmp.TargetUnknownLossPercent = dt["TargetUnknownLossPercent"] != DBNull.Value ? Convert.ToDecimal(dt["TargetUnknownLossPercent"]) : 0;
                        tmp.TargetUnknownLossValue = dt["TargetUnknownLossValue"] != DBNull.Value ? Convert.ToDecimal(dt["TargetUnknownLossValue"]) : 0;
                        tmp.DalkotCode = dt["DalkotCode"].ToString() ?? string.Empty;
                        tmp.DalkotName = dt["DalkotName"].ToString() ?? string.Empty;
                        tmp.RMName = dt["RMName"].ToString() ?? string.Empty;
                        tmp.KorwilName = dt["KorwilName"].ToString() ?? string.Empty;
                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;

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

        [HttpPost("ShrinkageGetDCLog_BySiteCodeMY")]
        public async Task<IActionResult> ShrinkageGetDCLog_BySiteCodeMY(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            List<ShrinkageDCLog> Data = new List<ShrinkageDCLog>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetDCLog_BySiteCodeMY(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageDCLog tmp = new ShrinkageDCLog();

                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;
                        tmp.DCCode = dt["DCCode"].ToString() ?? string.Empty;
                        tmp.DCName = dt["DCName"].ToString() ?? string.Empty;
                        tmp.Region = dt["Region"].ToString() ?? string.Empty;
                        tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;
                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;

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

        [HttpPost("ShrinkageGetDCLog_UI")]
        public async Task<IActionResult> ShrinkageGetDCLog_UI(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();
            List<ShrinkageDCLog> Data = new List<ShrinkageDCLog>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetDCLog_UI(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageDCLog tmp = new ShrinkageDCLog();

                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;
                        tmp.DCCode = dt["DCCode"].ToString() ?? string.Empty;
                        tmp.DCName = dt["DCName"].ToString() ?? string.Empty;
                        //tmp.Region = dt["Region"].ToString() ?? string.Empty;
                        //tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        //tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;
                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;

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

        [HttpPost("ShrinkageGetDCLog_UITotalRow")]
        public async Task<IActionResult> ShrinkageGetDCLog_UITotalRow(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = ShrinkageService.ShrinkageGetDCLog_UITotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("ShrinkageGetTarget_BySiteCodeMY")]
        public async Task<IActionResult> ShrinkageGetTarget_BySiteCodeMY(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            List<ShrinkageTarget> Data = new List<ShrinkageTarget>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetTarget_BySiteCodeMY(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageTarget tmp = new ShrinkageTarget();

                        tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;
                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;
                        tmp.TargetSales = dt["TargetSales"] != DBNull.Value ? Convert.ToDecimal(dt["TargetSales"]) : 0;
                        tmp.TargetKnownLossPercent = dt["TargetKnownLossPercent"] != DBNull.Value ? Convert.ToDecimal(dt["TargetKnownLossPercent"]) : 0;
                        tmp.TargetKnownLossValue = dt["TargetKnownLossValue"] != DBNull.Value ? Convert.ToDecimal(dt["TargetKnownLossValue"]) : 0;
                        tmp.TargetUnknownLossPercent = dt["TargetUnknownLossPercent"] != DBNull.Value ? Convert.ToDecimal(dt["TargetUnknownLossPercent"]) : 0;
                        tmp.TargetUnknownLossValue = dt["TargetUnknownLossValue"] != DBNull.Value ? Convert.ToDecimal(dt["TargetUnknownLossValue"]) : 0;
                        tmp.DalkotCode = dt["DalkotCode"].ToString() ?? string.Empty;
                        tmp.DalkotName = dt["DalkotName"].ToString() ?? string.Empty;
                        tmp.RMName = dt["RMName"].ToString() ?? string.Empty;
                        tmp.KorwilName = dt["KorwilName"].ToString() ?? string.Empty;
                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;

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

        [HttpPost("ShrinkageGetTarget_UI")]
        public async Task<IActionResult> ShrinkageGetTarget_UI(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();
            List<ShrinkageTarget> Data = new List<ShrinkageTarget>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetTarget_UI(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageTarget tmp = new ShrinkageTarget();

                        tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;
                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;
                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;
                        tmp.TargetSales = dt["TargetSales"] != DBNull.Value ? Convert.ToDecimal(dt["TargetSales"]) : 0;
                        tmp.TargetKnownLossPercent = dt["TargetKnownLossPercent"] != DBNull.Value ? Convert.ToDecimal(dt["TargetKnownLossPercent"]) : 0;
                        tmp.TargetKnownLossValue = dt["TargetKnownLossValue"] != DBNull.Value ? Convert.ToDecimal(dt["TargetKnownLossValue"]) : 0;
                        tmp.TargetUnknownLossPercent = dt["TargetUnknownLossPercent"] != DBNull.Value ? Convert.ToDecimal(dt["TargetUnknownLossPercent"]) : 0;
                        tmp.TargetUnknownLossValue = dt["TargetUnknownLossValue"] != DBNull.Value ? Convert.ToDecimal(dt["TargetUnknownLossValue"]) : 0;
                        tmp.DalkotCode = dt["DalkotCode"].ToString() ?? string.Empty;
                        tmp.DalkotName = dt["DalkotName"].ToString() ?? string.Empty;
                        tmp.RMName = dt["RMName"].ToString() ?? string.Empty;
                        tmp.KorwilName = dt["KorwilName"].ToString() ?? string.Empty;
                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;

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

        [HttpPost("ShrinkageGetTarget_UITotalRow")]
        public async Task<IActionResult> ShrinkageGetTarget_UITotalRow(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = ShrinkageService.ShrinkageGetTarget_UITotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("ShrinkageGetMasterDalkot")]
        public async Task<IActionResult> ShrinkageGetMasterDalkot(QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<List<ShrinkageMasterDalkot>> res = new ResultModel<List<ShrinkageMasterDalkot>>();
            List<ShrinkageMasterDalkot> Data = new List<ShrinkageMasterDalkot>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterDalkot(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterDalkot tmp = new ShrinkageMasterDalkot();

                        tmp.DalkotCode = dt["DalkotCode"].ToString() ?? string.Empty;
                        tmp.DalkotName = dt["DalkotName"].ToString() ?? string.Empty;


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

        [HttpPost("ShrinkageGetMasterDCLog")]
        public async Task<IActionResult> ShrinkageGetMasterDCLog(QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<List<ShrinkageMasterDCLog>> res = new ResultModel<List<ShrinkageMasterDCLog>>();
            List<ShrinkageMasterDCLog> Data = new List<ShrinkageMasterDCLog>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterDCLog(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterDCLog tmp = new ShrinkageMasterDCLog();

                        tmp.DCLogName = dt["DCLogName"].ToString() ?? string.Empty;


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

        [HttpPost("ShrinkageGetMasterKorwil")]
        public async Task<IActionResult> ShrinkageGetMasterKorwil(QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<List<ShrinkageMasterKorwil>> res = new ResultModel<List<ShrinkageMasterKorwil>>();
            List<ShrinkageMasterKorwil> Data = new List<ShrinkageMasterKorwil>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterKorwil(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterKorwil tmp = new ShrinkageMasterKorwil();

                        tmp.KorwilName = dt["KorwilName"].ToString() ?? string.Empty;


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

        [HttpPost("ShrinkageGetMasterMonth")]
        public async Task<IActionResult> ShrinkageGetMasterMonth(QueryModel<ShrinkageMasterMonth> data)
        {
            ResultModel<List<ShrinkageMasterMonth>> res = new ResultModel<List<ShrinkageMasterMonth>>();
            List<ShrinkageMasterMonth> Data = new List<ShrinkageMasterMonth>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterMonth(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterMonth tmp = new ShrinkageMasterMonth();

                        tmp.Month = dt["Month"] != DBNull.Value ? Convert.ToInt32(dt["Month"]) : 0;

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

        [HttpPost("ShrinkageGetMasterRM")]
        public async Task<IActionResult> ShrinkageGetMasterRM(QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<List<ShrinkageMasterRM>> res = new ResultModel<List<ShrinkageMasterRM>>();
            List<ShrinkageMasterRM> Data = new List<ShrinkageMasterRM>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterRM(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterRM tmp = new ShrinkageMasterRM();

                        tmp.RMName = dt["RMName"].ToString() ?? string.Empty;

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

        [HttpPost("ShrinkageGetMasterSite")]
        public async Task<IActionResult> ShrinkageGetMasterSite(QueryModel<ShrinkageMasterSite> data)
        {
            ResultModel<List<ShrinkageMasterSite>> res = new ResultModel<List<ShrinkageMasterSite>>();
            List<ShrinkageMasterSite> Data = new List<ShrinkageMasterSite>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterSite(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterSite tmp = new ShrinkageMasterSite();

                        tmp.SiteCode = dt["SiteCode"].ToString() ?? string.Empty;
                        tmp.SiteName = dt["SiteName"].ToString() ?? string.Empty;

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

        [HttpPost("ShrinkageGetMasterYear")]
        public async Task<IActionResult> ShrinkageGetMasterYear(QueryModel<ShrinkageMasterYear> data)
        {
            ResultModel<List<ShrinkageMasterYear>> res = new ResultModel<List<ShrinkageMasterYear>>();
            List<ShrinkageMasterYear> Data = new List<ShrinkageMasterYear>();
            DataTable ShrinkageDCLog = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ShrinkageDCLog = ShrinkageService.ShrinkageGetMasterYear(data.Data, _conString);
                if (ShrinkageDCLog.Rows.Count > 0)
                {

                    foreach (DataRow dt in ShrinkageDCLog.Rows)
                    {
                        ShrinkageMasterYear tmp = new ShrinkageMasterYear();

                        tmp.Year = dt["Year"] != DBNull.Value ? Convert.ToInt32(dt["Year"]) : 0;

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

        #region Insert

        [HttpPost("ShrinkageInsertDCLog")]
        public async Task<IActionResult> ShrinkageInsertDCLog(QueryModel<List<ShrinkageDCLog>> data)
        {
            ResultModel<QueryModel<List<ShrinkageDCLog>>> res = new ResultModel<QueryModel<List<ShrinkageDCLog>>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = ShrinkageService.ListToDataTable<ShrinkageDCLog>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ShrinkageService.ShrinkageInsertDCLog(GetData, _conString);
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

        [HttpPost("ShrinkageInsertTarget")]
        public async Task<IActionResult> ShrinkageInsertTarget(QueryModel<List<ShrinkageTarget>> data)
        {
            ResultModel<QueryModel<List<ShrinkageTarget>>> res = new ResultModel<QueryModel<List<ShrinkageTarget>>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = ShrinkageService.ListToDataTable<ShrinkageTarget>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ShrinkageService.ShrinkageInsertTarget(GetData, _conString);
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

        [HttpPost("ShrinkageInsertMasterSite")]
        public async Task<IActionResult> ShrinkageInsertMasterSite(QueryModel<List<ShrinkageMasterSite>> data)
        {
            ResultModel<QueryModel<List<ShrinkageMasterSite>>> res = new ResultModel<QueryModel<List<ShrinkageMasterSite>>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = ShrinkageService.ListToDataTable<ShrinkageMasterSite>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = ShrinkageService.ShrinkageInsertMasterSite(GetData, _conString);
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

        [HttpPost("ShrinkageInsertMasterDalkot")]
        public async Task<IActionResult> ShrinkageInsertMasterDalkot(QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDalkot>> res = new ResultModel<QueryModel<ShrinkageMasterDalkot>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageInsertMasterDalkot(data.Data, _conString);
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

        [HttpPost("ShrinkageInsertMasterDCLog")]
        public async Task<IActionResult> ShrinkageInsertMasterDCLog(QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDCLog>> res = new ResultModel<QueryModel<ShrinkageMasterDCLog>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageInsertMasterDCLog(data.Data, _conString);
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

        [HttpPost("ShrinkageInsertMasterKorwil")]
        public async Task<IActionResult> ShrinkageInsertMasterKorwil(QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<QueryModel<ShrinkageMasterKorwil>> res = new ResultModel<QueryModel<ShrinkageMasterKorwil>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageInsertMasterKorwil(data.Data, _conString);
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

        [HttpPost("ShrinkageInsertMasterRM")]
        public async Task<IActionResult> ShrinkageInsertMasterRM(QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<QueryModel<ShrinkageMasterRM>> res = new ResultModel<QueryModel<ShrinkageMasterRM>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageInsertMasterRM(data.Data, _conString);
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

        #region Update

        [HttpPost("ShrinkageUpdateTarget")]
        public async Task<IActionResult> ShrinkageUpdateTarget(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageUpdateTarget(data.Data, _conString);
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

        #region Delete

        [HttpPost("ShrinkageDeleteTarget")]
        public async Task<IActionResult> ShrinkageDeleteTarget(QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageDeleteTarget(data.Data, _conString);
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

        [HttpPost("ShrinkageDeleteDCLog_Site")]
        public async Task<IActionResult> ShrinkageDeleteDCLog_Site(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageDeleteDCLog_Site(data.Data, _conString);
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

        [HttpPost("ShrinkageDeleteDCLog_ALL")]
        public async Task<IActionResult> ShrinkageDeleteDCLog_ALL(QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();
            IActionResult actionResult = null;

            try
            {
                bool val = ShrinkageService.ShrinkageDeleteDCLog_ALL(data.Data, _conString);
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


    }
}
