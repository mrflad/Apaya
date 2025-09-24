using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using SCDA.Services;
using SCDA.Models;
using System.Collections.Generic;
using SCDA.Models.Piditi;
using SCDA.Models.DbModel;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using static Azure.Core.HttpHeader;
using SupplyChainApplication.Shared.MainModel.Piditi;

[Route("api/PiditiDA")]
[ApiController]
public class PiditiDAController : Controller
{
    private readonly HttpClient _http;
    private string PathFolder;
    private readonly string _conString;

    private readonly string _RowsOfPage;
    private readonly PiditiDAService PiditiDAService;

    public PiditiDAController(HttpClient http, IConfiguration config)
    {
        _http = http;
        _conString = config.GetValue<string>("ConnectionStrings:SCPiditi");
        _RowsOfPage = config.GetValue<string>("Paging:RowsOfPagePiditi");
        PiditiDAService = new PiditiDAService();
    }

    [HttpPost("GetReconciledDC")]
    public async Task<IActionResult> GetReconciledDC(QueryModel<KoliDataModel> data)
    {
        ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ReconciledDC> Data = new List<ReconciledDC>();

        try
        {
            HeaderData = PiditiDAService.GetReconciledDC(_conString, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ReconciledDC tmp = new ReconciledDC();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.InternalShipmentNumber = dt["InternalShipmentNumber"].ToString();
                    tmp.OriginalTotalQtyPicklist = Convert.ToInt32(dt["OriginalTotalQtyPicklist"]);
                    tmp.AdjustedQtyPicklist = Convert.ToInt32(dt["AdjustedQtyPicklist"]);
                    tmp.Diferent = Convert.ToInt32(dt["Diferent"]);
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.NoContainer = string.IsNullOrEmpty(dt["NoContainer"].ToString()) ? string.Empty : dt["NoContainer"].ToString();
                    tmp.NoContainerExcISN = string.IsNullOrEmpty(dt["NoContainerExcISN"].ToString()) ? string.Empty : dt["NoContainerExcISN"].ToString();
                    tmp.StatusScaleDC = string.IsNullOrEmpty(dt["StatusScaleDC"].ToString()) ? string.Empty : dt["StatusScaleDC"].ToString();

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

    [HttpPost("GetReconciledDCHeader")]
    public async Task<IActionResult> GetReconciledDCHeader(QueryModel<ReconciledDCGet> data)
    {
        ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ReconciledDC> Data = new List<ReconciledDC>();

        try
        {
            HeaderData = PiditiDAService.GetReconciledDCHeader(_conString, data.locationid, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ReconciledDC tmp = new ReconciledDC();

                    tmp.IdHeaderPicklist = Convert.ToInt32(dt["IdHeaderPicklist"]);
                    tmp.IdDetailPicklist = Convert.ToInt32(dt["IdDetailPicklist"]);
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ToSiteId = Convert.ToInt32(dt["ToSiteId"]);
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.InternalShipmentNumber = dt["InternalShipmentNumber"].ToString();
                    tmp.OriginalTotalQtyPicklist = Convert.ToInt32(dt["OriginalTotalQtyPicklist"]);
                    tmp.AdjustedQtyPicklist = Convert.ToInt32(dt["AdjustedQtyPicklist"]);
                    tmp.Diferent = Convert.ToInt32(dt["Diferent"]);
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.TypeTr = dt["TypeTr"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.NoContainer = dt["NoContainer"] != null ? dt["NoContainer"].ToString() : string.Empty;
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



    [HttpPost("GetReconciledTokoHeader")]
    public async Task<IActionResult> GetReconciledTokoHeader(QueryModel<ReconciledTokoGet> data)
    {
        ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ReconciledTokoHeader> Data = new List<ReconciledTokoHeader>();

        try
        {
            HeaderData = PiditiDAService.GetReconciledTokoHeader(_conString, data.locationid, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ReconciledTokoHeader tmp = new ReconciledTokoHeader();

                    tmp.IdDetailPicklist = Convert.ToInt32(dt["IdDetailPicklist"]);
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.InternalShipmentNumber = dt["InternalShipmentNumber"].ToString();
                    tmp.OriginalTotalQtyPicklist = Convert.ToInt32(dt["OriginalTotalQtyPicklist"]);
                    tmp.AdjustedQtyPicklist = Convert.ToInt32(dt["AdjustedQtyPicklist"]);
                    tmp.Diferent = Convert.ToInt32(dt["Diferent"]);
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.IdStatus = dt["IdStatus"].ToString();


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




    [HttpPost("GetItemDetailsByBarcode")]
    public async Task<IActionResult> GetItemDetailsByBarcode(QueryModel<ItemDetailsModel> data)
    {
        ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ItemDetails> Data = new List<ItemDetails>();

        try
        {
            HeaderData = PiditiDAService.GetItemDetailsByBarcode(_conString, data.Data.Barcodes, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ItemDetails tmp = new ItemDetails();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.ItemName = dt["ItemName"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();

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

    //[HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}")]
    //public async Task<IActionResult> GetItemLottable2ByBarcode(Int64 barcode, string initials, int DepartureSite)
    //{
    //    ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
    //    DataTable dataTable = PiditiDAService.GetItemLottable2ByBarcode(_conString, barcode, initials, DepartureSite);
    //    List<ItemDetailsLott> dataList = new List<ItemDetailsLott>();

    //    if (dataTable.Rows.Count > 0)
    //    {
    //        foreach (DataRow row in dataTable.Rows)
    //        {
    //            dataList.Add(new ItemDetailsLott
    //            {
    //                ItemNo = row["ItemNo"].ToString(),
    //                Lottable2 = row["Lottable2"].ToString()

    //            });
    //        }

    //        res.Data = dataList;
    //        res.isSuccess = true;
    //        res.ErrorCode = "00";
    //        res.ErrorMessage = "";
    //    }
    //    else
    //    {
    //        res.Data = null;
    //        res.isSuccess = true;
    //        res.ErrorCode = "01";
    //        res.ErrorMessage = "Fetch Empty";
    //    }

    //    return Ok(res);
    //}

    [HttpPost("GetItemDetailsToko")]
    public async Task<IActionResult> GetItemDetailsToko(QueryModel<ItemDetailsTokoModel> data)
    {
        ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ItemDetailsToko> Data = new List<ItemDetailsToko>();

        try
        {
            HeaderData = PiditiDAService.GetItemDetailsToko(_conString, data.Data.Barcodes, data.Data.NoKoli);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ItemDetailsToko tmp = new ItemDetailsToko();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.UOM = dt["UOM"].ToString();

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


    //[HttpGet("GetItemDetailsTokoLott/{barcode}/{noKoli}")]
    //public async Task<IActionResult> GetItemDetailsTokoLott(Int64 barcode, string noKoli)
    //{
    //    ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();
    //    DataTable dataTable = PiditiDAService.GetItemDetailsTokoLott(_conString, barcode, noKoli);
    //    List<ItemDetailsTokoLott> dataList = new List<ItemDetailsTokoLott>();

    //    if (dataTable.Rows.Count > 0)
    //    {
    //        foreach (DataRow row in dataTable.Rows)
    //        {
    //            dataList.Add(new ItemDetailsTokoLott
    //            {

    //                Lottable2 = row["Lottable2"].ToString()
    //            });
    //        }

    //        res.Data = dataList;
    //        res.isSuccess = true;
    //        res.ErrorCode = "00";
    //        res.ErrorMessage = "";
    //    }
    //    else
    //    {
    //        res.Data = null;
    //        res.isSuccess = true;
    //        res.ErrorCode = "01";
    //        res.ErrorMessage = "Fetch Empty";
    //    }

    //    return Ok(res);
    //}


    [HttpPost("InsertHeaderAndDetailPicklist")]
    public async Task<IActionResult> InsertHeaderAndDetailPicklist(QueryModel<HeaderDetailPicklistModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();
        ReturnMessagePicklist dataResult = new ReturnMessagePicklist();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertHeaderAndDetailPicklist(_conString, data.Data.Header, data.Data.Details, data.userEmail, data.locationid);

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }

        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("InsertHeaderAndDetailDataDC")]
    public async Task<IActionResult> InsertHeaderAndDetailDataDC(QueryModel<HeaderDetailDataDCModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertHeaderAndDetailDataDC(data.Data.Header, data.Data.Details, _conString, data.userEmail, data.locationid);

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }






    [HttpPost("GetHeaderPicklist")]
    public async Task<IActionResult> GetHeaderPicklist(QueryModel<GetHeaderPicklistModel> data)
    {
        ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderPicklist> Data = new List<GetHeaderPicklist>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderPicklist(_conString, data.locationid, data.Data.IdStatus, data.Data.PageNumber, Convert.ToInt32(_RowsOfPage), data.Data.Condition);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderPicklist tmp = new GetHeaderPicklist();
                    tmp.IdHeaderPicklist = Convert.ToInt32(dt["IdHeaderPicklist"]);
                    tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.DepartureSite = Convert.ToInt32(dt["DepartureSite"]);
                    tmp.ToSiteId = Convert.ToInt32(dt["ToSiteId"]);
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString(); // Konversi ke char
                    tmp.WaveNumber = dt["WaveNumber"].ToString();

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

    [HttpPost("GetHeaderPicklistALL")]
    public async Task<IActionResult> GetHeaderPicklistALL(QueryModel<GetHeaderPicklistModel> data)
    {
        ResultModel<int?> res = new ResultModel<int?>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        int ListData = 0;

        try
        {
            HeaderData = PiditiDAService.GetHeaderPicklistALL(_conString, data.locationid, data.Data.IdStatus, Convert.ToInt32(_RowsOfPage), data.Data.Condition);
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



    //[HttpGet("GetDetailPicklist/{idHeaderPicklist}")]
    //public async Task<IActionResult> GetDetailPicklist(int idHeaderPicklist)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetDetailPicklist(_conString, idHeaderPicklist);
    //        List<DetailPicklistModel> dataList = new List<DetailPicklistModel>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new DetailPicklistModel
    //                {
    //                    IdDetailPicklist = Convert.ToInt32(row["IdDetailPicklist"]),
    //                    IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
    //                    IdItem = Convert.ToDecimal(row["IdItem"]),
    //                    InternalShipmentNumber = Convert.ToDecimal(row["InternalShipmentNumber"]),
    //                    ItemNo = Convert.ToDecimal(row["ItemNo"]),
    //                    Description = row["Description"].ToString(),
    //                    Lottable2 = row["Lottable2"].ToString(),
    //                    TotalQty = Convert.ToInt32(row["TotalQty"]),
    //                    UOM = row["UOM"].ToString(),
    //                    AuditUsername = row["AuditUsername"].ToString(),
    //                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
    //                    AuditActivity = Convert.ToString(row["AuditActivity"])[0]
    //                });
    //            }
    //            return Ok(new ResultModel<List<DetailPicklistModel>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<DetailPicklistModel>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<DetailPicklistModel>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }
    //}
    //[HttpGet("GetHeaderDataDC/{departureSite}")]
    //public async Task<IActionResult> GetHeaderDataDC(decimal departureSite)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetHeaderDataDC(_conString, departureSite);
    //        List<GetHeaderDataDC> dataList = new List<GetHeaderDataDC>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new GetHeaderDataDC
    //                {
    //                    IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
    //                    IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
    //                    IdStatus = Convert.ToInt32(row["IdStatus"]),
    //                    NoKoli = row["NoKoli"].ToString(),
    //                    DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
    //                    WaveNumber = row["WaveNumber"].ToString(),
    //                    AuditUsername = row["AuditUsername"].ToString(),
    //                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
    //                    AuditActivity = row["AuditActivity"].ToString()
    //                });
    //            }
    //            return Ok(new ResultModel<List<GetHeaderDataDC>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<GetHeaderDataDC>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<GetHeaderDataDC>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }
    //}
    //[HttpGet("GetDetailDataDC/{idHeaderDataDc}")]
    //public async Task<IActionResult> GetDetailDataDC(int idHeaderDataDc)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetDetailDataDC(_conString, idHeaderDataDc);
    //        List<GetDetailDataDC> dataList = new List<GetDetailDataDC>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new GetDetailDataDC
    //                {
    //                    IdDetailDataDC = Convert.ToInt32(row["IdDetailDataDC"]),
    //                    IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
    //                    ItemNo = row["ItemNo"].ToString(),
    //                    Description = row["Description"].ToString(),
    //                    Lottable2 = row["Lottable2"].ToString(),
    //                    TotalQty = Convert.ToInt32(row["TotalQty"]),
    //                    AuditUsername = row["AuditUsername"].ToString(),
    //                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
    //                    AuditActivity = row["AuditActivity"].ToString()
    //                });
    //            }
    //            return Ok(new ResultModel<List<GetDetailDataDC>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<GetDetailDataDC>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<GetDetailDataDC>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }



    //}
    //[HttpGet("GetHeaderDataToko/{departureSite}")]
    //public async Task<IActionResult> GetHeaderDataToko(decimal departureSite)
    //{
    //    ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();
    //    DataTable dataTable = PiditiDAService.GetHeaderDataToko(_conString, departureSite);
    //    List<GetHeaderDataToko> dataList = new List<GetHeaderDataToko>();

    //    if (dataTable.Rows.Count > 0)
    //    {
    //        foreach (DataRow row in dataTable.Rows)
    //        {
    //            dataList.Add(new GetHeaderDataToko
    //            {
    //                IdHeaderDataToko = Convert.ToInt32(row["IdHeaderDataToko"]),
    //                IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
    //                NoKoli = row["NoKoli"].ToString(),
    //                DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
    //                DepartureSiteName = row["DepartureSiteName"].ToString(),
    //                WaveNumber = Convert.ToInt32(row["WaveNumber"]),
    //                AuditUsername = row["AuditUsername"].ToString(),
    //                AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
    //                AuditActivity = row["AuditActivity"].ToString()
    //            });
    //        }

    //        res.Data = dataList;
    //        res.isSuccess = true;
    //        res.ErrorCode = "00";
    //        res.ErrorMessage = "";
    //    }
    //    else
    //    {
    //        res.Data = null;
    //        res.isSuccess = true;
    //        res.ErrorCode = "01";
    //        res.ErrorMessage = "Fetch Empty";
    //    }

    //    return Ok(res);
    //}
    //[HttpGet("GetDetailDataToko/{idHeaderDataToko}")]
    //public async Task<IActionResult> GetDetailDataToko(int idHeaderDataToko)
    //{
    //    ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
    //    DataTable dataTable = PiditiDAService.GetDetailDataToko(_conString, idHeaderDataToko);
    //    List<GetDetailDataToko> dataList = new List<GetDetailDataToko>();

    //    if (dataTable.Rows.Count > 0)
    //    {
    //        foreach (DataRow row in dataTable.Rows)
    //        {
    //            dataList.Add(new GetDetailDataToko
    //            {
    //                IdDetailDataToko = Convert.ToInt32(row["IdDetailDataToko"]),
    //                IdHeaderDataToko = Convert.ToInt32(row["IdHeaderDataToko"]),
    //                ItemNo = row["ItemNo"].ToString(),
    //                Barcode = row["Barcode"].ToString(),
    //                Description = row["Description"].ToString(),
    //                Lottable2 = row["Lottable2"].ToString(),
    //                TotalQty = Convert.ToInt32(row["TotalQty"]),
    //                AuditUsername = row["AuditUsername"].ToString(),
    //                AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
    //                AuditActivity = row["AuditActivity"].ToString()
    //            });
    //        }

    //        res.Data = dataList;
    //        res.isSuccess = true;
    //        res.ErrorCode = "00";
    //        res.ErrorMessage = "";
    //    }
    //    else
    //    {
    //        res.Data = null;
    //        res.isSuccess = true;
    //        res.ErrorCode = "01";
    //        res.ErrorMessage = "Fetch Empty";
    //    }

    //    return Ok(res);
    //}

    [HttpPost("GetDetailDataByItemNoAndWaveNumber")]
    public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber(QueryModel<DetailDataDataDC> data)
    {
        ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DetailData> Data = new List<DetailData>();

        try
        {
            HeaderData = PiditiDAService.GetDetailDataByItemNoAndWaveNumber(_conString, data.Data.ItemNo, data.Data.Initial, data.locationid, data.Data.Lottable2);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DetailData tmp = new DetailData();
                    tmp.IdDetailDataDC = Convert.ToInt32(dt["IdDetailDataDC"]);
                    tmp.IdHeaderDataDc = Convert.ToInt32(dt["IdHeaderDataDc"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToDecimal(dt["TotalQty"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"] as DateTime?;
                    tmp.AuditActivity = dt["AuditActivity"].ToString();

                    tmp.Initial = dt["Initial"].ToString();
                    tmp.NoKoli = dt["NoKoli"].ToString();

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

    [HttpPost("GetDataByWaveNumber")]
    public async Task<IActionResult> GetDataByWaveNumber(QueryModel<KoliDataModel> data)
    {
        ResultModel<List<DataByWaveNumber>> res = new ResultModel<List<DataByWaveNumber>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DataByWaveNumber> Data = new List<DataByWaveNumber>();

        try
        {
            HeaderData = PiditiDAService.GetDataByWaveNumber(_conString, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DataByWaveNumber tmp = new DataByWaveNumber();
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.DepartureSite = Convert.ToDecimal(dt["DepartureSite"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.ToSiteName = dt["ToSiteName"].ToString();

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


    [HttpPost("GetDataByWaveNumbertoko")]
    public async Task<IActionResult> GetDataByWaveNumbertoko(QueryModel<KoliDataTokoModel> data)
    {
        ResultModel<List<WaveNumberData>> res = new ResultModel<List<WaveNumberData>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<WaveNumberData> Data = new List<WaveNumberData>();

        try
        {
            HeaderData = PiditiDAService.GetDataByWaveNumbertoko(_conString, data.Data.Initial, data.locationid, data.Data.Nokolisnya);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    WaveNumberData tmp = new WaveNumberData();
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.DepartureSite = Convert.ToDecimal(dt["DepartureSite"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.UOM = dt["UOM"].ToString();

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




    [HttpPost("UpdateDetailDataDCStatus")]
    public async Task<IActionResult> UpdateDetailDataDCStatus(QueryModel<DetailDataDCStatusUpdateModel> data)
    {
        ResultModel<QueryModel<DetailDataDCStatusUpdateModel>> res = new ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateDetailDataDCStatus(_conString, data.Data.ItemNo, data.Data.Initial, data.Data.IdDetailDataDC, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("UpdateRejectDetailDataTokoStatus")]
    public async Task<IActionResult> UpdateRejectDetailDataTokoStatus(QueryModel<UpdateRejectDetailDataTokoStatus> data)
    {
        ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateRejectDetailDataTokoStatus(_conString, data.Data.ItemNo, data.Data.Initial, data.Data.IdDetailDataToko, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }




    [HttpPost("UpdateDetailDataPicklistStatus")]
    public async Task<IActionResult> UpdateDetailDataPicklistStatus(QueryModel<PicklistUpdateModel> data)
    {
        ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateDetailDataPicklistStatus(_conString, data.Data.ItemNo, data.Data.Initial, data.Data.IdDetailPicklists, data.Data.Reasonnya, data.userEmail, data.Data.AuditActivity, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("UpdateDetailDataPicklistStatusToko")]
    public async Task<IActionResult> UpdateDetailDataPicklistStatusToko(QueryModel<PicklistUpdateModel> data)
    {
        ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateDetailDataPicklistStatusToko(_conString, data.Data.ItemNo, data.Data.Initial, data.Data.IdDetailPicklists, data.Data.Reasonnya, data.Data.AuditUsername, data.Data.AuditActivity, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("GetHeaderPicklistToko")]
    public async Task<IActionResult> GetHeaderPicklistToko(QueryModel<AGetHeaderPicklistTokoModel> data)
    {
        ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderPicklistToko> Data = new List<GetHeaderPicklistToko>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderPicklistToko(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderPicklistToko tmp = new GetHeaderPicklistToko();
                    tmp.IdHeaderPicklist = Convert.ToInt32(dt["IdHeaderPicklist"]);
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();


                    tmp.ToSiteId = Convert.ToDecimal(dt["ToSiteId"]);
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.DepartureSite = Convert.ToDecimal(dt["DepartureSite"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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

    [HttpGet("GenerateInitial")]
    public async Task<IActionResult> GenerateInitial()
    {
        try
        {
            string initialString = PiditiDAService.GenerateInitial(_conString);

            if (!string.IsNullOrEmpty(initialString))
            {
                var response = new InitialModel { NewInitial = initialString };
                return Ok(new ResultModel<InitialModel> { Data = response, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<InitialModel> { Data = null, isSuccess = false, ErrorCode = "01", ErrorMessage = "Initial string generation failed" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<InitialModel> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }

    [HttpPost("GetInitialByIdHeaderPicklist")]
    public async Task<IActionResult> GetInitialByIdHeaderPicklist(QueryModel<KoliDataModel> data)
    {
        ResultModel<List<HeaderPicklistModel>> res = new ResultModel<List<HeaderPicklistModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<HeaderPicklistModel> Data = new List<HeaderPicklistModel>();

        try
        {
            HeaderData = PiditiDAService.GetInitialByIdHeaderPicklist(_conString, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    HeaderPicklistModel tmp = new HeaderPicklistModel();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ToSiteName = dt["ToSiteName"].ToString();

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
    [HttpPost("GetHistoryEditPicklistByDetailId")]
    public async Task<IActionResult> GetHistoryEditPicklistByDetailId(QueryModel<ReconciledDCModel> data)
    {
        ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<HistoryEditPicklistModel> Data = new List<HistoryEditPicklistModel>();

        try
        {
            HeaderData = PiditiDAService.GetHistoryEditPicklistByDetailId(_conString, data.Data.IdDetailPicklist);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    HistoryEditPicklistModel tmp = new HistoryEditPicklistModel();
                    tmp.IdHistoryEditPicklist = Convert.ToInt32(dt["IdHistoryEditPicklist"]);
                    tmp.IdDetailPicklist = Convert.ToInt32(dt["IdDetailPicklist"]);
                    tmp.QtyOld = dt["QtyOld"].ToString();
                    tmp.QtyNew = dt["QtyNew"].ToString();
                    tmp.Reason = dt["Reason"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt.IsNull("AuditActivity") ? (char?)null : Convert.ToChar(dt["AuditActivity"]);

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

    [HttpPost("GetHistoryRejectPicklistByDetailId")]
    public async Task<IActionResult> GetHistoryRejectPicklistByDetailId(QueryModel<ReconciledDCModel> data)
    {
        ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<HistoryRejectPicklistModel> Data = new List<HistoryRejectPicklistModel>();

        try
        {
            HeaderData = PiditiDAService.GetHistoryRejectPicklistByDetailId(_conString, data.Data.IdDetailPicklist);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    HistoryRejectPicklistModel tmp = new HistoryRejectPicklistModel();
                    tmp.IdHistoryRejectDetailPicklist = Convert.ToInt32(dt["IdHistoryRejectDetailPicklist"]);
                    tmp.IdDetailPicklist = dt.IsNull("IdDetailPicklist") ? (int?)null : Convert.ToInt32(dt["IdDetailPicklist"]);
                    tmp.Reason = dt["Reason"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt.IsNull("AuditActivity") ? (char?)null : Convert.ToChar(dt["AuditActivity"]);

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

    [HttpPost("UpdatePicklistStatus")]
    public async Task<IActionResult> UpdatePicklistStatus(QueryModel<AllUpdateModelcs> data)
    {
        ResultModel<QueryModel<AllUpdateModelcs>> res = new ResultModel<QueryModel<AllUpdateModelcs>>();
        try
        {
            PiditiDAService.UpdatePicklistStatus(
                _conString,

                data.userEmail,
                data.Data.Reasonnya,
                data.Data.Initial,
                data.locationid
            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("UpdateApprovedStatus")]
    public async Task<IActionResult> UpdateApprovedStatus(QueryModel<AllApprovedModelcs> data)
    {
        ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
        try
        {
            PiditiDAService.UpdateApprovedStatus(
                _conString,



                data.Data.Initial,
                data.userEmail,
                data.locationid
            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("UpdateApprovedStatusToko")]
    public async Task<IActionResult> UpdateApprovedStatusToko(QueryModel<AllApprovedModelcs> data)
    {
        ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
        try
        {
            PiditiDAService.UpdateApprovedStatusToko(
                _conString,


                data.Data.Initial,
                data.userEmail,
                data.locationid
            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

   

    [HttpPost("InsertHeaderAndDetailDataToko")]
    public async Task<IActionResult> InsertHeaderAndDetailDataToko(QueryModel<HeaderDetailDataTokoModelInsert> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertHeaderAndDetailDataToko(data.Data.HeaderToko, data.Data.DetailDataToko, _conString, data.userEmail, data.locationid);



            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetDataByInitialAndItemNo")]
    public async Task<IActionResult> GetDataByInitialAndItemNo(QueryModel<DataByInitialAndItemNoModel> data)
    {
        ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DataByInitialAndItemNo> Data = new List<DataByInitialAndItemNo>();

        try
        {
            HeaderData = PiditiDAService.GetDataByInitialAndItemNo(_conString, data.Data.Initial, data.Data.ItemNo, data.locationid, data.Data.Lottable2);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DataByInitialAndItemNo tmp = new DataByInitialAndItemNo();
                    tmp.IdHeaderDataToko = Convert.ToInt32(dt["IdHeaderDataToko"]);
                    tmp.IdDetailDataToko = Convert.ToInt32(dt["IdDetailDataToko"]);
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.Remark = dt["Remark"].ToString();
                    tmp.TotalQty = Convert.ToDecimal(dt["TotalQty"]);
                    tmp.tanggalkadaluarsa = dt["tanggalkadaluarsa"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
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
    [HttpPost("InsertHeaderAndDetailPicklistTambahan")]
    public async Task<IActionResult> InsertHeaderAndDetailPicklistTambahan(QueryModel<HeaderDetailPicklistModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();
        ReturnMessagePicklist dataResult = new ReturnMessagePicklist();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertHeaderAndDetailPicklistTambahan(_conString, data.Data.Header, data.Data.Details, data.userEmail, data.locationid);

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }

        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }



    [HttpPost("GetDataSJKoli")]
    public async Task<IActionResult> GetDataSJKoli(QueryModel<KoliDataModel> data)
    {
        ResultModel<List<KoliData>> res = new ResultModel<List<KoliData>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<KoliData> Data = new List<KoliData>();

        try
        {
            HeaderData = PiditiDAService.GetDataSJKoli(_conString, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    KoliData tmp = new KoliData();
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.TotalQty = Convert.ToDecimal(dt["TotalQty"]);
                    tmp.TotalTR = Convert.ToDecimal(dt["TotalTR"]);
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

    [HttpPost("GetHistoryInitialWithStatus")]
    public async Task<IActionResult> GetHistoryInitialWithStatus(QueryModel<KoliDataModel> data)
    {
        ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<HistoryInitialWithStatus> Data = new List<HistoryInitialWithStatus>();

        try
        {
            HeaderData = PiditiDAService.GetHistoryInitialWithStatus(_conString, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    HistoryInitialWithStatus tmp = new HistoryInitialWithStatus();
                    tmp.IdHistoryWave = Convert.ToInt32(dt["IdHistoryWave"]);
                    tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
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
    [HttpPost("InsertMasterItem")]
    public async Task<IActionResult> InsertMasterItem(QueryModel<MasterItemModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();
        ReturnMessagePicklist dataResult = new ReturnMessagePicklist();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertMasterItem(_conString, data.Data.DataMasterItem, data.userEmail);




            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetItemByItemNoMasterItem")]
    public async Task<IActionResult> GetItemByItemNoMasterItem(QueryModel<ItemModel> data)
    {
        ResultModel<List<Item>> res = new ResultModel<List<Item>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<Item> Data = new List<Item>();

        try
        {
            HeaderData = PiditiDAService.GetItemByItemNoMasterItem(_conString, data.Data.ItemNo);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    Item tmp = new Item();
                    tmp.IdItem = Convert.ToInt32(dt["IdItem"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.ItemName = dt["ItemName"].ToString();
                    tmp.Barcode = dt["Barcode"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt.IsNull("AuditActivity") ? (char?)null : Convert.ToChar(dt["AuditActivity"]);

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

    [HttpPost("GetDetailDataDCScale")]
    public async Task<IActionResult> GetDetailDataDCScale(QueryModel<DataScale> Data)
    {
        ResultModel<List<DataScale>> res = new ResultModel<List<DataScale>>();
        try
        {
            DataTable dataTable = PiditiDAService.GetDetailDataDCScale(_conString, Data);
            List<DataScale> dataList = new List<DataScale>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DataScale
                    {
                        IdHeaderPiclist = Convert.ToInt32(row["IdHeaderPiclist"]),
                        IdDetailPicklist = Convert.ToInt32(row["IdDetailPicklist"]),
                        Initial = row["Initial"].ToString(),
                        WaveNumber = Convert.ToInt32(row["WaveNumber"]),
                        LineNumber = Convert.ToInt32(row["LineNumber"]),
                        ToSiteName = row["ToSiteName"].ToString(),
                        ItemNo = row["ItemNo"].ToString(),
                        InternalShipmentLineNumber = Convert.ToInt32(row["InternalShipmentLineNumber"]),
                        InternalShipmentNumber = Convert.ToInt32(row["InternalShipmentNumber"]),
                        ShipmentId = row["ShipmentId"].ToString(),
                        NoKoli = row["NoKoli"].ToString(),
                        OriginalTotalQtyPicklist = Convert.ToInt32(row["OriginalTotalQtyPicklist"]),
                        AdjustedQtyPicklist = Convert.ToInt32(row["AdjustedQtyPicklist"]),
                        Diferent = Convert.ToInt32(row["Diferent"]),
                        Lottable2 = (row["Lottable2"] != DBNull.Value) ? row["Lottable2"].ToString() : string.Empty,
                        Description = row["Description"].ToString(),
                        UOM = row["UOM"].ToString(),
                        IdStatus = Convert.ToInt32(row["IdStatus"]),
                        StatusName = row["StatusName"].ToString(),
                        Remark = row["Remark"].ToString()
                    });
                }

                res.Data = dataList;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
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
        }

        return Ok(res);
    }

    [HttpPost("InsertDataRekonsileDCScale")]
    public async Task<IActionResult> InsertDataRekonsileDCScale(QueryModel<DataScale> Data)
    {
        ResultModel<bool> res = new ResultModel<bool>();
        try
        {
            bool dataTable = PiditiDAService.InsertDataRekonsileDCScale(Data, _conString);

            res.Data = dataTable;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";

        }
        catch (Exception ex)
        {
            res.Data = false;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
        }

        return Ok(res);
    }


    [HttpPost("UpdateDetailDataDCScale")]
    public async Task<IActionResult> UpdateDetailDataDCScale(QueryModel<List<DataScale>> Data)
    {
        ResultModel<bool> res = new ResultModel<bool>();
        try
        {
            DataTable DataList = PiditiDAService.ListToDataTable<DataScale>(Data.Data, Data.userEmail, Data.userAction, Data.userActionDate, "");
            int site = Data.Data.FirstOrDefault()?.DepartureSite ?? 10062;

            bool dataTable = PiditiDAService.UpdateDetailDataDCScale(site, Data.userEmail, DataList, _conString);
            res.Data = dataTable;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";

        }
        catch (Exception ex)
        {
            res.Data = false;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
        }

        return Ok(res);
    }

    [HttpPost("UpdateInternalShimpentScale")]
    public async Task<IActionResult> UpdateInternalShimpentScale(QueryModel<DataScale> Data)
    {
        ResultModel<bool> res = new ResultModel<bool>();
        try
        {
            bool dataTable = PiditiDAService.UpdateInternalShimpentScale(Data, _conString);
            res.Data = dataTable;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";

        }
        catch (Exception ex)
        {
            res.Data = false;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
        }

        return Ok(res);
    }




    [HttpPost("UpdateItemName")]
    public async Task<IActionResult> UpdateItemName(QueryModel<EditItemName> data)
    {
        ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateItemName(_conString, data.Data.IdItem, data.Data.NewItemName, data.Data.AuditUsername);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }

    }
    [HttpPost("GetDataByNoKoli")]
    public async Task<IActionResult> GetDataByNoKoli(QueryModel<NoKoliDataModel> data)
    {
        ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<NoKoliData> Data = new List<NoKoliData>();

        try
        {
            HeaderData = PiditiDAService.GetDataByNoKoli(_conString, data.Data.NoKoli);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    NoKoliData tmp = new NoKoliData();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.Comment = dt["Comment"].ToString();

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
    [HttpPost("GetHistoryInitialWithStatusDownload")]
    public async Task<IActionResult> GetHistoryInitialWithStatusDownload(QueryModel<KoliDataModel> data)
    {
        ResultModel<List<HistoryInitialWithStatusDownload>> res = new ResultModel<List<HistoryInitialWithStatusDownload>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<HistoryInitialWithStatusDownload> Data = new List<HistoryInitialWithStatusDownload>();

        try
        {
            HeaderData = PiditiDAService.GetHistoryInitialWithStatusDownload(_conString, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    HistoryInitialWithStatusDownload tmp = new HistoryInitialWithStatusDownload();
                    tmp.IdHistoryWave = Convert.ToInt32(dt["IdHistoryWave"]);
                    tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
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

    [HttpPost("GetDetailDataByItemNoAndWaveNumberDC")]
    public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC(QueryModel<DetailDataDataDC> data)
    {
        ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DetailData> Data = new List<DetailData>();

        try
        {
            HeaderData = PiditiDAService.GetDetailDataByItemNoAndWaveNumberDC(_conString, data.Data.Initial, data.Data.ItemNo, data.locationid, data.Data.Lottable2);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DetailData tmp = new DetailData();
                    tmp.IdDetailDataDC = Convert.ToInt32(dt["IdDetailDataDC"]);
                    tmp.IdHeaderDataDc = Convert.ToInt32(dt["IdHeaderDataDc"]);
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToDecimal(dt["TotalQty"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"] as DateTime?;
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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
    [HttpPost("GetWavenumberDC")]
    public async Task<IActionResult> GetWavenumberDC(QueryModel<ReconciledDCGet> data)
    {
        ResultModel<List<GetWavenumberDC>> res = new ResultModel<List<GetWavenumberDC>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetWavenumberDC> Data = new List<GetWavenumberDC>();

        try
        {
            HeaderData = PiditiDAService.GetWavenumberDC(_conString, data.locationid, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetWavenumberDC tmp = new GetWavenumberDC();

                    tmp.WaveNumber = dt["WaveNumber"].ToString();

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
    [HttpPost("RejectWaveNumberDCALL")]
    public async Task<IActionResult> RejectWaveNumberDCALL(QueryModel<RejectWaveNumberDCModel> data)
    {
        ResultModel<QueryModel<RejectWaveNumberDCModel>> res = new ResultModel<QueryModel<RejectWaveNumberDCModel>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.RejectWaveNumberDCALL(_conString, data.Data.WaveNumber, data.Data.ReasonReject, data.Data.Initial, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("UpdateAndLogDetailPicklistTotalQty")]
    public async Task<IActionResult> UpdateAndLogDetailPicklistTotalQty(QueryModel<PicklistDetailUpdateModel> data)
    {
        ResultModel<QueryModel<PicklistDetailUpdateModel>> res = new ResultModel<QueryModel<PicklistDetailUpdateModel>>();
        try
        {
            PiditiDAService.UpdateAndLogDetailPicklistTotalQty(
                _conString,
                data.Data.IdDetailPicklist,
                data.Data.NewTotalQty,
                data.Data.Reasonnya,
                data.userEmail,
                data.locationid


            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("GetDataSugestBarangRusakToko")]
    public async Task<IActionResult> GetDataSugestBarangRusakToko(QueryModel<DataByBarangRusakTokoSuggest> data)
    {
        ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<SugestBarangRusakToko> Data = new List<SugestBarangRusakToko>();

        try
        {
            HeaderData = PiditiDAService.GetDataSugestBarangRusakToko(_conString, data.locationid, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    SugestBarangRusakToko tmp = new SugestBarangRusakToko();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.Status = Convert.ToInt16(dt["Status"]);
                    tmp.PicklistTotalQty = Convert.ToInt32(dt["PicklistTotalQty"]);
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.BARANGBERMASALAH = dt.IsNull("BARANGBERMASALAH") ? 0 : Convert.ToInt32(dt["BARANGBERMASALAH"]);
                    tmp.UOM = dt["UOM"].ToString();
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
    [HttpPost("InsertSugestBarangRusakToko")]
    public async Task<IActionResult> InsertSugestBarangRusakToko(QueryModel<HeaderDetailSuggestBarangRusakInsert> data)
    {
        var res = new ResultModel<ReturnMessageInsertDC>();
        var dataResult = new ReturnMessageInsertDC();

        try
        {
            var dataTable = PiditiDAService.InsertSugestBarangRusakToko(
                data.Data.HeaderSuggestBarangRusak,
                data.Data.DetailSuggestBarangRusak,
                _conString,
                data.userEmail,
                data.locationid
            );

            if (dataTable.Rows.Count > 0)
            {
                dataResult.message = dataTable.Rows[0]["MESSAGE"].ToString();
                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                return Ok(res);
            }

            // Handle case when no rows are returned
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "02";
            res.ErrorMessage = "No data returned.";
            return BadRequest(res);
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = $"SQL Error: {ex.Message}";
            return BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = $"Unexpected Error: {ex.Message}";
            return BadRequest(res);
        }
    }

    [HttpPost("GetHeaderBarangBermasalahDC")]
    public async Task<IActionResult> GetHeaderBarangBermasalahDC(QueryModel<SummaryHeaderBarangBermasalahData> data)
    {
        ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderBarangBermasalah> Data = new List<GetHeaderBarangBermasalah>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderBarangBermasalahDC(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderBarangBermasalah tmp = new GetHeaderBarangBermasalah();
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ToSiteId = dt["ToSiteId"].ToString();
                    tmp.DepartureSite = dt["DepartureSite"].ToString();
                    tmp.IdStatusRead = Convert.ToInt32(dt["IdStatusRead"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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
    [HttpPost("GetDetailSuggestBarangRusak")]
    public async Task<IActionResult> GetDetailSuggestBarangRusak(QueryModel<DataSuggestBA> data)
    {
        ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailSuggestBarangRusak> Data = new List<ADetailSuggestBarangRusak>();

        try
        {
            HeaderData = PiditiDAService.GetDetailSuggestBarangRusak(_conString, data.locationid, data.Data.NomorBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailSuggestBarangRusak tmp = new ADetailSuggestBarangRusak();
                    tmp.IdHeaderSuggestBarangRusak = Convert.ToInt32(dt["IdHeaderSuggestBarangRusak"]);
                    tmp.IdDetailSuggestBarangRusak = dt["IdDetailSuggestBarangRusak"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();

                    tmp.WaveNumber = Convert.ToInt32(dt["WaveNumber"]);
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToInt32(dt["TotalQty"]);
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.Decision = dt["StatusBarang"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();

                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();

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

    [HttpPost("GetDetailSuggestBarangRusakDC")]
    public async Task<IActionResult> GetDetailSuggestBarangRusakDC(QueryModel<DataSuggestBA> data)
    {
        ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailSuggestBarangRusak> Data = new List<ADetailSuggestBarangRusak>();

        try
        {
            HeaderData = PiditiDAService.GetDetailSuggestBarangRusakDC(_conString, data.locationid, data.Data.NomorBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailSuggestBarangRusak tmp = new ADetailSuggestBarangRusak();
                    tmp.IdHeaderSuggestBarangRusak = Convert.ToInt32(dt["IdHeaderSuggestBarangRusak"]);
                    tmp.IdDetailSuggestBarangRusak = dt["IdDetailSuggestBarangRusak"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = Convert.ToInt32(dt["WaveNumber"]);
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToInt32(dt["TotalQty"]);
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.Decision = dt["StatusBarang"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.store = dt["ToSiteId"].ToString();
                    tmp.BaSistem = dt["NoBA"].ToString();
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
    [HttpPost("GetDetailSuggestBarangRusakDownload")]
    public async Task<IActionResult> GetDetailSuggestBarangRusakDownload(QueryModel<DataSuggestBADownload> data)
    {
        ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailSuggestBarangRusak> Data = new List<ADetailSuggestBarangRusak>();

        try
        {
            HeaderData = PiditiDAService.GetDetailSuggestBarangRusakDownload(_conString, data.Data.NomorBA, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailSuggestBarangRusak tmp = new ADetailSuggestBarangRusak();
                    tmp.IdHeaderSuggestBarangRusak = Convert.ToInt32(dt["IdHeaderSuggestBarangRusak"]);
                    tmp.IdDetailSuggestBarangRusak = dt["IdDetailSuggestBarangRusak"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.WaveNumber = Convert.ToInt32(dt["WaveNumber"]);
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToInt32(dt["TotalQty"]);
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.Decision = dt["StatusBarang"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();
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

    [HttpPost("InsertBarangRusakToko")]
    public async Task<IActionResult> InsertBarangRusakToko(QueryModel<HeaderDetailBarangRusakTokoInsert> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertBarangRusakToko(data.Data.HeaderSuggestBarangRusakToko, data.Data.DetailSuggestBarangRusakToko, _conString, data.userEmail, data.locationid);



            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }
    [HttpPost("SugestBarangRusakTokoPerItem")]
    public async Task<IActionResult> SugestBarangRusakTokoPerItem(QueryModel<DataByBarangRusakTokoPeritem> data)
    {
        ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<SugestBarangRusakToko> Data = new List<SugestBarangRusakToko>();

        try
        {
            HeaderData = PiditiDAService.SugestBarangRusakTokoPerItem(_conString, data.locationid, data.Data.Initial, data.Data.ItemNo, data.Data.Lottable2);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    SugestBarangRusakToko tmp = new SugestBarangRusakToko();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.Status = Convert.ToInt16(dt["Status"]);
                    tmp.PicklistTotalQty = Convert.ToInt32(dt["PicklistTotalQty"]);
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.BARANGBERMASALAH = dt.IsNull("BARANGBERMASALAH") ? 0 : Convert.ToInt32(dt["BARANGBERMASALAH"]);
                    tmp.UOM = dt["UOM"].ToString();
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
    [HttpPost("UpdateReadBarangRusakDC")]
    public async Task<IActionResult> UpdateReadBarangRusakDC(QueryModel<AllApprovedModelcs> data)
    {
        ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
        try
        {
            PiditiDAService.UpdateReadBarangRusakDC(
                _conString,
                data.Data.Initial,
                data.locationid
            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
    [HttpPost("GetDataByBarcode")]
    public async Task<IActionResult> GetDataByBarcode(QueryModel<AddOnModelInsert> data)
    {
        ResultModel<List<AddOn>> res = new ResultModel<List<AddOn>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<AddOn> Data = new List<AddOn>();

        try
        {
            HeaderData = PiditiDAService.GetDataByBarcode(_conString, data.Data.Barcodes);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    AddOn tmp = new AddOn();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["ItemName"].ToString();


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

    [HttpPost("InsertHeaderAndDetailDataTokoPicklistTampungan")]
    public async Task<IActionResult> InsertHeaderAndDetailDataTokoPicklistTampungan(QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertHeaderAndDetailDataTokoPicklistTampungan(data.Data.HeaderTokoPicklistTampungan, data.Data.DetailDataTokoPicklistTampungan, _conString, data.userEmail, data.locationid);



            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }
    [HttpPost("UpdateShipmentIDToko")]
    public async Task<IActionResult> UpdateShipmentIDToko(QueryModel<EditItemName> data)
    {
        ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateShipmentIDToko(_conString, data.Data.IdItem, data.Data.NewItemName, data.Data.AuditUsername, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }

    }
    [HttpPost("SendDataTR")]
    public async Task<IActionResult> SendDataTR(QueryModel<AllHeaderDetailTrackingSendTR> data)
    {
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

        try
        {
            // Proses data melalui service
            DataTable dataTable = await Task.Run(() =>
                PiditiDAService.SendDataTR(
                    data.Data.HeaderTrackingSend,
                    data.Data.DetailTrackingSend,
                    data.Data.DetailTrackingUserInsert,
                    _conString,
                    data.userEmail
                )
            );

            if (dataTable?.Rows.Count > 0)
            {
                // Jika data berhasil disimpan
                res.Data = new ReturnMessageInsertDC
                {
                    message = dataTable.Rows[0]["MESSAGE"].ToString()
                };
                res.isSuccess = true;
                res.ErrorCode = "00";
                return Ok(res);
            }

            // Jika tidak ada data yang dikembalikan
            res.isSuccess = false;
            res.ErrorCode = "02";
            res.ErrorMessage = "No data returned.";
            return BadRequest(res);
        }
        catch (SqlException ex)
        {
            // Tangani error SQL
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = $"Database error: {ex.Message}";
            return StatusCode(500, res);
        }
        catch (Exception ex)
        {
            // Tangani error umum
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            return StatusCode(500, res);
        }
    }



    [HttpPost("InsertTrackingUser")]
    public async Task<IActionResult> InsertTrackingUser(QueryModel<HeaderDetaiTrackingUserInsert> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.InsertTrackingUser(data.Data.HeaderTrackingUserInsert, data.Data.DetailTrackingUserInsert, _conString, data.userEmail);

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }
    [HttpPost("TrackingUser")]
    public async Task<IActionResult> TrackingUser(QueryModel<GetHeaderPicklistTokoModel> data)
    {
        ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderTrackingUser> Data = new List<GetHeaderTrackingUser>();

        try
        {
            HeaderData = PiditiDAService.TrackingUser(_conString, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderTrackingUser tmp = new GetHeaderTrackingUser();
                    tmp.IdHeaderTrackingUser = Convert.ToInt32(dt["IdHeaderTrackingUser"]);
                    tmp.store = dt["store"].ToString();
                    tmp.externalDocumentNo = dt["externalDocumentNo"].ToString();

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
    [HttpPost("GetDetailTrackingUser")]
    public async Task<IActionResult> GetDetailTrackingUser(QueryModel<GetDetailTRDC> data)
    {
        ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetDetailTrackingUserModel> Data = new List<GetDetailTrackingUserModel>();

        try
        {
            HeaderData = PiditiDAService.GetDetailTrackingUser(_conString, data.locationid, data.Data.NoBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetDetailTrackingUserModel tmp = new GetDetailTrackingUserModel();


                    tmp.itemNo = dt["itemNo"].ToString();
                    tmp.lotNo = dt["lotNo"].ToString();
                    tmp.sourceofSupplied = dt["sourceofSupplied"].ToString();
                    tmp.quantity = Convert.ToInt32(dt["quantity"]);
                    tmp.store = dt["store"].ToString();

                    tmp.NoBA = dt["NoBA"].ToString();
                    tmp.StatusSend = dt["StatusSend"].ToString();
                    tmp.OriginalTRNo = dt["OriginalTRNo"].ToString();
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
    //[HttpGet("GetDetailDataBarsakToko/{tosideid}/{initials}/{itemNo}")]
    //public async Task<IActionResult> GetDetailDataBarsakToko(Int32 tosideid, string initials, string itemNo)
    //{
    //    ResultModel<List<DetailDataBarsakToko>> res = new ResultModel<List<DetailDataBarsakToko>>();
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetDetailDataBarsakToko(_conString, tosideid, initials, itemNo);
    //        List<DetailDataBarsakToko> dataList = new List<DetailDataBarsakToko>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new DetailDataBarsakToko
    //                {

    //                    Initial = row["Initial"].ToString(),

    //                    ItemNo = row["ItemNo"].ToString(),

    //                    Description = row["Description"].ToString(),
    //                    Lottable2 = row["Lottable2"].ToString(),
    //                    StatusName = row["StatusName"].ToString(),
    //                    TotalQtyAggregated = Convert.ToDecimal(row["TotalQtyAggregated"]),
    //                    LoadingManifest = row["LoadingManifest"].ToString(),
    //                    AuditUsername = row["AuditUsername"].ToString(),
    //                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"])

    //                });
    //            }

    //            res.Data = dataList;
    //            res.isSuccess = true;
    //            res.ErrorCode = "00";
    //            res.ErrorMessage = "";
    //        }
    //        else
    //        {
    //            res.Data = null;
    //            res.isSuccess = true;
    //            res.ErrorCode = "01";
    //            res.ErrorMessage = "Fetch Empty";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        res.Data = null;
    //        res.isSuccess = false;
    //        res.ErrorCode = "99";
    //        res.ErrorMessage = ex.Message;
    //    }

    //    return Ok(res);
    //}
    [HttpPost("UpdateApprovedBarangRusakDC")]
    public async Task<IActionResult> UpdateApprovedBarangRusakDC(QueryModel<ApprovedStatusDC> data)
    {
        ResultModel<QueryModel<ApprovedStatusDC>> res = new ResultModel<QueryModel<ApprovedStatusDC>>();
        try
        {
            PiditiDAService.UpdateApprovedBarangRusakDC(
                _conString,

                data.Data.itemNo,
                data.Data.ShipmentId,
                data.Data.WaveNumber,
                data.Data.Lottable,
                data.Data.NomorBA,

                data.userEmail,
                data.locationid
            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("GetTotalPagesForPicklistToko")]
    public async Task<IActionResult> GetTotalPagesForPicklistToko(QueryModel<GetHeaderPicklistTokoModel> data)
    {
        ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetTotalPagesForPicklistToko> Data = new List<GetTotalPagesForPicklistToko>();

        try
        {
            HeaderData = PiditiDAService.GetTotalPagesForPicklistToko(_conString, data.Data.IdStatus, data.locationid, data.Data.pageSize);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetTotalPagesForPicklistToko tmp = new GetTotalPagesForPicklistToko();
                    tmp.TotalPages = Convert.ToInt32(dt["TotalPages"]);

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


    [HttpPost("GetTotalPagesForPicklistTokoSearch")]
    public async Task<IActionResult> GetTotalPagesForPicklistTokoSearch(QueryModel<GetHeaderPicklistTokoModelSearch> data)
    {
        ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetTotalPagesForPicklistToko> Data = new List<GetTotalPagesForPicklistToko>();

        try
        {
            HeaderData = PiditiDAService.GetTotalPagesForPicklistTokoSearch(_conString, data.Data.IdStatus, data.Data.initial, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetTotalPagesForPicklistToko tmp = new GetTotalPagesForPicklistToko();
                    tmp.TotalPages = Convert.ToInt32(dt["TotalPages"]);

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

    [HttpPost("GetHeaderPicklistTokoSearch")]
    public async Task<IActionResult> GetHeaderPicklistTokoSearch(QueryModel<GetHeaderPicklistTokoModelSearch> data)
    {
        ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderPicklistToko> Data = new List<GetHeaderPicklistToko>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderPicklistTokoSearch(_conString, data.Data.IdStatus, data.Data.initial, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderPicklistToko tmp = new GetHeaderPicklistToko();
                    tmp.IdHeaderPicklist = Convert.ToInt32(dt["IdHeaderPicklist"]);
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.WaveNumber = Convert.ToDecimal(dt["WaveNumber"]);
                    tmp.ToSiteId = Convert.ToDecimal(dt["ToSiteId"]);
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.DepartureSite = Convert.ToDecimal(dt["DepartureSite"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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



    [HttpPost("GetTotalPagesForSuggestBarangRusakDC")]
    public async Task<IActionResult> GetTotalPagesForSuggestBarangRusakDC(QueryModel<SummaryHeaderBarangBermasalahData> data)
    {
        ResultModel<int?> res = new ResultModel<int?>();
        int ListData = 0;
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;

        try
        {
            HeaderData = PiditiDAService.GetTotalPagesForSuggestBarangRusakDC(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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

    [HttpPost("GetHeaderSuggestBarangRusakDCSearch")]
    public async Task<IActionResult> GetHeaderSuggestBarangRusakDCSearch(QueryModel<GetHeaderPicklistTokoModelSearch> data)
    {
        ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderBarangBermasalah> Data = new List<GetHeaderBarangBermasalah>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderSuggestBarangRusakDCSearch(_conString, data.Data.IdStatus, data.Data.initial, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderBarangBermasalah tmp = new GetHeaderBarangBermasalah();
                    tmp.IdHeaderPicklist = Convert.ToInt32(dt["IdHeaderSuggestBarangRusak"]);
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ToSiteId = dt["ToSiteId"].ToString();
                    tmp.DepartureSite = dt["DepartureSite"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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

    [HttpPost("GetHeaderTrackingUserDC")]
    public async Task<IActionResult> GetHeaderTrackingUserDC(QueryModel<GetHeaderPicklistTokoModel> data)
    {
        ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderTrackingUser> Data = new List<GetHeaderTrackingUser>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderTrackingUserDC(_conString, data.Data.IdStatus, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderTrackingUser tmp = new GetHeaderTrackingUser();
                    tmp.IdHeaderTrackingUser = Convert.ToInt32(dt["IdHeaderTrackingUser"]);
                    tmp.store = dt["store"].ToString();
                    tmp.externalDocumentNo = dt["externalDocumentNo"].ToString();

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

    [HttpPost("GetHeaderTrackingUserDCSearch")]
    public async Task<IActionResult> GetHeaderTrackingUserDCSearch(QueryModel<GetHeaderPicklistTokoModelSearch> data)
    {
        ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderTrackingUser> Data = new List<GetHeaderTrackingUser>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderTrackingUserDCSearch(_conString, data.Data.IdStatus, data.Data.initial, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderTrackingUser tmp = new GetHeaderTrackingUser();
                    tmp.IdHeaderTrackingUser = Convert.ToInt32(dt["IdHeaderTrackingUser"]);
                    tmp.store = dt["store"].ToString();
                    tmp.externalDocumentNo = dt["externalDocumentNo"].ToString();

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

    //[HttpGet("GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}")]
    //public async Task<IActionResult> GetTotalPagesForPicklistToko(string toSiteId, Int32 pageSize)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetTotalPagesForPicklistDC(toSiteId, pageSize, _conString);
    //        List<GetTotalPagesForPicklistToko> dataList = new List<GetTotalPagesForPicklistToko>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new GetTotalPagesForPicklistToko
    //                {

    //                    TotalPages = Convert.ToInt32(row["TotalPages"])

    //                });
    //            }
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }
    //}

    //[HttpGet("GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}")]
    //public async Task<IActionResult> GetTotalPagesForPicklistDCSearch(string idstatus, string toSiteId, Int32 pageSize, string initial)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetTotalPagesForPicklistDCSearch(toSiteId, pageSize, initial, _conString);
    //        List<GetTotalPagesForPicklistToko> dataList = new List<GetTotalPagesForPicklistToko>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new GetTotalPagesForPicklistToko
    //                {

    //                    TotalPages = Convert.ToInt32(row["TotalPages"])

    //                });
    //            }
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }
    //}

    [HttpPost("GetDetailTrackingUserDC")]
    public async Task<IActionResult> GetDetailTrackingUserDC(QueryModel<GetDetailTRDC> data)
    {
        ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetDetailTrackingUserModel> Data = new List<GetDetailTrackingUserModel>();

        try
        {
            HeaderData = PiditiDAService.GetDetailTrackingUserDC(_conString, data.locationid, data.Data.NoBA, data.Data.IdDetailTrackingUsers);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetDetailTrackingUserModel tmp = new GetDetailTrackingUserModel();

                    tmp.IdDetailTrackingUser = dt["IdDetailTrackingUser"].ToString();
                    tmp.itemNo = dt["itemNo"].ToString();
                    tmp.lotNo = dt["lotNo"].ToString();
                    tmp.sourceofSupplied = dt["sourceofSupplied"].ToString();
                    tmp.quantity = Convert.ToInt32(dt["quantity"]);
                    tmp.store = dt["store"].ToString();
                    tmp.Uom = dt["uom"].ToString();
                    tmp.NoBA = dt["NoBA"].ToString();
                    tmp.StatusSend = dt["StatusSend"].ToString();
                    tmp.OriginalTRNo = dt["OriginalTRNo"].ToString();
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
    //[HttpGet("GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}")]
    //public async Task<IActionResult> GetTotalPagesForTrackingUserTokoNoSearch(string toSiteId, Int32 pageSize)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetTotalPagesForTrackingUserTokoNoSearch(toSiteId, pageSize, _conString);
    //        List<GetTotalPagesForPicklistToko> dataList = new List<GetTotalPagesForPicklistToko>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new GetTotalPagesForPicklistToko
    //                {

    //                    TotalPages = Convert.ToInt32(row["TotalPages"])

    //                });
    //            }
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }
    //}

    //[HttpGet("GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}")]
    //public async Task<IActionResult> GetTotalPagesForTrackingUserTokoSearch(string idstatus, string toSiteId, Int32 pageSize, string initial)
    //{
    //    try
    //    {
    //        DataTable dataTable = PiditiDAService.GetTotalPagesForTrackingUserTokoSearch(toSiteId, pageSize, initial, _conString);
    //        List<GetTotalPagesForPicklistToko> dataList = new List<GetTotalPagesForPicklistToko>();

    //        if (dataTable.Rows.Count > 0)
    //        {
    //            foreach (DataRow row in dataTable.Rows)
    //            {
    //                dataList.Add(new GetTotalPagesForPicklistToko
    //                {

    //                    TotalPages = Convert.ToInt32(row["TotalPages"])

    //                });
    //            }
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
    //        }
    //        else
    //        {
    //            return Ok(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new ResultModel<List<GetTotalPagesForPicklistToko>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
    //    }
    //}
    [HttpPost("GetHeaderTrackingUserSearch")]
    public async Task<IActionResult> GetHeaderTrackingUserSearch(QueryModel<GetHeaderPicklistTokoModelSearch> data)
    {
        ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderTrackingUser> Data = new List<GetHeaderTrackingUser>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderTrackingUserSearch(_conString, data.Data.IdStatus, data.Data.initial, data.Data.currentPage, data.Data.pageSize, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderTrackingUser tmp = new GetHeaderTrackingUser();
                    tmp.IdHeaderTrackingUser = Convert.ToInt32(dt["IdHeaderTrackingUser"]);
                    tmp.store = dt["store"].ToString();
                    tmp.externalDocumentNo = dt["externalDocumentNo"].ToString();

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

    [HttpPost("GetHeaderSuggestBarsakTokoReport")]
    public async Task<IActionResult> GetHeaderSuggestBarsakTokoReport(QueryModel<BAReportParam> data)
    {
        ResultModel<List<BAReport>> res = new ResultModel<List<BAReport>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<BAReport> Data = new List<BAReport>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderSuggestBarsakTokoReport(_conString, data.Data.ToSiteId, data.Data.IdStatus, data.Data.Initial, data.Data.StartDate, data.Data.EndDate);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    BAReport tmp = new BAReport();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.NomorBASystem = dt["NoBA"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.OriginalTRNo = dt["OriginalTRNo"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = string.IsNullOrEmpty(dt["Lottable2"].ToString()) ? string.Empty : dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToInt32(dt["TotalQty"]);
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.StatusBarang = dt["StatusBarang"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();
                    tmp.ToSideID = dt["ToSiteId"].ToString();
                    tmp.Keterangan_Comment = dt["Keterangan_Comment"].ToString();


                    if (tmp.KeteranganBarang == "BARANG NORMAL")
                    {
                        if (tmp.TotalQty < 0)
                        {
                            tmp.KeteranganBarang = "BARANG KURANG";
                        }
                        else if (tmp.TotalQty > 0)
                        {
                            tmp.KeteranganBarang = "BARANG LEBIH";
                        }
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
    [HttpPost("GetItemDetailsByNoBANya")]
    public async Task<IActionResult> GetItemDetailsByNoBANya(QueryModel<NoBaModel> data)
    {
        ResultModel<List<ItemNoBA>> res = new ResultModel<List<ItemNoBA>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ItemNoBA> Data = new List<ItemNoBA>();

        try
        {
            HeaderData = PiditiDAService.GetItemDetailsByNoBANya(_conString, data.Data.IdSite, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ItemNoBA tmp = new ItemNoBA();
                    tmp.NoBA = dt["GeneratedNoBA"].ToString();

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
    [HttpPost("UpdateTRStatus")]
    public async Task<IActionResult> UpdateTRStatus(QueryModel<UpdateTRTracking> data)
    {
        ResultModel<QueryModel<UpdateTRTracking>> res = new ResultModel<QueryModel<UpdateTRTracking>>();
        try
        {
            PiditiDAService.UpdateTRStatus(
                _conString,
                data.userEmail,
                data.Data.sitenya,
                data.Data.StatusSent,
                data.Data.IdDetailTrackingUser
            );

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            return Ok(res);
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("UpdateRejectItemBarangRusak")]
    public async Task<IActionResult> UpdateRejectItemBarangRusak(QueryModel<RejectItemSuggestBarangRusakDC> data)
    {
        ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateRejectItemBarangRusak(_conString, data.Data.IdDetailSuggestBarangRusak, data.Data.Initial, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
    [HttpPost("GetHeaderBarangBermasalah")]
    public async Task<IActionResult> GetHeaderBarangBermasalah(QueryModel<SummaryHeaderBarangBermasalahData> data)
    {
        ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderBarangBermasalah> Data = new List<GetHeaderBarangBermasalah>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderBarangBermasalah(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderBarangBermasalah tmp = new GetHeaderBarangBermasalah();
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ToSiteId = dt["ToSiteId"].ToString();
                    tmp.DepartureSite = dt["DepartureSite"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.IdStatusReject = dt["IdStatusReject"].ToString();
                    tmp.NoBAAutoTR = dt["NoBAAutoTR"].ToString();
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

    [HttpPost("UpdateCancelAllBA")]
    public async Task<IActionResult> UpdateCancelAllBA(QueryModel<RejectItemSuggestBarangRusakDC> data)
    {
        ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.UpdateCancelAllBA(_conString, data.Data.Initial, data.Data.Tosite, data.Data.NoBA, data.Data.comment, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("InsertHeaderDetailEditBarangRusak")]
    public async Task<IActionResult> InsertHeaderDetailEditBarangRusak(QueryModel<InsertHeaderEditBarangRusakModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            // Panggil service dan dapatkan hasil ke dalam dataTable
            dataTable = PiditiDAService.InsertHeaderDetailEditBarangRusak(
                _conString,
                data.Data.ToSiteId,
                data.Data.DepartureSite,
                data.Data.Initial,
                data.Data.externalDocumentNo,
                data.Data.IdDetailSuggestBarangRusak,
                data.Data.itemNo,
                data.Data.Quantity,
                data.Data.QuantityLama,
                data.Data.lottable,
                data.Data.reason,
                data.Data.desicion,
                data.Data.desicionlama,
                data.userEmail
            );

            // Proses dataTable untuk mendapatkan pesan
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();
                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetDetailHistoryEditBarangRusak")]
    public async Task<IActionResult> GetDetailHistoryEditBarangRusak(QueryModel<GetDetailHistoryEdit> data)
    {
        ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DetailHistoryEditBarangRusakModel> Data = new List<DetailHistoryEditBarangRusakModel>();

        try
        {
            HeaderData = PiditiDAService.GetDetailHistoryEditBarangRusak(_conString, data.Data.NoBA, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DetailHistoryEditBarangRusakModel tmp = new DetailHistoryEditBarangRusakModel();
                    tmp.itemno = dt["itemno"].ToString();
                    tmp.qty = dt["qty"].ToString();
                    tmp.qtylama = dt["qtylama"].ToString();
                    tmp.lottable = dt["lottable"].ToString();
                    tmp.reason = dt["reason"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(dt["AuditDateTime"]);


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

    [HttpPost("SentDataRevisiBarangRusak")]
    public async Task<IActionResult> SentDataRevisiBarangRusak(QueryModel<GetDetailHistoryEdit> data)
    {
        ResultModel<QueryModel<GetDetailHistoryEdit>> res = new ResultModel<QueryModel<GetDetailHistoryEdit>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.SentDataRevisiBarangRusak(_conString, data.Data.Initial, data.Data.NoBA, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
    [HttpPost("GetHeaderBarangBermasalahDCSummary")]
    public async Task<IActionResult> GetHeaderBarangBermasalahDCSummary(QueryModel<SummaryHeaderBarangBermasalahData> data)
    {
        ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderBarangBermasalah> Data = new List<GetHeaderBarangBermasalah>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderBarangBermasalahDCSummary(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderBarangBermasalah tmp = new GetHeaderBarangBermasalah();
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ToSiteId = dt["ToSiteId"].ToString();
                    tmp.DepartureSite = dt["DepartureSite"].ToString();
                    tmp.IdStatusReject = dt["IdStatusReject"].ToString();
                    tmp.IdStatusRead = Convert.ToInt32(dt["IdStatusRead"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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
    [HttpPost("CancelBarangRusakGetData")]
    public async Task<IActionResult> CancelBarangRusakGetData(QueryModel<GetDetailSuggestBarangBermasalahPerItem> data)
    {
        ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailSuggestBarangRusak> Data = new List<ADetailSuggestBarangRusak>();

        try
        {
            HeaderData = PiditiDAService.CancelBarangRusakGetData(_conString, data.locationid, data.Data.NoBA, data.Data.IdDetailSuggestBarangRusak);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailSuggestBarangRusak tmp = new ADetailSuggestBarangRusak();
                    tmp.IdHeaderSuggestBarangRusak = Convert.ToInt32(dt["IdHeaderSuggestBarangRusak"]);
                    tmp.IdDetailSuggestBarangRusak = dt["IdDetailSuggestBarangRusak"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.WaveNumber = Convert.ToInt32(dt["WaveNumber"]);
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.IdStatus = Convert.ToInt32(dt["IdStatus"]);
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToInt32(dt["TotalQty"]);
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.Decision = dt["StatusBarang"].ToString();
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

    [HttpPost("InsertEditBarangBermasalahReject")]
    public async Task<IActionResult> InsertEditBarangBermasalahReject(QueryModel<InsertHeaderEditBarangRusakModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            // Panggil service dan dapatkan hasil ke dalam dataTable
            dataTable = PiditiDAService.InsertEditBarangBermasalahReject(
                _conString,
                data.Data.ToSiteId,
                data.Data.DepartureSite,
                data.Data.Initial,
                data.Data.externalDocumentNo,
                data.Data.IdDetailSuggestBarangRusak,
                data.Data.itemNo,
                data.Data.Quantity,
                data.Data.QuantityLama,
                data.Data.lottable,
                data.Data.reason,
                data.Data.desicion,
                data.Data.desicionlama,
                data.userEmail
            );

            // Proses dataTable untuk mendapatkan pesan
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();
                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetDetailHistoryEditBarangRusakDC")]
    public async Task<IActionResult> GetDetailHistoryEditBarangRusakDC(QueryModel<GetDetailHistoryEdit> data)
    {
        ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DetailHistoryEditBarangRusakModel> Data = new List<DetailHistoryEditBarangRusakModel>();

        try
        {
            HeaderData = PiditiDAService.GetDetailHistoryEditBarangRusakDC(_conString, data.Data.NoBA, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DetailHistoryEditBarangRusakModel tmp = new DetailHistoryEditBarangRusakModel();
                    tmp.itemno = dt["itemno"].ToString();
                    tmp.qty = dt["qty"].ToString();
                    tmp.qtylama = dt["qtylama"].ToString();
                    tmp.lottable = dt["lottable"].ToString();
                    tmp.reason = dt["reason"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(dt["AuditDateTime"]);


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

    [HttpPost("InsertTransferRequestStatusDetail")]
    public async Task<IActionResult> InsertTransferRequestStatusDetail(QueryModel<InsertTransferRequestStatusDetail> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            // Panggil service dan dapatkan hasil ke dalam dataTable
            dataTable = PiditiDAService.InsertTransferRequestStatusDetail(
                _conString,

                data.Data.GetReportingServiceModel.FromSideId,

                data.userEmail,
                data.Data.FixKirimTransferRequestStatusDetailNya
            );

            // Proses dataTable untuk mendapatkan pesan
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();
                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
            else
            {
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = "No data found.";
                actionResult = BadRequest(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "SQL Error: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetTotalPagesForHeaderSuggestBarsakToko")]
    public async Task<IActionResult> GetTotalPagesForHeaderSuggestBarsakToko(QueryModel<SummaryHeaderBarangBermasalahData> data)
    {
        ResultModel<int?> res = new ResultModel<int?>();
        int ListData = 0;
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;

        try
        {
            HeaderData = PiditiDAService.GetTotalPagesForHeaderSuggestBarsakToko(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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
    [HttpPost("GetDetailHistoryRejectBarangRusak")]
    public async Task<IActionResult> GetDetailHistoryRejectBarangRusak(QueryModel<DataSuggestBA> data)
    {
        ResultModel<List<ADetailRejectBarangRusak>> res = new ResultModel<List<ADetailRejectBarangRusak>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailRejectBarangRusak> Data = new List<ADetailRejectBarangRusak>();

        try
        {
            HeaderData = PiditiDAService.GetDetailHistoryRejectBarangRusak(_conString, data.locationid, data.Data.NomorBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailRejectBarangRusak tmp = new ADetailRejectBarangRusak();

                    tmp.Initial = dt["Initial"].ToString();
                    tmp.ToSite = dt["ToSite"].ToString();
                    tmp.NoBA = dt["NoBA"].ToString();
                    tmp.Reason = dt["Reason"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();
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
    [HttpPost("GetTotalPagesForHeaderPicklistToko")]
    public async Task<IActionResult> GetTotalPagesForHeaderPicklistToko(QueryModel<AGetHeaderPicklistTokoModel> data)
    {
        ResultModel<int?> res = new ResultModel<int?>();
        int ListData = 0;
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;

        try
        {
            HeaderData = PiditiDAService.GetTotalPagesForHeaderPicklistToko(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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
    [HttpPost("GetHeaderPicklistTokoSummary")]
    public async Task<IActionResult> GetHeaderPicklistTokoSummary(QueryModel<AGetHeaderPicklistTokoModel> data)
    {
        ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<GetHeaderPicklistToko> Data = new List<GetHeaderPicklistToko>();

        try
        {
            HeaderData = PiditiDAService.GetHeaderPicklistTokoSummary(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    GetHeaderPicklistToko tmp = new GetHeaderPicklistToko();
                    tmp.IdHeaderPicklist = Convert.ToInt32(dt["IdHeaderPicklist"]);
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();

                    tmp.ToSiteId = Convert.ToDecimal(dt["ToSiteId"]);
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.DepartureSite = Convert.ToDecimal(dt["DepartureSite"]);
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = Convert.ToDateTime(dt["AuditDateTime"]);
                    tmp.AuditActivity = dt["AuditActivity"].ToString();
                    tmp.Initial = dt["Initial"].ToString();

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
    [HttpPost("GetTotalPagesForHeaderPicklistTokoSummary")]
    public async Task<IActionResult> GetTotalPagesForHeaderPicklistTokoSummary(QueryModel<AGetHeaderPicklistTokoModel> data)
    {
        ResultModel<int?> res = new ResultModel<int?>();
        int ListData = 0;
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;

        try
        {
            HeaderData = PiditiDAService.GetTotalPagesForHeaderPicklistTokoSummary(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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
    [HttpPost("GetHeaderSuggestBarsakDCSummaryTotalRow")]
    public async Task<IActionResult> GetHeaderSuggestBarsakDCSummaryTotalRow(QueryModel<SummaryHeaderBarangBermasalahData> data)
    {
        ResultModel<int?> res = new ResultModel<int?>();
        int ListData = 0;
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;

        try
        {
            HeaderData = PiditiDAService.GetHeaderSuggestBarsakDCSummaryTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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

    [HttpPost("GetDataIdApproved")]
    public async Task<IActionResult> GetDataIdApproved(QueryModel<DataNoKoliModel> data)
    {
        ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DataNoKoli> Data = new List<DataNoKoli>();

        try
        {
            HeaderData = PiditiDAService.GetDataIdApproved(_conString, data.locationid, data.Data.Initial);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DataNoKoli tmp = new DataNoKoli();


                    tmp.IdStatusApproved = dt["IdStatusApproved"].ToString();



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

    [HttpPost("GetDataTambahItemToko")]
    public async Task<IActionResult> GetDataTambahItemToko(QueryModel<GetItemoNoAddItem> data)
    {
        ResultModel<List<PiditiAddItem>> res = new ResultModel<List<PiditiAddItem>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<PiditiAddItem> Data = new List<PiditiAddItem>();

        try
        {
            HeaderData = PiditiDAService.GetDataTambahItemToko(_conString, data.Data.FromSite, data.Data.Initial, data.Data.NoBa);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    PiditiAddItem tmp = new PiditiAddItem();
                    tmp.IdHeaderPicklist = dt["IdHeaderPicklist"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.ItemName = dt["ItemName"].ToString();
                    tmp.Lottable = dt["Lottable"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.ShipmentID = dt["ShipmentID"].ToString();
                    tmp.IdHeaderSuggestBarangRusak = dt["IdHeaderSuggestBarangRusak"].ToString();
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
    [HttpPost("InsertAddItemBarangRusak")]
    public async Task<IActionResult> InsertAddItemBarangRusak(QueryModel<InsertAddItemBarangRusakToko> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            // Panggil service dan dapatkan hasil ke dalam dataTable
            dataTable = PiditiDAService.InsertAddItemBarangRusak(
            _conString,
            data.locationid,
            data.Data.Initial,
            data.Data.itemNo,
            data.Data.Description,
            data.Data.Quantity,
            data.Data.lottable,
            data.Data.UOM,
            data.Data.WaveNumber,
            data.Data.IdHeaderSuggestBarangRusak,
            data.Data.ShipmentID,
            data.Data.desicion,
            data.Data.KeteranganBarang,
            data.userEmail
            );

            // Proses dataTable untuk mendapatkan pesan
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["MESSAGE"].ToString();
                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetDatCheckerDC")]
    public async Task<IActionResult> GetDatCheckerDC(QueryModel<GetDataCheckerDC> data)
    {
        ResultModel<List<DataByCheckerDC>> res = new ResultModel<List<DataByCheckerDC>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DataByCheckerDC> Data = new List<DataByCheckerDC>();

        try
        {
            HeaderData = PiditiDAService.GetDatCheckerDC(_conString, data.Data.TanggalAwal, data.Data.TanggalAkhir, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DataByCheckerDC tmp = new DataByCheckerDC();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.DepartureSite = dt["DepartureSite"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = dt["TotalQty"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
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

    [HttpPost("CheckItemPicklist")]
    public async Task<IActionResult> CheckItemPicklist(QueryModel<CheckHeaderDetailDataDCModel> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.CheckItemPicklist(data.Data.HeaderCheck, data.Data.DetailsCheck, _conString,  data.locationid);

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["Message"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("GetBarangRusakReportDC")]
    public async Task<IActionResult> GetBarangRusakReportDC(QueryModel<BAReportParamDC> data)
    {
        ResultModel<List<BAReport>> res = new ResultModel<List<BAReport>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<BAReport> Data = new List<BAReport>();

        try
        {
            HeaderData = PiditiDAService.GetBarangRusakReportDC(_conString, data.Data.FromSide, data.Data.Initial, data.Data.StartDate, data.Data.EndDate);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    BAReport tmp = new BAReport();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.NomorBASystem = dt["NoBA"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.OriginalTRNo = dt["OriginalTRNo"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = string.IsNullOrEmpty(dt["Lottable2"].ToString()) ? string.Empty : dt["Lottable2"].ToString();
                    tmp.TotalQty = Convert.ToInt32(dt["TotalQty"]);
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.StatusBarang = dt["StatusBarang"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();

                    tmp.ToSideID = dt["ToSiteId"].ToString();
                    tmp.Keterangan_Comment = dt["Keterangan_Comment"].ToString();


                    if (tmp.KeteranganBarang == "BARANG NORMAL")
                    {
                        if (tmp.TotalQty < 0)
                        {
                            tmp.KeteranganBarang = "BARANG KURANG";
                        }
                        else if (tmp.TotalQty > 0)
                        {
                            tmp.KeteranganBarang = "BARANG LEBIH";
                        }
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

    [HttpPost("AGetNoBAExisting")]
    public async Task<IActionResult> AGetNoBAExisting(QueryModel<AGetNoBAExistingInsert> data)
    {
        DataTable dataTable = new DataTable();
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
        ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
        IActionResult actionResult = null;

        try
        {
            dataTable = PiditiDAService.AGetNoBAExisting(data.Data.HeaderNya, _conString);



            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow detailRow in dataTable.Rows)
                {
                    dataResult.message = detailRow["Result"].ToString();

                }

                res.Data = dataResult;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";

                actionResult = Ok(res);
            }
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = "Error validasi TotalQty: " + ex.Message;
            actionResult = BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            actionResult = BadRequest(res);
        }

        return actionResult;
    }

    [HttpPost("CancelAllBA")]
    public async Task<IActionResult> CancelAllBA(QueryModel<CancelBeritaAcara> data)
    {
        ResultModel<QueryModel<CancelBeritaAcara>> res = new ResultModel<QueryModel<CancelBeritaAcara>>();
        IActionResult actionResult = null;
        try
        {
            // Memanggil fungsi dengan argumen yang benar
            PiditiDAService.CancelAllBA(_conString, data.Data.Initial, data.Data.Tosite, data.Data.NoBA, data.Data.comment, data.userEmail, data.locationid);

            res.Data = data;
            res.isSuccess = true;
            res.ErrorCode = "00";
            res.ErrorMessage = "";
            actionResult = Ok(res);
            return actionResult;
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
    //////////////////////////////////////// NEW ///////////////////////////////////////////// 

    [HttpPost("GetItemDetailsByInitialAddItem")]
    public async Task<IActionResult> GetItemDetailsByInitialAddItem(QueryModel<ItemDetailsModel> data)
    {
        ResultModel<List<AItemDetailsAddNoKoli>> res = new ResultModel<List<AItemDetailsAddNoKoli>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<AItemDetailsAddNoKoli> Data = new List<AItemDetailsAddNoKoli>();

        try
        {
            HeaderData = PiditiDAService.GetItemDetailsByInitialAddItem(_conString, data.Data.Initial, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    AItemDetailsAddNoKoli tmp = new AItemDetailsAddNoKoli();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.ItemName = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.ToSiteId = dt["ToSiteId"].ToString();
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

    [HttpPost("GetDataScaleDC")]
    public async Task<IActionResult> GetDataScaleDC(QueryModel<GetDataCheckerDC> data)
    {
        ResultModel<List<DataScaleDC>> res = new ResultModel<List<DataScaleDC>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<DataScaleDC> Data = new List<DataScaleDC>();

        try
        {
            HeaderData = PiditiDAService.GetDataScaleDC(_conString, data.Data.TanggalAwal, data.Data.TanggalAkhir, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    DataScaleDC tmp = new DataScaleDC();
                    tmp.IdHeaderPiclist = dt["IdHeaderPiclist"].ToString();
                    tmp.IdDetailPicklist = dt["IdDetailPicklist"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.WaveNumber = dt["WaveNumber"].ToString();
                    tmp.LineNumber = dt["LineNumber"].ToString();
                    tmp.ToSiteName = dt["ToSiteName"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.InternalShipmentLineNumber = dt["InternalShipmentLineNumber"].ToString();
                    tmp.InternalShipmentNumber = dt["InternalShipmentNumber"].ToString();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.NoKoli = dt["NoKoli"].ToString();
                    tmp.OriginalTotalQtyPicklist = dt["OriginalTotalQtyPicklist"].ToString();
                    tmp.AdjustedQtyPicklist = dt["AdjustedQtyPicklist"].ToString();
                    tmp.Diferent = dt["Diferent"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.IdStatus = dt["IdStatus"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.Remark = dt["Remark"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();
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
    [HttpPost("InsertValueAutoTR")]
    public async Task<IActionResult> InsertValueAutoTR(QueryModel<AllParameterInsertAutoTR> data)
    {
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

        try
        {
            // Proses data melalui service
            DataTable dataTable = await Task.Run(() =>
                PiditiDAService.InsertValueAutoTR(
                    data.Data.ParameterAutoTR,
                    data.Data.TrackingSendTRSelisihType,
                    data.Data.DetailInsertAutoTRType,
                    _conString,
                    data.userEmail
                )
            );

            if (dataTable?.Rows.Count > 0)
            {
                // Jika data berhasil disimpan
                res.Data = new ReturnMessageInsertDC
                {
                    message = dataTable.Rows[0]["MESSAGE"].ToString()
                };
                res.isSuccess = true;
                res.ErrorCode = "00";
                return Ok(res);
            }

            // Jika tidak ada data yang dikembalikan
            res.isSuccess = false;
            res.ErrorCode = "02";
            res.ErrorMessage = "No data returned.";
            return BadRequest(res);
        }
        catch (SqlException ex)
        {
            // Tangani error SQL
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = $"Database error: {ex.Message}";
            return StatusCode(500, res);
        }
        catch (Exception ex)
        {
            // Tangani error umum
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            return StatusCode(500, res);
        }



    }

    [HttpPost("GetNoBA")]
    public async Task<IActionResult> GetNoBA(QueryModel<ANoBAParam> data)
    {
        ResultModel<List<ANoBA>> res = new ResultModel<List<ANoBA>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ANoBA> Data = new List<ANoBA>();

        try
        {
            HeaderData = PiditiDAService.GetNoBA(_conString, data.Data.Toside);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ANoBA tmp = new ANoBA();

                    tmp.NomorBA = dt["NomorBA"].ToString();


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

    [HttpPost("GetDataDetailNoBA")]
    public async Task<IActionResult> GetDataDetailNoBA(QueryModel<ADetailNoBAParam> data)
    {
        ResultModel<List<ADetailNoBA>> res = new ResultModel<List<ADetailNoBA>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailNoBA> Data = new List<ADetailNoBA>();

        try
        {
            HeaderData = PiditiDAService.GetDataDetailNoBA(_conString, data.Data.NoBA, data.locationid);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailNoBA tmp = new ADetailNoBA();
                    tmp.ShipmentId = dt["ShipmentId"].ToString();
                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Description = dt["Description"].ToString();
                    tmp.Lottable2 = dt["Lottable2"].ToString();
                    tmp.TotalQty = dt["TotalQty"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.ToSiteId = dt["ToSiteId"].ToString();
                    tmp.DepartureSite = dt["DepartureSite"].ToString();
                    tmp.NomorBA = dt["NomorBA"].ToString();
                    tmp.BATerakhir = dt["LastNoBA"].ToString();
                    tmp.SISA_QTY = dt["SISA_QTY"].ToString();
                    tmp.KeteranganBarang = dt["KeteranganBarang"].ToString();
                    tmp.StatusBarang = dt["StatusBarang"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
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
    [HttpPost("GetDetailAutoTRItem")]
    public async Task<IActionResult> GetDetailAutoTRItem(QueryModel<DataSuggestBA> data)
    {
        ResultModel<List<ADetailItemAutoTR>> res = new ResultModel<List<ADetailItemAutoTR>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailItemAutoTR> Data = new List<ADetailItemAutoTR>();

        try
        {
            HeaderData = PiditiDAService.GetDetailAutoTRItem(_conString, data.locationid, data.Data.NomorBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailItemAutoTR tmp = new ADetailItemAutoTR();
                    tmp.IdDetailSelisihReceiving = Convert.ToInt32(dt["IdDetailSelisihReceiving"]);

                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.ItemName = dt["ItemName"].ToString();
                    tmp.NoBA = dt["NoBA"].ToString();

                    tmp.ShipmentId = dt["ShipmentId"].ToString();

                    tmp.Lottable = dt["Lottable"].ToString();
                    tmp.UOM = dt["UOM"].ToString();
                    tmp.OriginalTRNo = dt["OriginalTRNo"].ToString();

                    tmp.NoBASistem = dt["NoBASistem"].ToString();
                    tmp.IdStatus = dt["IdStatus"].ToString();

                    tmp.TotalQty = dt["TotalQty"].ToString();
                    tmp.NoLM = dt["NoLM"].ToString();
                    tmp.Initial = dt["Initial"].ToString();
                    tmp.StatusName = dt["StatusName"].ToString();
                    tmp.FromSite = dt["FromSite"].ToString();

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

    //[HttpPost("UpdatetValueAutoTR")]
    //public async Task<IActionResult> UpdatetValueAutoTR(QueryModel<AllParameterInsertAutoTR> data)
    //{
    //    ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

    //    try
    //    {
    //        // Proses data melalui service
    //        DataTable dataTable = await Task.Run(() =>
    //            PiditiDAService.UpdatetValueAutoTR(
    //                data.Data.ParameterAutoTR,
    //                data.Data.TrackingSendTRSelisihType,
    //                data.Data.DetailInsertAutoTRType,
    //                _conString,
    //                data.userEmail
    //            )
    //        );

    //        if (dataTable?.Rows.Count > 0)
    //        {
    //            // Jika data berhasil disimpan
    //            res.Data = new ReturnMessageInsertDC
    //            {
    //                message = dataTable.Rows[0]["MESSAGE"].ToString()
    //            };
    //            res.isSuccess = true;
    //            res.ErrorCode = "00";
    //            return Ok(res);
    //        }

    //        // Jika tidak ada data yang dikembalikan
    //        res.isSuccess = false;
    //        res.ErrorCode = "02";
    //        res.ErrorMessage = "No data returned.";
    //        return BadRequest(res);
    //    }
    //    catch (SqlException ex)
    //    {
    //        // Tangani error SQL
    //        res.isSuccess = false;
    //        res.ErrorCode = "01";
    //        res.ErrorMessage = $"Database error: {ex.Message}";
    //        return StatusCode(500, res);
    //    }
    //    catch (Exception ex)
    //    {
    //        // Tangani error umum
    //        res.isSuccess = false;
    //        res.ErrorCode = "99";
    //        res.ErrorMessage = ex.Message;
    //        return StatusCode(500, res);
    //    }
    //}

    [HttpPost("InsertSugestBarangRusakTokoAutoTR")]
    public async Task<IActionResult> InsertSugestBarangRusakTokoAutoTR(
    QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> data)
    {
        var res = new ResultModel<List<DetailDataInsertReturn>>();

        try
        {
            var dataTable = PiditiDAService.InsertSugestBarangRusakTokoAutoTR(
                data.Data.HeaderSuggestBarangRusak,
                data.Data.DetailSuggestBarangRusak,
                _conString,
                data.userEmail,
                data.locationid
            );

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                // helper aman untuk nama kolom
                string GetVal(DataRow r, string col) =>
                    (r.Table.Columns.Contains(col) && r[col] != DBNull.Value) ? r[col].ToString() : string.Empty;

                var list = dataTable.Rows
                    .Cast<DataRow>()
                    .Select(r => new DetailDataInsertReturn
                    {
                        MESSAGE = GetVal(r, "MESSAGE"),
                        ItemNo = GetVal(r, "ItemNo"),
                        Lottable = !string.IsNullOrEmpty(GetVal(r, "Lottable"))
                                        ? GetVal(r, "Lottable")
                                        : GetVal(r, "Lottable2"),
                        ShipmentId = GetVal(r, "ShipmentId"),
                        SentStatus = GetVal(r, "SentStatus"),
                        AutoTRBARunningNumber = GetVal(r, "AutoTRBARunningNumber")

                    })
                    .ToList();

                res.Data = list;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = string.Empty;

                return Ok(res);
            }

            // Tidak ada data yang dikembalikan
            res.Data = new List<DetailDataInsertReturn>();
            res.isSuccess = false;
            res.ErrorCode = "02";
            res.ErrorMessage = "No data returned.";
            return BadRequest(res);
        }
        catch (SqlException ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = $"SQL Error: {ex.Message}";
            return BadRequest(res);
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = $"Unexpected Error: {ex.Message}";
            return BadRequest(res);
        }
    }

    [HttpPost("UpdateTrackingSendTRAuto")]
    public async Task<IActionResult> UpdateTrackingSendTRAuto(QueryModel<AllParameterInsertAutoTR> data)
    {
        ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

        try
        {
            // Proses data melalui service
            DataTable dataTable = await Task.Run(() =>
               PiditiDAService.UpdateTrackingSendTRAuto(
                   data.Data.ParameterAutoTR,
                   data.Data.TrackingSendTRSelisihType,
                   data.Data.DetailInsertAutoTRType,
                   _conString,
                   data.userEmail
               )
           );

            if (dataTable?.Rows.Count > 0)
            {
                // Jika data berhasil disimpan
                res.Data = new ReturnMessageInsertDC
                {
                    message = dataTable.Rows[0]["MESSAGE"].ToString()
                };
                res.isSuccess = true;
                res.ErrorCode = "00";
                return Ok(res);
            }

            // Jika tidak ada data yang dikembalikan
            res.isSuccess = false;
            res.ErrorCode = "02";
            res.ErrorMessage = "No data returned.";
            return BadRequest(res);
        }
        catch (SqlException ex)
        {
            // Tangani error SQL
            res.isSuccess = false;
            res.ErrorCode = "01";
            res.ErrorMessage = $"Database error: {ex.Message}";
            return StatusCode(500, res);
        }
        catch (Exception ex)
        {
            // Tangani error umum
            res.isSuccess = false;
            res.ErrorCode = "99";
            res.ErrorMessage = ex.Message;
            return StatusCode(500, res);
        }



    }
    [HttpPost("GetReportSentTR")]
    public async Task<IActionResult> GetReportSentTR(QueryModel<DataSuggestBA> data)
    {
        ResultModel<List<AGetReportSentTRList>> res = new ResultModel<List<AGetReportSentTRList>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<AGetReportSentTRList> Data = new List<AGetReportSentTRList>();

        try
        {
            HeaderData = PiditiDAService.GetReportSentTR(_conString, data.locationid, data.Data.NomorBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    AGetReportSentTRList tmp = new AGetReportSentTRList();

                    tmp.JsonIsiData = dt["JsonIsiData"].ToString();
                    tmp.StatusSend = dt["StatusSend"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();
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

    [HttpPost("GetDetailSuggestBarangRusakAutoTR")]
    public async Task<IActionResult> GetDetailSuggestBarangRusakAutoTR(QueryModel<DataSuggestBA> data)
    {
        ResultModel<List<ADetailSuggestBarangRusakAutoTR>> res = new ResultModel<List<ADetailSuggestBarangRusakAutoTR>>();
        DataTable HeaderData = new DataTable();
        IActionResult actionResult = null;
        List<ADetailSuggestBarangRusakAutoTR> Data = new List<ADetailSuggestBarangRusakAutoTR>();

        try
        {
            HeaderData = PiditiDAService.GetDetailSuggestBarangRusakAutoTR(_conString, data.locationid, data.Data.NomorBA);
            if (HeaderData.Rows.Count > 0)
            {
                foreach (DataRow dt in HeaderData.Rows)
                {
                    ADetailSuggestBarangRusakAutoTR tmp = new ADetailSuggestBarangRusakAutoTR();

                    tmp.ItemNo = dt["ItemNo"].ToString();
                    tmp.Quantity = Convert.ToInt32(dt["Quantity"]);
                    tmp.LotNo = dt["LotNo"].ToString();
                    tmp.sourceofSupplied = dt["sourceofSupplied"].ToString();


                    tmp.HeaderStore = dt["HeaderStore"].ToString();

                    tmp.DetailStore = dt["DetailStore"].ToString();
                    tmp.externalDocumentNo = dt["externalDocumentNo"].ToString();
                    tmp.Uom = dt["Uom"].ToString();
                    tmp.NoBA = dt["NoBA"].ToString();


                    tmp.StatusSend = dt["StatusSend"].ToString();
                    tmp.AuditUsername = dt["AuditUsername"].ToString();
                    tmp.AuditDateTime = dt["AuditDateTime"].ToString();

                    tmp.NoBAAutoTR = dt["NoBAAutoTR"].ToString();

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

}
