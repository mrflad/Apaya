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
        _RowsOfPage = config.GetValue<string>("Paging:RowsOfPage");
        PiditiDAService = new PiditiDAService();
    }

    [HttpGet("GetReconciledDC/{departureSite}/{initials}")]
    public async Task<IActionResult> GetReconciledDC(string departureSite, string initials)
    {
        ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
        DataTable dataTable = PiditiDAService.GetReconciledDC(_conString, departureSite, initials);
        List<ReconciledDC> dataList = new List<ReconciledDC>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new ReconciledDC
                {
                    WaveNumber = row["WaveNumber"].ToString(),
                    ItemNo = row["ItemNo"].ToString(),
                    Description = row["Description"].ToString(),
                    InternalShipmentNumber = row["InternalShipmentNumber"].ToString(),
                    OriginalTotalQtyPicklist = Convert.ToInt32(row["OriginalTotalQtyPicklist"]),
                    AdjustedQtyPicklist = Convert.ToInt32(row["AdjustedQtyPicklist"]),
                    Diferent = Convert.ToInt32(row["Diferent"]),
                    Lottable2 = row["Lottable2"].ToString(),
                    ShipmentId = row["ShipmentId"].ToString(),
                    NoContainer = string.IsNullOrEmpty(row["NoContainer"].ToString()) ? string.Empty : row["NoContainer"].ToString(),
                    NoContainerExcISN = string.IsNullOrEmpty(row["NoContainerExcISN"].ToString()) ? string.Empty : row["NoContainerExcISN"].ToString(),
                    StatusScaleDC = string.IsNullOrEmpty(row["StatusScaleDC"].ToString()) ? string.Empty : row["StatusScaleDC"].ToString()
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

        return Ok(res);
    }

    [HttpGet("GetReconciledDCHeader/{departureSite}/{initials}")]
    public async Task<IActionResult> GetReconciledDCHeader(Int32 departureSite, string initials)
    {
        ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
        try
        {
            DataTable dataTable = PiditiDAService.GetReconciledDCHeader(_conString, departureSite, initials);
            List<ReconciledDC> dataList = new List<ReconciledDC>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new ReconciledDC
                    {
                        IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
                        IdDetailPicklist = Convert.ToInt32(row["IdDetailPicklist"]),
                        Initial = row["Initial"].ToString(),
                        WaveNumber = row["WaveNumber"].ToString(),
                        ToSiteId = Convert.ToInt32(row["ToSiteId"]),
                        ToSiteName = row["ToSiteName"].ToString(),
                        ItemNo = row["ItemNo"].ToString(),
                        InternalShipmentNumber = row["InternalShipmentNumber"].ToString(),
                        OriginalTotalQtyPicklist = Convert.ToInt32(row["OriginalTotalQtyPicklist"]),
                        AdjustedQtyPicklist = Convert.ToInt32(row["AdjustedQtyPicklist"]),
                        Diferent = Convert.ToInt32(row["Diferent"]),
                        Lottable2 = row["Lottable2"].ToString(),
                        Description = row["Description"].ToString(),
                        UOM = row["UOM"].ToString(),
                        StatusName = row["StatusName"].ToString(),
                        AuditActivity = Convert.ToString(row["AuditActivity"])[0],
                        ShipmentId = row["ShipmentId"].ToString(),
                        NoContainer = row["NoContainer"] != null ? row["NoContainer"].ToString() : string.Empty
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
                res.ErrorMessage = "";
            }
        }
        catch (Exception ex)
        {
            res.Data = null;
            res.isSuccess = true;
            res.ErrorCode = "01";
            res.ErrorMessage = ex.Message;
        }


        return Ok(res);
    }



    [HttpGet("GetReconciledTokoHeader/{toSiteId}/{initials}")]
    public async Task<IActionResult> GetReconciledTokoHeader(string toSiteId, string initials)
    {
        ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();
        DataTable dataTable = PiditiDAService.GetReconciledTokoHeader(_conString, toSiteId, initials);
        List<ReconciledTokoHeader> dataList = new List<ReconciledTokoHeader>();

        if (dataTable.Rows.Count > 0)
        {
            try
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new ReconciledTokoHeader
                    {
                        IdDetailPicklist = Convert.ToInt32(row["IdDetailPicklist"]),
                        Initial = row["Initial"].ToString(),
                        WaveNumber = row["WaveNumber"].ToString(),
                        ItemNo = row["ItemNo"].ToString(),
                        InternalShipmentNumber = row["InternalShipmentNumber"].ToString(),
                        OriginalTotalQtyPicklist = Convert.ToInt32(row["OriginalTotalQtyPicklist"]),
                        AdjustedQtyPicklist = Convert.ToInt32(row["AdjustedQtyPicklist"]),
                        Diferent = Convert.ToInt32(row["Diferent"]),
                        Lottable2 = row["Lottable2"].ToString(),
                        Description = row["Description"].ToString(),
                        UOM = row["UOM"].ToString(),
                        StatusName = row["StatusName"].ToString(),
                        ShipmentId = row["ShipmentId"].ToString(),
                    });
                }

                res.Data = dataList;
                res.isSuccess = true;
                res.ErrorCode = "00";
                res.ErrorMessage = "";
            }
            catch (Exception x)
            {
                x.Message.ToString();
            }

        }
        else
        {
            res.Data = null;
            res.isSuccess = true;
            res.ErrorCode = "01";
            res.ErrorMessage = "Fetch Empty";
        }

        return Ok(res);
    }




    [HttpGet("GetItemDetailsByBarcode/{barcode}/{initials}/{DepartureSite}")]
    public async Task<IActionResult> GetItemDetailsByBarcode(Int64 barcode, string initials, int DepartureSite)
    {
        ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
        DataTable dataTable = PiditiDAService.GetItemDetailsByBarcode(_conString, barcode, initials, DepartureSite);
        List<ItemDetails> dataList = new List<ItemDetails>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new ItemDetails
                {
                    ItemNo = row["ItemNo"].ToString(),
                    ItemName = row["ItemName"].ToString(),
                    Lottable2 = row["Lottable2"].ToString()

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

        return Ok(res);
    }

    [HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}")]
    public async Task<IActionResult> GetItemLottable2ByBarcode(Int64 barcode, string initials, int DepartureSite)
    {
        ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
        DataTable dataTable = PiditiDAService.GetItemLottable2ByBarcode(_conString, barcode, initials, DepartureSite);
        List<ItemDetailsLott> dataList = new List<ItemDetailsLott>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new ItemDetailsLott
                {
                    ItemNo = row["ItemNo"].ToString(),
                    Lottable2 = row["Lottable2"].ToString()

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

        return Ok(res);
    }

    [HttpGet("GetItemDetailsToko/{barcode}/{noKoli}")]
    public async Task<IActionResult> GetItemDetailsToko(Int64 barcode, string noKoli)
    {
        ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();
        DataTable dataTable = PiditiDAService.GetItemDetailsToko(_conString, barcode, noKoli);
        List<ItemDetailsToko> dataList = new List<ItemDetailsToko>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new ItemDetailsToko
                {
                    ItemNo = row["ItemNo"].ToString(),
                    NoKoli = row["NoKoli"].ToString(),
                    Description = row["Description"].ToString(),
                    Initial = row["Initial"].ToString(),
                    Lottable2 = row["Lottable2"].ToString()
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

        return Ok(res);
    }


    [HttpGet("GetItemDetailsTokoLott/{barcode}/{noKoli}")]
    public async Task<IActionResult> GetItemDetailsTokoLott(Int64 barcode, string noKoli)
    {
        ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();
        DataTable dataTable = PiditiDAService.GetItemDetailsTokoLott(_conString, barcode, noKoli);
        List<ItemDetailsTokoLott> dataList = new List<ItemDetailsTokoLott>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new ItemDetailsTokoLott
                {
                  
                    Lottable2 = row["Lottable2"].ToString()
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

        return Ok(res);
    }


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






    [HttpGet("GetHeaderPicklist/{departureSite}")]
    public async Task<IActionResult> GetHeaderPicklist(Int32 departureSite)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHeaderPicklist(_conString, departureSite);
            List<GetHeaderPicklist> dataList = new List<GetHeaderPicklist>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new GetHeaderPicklist
                    {
                        IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
                        IdStatus = Convert.ToInt32(row["IdStatus"]),
                        StatusName = row["StatusName"].ToString(),
                        Initial = row["Initial"].ToString(),
                        DepartureSite = Convert.ToInt32(row["DepartureSite"]),
                        ToSiteId = Convert.ToInt32(row["ToSiteId"]),
                        ToSiteName = row["ToSiteName"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = Convert.ToString(row["AuditActivity"])[0], // Konversi ke char
                        WaveNumber = Convert.ToInt32(row["WaveNumber"]),

                    });
                }
                return Ok(new ResultModel<List<GetHeaderPicklist>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<GetHeaderPicklist>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<GetHeaderPicklist>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }



    [HttpGet("GetDetailPicklist/{idHeaderPicklist}")]
    public async Task<IActionResult> GetDetailPicklist(int idHeaderPicklist)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDetailPicklist(_conString, idHeaderPicklist);
            List<DetailPicklistModel> dataList = new List<DetailPicklistModel>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DetailPicklistModel
                    {
                        IdDetailPicklist = Convert.ToInt32(row["IdDetailPicklist"]),
                        IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
                        IdItem = Convert.ToDecimal(row["IdItem"]),
                        InternalShipmentNumber = Convert.ToDecimal(row["InternalShipmentNumber"]),
                        ItemNo = Convert.ToDecimal(row["ItemNo"]),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        TotalQty = Convert.ToInt32(row["TotalQty"]),
                        UOM = row["UOM"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = Convert.ToString(row["AuditActivity"])[0]
                    });
                }
                return Ok(new ResultModel<List<DetailPicklistModel>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<DetailPicklistModel>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<DetailPicklistModel>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }
    [HttpGet("GetHeaderDataDC/{departureSite}")]
    public async Task<IActionResult> GetHeaderDataDC(decimal departureSite)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHeaderDataDC(_conString, departureSite);
            List<GetHeaderDataDC> dataList = new List<GetHeaderDataDC>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new GetHeaderDataDC
                    {
                        IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
                        IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
                        IdStatus = Convert.ToInt32(row["IdStatus"]),
                        NoKoli = row["NoKoli"].ToString(),
                        DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
                        WaveNumber = row["WaveNumber"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = row["AuditActivity"].ToString()
                    });
                }
                return Ok(new ResultModel<List<GetHeaderDataDC>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<GetHeaderDataDC>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<GetHeaderDataDC>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }
    [HttpGet("GetDetailDataDC/{idHeaderDataDc}")]
    public async Task<IActionResult> GetDetailDataDC(int idHeaderDataDc)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDetailDataDC(_conString, idHeaderDataDc);
            List<GetDetailDataDC> dataList = new List<GetDetailDataDC>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new GetDetailDataDC
                    {
                        IdDetailDataDC = Convert.ToInt32(row["IdDetailDataDC"]),
                        IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
                        ItemNo = row["ItemNo"].ToString(),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        TotalQty = Convert.ToInt32(row["TotalQty"]),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = row["AuditActivity"].ToString()
                    });
                }
                return Ok(new ResultModel<List<GetDetailDataDC>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<GetDetailDataDC>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<GetDetailDataDC>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }



    }
    [HttpGet("GetHeaderDataToko/{departureSite}")]
    public async Task<IActionResult> GetHeaderDataToko(decimal departureSite)
    {
        ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();
        DataTable dataTable = PiditiDAService.GetHeaderDataToko(_conString, departureSite);
        List<GetHeaderDataToko> dataList = new List<GetHeaderDataToko>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new GetHeaderDataToko
                {
                    IdHeaderDataToko = Convert.ToInt32(row["IdHeaderDataToko"]),
                    IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
                    NoKoli = row["NoKoli"].ToString(),
                    DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
                    DepartureSiteName = row["DepartureSiteName"].ToString(),
                    WaveNumber = Convert.ToInt32(row["WaveNumber"]),
                    AuditUsername = row["AuditUsername"].ToString(),
                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                    AuditActivity = row["AuditActivity"].ToString()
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

        return Ok(res);
    }
    [HttpGet("GetDetailDataToko/{idHeaderDataToko}")]
    public async Task<IActionResult> GetDetailDataToko(int idHeaderDataToko)
    {
        ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
        DataTable dataTable = PiditiDAService.GetDetailDataToko(_conString, idHeaderDataToko);
        List<GetDetailDataToko> dataList = new List<GetDetailDataToko>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new GetDetailDataToko
                {
                    IdDetailDataToko = Convert.ToInt32(row["IdDetailDataToko"]),
                    IdHeaderDataToko = Convert.ToInt32(row["IdHeaderDataToko"]),
                    ItemNo = row["ItemNo"].ToString(),
                    Barcode = row["Barcode"].ToString(),
                    Description = row["Description"].ToString(),
                    Lottable2 = row["Lottable2"].ToString(),
                    TotalQty = Convert.ToInt32(row["TotalQty"]),
                    AuditUsername = row["AuditUsername"].ToString(),
                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                    AuditActivity = row["AuditActivity"].ToString()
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

        return Ok(res);
    }
    [HttpGet("GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}")]
    public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber(decimal itemNo, string initials, Int32 IdSite, string lotts)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDetailDataByItemNoAndWaveNumber(_conString, itemNo, initials, IdSite, lotts);
            List<DetailData> dataList = new List<DetailData>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DetailData
                    {
                        IdDetailDataDC = Convert.ToInt32(row["IdDetailDataDC"]),
                        IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
                        NoKoli = row["NoKoli"].ToString(),
                        ItemNo = row["ItemNo"].ToString(),
                        StatusName = row["StatusName"].ToString(),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        TotalQty = Convert.ToDecimal(row["TotalQty"]),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = row["AuditDateTime"] as DateTime?,
                        AuditActivity = row["AuditActivity"].ToString(),

                        Initial = row["Initial"].ToString()
                    });
                }
                return Ok(new ResultModel<List<DetailData>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<DetailData>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<DetailData>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }
    [HttpGet("GetDataByWaveNumber/{toSideId}/{initials}")]
    public async Task<IActionResult> GetDataByWaveNumber(int toSideId, string initials)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDataByWaveNumber(_conString, toSideId, initials);
            List<DataByWaveNumber> dataList = new List<DataByWaveNumber>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DataByWaveNumber
                    {
                        NoKoli = row["NoKoli"].ToString(),

                        Initial = row["Initial"].ToString(),
                        DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
                        ItemNo = row["ItemNo"].ToString(),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        UOM = row["UOM"].ToString(),
                        ToSiteName = row["ToSiteName"].ToString()
                    });
                }
                return Ok(new ResultModel<List<DataByWaveNumber>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<DataByWaveNumber>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<DataByWaveNumber>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }


    [HttpGet("GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}")]
    public async Task<IActionResult> GetDataByWaveNumbertoko(string initials, int toSideId, string noKolis)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDataByWaveNumbertoko(_conString, initials, toSideId, noKolis);
            List<WaveNumberData> dataList = new List<WaveNumberData>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new WaveNumberData
                    {
                        // Isi dengan properti yang sesuai dari row, contoh:
                        NoKoli = row["NoKoli"].ToString(),
                        Initial = row["Initial"].ToString(),
                        DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
                        ItemNo = row["ItemNo"].ToString(),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        UOM = row["UOM"].ToString()

                    });
                }

                return Ok(new ResultModel<List<WaveNumberData>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<WaveNumberData>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<WaveNumberData>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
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

    [HttpGet("GetHeaderPicklistToko/{idstatus}/{toSiteId}")]
    public async Task<IActionResult> GetHeaderPicklistToko(string idstatus, string toSiteId)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHeaderPicklistToko(idstatus, toSiteId, _conString);
            List<GetHeaderPicklistToko> dataList = new List<GetHeaderPicklistToko>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new GetHeaderPicklistToko
                    {
                        IdHeaderPicklist = Convert.ToInt32(row["IdHeaderPicklist"]),
                        IdStatus = Convert.ToInt32(row["IdStatus"]),
                        StatusName = row["StatusName"].ToString(),
                        WaveNumber = Convert.ToDecimal(row["WaveNumber"]),
                        ToSiteId = Convert.ToDecimal(row["ToSiteId"]),
                        ToSiteName = row["ToSiteName"].ToString(),
                        DepartureSite = Convert.ToDecimal(row["DepartureSite"]),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = Convert.ToString(row["AuditActivity"])[0],
                        Initial = row["Initial"].ToString(),
                    });
                }
                return Ok(new ResultModel<List<GetHeaderPicklistToko>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<GetHeaderPicklistToko>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<GetHeaderPicklistToko>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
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

    [HttpGet("GetInitialByIdHeaderPicklist/{initial}/{toSideId}")]
    public async Task<IActionResult> GetInitialByIdHeaderPicklist(string initial, int toSideId)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetInitialByIdHeaderPicklist(_conString, initial, toSideId);
            List<HeaderPicklistModel> dataList = new List<HeaderPicklistModel>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new HeaderPicklistModel
                    {


                        Initial = row["Initial"].ToString(),
                        WaveNumber = row["WaveNumber"].ToString(),
                        ToSiteName = row["ToSiteName"].ToString(),
                    });
                }
                return Ok(new ResultModel<List<HeaderPicklistModel>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<HeaderPicklistModel>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<HeaderPicklistModel>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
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
    [HttpGet("GetHistoryEditPicklistByDetailId/{idDetailPicklist}")]
    public async Task<IActionResult> GetHistoryEditPicklistByDetailId(int idDetailPicklist)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHistoryEditPicklistByDetailId(_conString, idDetailPicklist);
            List<HistoryEditPicklistModel> dataList = new List<HistoryEditPicklistModel>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new HistoryEditPicklistModel
                    {
                        IdHistoryEditPicklist = Convert.ToInt32(row["IdHistoryEditPicklist"]),
                        IdDetailPicklist = row.IsNull("IdDetailPicklist") ? (int?)null : Convert.ToInt32(row["IdDetailPicklist"]),
                        QtyOld = row["QtyOld"].ToString(),
                        QtyNew = row["QtyNew"].ToString(),
                        Reason = row["Reason"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = row.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = row.IsNull("AuditActivity") ? (char?)null : Convert.ToString(row["AuditActivity"])[0]
                    });
                }
                return Ok(new ResultModel<List<HistoryEditPicklistModel>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<HistoryEditPicklistModel>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<HistoryEditPicklistModel>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }

    [HttpGet("GetHistoryRejectPicklistByDetailId/{idDetailPicklist}")]
    public async Task<IActionResult> GetHistoryRejectPicklistByDetailId(int idDetailPicklist)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHistoryRejectPicklistByDetailId(_conString, idDetailPicklist);
            List<HistoryRejectPicklistModel> dataList = new List<HistoryRejectPicklistModel>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new HistoryRejectPicklistModel
                    {
                        IdHistoryRejectDetailPicklist = Convert.ToInt32(row["IdHistoryRejectDetailPicklist"]),
                        IdDetailPicklist = row.IsNull("IdDetailPicklist") ? (int?)null : Convert.ToInt32(row["IdDetailPicklist"]),
                        Reason = row["Reason"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = row.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = row.IsNull("AuditActivity") ? (char?)null : Convert.ToString(row["AuditActivity"])[0]
                    });
                }
                return Ok(new ResultModel<List<HistoryRejectPicklistModel>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<HistoryRejectPicklistModel>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<HistoryRejectPicklistModel>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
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

    [HttpGet("GetDataNoKoli/{initials}/{toSideId}")]
    public async Task<IActionResult> GetDataNoKoli(string initials, Int32 toSideId)
    {
        ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();
        try
        {
            DataTable dataTable = PiditiDAService.GetDataNoKoli(_conString, initials, toSideId);
            List<DataNoKoli> dataList = new List<DataNoKoli>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DataNoKoli
                    {
                        NoKoli = row["NoKoli"].ToString()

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

    [HttpGet("GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}")]
    public async Task<IActionResult> GetDataByInitialAndItemNo(string initials, string itemNo, string tosideid, string lottaw)
    {
        ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
        try
        {
            DataTable dataTable = PiditiDAService.GetDataByInitialAndItemNo(_conString, initials, itemNo, tosideid, lottaw);
            List<DataByInitialAndItemNo> dataList = new List<DataByInitialAndItemNo>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DataByInitialAndItemNo
                    {
                        IdHeaderDataToko = Convert.ToInt32(row["IdHeaderDataToko"]),
                        IdDetailDataToko = Convert.ToInt32(row["IdDetailDataToko"]),
                        Initial = row["Initial"].ToString(),

                        ItemNo = row["ItemNo"].ToString(),
                        StatusName = row["StatusName"].ToString(),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        TotalQty = Convert.ToDecimal(row["TotalQty"]),
                        tanggalkadaluarsa = row["tanggalkadaluarsa"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = row["AuditActivity"].ToString()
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

    [HttpGet("GetHeaderPicklistPercentage/{departureSite}")]
    public async Task<IActionResult> GetHeaderPicklistPercentage(decimal departureSite)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHeaderPicklistPercentage(_conString, departureSite);



            List<HeaderPicklistPercentage> dataList = new List<HeaderPicklistPercentage>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new HeaderPicklistPercentage
                    {
                        TotalRecords = Convert.ToInt32(row["TotalRecords"]),
                        Status3Count = Convert.ToInt32(row["Status3Count"]),
                        Status3Percentage = Convert.ToInt32(row["Status3Percentage"])
                    });
                }
                return Ok(new ResultModel<List<HeaderPicklistPercentage>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<HeaderPicklistPercentage>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<HeaderPicklistPercentage>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }

    [HttpGet("GetDataSJKoli/{initials}/{departurSite}")]
    public async Task<IActionResult> GetDataSJKoli(string initials, int departurSite)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDataSJKoli(_conString, initials, departurSite);
            List<KoliData> dataList = new List<KoliData>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new KoliData
                    {
                        NoKoli = row["NoKoli"].ToString(),
                        Initial = row["Initial"].ToString(),
                        ToSiteName = row["ToSiteName"].ToString(),
                        WaveNumber = row["WaveNumber"].ToString(),


                    });
                }
                return Ok(new ResultModel<List<KoliData>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<KoliData>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<KoliData>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }

    [HttpGet("GetHistoryInitialWithStatus/{initial}")]
    public async Task<IActionResult> GetHistoryInitialWithStatus(string initial)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetHistoryInitialWithStatus(_conString, initial);
            List<HistoryInitialWithStatus> dataList = new List<HistoryInitialWithStatus>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new HistoryInitialWithStatus
                    {
                        IdHistoryWave = Convert.ToInt32(row["IdHistoryWave"]),
                        IdStatus = Convert.ToInt32(row["IdStatus"]),
                        StatusName = row["StatusName"].ToString(),
                        Initial = row["Initial"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = Convert.ToString(row["AuditActivity"])[0]


                    });
                }
                return Ok(new ResultModel<List<HistoryInitialWithStatus>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<HistoryInitialWithStatus>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<HistoryInitialWithStatus>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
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

    [HttpGet("GetItemByItemNoMasterItem/{itemNo}")]
    public async Task<IActionResult> GetItemByItemNoMasterItem(string itemNo)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetItemByItemNoMasterItem(_conString, itemNo);
            List<Item> dataList = new List<Item>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new Item
                    {
                        IdItem = Convert.ToInt32(row["IdItem"]),
                        ItemNo = row["ItemNo"].ToString(),
                        ItemName = row["ItemName"].ToString(),
                        Barcode = row["Barcode"].ToString(),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = row.IsNull("AuditDateTime") ? (DateTime?)null : Convert.ToDateTime(row["AuditDateTime"]),
                        AuditActivity = row.IsNull("AuditActivity") ? (char?)null : Convert.ToChar(row["AuditActivity"])


                    });
                }
                return Ok(new ResultModel<List<Item>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<Item>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<Item>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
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
    [HttpGet("GetDataByNoKoli/{noKoli}")]
    public async Task<IActionResult> GetDataByNoKoli(string noKoli)
    {
        ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
        DataTable dataTable = PiditiDAService.GetDataByNoKoli(_conString, noKoli);
        List<NoKoliData> dataList = new List<NoKoliData>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new NoKoliData
                {
                    ItemNo = row["ItemNo"].ToString(),
                    Description = row["Description"].ToString(),
                    Lottable2 = row["Lottable2"].ToString(),
                    UOM = row["UOM"].ToString(),
                    Comment = row["Comment"].ToString(),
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

        return Ok(res);
    }
    [HttpGet("GetHistoryInitialWithStatusDownload/{initial}")]
    public async Task<IActionResult> GetHistoryInitialWithStatusDownload(string initial)
    {
        ResultModel<List<HistoryInitialWithStatusDownload>> res = new ResultModel<List<HistoryInitialWithStatusDownload>>();
        DataTable dataTable = PiditiDAService.GetHistoryInitialWithStatusDownload(_conString, initial);
        List<HistoryInitialWithStatusDownload> dataList = new List<HistoryInitialWithStatusDownload>();

        if (dataTable.Rows.Count > 0)
        {
            foreach (DataRow row in dataTable.Rows)
            {
                dataList.Add(new HistoryInitialWithStatusDownload
                {
                    IdHistoryWave = Convert.ToInt32(row["IdHistoryWave"]),
                    IdStatus = Convert.ToInt32(row["IdStatus"]),
                    StatusName = row["StatusName"].ToString(),
                    Initial = row["Initial"].ToString(),
                    AuditUsername = row["AuditUsername"].ToString(),
                    AuditDateTime = Convert.ToDateTime(row["AuditDateTime"]),
                    AuditActivity = Convert.ToString(row["AuditActivity"])[0]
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

        return Ok(res);
    }

    [HttpGet("GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottable2}")]
    public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC(decimal itemNo, string initials, Int32 IdSite, string lottable2)
    {
        try
        {
            DataTable dataTable = PiditiDAService.GetDetailDataByItemNoAndWaveNumberDC(_conString, itemNo, initials, IdSite, lottable2);
            List<DetailData> dataList = new List<DetailData>();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    dataList.Add(new DetailData
                    {
                        IdDetailDataDC = Convert.ToInt32(row["IdDetailDataDC"]),
                        IdHeaderDataDc = Convert.ToInt32(row["IdHeaderDataDc"]),
                        NoKoli = row["NoKoli"].ToString(),
                        ItemNo = row["ItemNo"].ToString(),
                        StatusName = row["StatusName"].ToString(),
                        Description = row["Description"].ToString(),
                        Lottable2 = row["Lottable2"].ToString(),
                        TotalQty = Convert.ToDecimal(row["TotalQty"]),
                        AuditUsername = row["AuditUsername"].ToString(),
                        AuditDateTime = row["AuditDateTime"] as DateTime?,
                        AuditActivity = row["AuditActivity"].ToString(),

                        Initial = row["Initial"].ToString()
                    });
                }
                return Ok(new ResultModel<List<DetailData>> { Data = dataList, isSuccess = true, ErrorCode = "00", ErrorMessage = "" });
            }
            else
            {
                return Ok(new ResultModel<List<DetailData>> { Data = null, isSuccess = true, ErrorCode = "01", ErrorMessage = "Fetch Empty" });
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new ResultModel<List<DetailData>> { Data = null, isSuccess = false, ErrorCode = "99", ErrorMessage = ex.Message });
        }
    }
}
