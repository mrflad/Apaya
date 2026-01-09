using Microsoft.AspNetCore.Mvc;
using SCDA.Models.DbModel;
using SCDA.Models.FlowThru;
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
    [Route("api/FlowThruDA")]
    [ApiController]
    public class FlowThruController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;
        private readonly string _RowsOfPage;
        FlowThruService FlowThruService = new FlowThruService();

        public FlowThruController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCPBI");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageFlowThru");
        }

        [HttpPost("FlowThruGetHeaderPO")]
        public async Task<IActionResult> FlowThruGetHeaderPO(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruHeaderPO>> res = new ResultModel<List<ModelFlowThruHeaderPO>>();
            List<ModelFlowThruHeaderPO> Data = new List<ModelFlowThruHeaderPO>();
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetHeaderPO_UI(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruHeaderPO tmp = new ModelFlowThruHeaderPO();

                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.POId = dt["POId"].ToString() ?? string.Empty;
                        tmp.Store = dt["Store"].ToString() ?? string.Empty;
                        tmp.SourceId = dt["SourceId"] != DBNull.Value ? Convert.ToInt32(dt["SourceId"]) : 0;
                        tmp.SourceofSupplied = dt["SourceofSupplied"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString() ?? string.Empty;
                        tmp.SourceofSuppliedType = dt["SourceofSuppliedType"] != DBNull.Value ? Convert.ToInt32(dt["SourceofSuppliedType"]) : 0;
                        tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                        tmp.Notes = dt["Notes"].ToString() ?? string.Empty;
                        tmp.RepsysDate = dt["RepsysDate"] != DBNull.Value ? Convert.ToDateTime(dt["RepsysDate"].ToString()) : DateTime.MinValue;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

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

        [HttpPost("FlowThruGetHeaderPOTotalRow")]
        public async Task<IActionResult> FlowThruGetHeaderPOTotalRow(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetHeaderPO_UITotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("FlowThruDataPO")]
        public async Task<IActionResult> FlowThruDataPO(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<ModelFlowThruDataPO> res = new ResultModel<ModelFlowThruDataPO>();
            ModelFlowThruDataPO Data = new ModelFlowThruDataPO();
            DataTable ModelFlowThruHeaderPO = new DataTable();
            DataTable ModelFlowThruGetDetailPO = new DataTable();
            DataTable ModelFlowThruDetailPOReceiving = new DataTable();
            DataTable ModelFlowThruHeaderPOTracking = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetHeaderPOByDoc(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {
                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruHeaderPO tmp = new ModelFlowThruHeaderPO();

                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.POId = dt["POId"].ToString() ?? string.Empty;
                        tmp.Store = dt["Store"].ToString() ?? string.Empty;
                        tmp.SourceId = dt["SourceId"] != DBNull.Value ? Convert.ToInt32(dt["SourceId"]) : 0;
                        tmp.SourceofSupplied = dt["SourceofSupplied"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString() ?? string.Empty;
                        tmp.SourceofSuppliedType = dt["SourceofSuppliedType"] != DBNull.Value ? Convert.ToInt32(dt["SourceofSuppliedType"]) : 0;
                        tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                        tmp.Notes = dt["Notes"].ToString() ?? string.Empty;
                        tmp.RepsysDate = dt["RepsysDate"] != DBNull.Value ? Convert.ToDateTime(dt["RepsysDate"].ToString()) : DateTime.MinValue;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                        Data.ModelFlowThruHeaderPO = tmp;

                        List<Task> tasks = new List<Task>();

                        tasks.Add(Task.Run(() =>
                        {
                            ModelFlowThruGetDetailPO = FlowThruService.FlowThruGetDetailPO(tmp, _conString);

                            foreach (DataRow dt in ModelFlowThruGetDetailPO.Rows)
                            {
                                ModelFlowThruDetailPO tmp2 = new ModelFlowThruDetailPO();

                                tmp2.Id = Convert.ToInt32(dt["Id"]);
                                tmp2.DocumentNo = dt["DocumentNo"] != DBNull.Value ? dt["DocumentNo"]?.ToString() ?? string.Empty : string.Empty;
                                tmp2.ItemNo = dt["ItemNo"] != DBNull.Value ? dt["ItemNo"]?.ToString() ?? string.Empty : string.Empty;
                                tmp2.MultiplePurchaseQty = dt["MultiplePurchaseQty"] != DBNull.Value ? Convert.ToDecimal(dt["MultiplePurchaseQty"].ToString()) : 0;
                                tmp2.SystemSuggestedQuantity = dt["SystemSuggestedQuantity"] != DBNull.Value ? Convert.ToDecimal(dt["SystemSuggestedQuantity"].ToString()) : 0;
                                tmp2.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"].ToString()) : 0;
                                tmp2.UnitofMeasureCode = dt["UnitofMeasureCode"] != DBNull.Value ? dt["UnitofMeasureCode"]?.ToString() ?? string.Empty : string.Empty;
                                tmp2.AuditUsername = dt["AuditUsername"] != DBNull.Value ? dt["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                                tmp2.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                                tmp2.AuditActivity = dt["AuditActivity"] != DBNull.Value ? dt["AuditActivity"]?.ToString() ?? string.Empty : string.Empty;

                                Data.ModelFlowThruDetailPO.Add(tmp2);

                            }
                        }));

                        tasks.Add(Task.Run(() =>
                        {
                            ModelFlowThruDetailPOReceiving = FlowThruService.FlowThruGetDetailPOReceiving(tmp, _conString);

                            foreach (DataRow dt in ModelFlowThruDetailPOReceiving.Rows)
                            {
                                ModelFlowThruDetailPOReceiving tmp3 = new ModelFlowThruDetailPOReceiving();

                                tmp3.Id = Convert.ToInt32(dt["Id"]);
                                tmp3.DocumentNo = dt["DocumentNo"] != DBNull.Value ? dt["DocumentNo"]?.ToString() ?? string.Empty : string.Empty;
                                tmp3.ReceivingNo = dt["ReceivingNo"] != DBNull.Value ? dt["ReceivingNo"]?.ToString() ?? string.Empty : string.Empty;
                                tmp3.ItemNo = dt["ItemNo"] != DBNull.Value ? dt["ItemNo"]?.ToString() ?? string.Empty : string.Empty;
                                tmp3.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"].ToString()) : 0;
                                tmp3.UnitofMeasureCode = dt["UnitofMeasureCode"] != DBNull.Value ? dt["UnitofMeasureCode"]?.ToString() ?? string.Empty : string.Empty;
                                tmp3.AuditUsername = dt["AuditUsername"] != DBNull.Value ? dt["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                                tmp3.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                                tmp3.AuditActivity = dt["AuditActivity"] != DBNull.Value ? dt["AuditActivity"]?.ToString() ?? string.Empty : string.Empty;

                                Data.ModelFlowThruDetailPOReceiving.Add(tmp3);

                            }
                        }));

                        tasks.Add(Task.Run(() =>
                        {
                            ModelFlowThruHeaderPOTracking = FlowThruService.FlowThruGetHeaderPOTracking(tmp, _conString);

                            foreach (DataRow dt in ModelFlowThruHeaderPOTracking.Rows)
                            {
                                ModelFlowThruHeaderPOTracking tmp4 = new ModelFlowThruHeaderPOTracking();

                                tmp4.Id = Convert.ToInt32(dt["Id"]);
                                tmp4.DocumentNo = dt["DocumentNo"] != DBNull.Value ? dt["DocumentNo"]?.ToString() ?? string.Empty : string.Empty;
                                tmp4.SentRequest = dt["SentRequest"] != DBNull.Value ? dt["SentRequest"]?.ToString() ?? string.Empty : string.Empty;
                                tmp4.RespondRequest = dt["RespondRequest"] != DBNull.Value ? dt["RespondRequest"]?.ToString() ?? string.Empty : string.Empty;
                                tmp4.AuditUsername = dt["AuditUsername"] != DBNull.Value ? dt["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                                tmp4.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                                tmp4.AuditActivity = dt["AuditActivity"] != DBNull.Value ? dt["AuditActivity"]?.ToString() ?? string.Empty : string.Empty;

                                Data.ModelFlowThruHeaderPOTracking.Add(tmp4);

                            }
                        }));

                        await Task.WhenAll(tasks);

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

        [HttpPost("FlowThruDataStore")]
        public async Task<IActionResult> FlowThruDataStore(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDataStore>> res = new ResultModel<List<ModelFlowThruDataStore>>();
            List<ModelFlowThruDataStore> StoreData = new List<ModelFlowThruDataStore>();

            DataTable ModelFlowThruHeaderPO = new DataTable();
            DataTable ModelFlowThruStoreHeaderTable = new DataTable();
            DataTable ModelFlowThruStoreDetailTable = new DataTable();

            DataTable ModelFlowThruStoreHeaderTRTable = new DataTable();
            DataTable ModelFlowThruStoreDetailTRTable = new DataTable();
            DataTable ModelFlowThruStoreDetailTRReceivingTable = new DataTable();


            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetStoreHeaderByDoc(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruDataStore Data = new();

                        ModelFlowThruStoreHeader tmp = new ModelFlowThruStoreHeader();

                        tmp.FlowThruStoreHeaderId = dt["FlowThruStoreHeaderId"] != DBNull.Value ? Convert.ToInt32(dt["FlowThruStoreHeaderId"]) : 0;
                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;
                        Data.ModelFlowThruStoreHeader = tmp;

                        List<Task> tasks = new List<Task>();

                        tasks.Add(Task.Run(() =>
                        {
                            ModelFlowThruStoreDetailTable = FlowThruService.FlowThruGetStoreDetail(tmp, _conString);

                            foreach (DataRow dt2 in ModelFlowThruStoreDetailTable.Rows)
                            {
                                ModelFlowThruStoreDetail tmp2 = new ModelFlowThruStoreDetail();

                                tmp2.Id = Convert.ToInt32(dt2["Id"]);
                                tmp2.FlowThruStoreHeaderId = dt2["FlowThruStoreHeaderId"] != DBNull.Value ? Convert.ToInt32(dt2["FlowThruStoreHeaderId"]) : 0;
                                tmp2.ItemNo = dt2["ItemNo"].ToString() ?? string.Empty;
                                tmp2.UnitofMeasureCode = dt2["UnitofMeasureCode"].ToString() ?? string.Empty;
                                tmp2.MultipleTransferQty = dt2["MultipleTransferQty"] != DBNull.Value ? Convert.ToInt32(dt2["MultipleTransferQty"]) : 0;
                                tmp2.SystemSuggestedQuantity = dt2["SystemSuggestedQuantity"] != DBNull.Value ? Convert.ToInt32(dt2["SystemSuggestedQuantity"]) : 0;
                                tmp2.OutstandingQty = dt2["OutstandingQty"] != DBNull.Value ? Convert.ToInt32(dt2["OutstandingQty"]) : 0;
                                tmp2.TotalQty = dt2["TotalQty"] != DBNull.Value ? Convert.ToInt32(dt2["TotalQty"]) : 0;
                                tmp2.Quantity = dt2["Quantity"] != DBNull.Value ? Convert.ToInt32(dt2["Quantity"]) : 0;
                                tmp2.AuditUsername = dt2["AuditUsername"] != DBNull.Value ? dt2["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                                tmp2.AuditDateTime = dt2["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt2["AuditDateTime"].ToString()) : DateTime.MinValue;
                                tmp2.AuditActivity = dt2["AuditActivity"] != DBNull.Value ? dt2["AuditActivity"]?.ToString() ?? string.Empty : string.Empty;

                                Data.ModelFlowThruStoreDetail.Add(tmp2);

                            }
                        }));

                        tasks.Add(Task.Run(async () =>
                        {
                            ModelFlowThruStoreHeaderTRTable = FlowThruService.FlowThruGetStoreHeaderTR(Data.ModelFlowThruStoreHeader, _conString);
                            if (ModelFlowThruStoreHeaderTRTable.Rows.Count > 0)
                            {
                                foreach (DataRow dt in ModelFlowThruStoreHeaderTRTable.Rows)
                                {
                                    ModelFlowThruStoreHeaderTR tmp = new ModelFlowThruStoreHeaderTR();

                                    tmp.Id = dt["Id"].ToString() ?? string.Empty;
                                    tmp.FlowThruStoreHeaderId = dt["FlowThruStoreHeaderId"] != DBNull.Value ? Convert.ToInt32(dt["FlowThruStoreHeaderId"]) : 0;
                                    tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                                    tmp.TRNoNav = dt["TRNoNav"].ToString() ?? string.Empty;
                                    tmp.Store = dt["Store"].ToString() ?? string.Empty;
                                    tmp.SourceId = dt["SourceId"] != DBNull.Value ? Convert.ToInt32(dt["SourceId"]) : 0;
                                    tmp.SourceofSupplied = dt["SourceofSupplied"].ToString() ?? string.Empty;
                                    tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                                    tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString() ?? string.Empty;
                                    tmp.SourceofSuppliedType = dt["SourceofSuppliedType"] != DBNull.Value ? Convert.ToInt32(dt["SourceofSuppliedType"]) : 0;
                                    tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                                    tmp.Notes = dt["Notes"].ToString() ?? string.Empty;
                                    tmp.TransactionNo = dt["TransactionNo"].ToString() ?? string.Empty;
                                    tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                                    tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                                    tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                                    List<Task> tasks2 = new List<Task>();

                                    tasks2.Add(Task.Run(() =>
                                    {
                                        ModelFlowThruStoreDetailTRTable = FlowThruService.FlowThruGetStoreDetailTR(tmp, _conString);

                                        foreach (DataRow dt in ModelFlowThruStoreDetailTRTable.Rows)
                                        {
                                            ModelFlowThruStoreDetailTR tmp2 = new ModelFlowThruStoreDetailTR();

                                            tmp2.LineNo = dt["LineNo"] != DBNull.Value ? Convert.ToInt32(dt["LineNo"]) : 0;
                                            tmp2.Id = dt["Id"].ToString() ?? string.Empty;
                                            tmp2.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                                            tmp2.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"]) : 0;
                                            tmp2.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;
                                            tmp2.LotNo = dt["LotNo"].ToString() ?? string.Empty;
                                            tmp2.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                                            tmp2.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                                            tmp2.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                                            tmp.ModelFlowThruStoreDetailTR.Add(tmp2);
                                        }
                                    }));

                                    tasks2.Add(Task.Run(() =>
                                    {
                                        ModelFlowThruStoreDetailTRReceivingTable = FlowThruService.FlowThruGetStoreDetailTRReceiving(tmp, _conString);

                                        foreach (DataRow dt in ModelFlowThruStoreDetailTRReceivingTable.Rows)
                                        {
                                            ModelFlowThruStoreDetailTRReceiving tmp3 = new ModelFlowThruStoreDetailTRReceiving();

                                            tmp3.LineNo = dt["LineNo"] != DBNull.Value ? Convert.ToInt32(dt["LineNo"]) : 0;
                                            tmp3.Id = dt["Id"].ToString() ?? string.Empty;
                                            tmp3.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                                            tmp3.ReceivingNo = dt["ReceivingNo"].ToString() ?? string.Empty;
                                            tmp3.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                                            tmp3.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"]) : 0;
                                            tmp3.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;
                                            tmp3.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                                            tmp3.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                                            tmp3.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                                            tmp.ModelFlowThruStoreDetailTRReceiving.Add(tmp3);
                                        }
                                    }));

                                    await Task.WhenAll(tasks2);
                                    Data.ModelFlowThruStoreHeaderTR.Add(tmp);
                                }
                            }
                        }));
                        await Task.WhenAll(tasks);
                        StoreData.Add(Data);
                    }

                    res.Data = StoreData;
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

        [HttpPost("FlowThruDataDC")]
        public async Task<IActionResult> FlowThruDataDC(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDataDC>> res = new ResultModel<List<ModelFlowThruDataDC>>();
            List<ModelFlowThruDataDC> DCData = new List<ModelFlowThruDataDC>();

            DataTable ModelFlowThruHeaderPO = new DataTable();
            DataTable ModelFlowThruDCHeaderTable = new DataTable();
            DataTable ModelFlowThruDCDetailTable = new DataTable();

            DataTable ModelFlowThruDCHeaderTRTable = new DataTable();
            DataTable ModelFlowThruDCDetailTRTable = new DataTable();
            DataTable ModelFlowThruDCDetailTRReceivingTable = new DataTable();


            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetDCHeaderByDoc(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruDataDC Data = new();

                        ModelFlowThruDCHeader tmp = new ModelFlowThruDCHeader();

                        tmp.FlowThruDCHeaderId = dt["FlowThruDCHeaderId"] != DBNull.Value ? Convert.ToInt32(dt["FlowThruDCHeaderId"]) : 0;
                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                        Data.ModelFlowThruDCHeader = tmp;

                        List<Task> tasks = new List<Task>();

                        tasks.Add(Task.Run(() =>
                        {
                            ModelFlowThruDCDetailTable = FlowThruService.FlowThruGetDCDetail(tmp, _conString);

                            foreach (DataRow dt2 in ModelFlowThruDCDetailTable.Rows)
                            {
                                ModelFlowThruDCDetail tmp2 = new ModelFlowThruDCDetail();

                                tmp2.Id = Convert.ToInt32(dt2["Id"]);
                                tmp2.FlowThruDCHeaderId = dt2["FlowThruDCHeaderId"] != DBNull.Value ? Convert.ToInt32(dt2["FlowThruDCHeaderId"]) : 0;
                                tmp2.ItemNo = dt2["ItemNo"].ToString() ?? string.Empty;
                                tmp2.UnitofMeasureCode = dt2["UnitofMeasureCode"].ToString() ?? string.Empty;
                                tmp2.Quantity = dt2["Quantity"] != DBNull.Value ? Convert.ToInt32(dt2["Quantity"]) : 0;
                                tmp2.AuditUsername = dt2["AuditUsername"] != DBNull.Value ? dt2["AuditUsername"]?.ToString() ?? string.Empty : string.Empty;
                                tmp2.AuditDateTime = dt2["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt2["AuditDateTime"].ToString()) : DateTime.MinValue;
                                tmp2.AuditActivity = dt2["AuditActivity"] != DBNull.Value ? dt2["AuditActivity"]?.ToString() ?? string.Empty : string.Empty;

                                Data.ModelFlowThruDCDetail.Add(tmp2);

                            }
                        }));

                        tasks.Add(Task.Run(async () =>
                        {
                            ModelFlowThruDCHeaderTRTable = FlowThruService.FlowThruGetDCHeaderTR(Data.ModelFlowThruDCHeader, _conString);
                            if (ModelFlowThruDCHeaderTRTable.Rows.Count > 0)
                            {
                                foreach (DataRow dt in ModelFlowThruDCHeaderTRTable.Rows)
                                {
                                    ModelFlowThruDCHeaderTR tmp = new ModelFlowThruDCHeaderTR();

                                    tmp.Id = dt["Id"].ToString() ?? string.Empty;
                                    tmp.FlowThruDCHeaderId = dt["FlowThruDCHeaderId"] != DBNull.Value ? Convert.ToInt32(dt["FlowThruDCHeaderId"]) : 0;
                                    tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                                    tmp.TRNoNav = dt["TRNoNav"].ToString() ?? string.Empty;
                                    tmp.Store = dt["Store"].ToString() ?? string.Empty;
                                    tmp.SourceId = dt["SourceId"] != DBNull.Value ? Convert.ToInt32(dt["SourceId"]) : 0;
                                    tmp.SourceofSupplied = dt["SourceofSupplied"].ToString() ?? string.Empty;
                                    tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                                    tmp.ExternalDocumentNo = dt["ExternalDocumentNo"].ToString() ?? string.Empty;
                                    tmp.SourceofSuppliedType = dt["SourceofSuppliedType"] != DBNull.Value ? Convert.ToInt32(dt["SourceofSuppliedType"]) : 0;
                                    tmp.IdStatus = dt["IdStatus"] != DBNull.Value ? Convert.ToInt32(dt["IdStatus"]) : 0;
                                    tmp.Notes = dt["Notes"].ToString() ?? string.Empty;
                                    tmp.TransactionNo = dt["TransactionNo"].ToString() ?? string.Empty;
                                    tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                                    tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                                    tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                                    List<Task> tasks2 = new List<Task>();

                                    tasks2.Add(Task.Run(() =>
                                    {
                                        ModelFlowThruDCDetailTRTable = FlowThruService.FlowThruGetDCDetailTR(tmp, _conString);

                                        foreach (DataRow dt in ModelFlowThruDCDetailTRTable.Rows)
                                        {
                                            ModelFlowThruDCDetailTR tmp2 = new ModelFlowThruDCDetailTR();

                                            tmp2.LineNo = dt["LineNo"] != DBNull.Value ? Convert.ToInt32(dt["LineNo"]) : 0;
                                            tmp2.Id = dt["Id"].ToString() ?? string.Empty;
                                            tmp2.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                                            tmp2.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"]) : 0;
                                            tmp2.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;
                                            tmp2.LotNo = dt["LotNo"].ToString() ?? string.Empty;
                                            tmp2.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                                            tmp2.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                                            tmp2.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                                            tmp.ModelFlowThruDCDetailTR.Add(tmp2);
                                        }
                                    }));

                                    tasks2.Add(Task.Run(() =>
                                    {
                                        ModelFlowThruDCDetailTRReceivingTable = FlowThruService.FlowThruGetDCDetailTRReceiving(tmp, _conString);

                                        foreach (DataRow dt in ModelFlowThruDCDetailTRReceivingTable.Rows)
                                        {
                                            ModelFlowThruDCDetailTRReceiving tmp3 = new ModelFlowThruDCDetailTRReceiving();

                                            tmp3.LineNo = dt["LineNo"] != DBNull.Value ? Convert.ToInt32(dt["LineNo"]) : 0;
                                            tmp3.Id = dt["Id"].ToString() ?? string.Empty;
                                            tmp3.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                                            tmp3.ReceivingNo = dt["ReceivingNo"].ToString() ?? string.Empty;
                                            tmp3.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                                            tmp3.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"]) : 0;
                                            tmp3.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;
                                            tmp3.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                                            tmp3.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"]) : DateTime.MinValue;
                                            tmp3.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                                            tmp.ModelFlowThruDCDetailTRReceiving.Add(tmp3);
                                        }
                                    }));

                                    await Task.WhenAll(tasks2);
                                    Data.ModelFlowThruDCHeaderTR.Add(tmp);
                                }
                            }
                        }));
                        await Task.WhenAll(tasks);
                        DCData.Add(Data);
                    }

                    res.Data = DCData;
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

        [HttpPost("FlowThruGetItemDetail")]
        public async Task<IActionResult> FlowThruGetItemDetail(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruItemDetail>> res = new ResultModel<List<ModelFlowThruItemDetail>>();
            List<ModelFlowThruItemDetail> Data = new List<ModelFlowThruItemDetail>();
            DataTable ModelFlowThruItemDetail = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruItemDetail = FlowThruService.FlowThruGetItemDetail(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
                if (ModelFlowThruItemDetail.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruItemDetail.Rows)
                    {
                        ModelFlowThruItemDetail tmp = new ModelFlowThruItemDetail();

                        tmp.Id = dt["Id"] != DBNull.Value ? Convert.ToInt32(dt["Id"]) : 0;
                        tmp.DocumentNo = dt["DocumentNo"]?.ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"]?.ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"]?.ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"]?.ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"]?.ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"]?.ToString() ?? string.Empty;
                        tmp.UnitofMeasureCode = dt["UnitofMeasureCode"]?.ToString() ?? string.Empty;
                        tmp.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"]) : 0;
                        tmp.Type = dt["Type"] != DBNull.Value ? Convert.ToInt32(dt["Type"]) : 0;
                        tmp.AuditUsername = dt["AuditUsername"]?.ToString() ?? string.Empty;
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

        [HttpPost("FlowThruGetItemDetailTotalRow")]
        public async Task<IActionResult> FlowThruGetItemDetailTotalRow(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetItemDetailTotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("FlowThruGetStoreHeaderByDoc")]
        public async Task<IActionResult> FlowThruGetStoreHeaderByDoc(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDataStore>> res = new ResultModel<List<ModelFlowThruDataStore>>();
            List<ModelFlowThruDataStore> StoreData = new List<ModelFlowThruDataStore>();

            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetStoreHeaderByDoc(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruDataStore Data = new();

                        ModelFlowThruStoreHeader tmp = new ModelFlowThruStoreHeader();

                        tmp.FlowThruStoreHeaderId = dt["FlowThruStoreHeaderId"] != DBNull.Value ? Convert.ToInt32(dt["FlowThruStoreHeaderId"]) : 0;
                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;
                        Data.ModelFlowThruStoreHeader = tmp;

                        StoreData.Add(Data);
                    }

                    res.Data = StoreData;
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

        [HttpPost("FlowThruGetDCHeaderByDoc")]
        public async Task<IActionResult> FlowThruGetDCHeaderByDoc(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDataDC>> res = new ResultModel<List<ModelFlowThruDataDC>>();
            List<ModelFlowThruDataDC> StoreData = new List<ModelFlowThruDataDC>();

            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetDCHeaderByDoc(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruDataDC Data = new();

                        ModelFlowThruDCHeader tmp = new ModelFlowThruDCHeader();

                        tmp.FlowThruDCHeaderId = dt["FlowThruDCHeaderId"] != DBNull.Value ? Convert.ToInt32(dt["FlowThruDCHeaderId"]) : 0;
                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.CategoryCode = dt["CategoryCode"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.Status = dt["Status"] != DBNull.Value ? Convert.ToInt32(dt["Status"]) : 0;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
                        tmp.AuditDateTime = dt["AuditDateTime"] != DBNull.Value ? Convert.ToDateTime(dt["AuditDateTime"].ToString()) : DateTime.MinValue;
                        tmp.AuditActivity = dt["AuditActivity"].ToString() ?? string.Empty;

                        Data.ModelFlowThruDCHeader = tmp;

                        StoreData.Add(Data);
                    }

                    res.Data = StoreData;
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

        [HttpPost("FlowThruGetDownloadAll")]
        public async Task<IActionResult> FlowThruGetDownloadAll(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDownloadAll>> res = new ResultModel<List<ModelFlowThruDownloadAll>>();
            List<ModelFlowThruDownloadAll> Data = new List<ModelFlowThruDownloadAll>();
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetDownloadAll(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruDownloadAll tmp = new ModelFlowThruDownloadAll();

                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.VendorNo = dt["VendorNo"].ToString() ?? string.Empty;
                        tmp.CategoryName = dt["CategoryName"].ToString() ?? string.Empty;
                        tmp.RepsysDate = dt["RepsysDate"] != DBNull.Value ? Convert.ToDateTime(dt["RepsysDate"].ToString()) : DateTime.MinValue;
                        tmp.POStatus = dt["POStatus"].ToString() ?? string.Empty;
                        tmp.POItem = dt["POItem"].ToString() ?? string.Empty;
                        tmp.POQuantity = dt["POQuantity"] != DBNull.Value ? Convert.ToDecimal(dt["POQuantity"]) : 0;

                        tmp.FromSiteId_Store = dt["FromSiteId_Store"].ToString() ?? string.Empty;
                        tmp.FromSiteName_Store = dt["FromSiteName_Store"].ToString() ?? string.Empty;
                        tmp.ToSiteId_Store = dt["ToSiteId_Store"].ToString() ?? string.Empty;
                        tmp.ToSiteName_Store = dt["ToSiteName_Store"].ToString() ?? string.Empty;
                        tmp.StoreStatus = dt["StoreStatus"].ToString() ?? string.Empty;
                        tmp.StoreItem = dt["StoreItem"].ToString() ?? string.Empty;
                        tmp.StoreQuantity = dt["StoreQuantity"] != DBNull.Value ? Convert.ToDecimal(dt["StoreQuantity"]) : 0;

                        tmp.TRDocumentNo_Store = dt["TRDocumentNo_Store"].ToString() ?? string.Empty;
                        tmp.TRNoNav_Store = dt["TRNoNav_Store"].ToString() ?? string.Empty;
                        tmp.TRStatus_Store = dt["TRStatus_Store"].ToString() ?? string.Empty;
                        tmp.TRItem_Store = dt["TRItem_Store"].ToString() ?? string.Empty;
                        tmp.TRQuantity_Store = dt["TRQuantity_Store"] != DBNull.Value ? Convert.ToDecimal(dt["TRQuantity_Store"]) : 0;

                        tmp.FromSiteId_DC = dt["FromSiteId_DC"].ToString() ?? string.Empty;
                        tmp.FromSiteName_DC = dt["FromSiteName_DC"].ToString() ?? string.Empty;
                        tmp.ToSiteId_DC = dt["ToSiteId_DC"].ToString() ?? string.Empty;
                        tmp.ToSiteName_DC = dt["ToSiteName_DC"].ToString() ?? string.Empty;
                        tmp.DCStatus = dt["DCStatus"].ToString() ?? string.Empty;
                        tmp.DCItem = dt["DCItem"].ToString() ?? string.Empty;
                        tmp.DCQuantity = dt["DCQuantity"] != DBNull.Value ? Convert.ToDecimal(dt["DCQuantity"]) : 0;

                        tmp.TRDocumentNo_DC = dt["TRDocumentNo_DC"].ToString() ?? string.Empty;
                        tmp.TRNoNav_DC = dt["TRNoNav_DC"].ToString() ?? string.Empty;
                        tmp.TRStatus_DC = dt["TRStatus_DC"].ToString() ?? string.Empty;
                        tmp.TRItem_DC = dt["TRItem_DC"].ToString() ?? string.Empty;
                        tmp.TRQuantity_DC = dt["TRQuantity_DC"] != DBNull.Value ? Convert.ToDecimal(dt["TRQuantity_DC"]) : 0;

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

        [HttpPost("FlowThruGetDownloadAll_ItemDetail")]
        public async Task<IActionResult> FlowThruGetDownloadAll_ItemDetail(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDownloadAll_ItemDetail>> res = new ResultModel<List<ModelFlowThruDownloadAll_ItemDetail>>();
            List<ModelFlowThruDownloadAll_ItemDetail> Data = new List<ModelFlowThruDownloadAll_ItemDetail>();
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetDownloadAll_ItemDetail(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruDownloadAll_ItemDetail tmp = new ModelFlowThruDownloadAll_ItemDetail();

                        tmp.DocumentNo = dt["DocumentNo"].ToString() ?? string.Empty;
                        tmp.FromSiteId = dt["FromSiteId"].ToString() ?? string.Empty;
                        tmp.FromSiteName = dt["FromSiteName"].ToString() ?? string.Empty;
                        tmp.ToSiteId = dt["ToSiteId"].ToString() ?? string.Empty;
                        tmp.ToSiteName = dt["ToSiteName"].ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;
                        tmp.Quantity = dt["Quantity"] != DBNull.Value ? Convert.ToDecimal(dt["Quantity"]) : 0;
                        tmp.Type = dt["Type"].ToString() ?? string.Empty;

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

        [HttpPost("FlowThruGetMasterSupplier")]
        public async Task<IActionResult> FlowThruGetMasterSupplier(QueryModel<string> data)
        {
            ResultModel<List<ModelFlowThruMasterSupplier>> res = new ResultModel<List<ModelFlowThruMasterSupplier>>();
            List<ModelFlowThruMasterSupplier> Data = new List<ModelFlowThruMasterSupplier>();
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetMasterSupplier_UI(_conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruMasterSupplier tmp = new ModelFlowThruMasterSupplier();

                        tmp.SiteMaster = dt["SiteMaster"].ToString() ?? string.Empty;
                        tmp.VendorNo = dt["VendorNo"].ToString() ?? string.Empty;
                        tmp.IdCategory = dt["IdCategory"].ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;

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

        [HttpPost("FlowThruGetMasterSupplier_UI_2")]
        public async Task<IActionResult> FlowThruGetMasterSupplier_UI_2(QueryModel<ModelFlowThruMasterSupplier> ModelFlowThruMasterSupplier)
        {
            ResultModel<List<ModelFlowThruMasterSupplier>> res = new ResultModel<List<ModelFlowThruMasterSupplier>>();
            List<ModelFlowThruMasterSupplier> Data = new List<ModelFlowThruMasterSupplier>();
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetMasterSupplier_UI_2(ModelFlowThruMasterSupplier.Data, _conString, Convert.ToInt32 (_RowsOfPage));
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        ModelFlowThruMasterSupplier tmp = new ModelFlowThruMasterSupplier();

                        tmp.Id = Convert.ToInt32(dt["Id"].ToString());
                        tmp.SiteMaster = dt["SiteMaster"].ToString() ?? string.Empty;
                        tmp.VendorNo = dt["VendorNo"].ToString() ?? string.Empty;
                        tmp.IdCategory = dt["IdCategory"].ToString() ?? string.Empty;
                        tmp.ItemNo = dt["ItemNo"].ToString() ?? string.Empty;
                        tmp.UnitofMeasureCode = dt["UnitofMeasureCode"].ToString() ?? string.Empty;
                        tmp.AuditUsername = dt["AuditUsername"].ToString() ?? string.Empty;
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

        [HttpPost("FlowThruGetMasterSupplier_UI_2TotalRow")]
        public async Task<IActionResult> FlowThruGetMasterSupplier_UI_2TotalRow(QueryModel<ModelFlowThruMasterSupplier> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetMasterSupplier_UI_2TotalRow(data.Data, _conString, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("FlowThruGetCheckStatusAll")]
        public async Task<IActionResult> FlowThruGetCheckStatusAll(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            bool Data = false;
            DataTable ModelFlowThruHeaderPO = new DataTable();
            IActionResult actionResult = null;

            try
            {
                ModelFlowThruHeaderPO = FlowThruService.FlowThruGetCheckStatusAll(data.Data, _conString);
                if (ModelFlowThruHeaderPO.Rows.Count > 0)
                {

                    foreach (DataRow dt in ModelFlowThruHeaderPO.Rows)
                    {
                        if (Convert.ToBoolean(dt["Result"]) == true)
                        {
                            Data = true;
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

        [HttpPost("FlowThruDeleteMasterItem")]
        public async Task<IActionResult> FlowThruDeleteMasterItem(QueryModel<ModelFlowThruMasterSupplier> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            int ListData = 0;
            IActionResult actionResult = null;

            try
            {
                bool val  = FlowThruService.FlowThruDeleteMasterItem(data.Data, _conString);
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
                    res.ErrorMessage = "Failed Delete Data";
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
        [HttpPost("FlowThruBatchDeleteMasterItem")]
        public async Task<IActionResult> FlowThruBatchDeleteMasterItem(
    QueryModel<List<ModelFlowThruMasterSupplier>> data)
        {
            ResultModel<bool> res = new();
            IActionResult actionResult;

            try
            {
                if (data?.Data == null || !data.Data.Any())
                    throw new Exception("No data to delete");

                DataTable tvpData = FlowThruService.ListToDataTable<ModelFlowThruMasterSupplier>(
                    data.Data,
                    data.userEmail,
                    data.userAction,
                    data.userActionDate,
                    ""
                );

                bool val = FlowThruService.FlowThruBatchDeleteMasterItem(
                    tvpData,
                    _conString
                );

                res.Data = val;
                res.isSuccess = val;
                res.ErrorCode = "00";
                res.ErrorMessage = val ? "" : "Failed Delete Data";

                actionResult = Ok(res);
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



        [HttpPost("FlowThruInsertMasterItem")]
        public async Task<IActionResult> FlowThruInsertMasterItem(QueryModel<List<ModelFlowThruMasterSupplier>> data)
        {
            ResultModel<List<ModelFlowThruMasterSupplier>> res = new ();
            IActionResult actionResult = null;

            try
            {
                DataTable GetData = FlowThruService.ListToDataTable<ModelFlowThruMasterSupplier>(data.Data, data.userEmail, data.userAction, data.userActionDate, "");
                bool val = FlowThruService.FlowThruInsertMasterItem(GetData, _conString);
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



    }
}
