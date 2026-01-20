using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.AutoWave;
using SCDA.Models;
using System.Data;
using SCDA.Services;

namespace SCDA.Controllers
{
    [Route("api/AutoWaveDA")]
    [ApiController]
    public class AutoWaveController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        AutoWaveService AutoWaveService = new AutoWaveService();

        public AutoWaveController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageAutoWave");
        }

        #region Get

        [HttpPost("GetAutoWaveHeaderPage")]
        public async Task<IActionResult> GetAutoWaveHeaderPage(QueryModel<AutoWaveData> data)
        {
            ResultModel<List<AutoWaveHeader>> res = new ResultModel<List<AutoWaveHeader>>();
            List<AutoWaveHeader> Data = new List<AutoWaveHeader>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = AutoWaveService.GetAutoWaveHeaderPage(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        AutoWaveHeader tmp = new AutoWaveHeader();

                        tmp.AutoWaveHeaderId = dt["AutoWaveHeaderId"].ToString() ?? string.Empty;
                        tmp.IdCode = dt["IdCode"].ToString() ?? string.Empty;
                        tmp.InternalLaunchNum = dt["InternalLaunchNum"].ToString() ?? string.Empty;
                        tmp.LocationCode = dt["LocationCode"].ToString() ?? string.Empty;
                        tmp.LocationName = dt["LocationName"].ToString() ?? string.Empty;
                        tmp.Type = dt["Type"] != DBNull.Value ? Convert.ToInt32(dt["Type"]) : 0;
                        tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                        tmp.Remark = dt["Remark"].ToString() ?? string.Empty;
                        tmp.WaveType = dt["WaveType"].ToString() ?? string.Empty;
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

        [HttpPost("GetAutoWaveHeaderPageTotal")]
        public async Task<IActionResult> GetAutoWaveHeaderPageTotal(QueryModel<AutoWaveData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = AutoWaveService.GetAutoWaveHeaderPageTotal(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("GetAutoWaveData")]
        public async Task<IActionResult> GetAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();
            AutoWaveData Data = new AutoWaveData();
            DataTable TmpHeader = new DataTable();
            DataTable TmpHeaderFilter = new DataTable();
            DataTable TmpDetail = new DataTable();
            DataTable TmpDetailSplit = new DataTable();

            DataTable TmpHeaderTracking = new DataTable();
            DataTable TmpDetailSplitTracking = new DataTable();
            IActionResult actionResult = null;

            try
            {
                TmpHeader = AutoWaveService.GetAutoWaveHeaderById(data.Data.AutoWaveHeader, _conString);
                if (TmpHeader.Rows.Count > 0)
                {

                    foreach (DataRow dt in TmpHeader.Rows)
                    {
                        AutoWaveHeader tmp = new AutoWaveHeader();

                        tmp.AutoWaveHeaderId = dt["AutoWaveHeaderId"].ToString() ?? string.Empty;
                        tmp.IdCode = dt["IdCode"].ToString() ?? string.Empty;
                        tmp.InternalLaunchNum = dt["InternalLaunchNum"].ToString() ?? string.Empty;
                        tmp.LocationCode = dt["LocationCode"].ToString() ?? string.Empty;
                        tmp.LocationName = dt["LocationName"].ToString() ?? string.Empty;
                        tmp.Type = dt["Type"] != DBNull.Value ? Convert.ToInt32(dt["Type"]) : 0;
                        tmp.WaveType = dt["WaveType"].ToString() ?? string.Empty;
                        tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                        tmp.Remark = dt["Remark"].ToString() ?? string.Empty;
                        tmp.AuditUserName = dt["AuditUserName"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;

                        Data.AutoWaveHeader = tmp;
                    }

                    TmpHeaderFilter = AutoWaveService.GetAutoWaveHeaderFilterByHeaderId(data.Data.AutoWaveHeader, _conString);
                    if (TmpHeaderFilter.Rows.Count > 0)
                    {
                        foreach (DataRow dt in TmpHeaderFilter.Rows)
                        {
                            AutoWaveHeaderFilter tmp = new AutoWaveHeaderFilter();

                            tmp.AutoWaveFilterId = dt["AutoWaveFilterId"]?.ToString() ?? string.Empty;
                            tmp.AutoWaveHeaderId = dt["AutoWaveHeaderId"]?.ToString() ?? string.Empty;
                            tmp.FilterType = dt["FilterType"]?.ToString() ?? string.Empty;
                            tmp.FilterValue = dt["FilterValue"]?.ToString() ?? string.Empty;
                            tmp.AuditUserName = dt["AuditUserName"]?.ToString() ?? string.Empty;
                            tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.Now;

                            Data.AutoWaveHeaderFilter.Add(tmp);
                        }

                    }

                    TmpDetail = AutoWaveService.GetAutoWaveDetailByHeaderId(data.Data.AutoWaveHeader, _conString);
                    if (TmpDetail.Rows.Count > 0)
                    {
                        foreach (DataRow dt in TmpDetail.Rows)
                        {
                            AutoWaveDetail tmp = new AutoWaveDetail();

                            tmp.AutoWaveDetailId = dt["AutoWaveDetailId"]?.ToString() ?? string.Empty;
                            tmp.AutoWaveHeaderId = dt["AutoWaveHeaderId"]?.ToString() ?? string.Empty;
                            tmp.FromSiteId = dt["FromSiteId"]?.ToString() ?? string.Empty;
                            tmp.FromSiteName = dt["FromSiteName"]?.ToString() ?? string.Empty;
                            tmp.ToSiteId = dt["ToSiteId"]?.ToString() ?? string.Empty;
                            tmp.ToSiteName = dt["ToSiteName"]?.ToString() ?? string.Empty;
                            tmp.TransferRequestNo = dt["TransferRequestNo"]?.ToString() ?? string.Empty;
                            tmp.InternalShipNum = dt["InternalShipNum"]?.ToString() ?? string.Empty;
                            tmp.InternalShipmentLineNumber = dt["InternalShipmentLineNumber"]?.ToString() ?? string.Empty;
                            tmp.TypeTR = dt["TypeTR"]?.ToString() ?? string.Empty;
                            tmp.ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty;
                            tmp.ItemName = dt["ItemName"]?.ToString() ?? string.Empty;
                            tmp.QtyBase = dt["QtyBase"] != DBNull.Value ? Convert.ToDecimal(dt["QtyBase"]) : 0;
                            tmp.Active = dt["Active"] != DBNull.Value ? Convert.ToBoolean(dt["Active"]) : false;
                            tmp.AuditUserName = dt["AuditUserName"]?.ToString() ?? string.Empty;
                            tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.Now;
                            tmp.AuditActivity = dt["AuditActivity"]?.ToString() ?? "I";

                            Data.AutoWaveDetail.Add(tmp);

                        }

                    }


                    TmpDetailSplit = AutoWaveService.GetAutoWaveDetailSplitByDetailId(data.Data.AutoWaveHeader, _conString);
                    if (TmpDetailSplit.Rows.Count > 0)
                    {
                        foreach (DataRow dt in TmpDetailSplit.Rows)
                        {
                            AutoWaveDetailSplit tmp = new AutoWaveDetailSplit();

                            tmp.AutoWaveDetailSplitId = dt["AutoWaveDetailSplitId"]?.ToString() ?? string.Empty;
                            tmp.AutoWaveDetailId = dt["AutoWaveDetailId"]?.ToString() ?? string.Empty;
                            tmp.InternalShipNumOld = dt["InternalShipNumOld"]?.ToString() ?? string.Empty;
                            tmp.InternalShipNumNew = dt["InternalShipNumNew"]?.ToString() ?? string.Empty;
                            tmp.InternalShipmentLineNumber = dt["InternalShipmentLineNumber"]?.ToString() ?? string.Empty;
                            tmp.ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty;
                            tmp.QtyBase = dt["QtyBase"] != DBNull.Value ? Convert.ToDecimal(dt["QtyBase"]) : 0;
                            tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                            tmp.InternalShipmentLineNumber = dt["InternalShipmentLineNumber"]?.ToString() ?? string.Empty;
                            tmp.Remark = dt["Remark"]?.ToString() ?? string.Empty;
                            tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.Now;
                            tmp.AuditActivity = dt["AuditActivity"]?.ToString() ?? "I";
                            Data.AutoWaveDetailSplit.Add(tmp);
                        }
                    }

                    TmpHeaderTracking = AutoWaveService.GetAutoWaveHeaderTrackingById(data.Data.AutoWaveHeader, _conString);
                    if (TmpHeaderTracking.Rows.Count > 0)
                    {
                        foreach (DataRow dt in TmpHeaderTracking.Rows)
                        {
                            AutoWaveDetailSplitTracking tmp = new AutoWaveDetailSplitTracking();

                            tmp.TrackingId = dt["TrackingId"]?.ToString() ?? Guid.NewGuid().ToString();
                            tmp.AutoWaveDetailSplitId = dt["AutoWaveHeaderId"]?.ToString() ?? string.Empty;
                            tmp.TrackingType = dt["TrackingType"]?.ToString();
                            tmp.SentJson = dt["SentJson"]?.ToString();
                            tmp.RespondJson = dt["RespondJson"]?.ToString();
                            tmp.IsSuccess = dt["IsSuccess"] != DBNull.Value
                                            ? Convert.ToBoolean(dt["IsSuccess"])
                                            : (bool?)null;

                            tmp.AuditUserName = dt["AuditUserName"]?.ToString();
                            tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value
                                                ? Convert.ToDateTime(dt["AuditDateTime"])
                                                : DateTime.Now;

                            tmp.AuditActivity = dt["AuditActivity"] != DBNull.Value
                                                ? Convert.ToChar(dt["AuditActivity"])
                                                : 'I';

                            Data.AutoWaveHeaderTracking.Add(tmp);

                        }
                    }


                    TmpDetailSplitTracking = AutoWaveService.GetAutoWaveDetailSplitTrackingById(data.Data.AutoWaveHeader, _conString);
                    if (TmpDetailSplitTracking.Rows.Count > 0)
                    {
                        foreach (DataRow dt in TmpDetailSplitTracking.Rows)
                        {
                            AutoWaveDetailSplitTracking tmp = new AutoWaveDetailSplitTracking();

                            tmp.TrackingId = dt["TrackingId"]?.ToString() ?? Guid.NewGuid().ToString();
                            tmp.AutoWaveDetailSplitId = dt["AutoWaveDetailSplitId"]?.ToString() ?? string.Empty;
                            tmp.TrackingType = dt["TrackingType"]?.ToString();
                            tmp.SentJson = dt["SentJson"]?.ToString();
                            tmp.RespondJson = dt["RespondJson"]?.ToString();
                            tmp.IsSuccess = dt["IsSuccess"] != DBNull.Value
                                            ? Convert.ToBoolean(dt["IsSuccess"])
                                            : (bool?)null;

                            tmp.AuditUserName = dt["AuditUserName"]?.ToString();
                            tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value
                                                ? Convert.ToDateTime(dt["AuditDateTime"])
                                                : DateTime.Now;

                            tmp.AuditActivity = dt["AuditActivity"] != DBNull.Value
                                                ? Convert.ToChar(dt["AuditActivity"])
                                                : 'I';

                            Data.AutoWaveDetailSplitTracking.Add(tmp);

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

        [HttpPost("GetAutoWaveStatus")]
        public async Task<IActionResult> GetAutoWaveStatus(QueryModel<string> data)
        {
            ResultModel<List<AutoWaveStatus>> res = new ResultModel<List<AutoWaveStatus>>();
            List<AutoWaveStatus> Data = new List<AutoWaveStatus>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = AutoWaveService.GetAutoWaveStatus(_conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        AutoWaveStatus tmp = new AutoWaveStatus();

                        tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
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

        [HttpPost("GetAutoWaveDownload")]
        public async Task<IActionResult> GetAutoWaveDownload(QueryModel<AutoWaveHeader> data)
        {
            ResultModel<List<AutoWaveDownload>> res = new ResultModel<List<AutoWaveDownload>>();
            List<AutoWaveDownload> Data = new List<AutoWaveDownload>();
            DataTable Tmp = new DataTable();
            IActionResult actionResult = null;

            try
            {
                Tmp = AutoWaveService.GetAutoWaveDownload(data.Data, _conString);
                if (Tmp.Rows.Count > 0)
                {

                    foreach (DataRow dt in Tmp.Rows)
                    {
                        AutoWaveDownload tmp = new AutoWaveDownload();

                        tmp.AutoWaveHeaderId = dt["AutoWaveHeaderId"]?.ToString() ?? string.Empty;
                        tmp.IdCode = dt["IdCode"]?.ToString() ?? string.Empty;
                        tmp.InternalLaunchNum = dt["InternalLaunchNum"]?.ToString() ?? string.Empty;
                        tmp.LocationCode = dt["LocationCode"]?.ToString() ?? string.Empty;
                        tmp.LocationName = dt["LocationName"]?.ToString() ?? string.Empty;
                        tmp.Type = dt["Type"]?.ToString() ?? string.Empty;
                        tmp.StatusName = dt["StatusName"]?.ToString() ?? string.Empty;
                        tmp.Remark = dt["Remark"]?.ToString() ?? string.Empty;
                        tmp.WaveType = dt["WaveType"]?.ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"]?.ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"]?.ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"]?.ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"]?.ToString() ?? string.Empty;
                        tmp.TransferRequestNo = dt["TransferRequestNo"]?.ToString() ?? string.Empty;
                        tmp.InternalShipNum = dt["InternalShipNum"]?.ToString() ?? string.Empty;
                        tmp.InternalShipNumNew = dt["InternalShipNumNew"]?.ToString() ?? string.Empty;
                        tmp.InternalShipmentLineNumber = dt["InternalShipmentLineNumber"]?.ToString() ?? string.Empty;
                        tmp.TypeTR = dt["TypeTR"]?.ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty;
                        tmp.ItemName = dt["ItemName"]?.ToString() ?? string.Empty;

                        tmp.QtyBaseOriginal = dt["QtyBaseOriginal"] != DBNull.Value ? Convert.ToDecimal(dt["QtyBaseOriginal"]) : 0;
                        tmp.QtyBaseSplit = dt["QtyBaseSplit"] != DBNull.Value ? Convert.ToDecimal(dt["QtyBaseSplit"]) : (decimal?)null;
                        tmp.Active = dt["Active"] != DBNull.Value && Convert.ToBoolean(dt["Active"]);
                        tmp.WaveType = dt["WaveType"]?.ToString() ?? string.Empty;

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

        [HttpPost("InsertAutoWaveData")]
        public async Task<IActionResult> InsertAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable Filter = AutoWaveService.ListToDataTable<AutoWaveHeaderFilter>(data.Data.AutoWaveHeaderFilter, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable Detail = AutoWaveService.ListToDataTable<AutoWaveDetail>(data.Data.AutoWaveDetail, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable Detailsplit = AutoWaveService.ListToDataTable<AutoWaveDetailSplit>(data.Data.AutoWaveDetailSplit, data.userEmail, data.userAction, data.userActionDate, "");

                bool val = AutoWaveService.InsertAutoWaveData(data.Data.AutoWaveHeader, Filter, Detail, Detailsplit, _conString);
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

        [HttpPost("UpdateAutoWaveHeaderById")]
        public async Task<IActionResult> UpdateAutoWaveHeaderById(QueryModel<AutoWaveHeader> data)
        {
            ResultModel<QueryModel<AutoWaveHeader>> res = new ResultModel<QueryModel<AutoWaveHeader>>();
            IActionResult actionResult = null;

            try
            {
                bool val = AutoWaveService.UpdateAutoWaveHeaderById(data.Data, _conString);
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

        [HttpPost("UpdateAutoWaveData")]
        public async Task<IActionResult> UpdateAutoWaveData(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {

                DataTable HeaderTrack = AutoWaveService.ListToDataTable<AutoWaveDetailSplitTracking>(data.Data.AutoWaveHeaderTracking, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable DetailSplitTrack = AutoWaveService.ListToDataTable<AutoWaveDetailSplitTracking>(data.Data.AutoWaveDetailSplitTracking, data.userEmail, data.userAction, data.userActionDate, "");
                DataTable DetailSplit = AutoWaveService.ListToDataTable<AutoWaveDetailSplit>(data.Data.AutoWaveDetailSplit, data.userEmail, data.userAction, data.userActionDate, "");


                AutoWaveService.UpdateAutoWaveData(data.Data.AutoWaveHeader,HeaderTrack,DetailSplit, DetailSplitTrack, _conString);
 
                res.Data = data;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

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

        [HttpPost("UpdateAutoWaveDetailStatus")]
        public async Task<IActionResult> UpdateAutoWaveDetailStatus(QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new ResultModel<QueryModel<AutoWaveData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable Detail = AutoWaveService.ListToDataTable<AutoWaveDetail>(data.Data.AutoWaveDetail, data.userEmail, data.userAction, data.userActionDate, "");

                AutoWaveService.UpdateAutoWaveDetailStatus(data.Data, Detail, _conString);

                res.Data = data;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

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

        [HttpPost("UpdateAutoWaveDetailSplitQty")]
        public async Task<IActionResult> UpdateAutoWaveDetailSplitQty(QueryModel<AutoWaveDetailSplit> data)
        {
            ResultModel<QueryModel<AutoWaveDetailSplit>> res = new ResultModel<QueryModel<AutoWaveDetailSplit>>();
            IActionResult actionResult = null;

            try
            {
                bool val = AutoWaveService.UpdateAutoWaveDetailSplitQty(data.Data, data.locationid.ToString(), _conString);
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
