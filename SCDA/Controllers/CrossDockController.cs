using Microsoft.AspNetCore.Mvc;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.CrossDock;
using SCDA.Services;
using System.Data;

namespace SCDA.Controllers
{
    [Route("api/CrossDockDA")]
    [ApiController]
    public class CrossDockController : Controller
    {
        private readonly HttpClient _http;
        private readonly string _conString;
        private readonly string _RowsOfPageCrossDock;
        CrossDockService CrossDockService = new CrossDockService();

        public CrossDockController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCDB");
            _RowsOfPageCrossDock = config.GetValue<string>("Paging:RowsOfPageCrossDock");
        }


        #region Insert

        [HttpPost("InsertCrossDockHeader")]
        public async Task<IActionResult> InsertCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = CrossDockService.ListToDataTable<CrossDockHeaderTR>(data.Data.CrossDockHeaderTR, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.InsertCrossDockHeader(data, GetData, _conString);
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

        [HttpPost("InsertCrossDockInbondDetail")]
        public async Task<IActionResult> InsertCrossDockInbondDetail(QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.InsertCrossDockInbondDetail(data, GetData, _conString);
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

        [HttpPost("InsertCrossDockOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.InsertCrossDockOutbondDetail(data, GetData, _conString);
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

        [HttpPost("InsertCrossDockTransitInbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitInbondDetail(QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.InsertCrossDockTransitInbondDetail(data, GetData, _conString);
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

        [HttpPost("InsertCrossDockTransitOutbondDetail")]
        public async Task<IActionResult> InsertCrossDockTransitOutbondDetail(QueryModel<CrossDockHeaderTransitData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.InsertCrossDockTransitOutbondDetail(data, GetData, _conString);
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

        [HttpPost("UpdateCrossDockHeader")]
        public async Task<IActionResult> UpdateCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockHeader(data, _conString);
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

        [HttpPost("UpdateCrossDockInbondDetail")]
        public async Task<IActionResult> UpdateCrossDockInbondDetail(QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockInbondDetail(data, _conString);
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

        [HttpPost("UpdateCrossDockOutbondDetail")]
        public async Task<IActionResult> UpdateCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockOutbondDetail(data, _conString);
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

        [HttpPost("UpdateCrossDockHeaderDelivery")]
        public async Task<IActionResult> UpdateCrossDockHeaderDelivery(QueryModel<CrossDockHeaderDelivery> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDelivery>> res = new ResultModel<QueryModel<CrossDockHeaderDelivery>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockHeaderDelivery(data, _conString);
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

        [HttpPost("UpdateCrossDockHeaderTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderTransit(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockHeaderTransit(data, _conString);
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

        [HttpPost("UpdateCrossDockHeaderDeliveryTransit")]
        public async Task<IActionResult> UpdateCrossDockHeaderDeliveryTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockHeaderDeliveryTransit(data, _conString);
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

        [HttpPost("UpdateCrossDockInbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockInbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockInbondDetailTransit(data, _conString);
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

        [HttpPost("UpdateCrossDockOutbondDetailTransit")]
        public async Task<IActionResult> UpdateCrossDockOutbondDetailTransit(QueryModel<CrossDockHeaderDeliveryTransit> data)
        {
            ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateCrossDockOutbondDetailTransit(data, _conString);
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

        [HttpPost("UpdateCrossDockKoliInbond")]
        public async Task<IActionResult>UpdateCrossDockKoliInbond (QueryModel<CrossDockInbondDetailData> data)
        {
            ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.UpdateCrossDockKoliInbond(data, GetData, _conString);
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
        
        [HttpPost("UpdateCrossDockVendor")]
        public async Task<IActionResult> UpdateCrossDockVendor(QueryModel<CrossDockVendor> data)
        {
            ResultModel<QueryModel<CrossDockVendor>> res = new ResultModel<QueryModel<CrossDockVendor>>();
            IActionResult actionResult = null;

            try
            {
                //DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.UpdateCrossDockVendor(data, _conString);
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

        [HttpPost("UpdateVendorCrossDockHeader")]
        public async Task<IActionResult> UpdateVendorCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();
            IActionResult actionResult = null;

            try
            {
                bool val = CrossDockService.UpdateVendorCrossDockHeader(data, _conString);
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
        [HttpPost("UpdateCrossDockPrice")]
        public async Task<IActionResult> UpdateCrossDockPrice(QueryModel<CrossDockPrice> data)
        {
            ResultModel<QueryModel<CrossDockPrice>> res = new ResultModel<QueryModel<CrossDockPrice>>();
            IActionResult actionResult = null;

            try
            {
                //DataTable GetData = CrossDockService.ListToDataTable<CrossDockTypeFile>(data.Data.CrossDockTypeFile, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = CrossDockService.UpdateCrossDockPrice(data, _conString);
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

        [HttpPost("GetCrossDockHeader")]
        public async Task<IActionResult> GetCrossDockHeader(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockHeader> Data = new List<CrossDockHeader>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeader(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockHeader tmp = new CrossDockHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.CreateDate = Convert.ToDateTime(dt["CreateDate"]);
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.VendorCode = dt["VendorCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLMVendor = (dt["NoLMVendor"] != DBNull.Value) ? dt["NoLMVendor"].ToString() : string.Empty;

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

        [HttpPost("GetCrossDockHeaderTotalRow")]
        public async Task<IActionResult> GetCrossDockHeaderTotalRow(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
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

        [HttpPost("GetCrossDockHeaderId")]
        public async Task<IActionResult> GetCrossDockHeaderId(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            CrossDockHeader tmp = new CrossDockHeader();

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderId(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.CreateDate = Convert.ToDateTime(dt["CreateDate"]);
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.VendorCode = dt["VendorCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLMVendor = (dt["NoLMVendor"] != DBNull.Value) ? dt["NoLMVendor"].ToString() : string.Empty;
                    }

                    res.Data = tmp;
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

        [HttpPost("GetCrossDockHeaderIdCode")]
        public async Task<IActionResult> GetCrossDockHeaderIdCode(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            CrossDockHeader tmp = new CrossDockHeader();

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderIdCode(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.CreateDate = Convert.ToDateTime(dt["CreateDate"]);
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.VendorCode = dt["VendorCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLMVendor = (dt["NoLMVendor"] != DBNull.Value) ? dt["NoLMVendor"].ToString() : string.Empty;
                    }

                    res.Data = tmp;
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

        [HttpPost("GetCrossDockHeaderTransit")]
        public async Task<IActionResult> GetCrossDockHeaderTransit(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockHeader> result = new List<CrossDockHeader>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderTransit(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockHeader tmp = new CrossDockHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.CreateDate = Convert.ToDateTime(dt["CreateDate"]);
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.VendorCode = dt["VendorCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLMVendor = (dt["NoLMVendor"] != DBNull.Value) ? dt["NoLMVendor"].ToString() : string.Empty;

                        result.Add(tmp);
                    }

                    res.Data = result;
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

        [HttpPost("GetCrossDockHeaderTransitTotalRow")]
        public async Task<IActionResult> GetCrossDockHeaderTransitTotalRow(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderTransitTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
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

        [HttpPost("GetCrossDockHeaderTR")]
        public async Task<IActionResult> GetCrossDockHeaderTR(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockHeaderTR> Data = new List<CrossDockHeaderTR>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderTR(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockHeaderTR tmp = new CrossDockHeaderTR();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockHeaderId = Convert.ToInt32(dt["CrossDockHeaderId"]);
                        tmp.NoTR = dt["NoTR"].ToString();
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.Description = dt["Description"].ToString();
                        tmp.Qty = Convert.ToDecimal(dt["Qty"]);
                        tmp.CostAmount = Convert.ToDecimal(dt["CostAmount"]);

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

        [HttpPost("GetCrossDockHeaderTracking")]
        public async Task<IActionResult> GetCrossDockHeaderTracking(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeaderTracking>> res = new ResultModel<List<CrossDockHeaderTracking>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockHeaderTracking> Data = new List<CrossDockHeaderTracking>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockHeaderTracking(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockHeaderTracking tmp = new CrossDockHeaderTracking();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockHeaderId = Convert.ToInt32(dt["CrossDockHeaderId"]);
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToTransitId = (dt["ToTransitId"] != DBNull.Value) ? dt["ToTransitId"].ToString() : string.Empty;
                        tmp.ToTransitName = (dt["ToTransiteName"] != DBNull.Value) ? dt["ToTransiteName"].ToString() : string.Empty;
                        tmp.NoLM = (dt["NoLM"] != DBNull.Value) ? dt["NoLM"].ToString() : string.Empty;
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.AuditUsername = dt["AuditUsername"].ToString();
                        tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);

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

        [HttpPost("GetCrossDockInbondDetail")]
        public async Task<IActionResult> GetCrossDockInbondDetail(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockInbondDetail> Data = new List<CrossDockInbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockInbondDetail(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockInbondDetail tmp = new CrossDockInbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockHeaderId = Convert.ToInt32(dt["CrossDockHeaderId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.NoKoli = dt["NoKoli"].ToString();
                        tmp.Type = Convert.ToInt32(dt["Type"]);
                        tmp.Berat = Convert.ToDecimal(dt["Berat"]);
                        tmp.Panjang = Convert.ToDecimal(dt["Panjang"]);
                        tmp.Lebar = Convert.ToDecimal(dt["Lebar"]);
                        tmp.Tinggi = Convert.ToDecimal(dt["Tinggi"]);
                        tmp.Kubikasi = Convert.ToDecimal(dt["Kubikasi"]);
                        tmp.Total = Convert.ToInt32(dt["Total"]);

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

        [HttpPost("GetCrossDockInbondDetailNoKoli")]
        public async Task<IActionResult> GetCrossDockInbondDetailNoKoli(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockInbondDetail> Data = new List<CrossDockInbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockInbondDetailNoKoli(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockInbondDetail tmp = new CrossDockInbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockHeaderId = Convert.ToInt32(dt["CrossDockHeaderId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.NoKoli = dt["NoKoli"].ToString();
                        tmp.Type = Convert.ToInt32(dt["Type"]);
                        tmp.Berat = Convert.ToDecimal(dt["Berat"]);
                        tmp.Panjang = Convert.ToDecimal(dt["Panjang"]);
                        tmp.Lebar = Convert.ToDecimal(dt["Lebar"]);
                        tmp.Tinggi = Convert.ToDecimal(dt["Tinggi"]);
                        tmp.Kubikasi = Convert.ToDecimal(dt["Kubikasi"]);
                        tmp.Total = Convert.ToInt32(dt["Total"]);
                        tmp.SourceSiteId = dt["ToSiteId"].ToString(); //ToSideId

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

        [HttpPost("GetCrossDockInbondDetailFile")]
        public async Task<IActionResult> GetCrossDockInbondDetailFile(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockTypeFile> Data = new List<CrossDockTypeFile>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockInbondDetailFile(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockTypeFile tmp = new CrossDockTypeFile();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.FileName = dt["FileName"].ToString();
                        tmp.FilePath = dt["FilePath"].ToString();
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

        [HttpPost("GetCrossDockOutbondDetailFile")]
        public async Task<IActionResult> GetCrossDockOutbondDetailFile(QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockTypeFile> Data = new List<CrossDockTypeFile>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockOutbondDetailFile(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockTypeFile tmp = new CrossDockTypeFile();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockDetailId = Convert.ToInt32(dt["CrossDockOutbondDetailId"]);
                        tmp.FileName = dt["FileName"].ToString();
                        tmp.FilePath = dt["FilePath"].ToString();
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

        [HttpPost("GetCrossDockAllFiles")]
        public async Task<IActionResult> GetCrossDockAllFiles(QueryModel<CrossDockHeader> data)
        {
            ResultModel<List<CrossDockTrackingFile>> res = new ResultModel<List<CrossDockTrackingFile>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockTrackingFile> Data = new List<CrossDockTrackingFile>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockAllFiles(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockTrackingFile tmp = new CrossDockTrackingFile();
                        tmp.Location = dt["Location"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.NoKoli = dt["NoKoli"].ToString();
                        tmp.FileName = dt["FileName"].ToString();
                        tmp.FilePath = dt["FilePath"].ToString();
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

        [HttpPost("GetCrossDockOutbondDetail")]
        public async Task<IActionResult> GetCrossDockOutbondDetail(QueryModel<CrossDockOutbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockOutbondDetail> Data = new List<CrossDockOutbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockOutbondDetail(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockOutbondDetail tmp = new CrossDockOutbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockInbondDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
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

        [HttpPost("GetCrossDockOutbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockOutbondDetailByCrossDockID(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockOutbondDetail> Data = new List<CrossDockOutbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockOutbondDetailByCrossDockID(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockOutbondDetail tmp = new CrossDockOutbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockInbondDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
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

        [HttpPost("GetCrossDockTransitInbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockTransitInbondDetailByCrossDockID(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockOutbondDetail> Data = new List<CrossDockOutbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockTransitInbondDetailByCrossDockID(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockOutbondDetail tmp = new CrossDockOutbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockInbondDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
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

        [HttpPost("GetCrossDockTransitInboundDetail")]
        public async Task<IActionResult> GetCrossDockTransitInboundDetail(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockOutbondDetail> Data = new List<CrossDockOutbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockTransitInboundDetail(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockOutbondDetail tmp = new CrossDockOutbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockInbondDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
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

        [HttpPost("GetCrossDockTransitOutbondDetail")]
        public async Task<IActionResult> GetCrossDockTransitOutbondDetail(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockOutbondDetail> Data = new List<CrossDockOutbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockTransitOutbondDetail(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockOutbondDetail tmp = new CrossDockOutbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockInbondDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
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

        [HttpPost("GetCrossDockTransitOutbondDetailByCrossDockID")]
        public async Task<IActionResult> GetCrossDockTransitOutbondDetailByCrossDockID(QueryModel<CrossDockInbondDetail> data)
        {
            ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockOutbondDetail> Data = new List<CrossDockOutbondDetail>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockTransitOutbondDetailByCrossDockID(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockOutbondDetail tmp = new CrossDockOutbondDetail();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.CrossDockInbondDetailId = Convert.ToInt32(dt["CrossDockInbondDetailId"]);
                        tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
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

        [HttpGet("GetCrossDockVendor")]
        public async Task<IActionResult> GetCrossDockVendor()
        {
            ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockVendor> Data = new List<CrossDockVendor>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockVendor(_conString);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockVendor tmp = new CrossDockVendor();
                        tmp.IdVendor = dt["IdVendor"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.Type = Convert.ToInt32(dt["Type"]);
                        tmp.Discount = (dt["Discount"] != DBNull.Value) ? Convert.ToDecimal(dt["Discount"].ToString()) : 0;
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

        [HttpPost("GetCrossDockPrice")]
        public async Task<IActionResult> GetCrossDockPrice(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<CrossDockPrice> res = new ResultModel<CrossDockPrice>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            CrossDockPrice tmp = new CrossDockPrice();

            try
            {
                HeaderData = CrossDockService.GetCrossDockPrice(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.PriceKg = Convert.ToDecimal(dt["PriceKg"]);
                        tmp.PriceM3 = Convert.ToDecimal(dt["PriceM3"]);
                    }

                    res.Data = tmp;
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

        [HttpPost("GetCrossDockSummary")]
        public async Task<IActionResult> GetCrossDockSummary(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockHeader> Data = new List<CrossDockHeader>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockSummary(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockHeader tmp = new CrossDockHeader();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.CreateDate = Convert.ToDateTime(dt["CreateDate"]);
                        tmp.IdStatus = Convert.ToInt32(dt["idStatus"]);
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.VendorCode = dt["VendorCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLMVendor = (dt["NoLMVendor"] != DBNull.Value) ? dt["NoLMVendor"].ToString() : string.Empty;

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

        [HttpPost("GetCrossDockSummaryTotalRow")]
        public async Task<IActionResult> GetCrossDockSummaryTotalRow(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = CrossDockService.GetCrossDockSummaryTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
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

        [HttpPost("GetCrossDockData")]
        public async Task<IActionResult> GetCrossDockData(QueryModel<CrossDockHeaderData> data)
        {
            ResultModel<List<CrossDockDownloadData>> res = new ResultModel<List<CrossDockDownloadData>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockDownloadData> Data = new List<CrossDockDownloadData>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockData(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockDownloadData tmp = new CrossDockDownloadData();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLMVendor = (dt["NoLMVendor"] != DBNull.Value) ? dt["NoLMVendor"].ToString() : string.Empty;
                        tmp.TotalKoli = (dt["TotalKoli"] != DBNull.Value) ? Convert.ToInt32(dt["TotalKoli"].ToString()) : 0;
                        tmp.TotalDocument = (dt["TotalDocument"] != DBNull.Value) ? Convert.ToInt32(dt["TotalDocument"].ToString()) : 0;
                        tmp.CreateDate = (dt["CreateDate"] != DBNull.Value) ? Convert.ToDateTime(dt["CreateDate"].ToString()) : DateTime.MinValue;
                        tmp.FromSiteNameTransit = dt["FromSiteNameTransit"].ToString();
                        tmp.ToSiteNameTransit = dt["ToSiteNameTransit"].ToString();
                        tmp.NoLM = dt["NoLM"].ToString();
                        tmp.Status = dt["Status"].ToString();
                        tmp.ProcessSent = (dt["ProcessSent"] != DBNull.Value) ? Convert.ToDateTime(dt["ProcessSent"].ToString()) : DateTime.MinValue;
                        tmp.EndStatus = dt["EndStatus"].ToString();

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

        [HttpPost("GetCrossDockVendorData")]
        public async Task<IActionResult> GetCrossDockVendorData(QueryModel<CrossDockVendorData> data)
        {
            ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockVendor> Data = new List<CrossDockVendor>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockVendorData(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockVendor tmp = new CrossDockVendor();
                        tmp.IdVendor = dt["IdVendor"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.Type = Convert.ToInt32(dt["Type"]);
                        //tmp.Discount = Convert.ToDecimal(dt["Discount"]);
                        tmp.Discount = (dt["Discount"] != DBNull.Value) ? Convert.ToDecimal(dt["Discount"].ToString()) :0;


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

        [HttpPost("GetCrossDockVendorTotalRow")]
        public async Task<IActionResult> GetCrossDockVendorTotalRow(QueryModel<CrossDockVendorData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = CrossDockService.GetCrossDockVendorTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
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
        [HttpPost("GetCrossDockPriceData")]
        public async Task<IActionResult> GetCrossDockPriceData(QueryModel<CrossDockPriceData> data)
        {
            ResultModel<List<CrossDockPrice>> res = new ResultModel<List<CrossDockPrice>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<CrossDockPrice> Data = new List<CrossDockPrice>();

            try
            {
                HeaderData = CrossDockService.GetCrossDockPriceData(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        CrossDockPrice tmp = new CrossDockPrice();
                        tmp.Id = Convert.ToInt32(dt["Id"]);
                        tmp.FromSiteId = dt["FromSiteId"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.PriceKg = Convert.ToDecimal(dt["PriceKg"]);
                        tmp.PriceM3 = Convert.ToDecimal(dt["PriceM3"]);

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

        [HttpPost("GetCrossDockPriceTotalRow")]
        public async Task<IActionResult> GetCrossDockPriceTotalRow(QueryModel<CrossDockPriceData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = CrossDockService.GetCrossDockPriceTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPageCrossDock));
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

        #endregion


        #region Download
        [HttpPost("CrossDockDownloadReportYear")]
        public async Task<IActionResult> CrossDockDownloadReportYear(QueryModel<reqCrossDockDownloadReportYear> data)
        {
            ResultModel<List<respCrossDockDownloadReportYear>> res = new ResultModel<List<respCrossDockDownloadReportYear>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<respCrossDockDownloadReportYear> Data = new List<respCrossDockDownloadReportYear>();

            try
            {
                HeaderData = CrossDockService.CrossDockDownloadReportYear(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        respCrossDockDownloadReportYear tmp = new respCrossDockDownloadReportYear();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLmVendor = dt["NoLmVendor"].ToString();
                        tmp.TotalKoli = dt["TotalKoli"].ToString();
                        tmp.TotalDocument = dt["TotalDocument"].ToString();
                        tmp.CreateDate = dt["CreateDate"].ToString();
                        tmp.FromSiteNameTransit = dt["FromSiteNameTransit"].ToString();
                        tmp.ToSiteNameTransit = dt["ToSiteNameTransit"].ToString();
                        tmp.NoLm = dt["NoLm"].ToString();
                        tmp.Status = dt["Status"].ToString();
                        tmp.ProcessSent = dt["ProcessSent"].ToString();
                        tmp.EndStatus = dt["EndStatus"].ToString();
                        tmp.NoTr = dt["NoTr"].ToString();
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.Description = dt["Description"].ToString();
                        tmp.Qty = dt["Qty"].ToString();
                        tmp.CostAmount = dt["CostAmount"].ToString();
                        tmp.AmountSupplier = dt["AmountSupplier"].ToString();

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
        [HttpPost("CrossDockDownloadOTSReportYear")]
        public async Task<IActionResult> CrossDockDownloadOTSReportYear(QueryModel<reqCrossDockDownloadReportYear> data)
        {
            ResultModel<List<respCrossDockDownloadReportYear>> res = new ResultModel<List<respCrossDockDownloadReportYear>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<respCrossDockDownloadReportYear> Data = new List<respCrossDockDownloadReportYear>();

            try
            {
                HeaderData = CrossDockService.CrossDockDownloadOTSReportYear(_conString, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        respCrossDockDownloadReportYear tmp = new respCrossDockDownloadReportYear();
                        tmp.IdCode = dt["IdCode"].ToString();
                        tmp.VendorName = dt["VendorName"].ToString();
                        tmp.FromSiteName = dt["FromSiteName"].ToString();
                        tmp.ToSiteName = dt["ToSiteName"].ToString();
                        tmp.NoLmVendor = dt["NoLmVendor"].ToString();
                        tmp.TotalKoli = dt["TotalKoli"].ToString();
                        tmp.TotalDocument = dt["TotalDocument"].ToString();
                        tmp.CreateDate = dt["CreateDate"].ToString();
                        tmp.FromSiteNameTransit = dt["FromSiteNameTransit"].ToString();
                        tmp.ToSiteNameTransit = dt["ToSiteNameTransit"].ToString();
                        tmp.NoLm = dt["NoLm"].ToString();
                        tmp.Status = dt["Status"].ToString();
                        tmp.ProcessSent = dt["ProcessSent"].ToString();
                        tmp.EndStatus = dt["EndStatus"].ToString();
                        tmp.NoTr = dt["NoTr"].ToString();
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.Description = dt["Description"].ToString();
                        tmp.Qty = dt["Qty"].ToString();
                        tmp.CostAmount = dt["CostAmount"].ToString();
                        tmp.AmountSupplier = dt["AmountSupplier"].ToString();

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
