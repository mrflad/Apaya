using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCBR.Models; 
using SCBR.Services;
using SCBR.Models.Piditi;
using SCBR.Models.Stream;
//using Newtonsoft.Json;
//using Microsoft.Data.SqlClient;
using System.Data;
using SCBR.Models.DbModel;
using SupplyChainApplication.Shared.MainModel.Piditi;


namespace SCBR.Controllers
{
    [Route("api/PiditiBR")]
    [ApiController]
    public class SCPiditiController : Controller
    {
        private readonly HttpClient _http;
        PiditiBRService PiditiBRService = new PiditiBRService();
        private string PathFolder;
        private int _Days = 0;

        public SCPiditiController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:PurchaseImport:UploadImportPath");
            _Days = config.GetValue<int>("tanggalreport:daysreportingtanggal");
        }

        [HttpPost("GetHeaderPicklist")]
        public async Task<IActionResult> GetHeaderPicklist(QueryModel<GetHeaderPicklistModel> data)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiDA/GetHeaderPicklist", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;


                    foreach (var item in respBody.Data)
                    {
                        item.days = _Days;
                    }

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiDA/GetHeaderPicklistALL", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("GetHeaderPicklistToko")]
        public async Task<IActionResult> GetHeaderPicklistToko(QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiDA/GetHeaderPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        private DataTable ConvertToDataTableToko(List<ReconciledTokoHeader> data)
        {
            DataTable dataTable = new DataTable();
            // Menambahkan kolom ke DataTable berdasarkan model ReconciledDC
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("InternalShipmentNumber", typeof(string));
            dataTable.Columns.Add("OriginalTotalQtyPicklist", typeof(int));
            dataTable.Columns.Add("AdjustedQtyPicklist", typeof(int));
            dataTable.Columns.Add("Diferent", typeof(int));
            dataTable.Columns.Add("Lottable2", typeof(string));

            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(item.WaveNumber, item.ItemNo, item.Description, item.InternalShipmentNumber, item.OriginalTotalQtyPicklist, item.AdjustedQtyPicklist, item.Diferent, item.Lottable2);
            }

            return dataTable;
        }


        //[HttpGet("GetDetailPicklist/{idHeaderPicklist}")]
        //public async Task<IActionResult> GetDetailPicklist(int idHeaderPicklist)
        //{
        //    ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/PiditiDA/GetDetailPicklist/{idHeaderPicklist}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetHeaderDataDC/{departureSite}")]
        //public async Task<IActionResult> GetHeaderDataDC(decimal departureSite)
        //{
        //    ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiDA/GetHeaderDataDC/{departureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        //[HttpGet("GetDetailDataDC/{idHeaderDataDc}")]
        //public async Task<IActionResult> GetDetailDataDC(int idHeaderDataDc)
        //{
        //    ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiDA/GetDetailDataDC/{idHeaderDataDc}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("GetReconciledDC")]
        public async Task<IActionResult> GetReconciledDC(QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiDA/GetReconciledDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledDC>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.ExportProgress(ConvertToDataTable(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        private DataTable ConvertToDataTable(List<ReconciledDC> data)
        {
            DataTable dataTable = new DataTable();
            // Menambahkan kolom ke DataTable berdasarkan model ReconciledDC
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("ShipmentId", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("InternalShipmentNumber", typeof(string));
            dataTable.Columns.Add("OriginalTotalQtyPicklist", typeof(int));
            dataTable.Columns.Add("AdjustedQtyPicklist", typeof(int));
            dataTable.Columns.Add("Diferent", typeof(int));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("NoContainer", typeof(string));
            dataTable.Columns.Add("NoContainerExcISN", typeof(string));
            dataTable.Columns.Add("StatusScaleDC", typeof(string));

            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(item.WaveNumber, item.ShipmentId, item.ItemNo, item.Description, item.InternalShipmentNumber, item.OriginalTotalQtyPicklist, item.AdjustedQtyPicklist, item.Diferent, item.Lottable2, item.NoContainer, item.NoContainerExcISN, item.StatusScaleDC);
            }

            return dataTable;
        }

        [HttpPost("GetInitialByIdHeaderPicklist")]
        public async Task<IActionResult> GetInitialByIdHeaderPicklist(QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiDA/GetInitialByIdHeaderPicklist", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HeaderPicklistModel>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.CreateQRInitialWavenumber(ConvertToDataTablesss(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        //private DataTable ConvertToDataTablesss(List<HeaderPicklistModel> data)
        //{
        //    try
        //    {
        //        DataTable dataTable = new DataTable();
        //        dataTable.Columns.Add("Initial", typeof(string));
        //        dataTable.Columns.Add("WaveNumber", typeof(string));


        //        foreach (HeaderPicklistModel item in data)
        //        {
        //            dataTable.Rows.Add(item.Initial.ToString());
        //            dataTable.Rows.Add(item.WaveNumber.ToString());

        //        }

        //        return dataTable;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }

        //}


        private DataTable ConvertToDataTablesss(List<HeaderPicklistModel> data)
        {
            DataTable dataTable = new DataTable();
           

            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("ToSiteName", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.Initial, item.WaveNumber, item.ToSiteName);
            }

            return dataTable;
        }


        [HttpPost("GetDataByWaveNumber")]
        public async Task<IActionResult> GetDataByWaveNumber(QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiDA/GetDataByWaveNumber", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataByWaveNumber>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.KertasKoliToPdf(ConvertToDataTables(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        private DataTable ConvertToDataTables(List<DataByWaveNumber> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("NoKoli", typeof(string));
          
            dataTable.Columns.Add("DepartureSite", typeof(decimal));
            dataTable.Columns.Add("ItemNo", typeof(decimal));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("UOM", typeof(string));
            dataTable.Columns.Add("ToSiteName", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.NoKoli, item.DepartureSite, item.ItemNo, item.Description, item.Lottable2,item.UOM, item.ToSiteName, item.Initial);
            }

            return dataTable;
        }


        [HttpPost("GetDataByWaveNumbertoko")]
        public async Task<IActionResult> GetDataByWaveNumbertoko(QueryModel<KoliDataTokoModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataTokoModel>>($"api/PiditiDA/GetDataByWaveNumbertoko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<WaveNumberData>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.KertasKoliToPdfToko(ConvertToDataTablesssss(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        private DataTable ConvertToDataTablesssss(List<WaveNumberData> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("NoKoli", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("DepartureSite", typeof(decimal));
            dataTable.Columns.Add("ItemNo", typeof(decimal));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("UOM", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.NoKoli, item.Initial, item.DepartureSite, item.ItemNo, item.Description, item.Lottable2, item.UOM);
            }

            return dataTable;
        }

        [HttpPost("GetReconciledDCHeader")]
        public async Task<IActionResult> GetReconciledDCHeader(QueryModel<ReconciledDCGet> data)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiDA/GetReconciledDCHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledDC>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    bool isBalanced = PiditiBRService.CalculateBalance(ConvertToDataTable(res.Data));

                    foreach (var item in respBody.Data)
                    {
                        item.IsBalanced = isBalanced;
                    }

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledTokoGet>>($"api/PiditiDA/GetReconciledTokoHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    bool isBalanced = PiditiBRService.CalculateBalanceToko(ConvertToDataTableToko(res.Data));

                    foreach (var item in respBody.Data)
                    {
                        item.IsBalanced = isBalanced;
                    }

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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



        //[HttpGet("GetHeaderDataToko/{departureSite}")]
        //public async Task<IActionResult> GetHeaderDataToko(decimal departureSite)
        //{
        //    ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiDA/GetHeaderDataToko/{departureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        //TES
        [HttpPost("GetDetailDataByItemNoAndWaveNumber")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber(QueryModel<DetailDataDataDC> data)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiDA/GetDetailDataByItemNoAndWaveNumber", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        //[HttpGet("GetDetailDataToko/{idHeaderDataToko}")]
        //public async Task<IActionResult> GetDetailDataToko(int idHeaderDataToko)
        //{
        //    ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiDA/GetDetailDataToko/{idHeaderDataToko}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("GetItemDetailsByBarcode")]
        public async Task<IActionResult> GetItemDetailsByBarcode(QueryModel<ItemDetailsModel> data)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiDA/GetItemDetailsByBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetails>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        //    IActionResult actionResult;
        //    //PiditiBRService brService = new PiditiBRService(); // Membuat instansi service

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiDA/GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}");

        //        if (result.isSuccess)
        //        {
        //            // Loop through each item and assign NoKoli
        //            //foreach (var item in result.Data)
        //            //{
        //            //	item.NoKoli = brService.GenerateNoKoli(IdSite); // Gunakan instansi service
        //            //}

        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}


        [HttpPost("GetItemDetailsByBarcodess")]
        public async Task<IActionResult> GetItemDetailsByBarcodess(QueryModel<NokoliModel> data)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
            IActionResult actionResult = null;
            PiditiBRService brService = new PiditiBRService();
            string a = PiditiBRService.GenerateNoKoli(data.locationid);
            try
            {
               
                

               

                if (!a.Equals(string.Empty))
                {
                    res.Data = new List<ItemDetails>();
                    res.Data.Add(new ItemDetails()
                    {
                        NoKoli = a
                    });

                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = false;
                    res.ErrorCode = "99";
                    res.ErrorMessage = "gagal";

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

        [HttpPost("GetItemDetailsToko")]
        public async Task<IActionResult> GetItemDetailsToko(QueryModel<ItemDetailsTokoModel> data)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsTokoModel>>($"api/PiditiDA/GetItemDetailsToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetailsToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiDA/GetItemDetailsTokoLott/{barcode}/{noKoli}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("InsertHeaderAndDetailPicklist")]
        public async Task<IActionResult> InsertHeaderAndDetailPicklist(QueryModel<HeaderDetailPicklistModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>($"api/PiditiDA/InsertHeaderAndDetailPicklist", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
        [HttpPost("InsertHeaderAndDetailDataDC")]
        public async Task<IActionResult> InsertHeaderAndDetailDataDC(QueryModel<HeaderDetailDataDCModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataDCModel>>($"api/PiditiDA/InsertHeaderAndDetailDataDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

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
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDCStatusUpdateModel>>($"api/PiditiDA/UpdateDetailDataDCStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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


        [HttpPost("UpdateRejectDetailDataTokoStatus")]
        public async Task<IActionResult> UpdateRejectDetailDataTokoStatus(QueryModel<UpdateRejectDetailDataTokoStatus> data)
        {
            ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateRejectDetailDataTokoStatus>>($"api/PiditiDA/UpdateRejectDetailDataTokoStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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



        [HttpPost("UpdateDetailDataPicklistStatus")]
        public async Task<IActionResult> UpdateDetailDataPicklistStatus(QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>($"api/PiditiDA/UpdateDetailDataPicklistStatus", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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


        [HttpPost("UpdateDetailDataPicklistStatusToko")]
        public async Task<IActionResult> UpdateDetailDataPicklistStatusToko(QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>($"api/PiditiDA/UpdateDetailDataPicklistStatusToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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


        [HttpGet("GenerateInitial")]
        public async Task<IActionResult> GenerateInitial()
        {
            ResultModel<InitialModel> res = new ResultModel<InitialModel>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<InitialModel>>($"api/PiditiDA/GenerateInitial/");

                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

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
        [HttpPost("UpdateAndLogDetailPicklistTotalQty")]
        public async Task<IActionResult> UpdateAndLogDetailPicklistTotalQty(QueryModel<PicklistDetailUpdateModel> File)
        {
            ResultModel<QueryModel<PicklistDetailUpdateModel>> res = new ResultModel<QueryModel<PicklistDetailUpdateModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<PicklistDetailUpdateModel>>($"api/PiditiDA/UpdateAndLogDetailPicklistTotalQty", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistDetailUpdateModel>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("GetHistoryEditPicklistByDetailId")]
        public async Task<IActionResult> GetHistoryEditPicklistByDetailId(QueryModel<ReconciledDCModel> data)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiDA/GetHistoryEditPicklistByDetailId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiDA/GetHistoryRejectPicklistByDetailId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> UpdatePicklistStatus(QueryModel<AllUpdateModelcs> File)
        {
            ResultModel<QueryModel<AllUpdateModelcs>> res = new ResultModel<QueryModel<AllUpdateModelcs>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AllUpdateModelcs>>($"api/PiditiDA/UpdatePicklistStatus", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllUpdateModelcs>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("UpdateApprovedStatus")]
        public async Task<IActionResult> UpdateApprovedStatus(QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
            IActionResult actionResult = null;

            try
            {

                var updateModelGetHeaderPicklist = new ReconciledDCGet
                {

                    Initial = File.Data.Initial


                };


                QueryModel<ReconciledDCGet> acong = new QueryModel<ReconciledDCGet>();
                acong = new QueryModel<ReconciledDCGet>();
                acong.Data = new ReconciledDCGet();
                acong.Data = updateModelGetHeaderPicklist;
                acong.locationid = Convert.ToInt32(File.locationid);






                var resultRecon = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiDA/GetReconciledDCHeader", acong);
                var resulthasil = await resultRecon.Content.ReadFromJsonAsync<ResultModel<List<ReconciledDC>>>();

                //var resultRecon = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiDA/GetReconciledDCHeader/{File.locationid}/{File.Data.Initial}");

                if (resulthasil.isSuccess && resulthasil.Data != null)
                {
                    bool isBalanced = PiditiBRService.CalculateBalance(ConvertToDataTable(resulthasil.Data));

                    if (isBalanced == true)
                    {
                        var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>($"api/PiditiDA/UpdateApprovedStatus", File);

                        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();
                        res.Data = respBody.Data;
                        res.isSuccess = respBody.isSuccess;
                        res.ErrorCode = respBody.ErrorCode;
                        res.ErrorMessage = respBody.ErrorMessage;

                        actionResult = Ok(res);
                    }
                    else
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "01";
                        res.ErrorMessage = "Data Belum Selesai";

                        actionResult = Ok(res);
                    }
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("UpdateApprovedStatusToko")]
        public async Task<IActionResult> UpdateApprovedStatusToko(QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>($"api/PiditiDA/UpdateApprovedStatusToko", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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


       
        [HttpPost("InsertHeaderAndDetailDataToko")]
        public async Task<IActionResult> InsertHeaderAndDetailDataToko(QueryModel<HeaderDetailDataTokoModelInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataTokoModelInsert>>($"api/PiditiDA/InsertHeaderAndDetailDataToko", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }


        [HttpPost("GetDataByInitialAndItemNo")]
        public async Task<IActionResult> GetDataByInitialAndItemNo(QueryModel<DataByInitialAndItemNoModel> data)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataByInitialAndItemNoModel>>($"api/PiditiDA/GetDataByInitialAndItemNo", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertHeaderAndDetailPicklistTambahan(QueryModel<HeaderDetailPicklistModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>($"api/PiditiDA/InsertHeaderAndDetailPicklistTambahan", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }




        [HttpPost("GetDataSJKoli")]
        public async Task<IActionResult> GetDataSJKoli(QueryModel<KoliDataModel> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiDA/GetDataSJKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<KoliData>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.ReportSuratJalanKoli(ConvertToDataTablesSJ(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        private DataTable ConvertToDataTablesSJ(List<KoliData> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("NoKoli", typeof(string));
            dataTable.Columns.Add("ToSiteName", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("TotalQty", typeof(string));
            dataTable.Columns.Add("TotalTR", typeof(string));


            foreach (var item in data)
            {
                dataTable.Rows.Add(item.NoKoli, item.ToSiteName, item.Initial, item.WaveNumber, item.TotalQty.ToString(), item.TotalTR.ToString());
            }

            return dataTable;
        }


        [HttpPost("GetHistoryInitialWithStatus")]
        public async Task<IActionResult> GetHistoryInitialWithStatus(QueryModel<KoliDataModel> data)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiDA/GetHistoryInitialWithStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertMasterItem(QueryModel<MasterItemModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<MasterItemModel>>($"api/PiditiDA/InsertMasterItem", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        [HttpPost("GetItemByItemNoMasterItem")]
        public async Task<IActionResult> GetItemByItemNoMasterItem(QueryModel<ItemModel> data)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemModel>>($"api/PiditiDA/GetItemByItemNoMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<Item>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiDA/GetDetailDataDCScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataScale>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("InsertDataRekonsileDCScale")]
        public async Task<IActionResult> InsertDataRekonsileDCScale(QueryModel<DataScale> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiDA/InsertDataRekonsileDCScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("UpdateDetailDataDCScale")]
        public async Task<IActionResult> UpdateDetailDataDCScale(QueryModel<List<DataScale>> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>($"api/PiditiDA/UpdateDetailDataDCScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("UpdateInternalShimpentScale")]
        public async Task<IActionResult> UpdateInternalShimpentScale(QueryModel<DataScale> Data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>($"api/PiditiDA/UpdateInternalShimpentScale", Data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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


        [HttpPost("UpdateItemName")]
        public async Task<IActionResult> UpdateItemName(QueryModel<EditItemName> data)
        {
            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>($"api/PiditiDA/UpdateItemName", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<EditItemName>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("GetDataByNoKoli")]
        public async Task<IActionResult> GetDataByNoKoli(QueryModel<NoKoliDataModel> data)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoKoliDataModel>>($"api/PiditiDA/GetDataByNoKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoKoliData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiDA/GetHistoryInitialWithStatusDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryInitialWithStatusDownload>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.DownloadHistoryInitial(ConvertToDataTable(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        private DataTable ConvertToDataTable(List<HistoryInitialWithStatusDownload> data)
        {
            DataTable dataTable = new DataTable();


            dataTable.Columns.Add("StatusName", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("AuditUsername", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));


            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(item.StatusName, item.Initial, item.AuditUsername, item.AuditDateTime);
            }

            return dataTable;
        }

        [HttpPost("GetDetailDataByItemNoAndWaveNumberDC")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC(QueryModel<DetailDataDataDC> data)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiDA/GetDetailDataByItemNoAndWaveNumberDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiDA/GetWavenumberDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetWavenumberDC>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
                var result = await _http.PostAsJsonAsync<QueryModel<RejectWaveNumberDCModel>>($"api/PiditiDA/RejectWaveNumberDCALL", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectWaveNumberDCModel>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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


        [HttpPost("GetDataSugestBarangRusakToko")]
        public async Task<IActionResult> GetDataSugestBarangRusakToko(QueryModel<DataByBarangRusakTokoSuggest> data)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoSuggest>>($"api/PiditiDA/GetDataSugestBarangRusakToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SugestBarangRusakToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertSugestBarangRusakToko(QueryModel<HeaderDetailSuggestBarangRusakInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsert>>($"api/PiditiDA/InsertSugestBarangRusakToko", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
       
        [HttpPost("GetHeaderBarangBermasalahDC")]
        public async Task<IActionResult> GetHeaderBarangBermasalahDC(QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiDA/GetHeaderBarangBermasalahDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiDA/GetDetailSuggestBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiDA/GetDetailSuggestBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBADownload>>($"api/PiditiDA/GetDetailSuggestBarangRusakDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.GetDetailSuggestBarangRusakDownloadPDF(ConvertToDataTablesGetDetailSuggestBarangRusakDownload(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        private DataTable ConvertToDataTablesGetDetailSuggestBarangRusakDownload(List<ADetailSuggestBarangRusak> data)
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("NomorBA", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("ShipmentId", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("TotalQty", typeof(int));
            dataTable.Columns.Add("KeteranganBarang", typeof(string));
            dataTable.Columns.Add("Decision", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));


            foreach (var itemssss in data)
            {
                dataTable.Rows.Add(itemssss.NomorBA, itemssss.Initial, itemssss.ShipmentId, itemssss.ItemNo, itemssss.Description, itemssss.TotalQty, itemssss.KeteranganBarang, itemssss.Decision, itemssss.AuditDateTime);
            }

            return dataTable;
        }
        [HttpPost("InsertBarangRusakToko")]
        public async Task<IActionResult> InsertBarangRusakToko(QueryModel<HeaderDetailBarangRusakTokoInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailBarangRusakTokoInsert>>($"api/PiditiDA/InsertBarangRusakToko", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
        [HttpPost("SugestBarangRusakTokoPerItem")]
        public async Task<IActionResult> SugestBarangRusakTokoPerItem(QueryModel<DataByBarangRusakTokoPeritem> data)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoPeritem>>($"api/PiditiDA/SugestBarangRusakTokoPerItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SugestBarangRusakToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> UpdateReadBarangRusakDC(QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>($"api/PiditiDA/UpdateReadBarangRusakDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("GetDataByBarcode")]
        public async Task<IActionResult> GetDataByBarcode(QueryModel<AddOnModelInsert> data)
        {
            ResultModel<List<AddOn>> res = new ResultModel<List<AddOn>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AddOnModelInsert>>($"api/PiditiDA/GetDataByBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AddOn>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertHeaderAndDetailDataTokoPicklistTampungan(QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan>>($"api/PiditiDA/InsertHeaderAndDetailDataTokoPicklistTampungan", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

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
                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>($"api/PiditiDA/UpdateShipmentIDToko", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<EditItemName>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("SendDataTR")]
        public async Task<IActionResult> SendDataTR(QueryModel<AllHeaderDetailTrackingSendTR> file)
        {
            IActionResult actionResult;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                // Panggil API DA untuk menyimpan data
                var result = await _http.PostAsJsonAsync<QueryModel<AllHeaderDetailTrackingSendTR>>("api/PiditiDA/SendDataTR", file);

                // Baca respon dari DA API
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                if (respBody != null)
                {
                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.isSuccess = false;
                    res.ErrorCode = "03";
                    res.ErrorMessage = "Response body is null.";
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                // Tangani error
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = StatusCode(500, res);
            }

            return actionResult;
        }

        [HttpPost("InsertTrackingUser")]
        public async Task<IActionResult> InsertTrackingUser(QueryModel<HeaderDetaiTrackingUserInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetaiTrackingUserInsert>>($"api/PiditiDA/InsertTrackingUser", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        [HttpPost("GetDetailTrackingUser")]
        public async Task<IActionResult> GetDetailTrackingUser(QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiDA/GetDetailTrackingUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailDataBarsakToko>>>($"api/PiditiDA/GetDetailDataBarsakToko/{tosideid}/{initials}/{itemNo}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}
        [HttpPost("UpdateApprovedBarangRusakDC")]
        public async Task<IActionResult> UpdateApprovedBarangRusakDC(QueryModel<ApprovedStatusDC> File)
        {
            ResultModel<QueryModel<ApprovedStatusDC>> res = new ResultModel<QueryModel<ApprovedStatusDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ApprovedStatusDC>>($"api/PiditiDA/UpdateApprovedBarangRusakDC", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ApprovedStatusDC>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("GetTotalPagesForPicklistToko")]
        public async Task<IActionResult> GetTotalPagesForPicklistToko(QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiDA/GetTotalPagesForPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiDA/GetTotalPagesForPicklistTokoSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiDA/GetHeaderPicklistTokoSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<NoBaModel>>($"api/PiditiDA/GetItemDetailsByNoBANya", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemNoBA>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiDA/GetTotalPagesForSuggestBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiDA/GetHeaderSuggestBarangRusakDCSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("TrackingUser")]
        public async Task<IActionResult> TrackingUser(QueryModel<GetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiDA/TrackingUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiDA/GetHeaderTrackingUserDCSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        //public async Task<IActionResult> GetTotalPagesForPicklistDC(string toSiteId, Int32 pageSize)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiDA/GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}");

        //        if (result.isSuccess && result.Data != null && result.Data.Any())
        //        {

        //            res.Data = result.Data;
        //        }
        //        else
        //        {
        //            res.Data = new List<GetTotalPagesForPicklistToko>();
        //        }

        //        res.isSuccess = result.isSuccess;
        //        res.ErrorCode = result.ErrorCode;
        //        res.ErrorMessage = result.ErrorMessage;

        //        actionResult = Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = new List<GetTotalPagesForPicklistToko>();
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        //[HttpGet("GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}")]
        //public async Task<IActionResult> GetTotalPagesForPicklistDCSearch(string toSiteId, Int32 pageSize, string initial)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiDA/GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}");

        //        if (result.isSuccess && result.Data != null && result.Data.Any())
        //        {

        //            res.Data = result.Data;
        //        }
        //        else
        //        {
        //            res.Data = new List<GetTotalPagesForPicklistToko>();
        //        }

        //        res.isSuccess = result.isSuccess;
        //        res.ErrorCode = result.ErrorCode;
        //        res.ErrorMessage = result.ErrorMessage;

        //        actionResult = Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = new List<GetTotalPagesForPicklistToko>();
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        [HttpPost("GetDetailTrackingUserDC")]
        public async Task<IActionResult> GetDetailTrackingUserDC(QueryModel<GetDetailTRDC> data)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiDA/GetDetailTrackingUserDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiDA/GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}");

        //        if (result.isSuccess && result.Data != null && result.Data.Any())
        //        {

        //            res.Data = result.Data;
        //        }
        //        else
        //        {
        //            res.Data = new List<GetTotalPagesForPicklistToko>();
        //        }

        //        res.isSuccess = result.isSuccess;
        //        res.ErrorCode = result.ErrorCode;
        //        res.ErrorMessage = result.ErrorMessage;

        //        actionResult = Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = new List<GetTotalPagesForPicklistToko>();
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        //[HttpGet("GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}")]
        //public async Task<IActionResult> GetTotalPagesForTrackingUserTokoSearch(string toSiteId, Int32 pageSize, string initial)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();
        //    IActionResult actionResult;

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiDA/GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}");

        //        if (result.isSuccess && result.Data != null && result.Data.Any())
        //        {

        //            res.Data = result.Data;
        //        }
        //        else
        //        {
        //            res.Data = new List<GetTotalPagesForPicklistToko>();
        //        }

        //        res.isSuccess = result.isSuccess;
        //        res.ErrorCode = result.ErrorCode;
        //        res.ErrorMessage = result.ErrorMessage;

        //        actionResult = Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = new List<GetTotalPagesForPicklistToko>();
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}

        [HttpPost("GetHeaderTrackingUserSearch")]
        public async Task<IActionResult> GetHeaderTrackingUserSearch(QueryModel<GetHeaderPicklistTokoModelSearch> data)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModelSearch>>($"api/PiditiDA/GetHeaderTrackingUserSearch", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiDA/GetHeaderTrackingUserDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParam>>($"api/PiditiDA/GetHeaderSuggestBarsakTokoReport", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BAReport>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.ExportBeritaAcara(ConvertToDataTableExportBeritaAcara(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        private DataTable ConvertToDataTableExportBeritaAcara(List<BAReport> data)
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("NomorBA", typeof(string));
            dataTable.Columns.Add("NoBA", typeof(string));
            dataTable.Columns.Add("ShipmentId", typeof(string));
            dataTable.Columns.Add("StatusName", typeof(string));
            dataTable.Columns.Add("OriginalTRNo", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("TotalQty", typeof(int));
            dataTable.Columns.Add("UOM", typeof(string));
            dataTable.Columns.Add("KeteranganBarang", typeof(string));
            dataTable.Columns.Add("StatusBarang", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));
            dataTable.Columns.Add("ToSiteId", typeof(string));
            dataTable.Columns.Add("Keterangan_Comment", typeof(string));

            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(
                item.Initial,
                item.WaveNumber,
                item.NomorBA,
                item.NomorBASystem,
                item.ShipmentId,
                item.StatusName,
                item.OriginalTRNo,
                item.ItemNo,
                item.Description,
                item.Lottable2,
                item.TotalQty,
                item.UOM,
                item.KeteranganBarang,
                item.StatusBarang,
                item.AuditDateTime,
                item.ToSideID,
                item.Keterangan_Comment);
            }

            return dataTable;
        }

        [HttpPost("UpdateTRStatus")]
        public async Task<IActionResult> UpdateTRStatus(QueryModel<UpdateTRTracking> File)
        {
            ResultModel<QueryModel<UpdateTRTracking>> res = new ResultModel<QueryModel<UpdateTRTracking>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<UpdateTRTracking>>($"api/PiditiDA/UpdateTRStatus", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateTRTracking>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("UpdateRejectItemBarangRusak")]
        public async Task<IActionResult> UpdateRejectItemBarangRusak(QueryModel<RejectItemSuggestBarangRusakDC> data)
        {
            ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>($"api/PiditiDA/UpdateRejectItemBarangRusak", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("GetHeaderBarangBermasalah")]
        public async Task<IActionResult> GetHeaderBarangBermasalah(QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiDA/GetHeaderBarangBermasalah", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;


                    foreach (var item in respBody.Data)
                    {
                        item.days = _Days;
                    }

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>($"api/PiditiDA/UpdateCancelAllBA", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("InsertHeaderDetailEditBarangRusak")]
        public async Task<IActionResult> InsertHeaderDetailEditBarangRusak(QueryModel<InsertHeaderEditBarangRusakModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>($"api/PiditiDA/InsertHeaderDetailEditBarangRusak", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }

        [HttpPost("GetDetailHistoryEditBarangRusak")]
        public async Task<IActionResult> GetDetailHistoryEditBarangRusak(QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiDA/GetDetailHistoryEditBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailHistoryEditBarangRusakModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiDA/SentDataRevisiBarangRusak", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<GetDetailHistoryEdit>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        [HttpPost("GetHeaderBarangBermasalahDCSummary")]
        public async Task<IActionResult> GetHeaderBarangBermasalahDCSummary(QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiDA/GetHeaderBarangBermasalahDCSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    foreach (var item in respBody.Data)
                    {
                        item.days = _Days;
                    }



                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailSuggestBarangBermasalahPerItem>>($"api/PiditiDA/CancelBarangRusakGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertEditBarangBermasalahReject(QueryModel<InsertHeaderEditBarangRusakModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>($"api/PiditiDA/InsertEditBarangBermasalahReject", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
        [HttpPost("GetDetailHistoryEditBarangRusakDC")]
        public async Task<IActionResult> GetDetailHistoryEditBarangRusakDC(QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiDA/GetDetailHistoryEditBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailHistoryEditBarangRusakModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertTransferRequestStatusDetail(QueryModel<InsertTransferRequestStatusDetail> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<InsertTransferRequestStatusDetail>>($"api/PiditiDA/InsertTransferRequestStatusDetail", File);


                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();


                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

               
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
        [HttpPost("GetTotalPagesForHeaderSuggestBarsakToko")]
        public async Task<IActionResult> GetTotalPagesForHeaderSuggestBarsakToko(QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiDA/GetTotalPagesForHeaderSuggestBarsakToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiDA/GetDetailHistoryRejectBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailRejectBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiDA/GetTotalPagesForHeaderPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiDA/GetHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiDA/GetTotalPagesForHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiDA/GetHeaderSuggestBarsakDCSummaryTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataNoKoliModel>>($"api/PiditiDA/GetDataIdApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataNoKoli>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetItemoNoAddItem>>($"api/PiditiDA/GetDataTambahItemToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PiditiAddItem>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<IActionResult> InsertAddItemBarangRusak(QueryModel<InsertAddItemBarangRusakToko> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<InsertAddItemBarangRusakToko>>($"api/PiditiDA/InsertAddItemBarangRusak", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }





        [HttpPost("GetDatCheckerDC")]
        public async Task<IActionResult> GetDatCheckerDC(QueryModel<GetDataCheckerDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiDA/GetDatCheckerDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataByCheckerDC>>>();

                if (respBody.isSuccess)
                {
                    // Optimized data conversion and writing process
                    byte[] DataStream = await PiditiBRService.GetDatCheckerDC(ConvertToDataTableDatCheckerDC(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        // Convert List to DataTable
        private DataTable ConvertToDataTableDatCheckerDC(List<DataByCheckerDC> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("DepartureSite", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("TotalQty", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));
            dataTable.Columns.Add("AuditUsername", typeof(string));
            dataTable.Columns.Add("StatusName", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.Initial, item.DepartureSite, item.ItemNo, item.Description, item.Lottable2, item.TotalQty, item.AuditDateTime, item.AuditUsername, item.StatusName);
            }

            return dataTable;
        }
        [HttpGet("GetDaysReport")]
        public async Task<IActionResult> GetDaysReport()
        {
            ResultModel<GetDaysReporting> res = new ResultModel<GetDaysReporting>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<GetDaysReporting>>($"api/PiditiDA/GetDaysReport/");

                if (result.isSuccess)
                {

                    res.Data = result.Data;
                }
                else
                {
                    res.Data = new GetDaysReporting();
                }

                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = new GetDaysReporting();
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }



        [HttpPost("CheckItemPicklist")]
        public async Task<IActionResult> CheckItemPicklist(QueryModel<CheckHeaderDetailDataDCModel> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<CheckHeaderDetailDataDCModel>>($"api/PiditiDA/CheckItemPicklist", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
        [HttpPost("GetBarangRusakReportDC")]
        public async Task<IActionResult> GetBarangRusakReportDC(QueryModel<BAReportParamDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParamDC>>($"api/PiditiDA/GetBarangRusakReportDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BAReport>>>();

                if (respBody.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.ExportBeritaAcara(ConvertToDataTableExportBeritaAcaraDC(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        private DataTable ConvertToDataTableExportBeritaAcaraDC(List<BAReport> data)
        {
            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("NomorBA", typeof(string));
            dataTable.Columns.Add("NoBA", typeof(string));
            dataTable.Columns.Add("ShipmentId", typeof(string));
            dataTable.Columns.Add("StatusName", typeof(string));
            dataTable.Columns.Add("OriginalTRNo", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("TotalQty", typeof(int));
            dataTable.Columns.Add("UOM", typeof(string));
            dataTable.Columns.Add("KeteranganBarang", typeof(string));
            dataTable.Columns.Add("StatusBarang", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));
            dataTable.Columns.Add("ToSiteId", typeof(string));
            dataTable.Columns.Add("Keterangan_Comment", typeof(string));

            // Mengisi data ke DataTable
            foreach (var item in data)
            {
                dataTable.Rows.Add(
                item.Initial,
                item.WaveNumber,
                item.NomorBA,
                item.NomorBASystem,
                item.ShipmentId,
                item.StatusName,
                item.OriginalTRNo,
                item.ItemNo,
                item.Description,
                item.Lottable2,
                item.TotalQty,
                item.UOM,
                item.KeteranganBarang,
                item.StatusBarang,
                item.AuditDateTime,
                item.ToSideID,
                item.Keterangan_Comment);

            }

            return dataTable;
        }
        [HttpPost("AGetNoBAExisting")]
        public async Task<IActionResult> AGetNoBAExisting(QueryModel<AGetNoBAExistingInsert> File)
        {
            IActionResult actionResult = null;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<AGetNoBAExistingInsert>>($"api/PiditiDA/AGetNoBAExisting", File);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = res.isSuccess;
                res.ErrorCode = res.ErrorCode;
                res.ErrorMessage = res.ErrorMessage;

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
                var result = await _http.PostAsJsonAsync<QueryModel<CancelBeritaAcara>>($"api/PiditiDA/CancelAllBA", data);

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CancelBeritaAcara>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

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
        //////////////////////////////////////// NEW ///////////////////////////////////// 
        
        [HttpPost("GetItemDetailsByInitialAddItem")]
        public async Task<IActionResult> GetItemDetailsByInitialAddItem(QueryModel<ItemDetailsModel> data)
        {
            ResultModel<List<AItemDetailsAddNoKoli>> res = new ResultModel<List<AItemDetailsAddNoKoli>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiDA/GetItemDetailsByInitialAddItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AItemDetailsAddNoKoli>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiDA/GetDataScaleDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataScaleDC>>>();

                if (respBody.isSuccess)
                {
                    // Optimized data conversion and writing process
                    byte[] DataStream = await PiditiBRService.GetDataScaleDC(ConvertToDataTableDatScaleDC(respBody.Data));
                    res.Data = DataStream;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        // Convert List to DataTable
        private DataTable ConvertToDataTableDatScaleDC(List<DataScaleDC> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("IdHeaderPiclist", typeof(string));
            dataTable.Columns.Add("IdDetailPicklist", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("WaveNumber", typeof(string));
            dataTable.Columns.Add("LineNumber", typeof(string));
            dataTable.Columns.Add("ToSiteName", typeof(string));
            dataTable.Columns.Add("ItemNo", typeof(string));
            dataTable.Columns.Add("InternalShipmentLineNumber", typeof(string));
            dataTable.Columns.Add("InternalShipmentNumber", typeof(string));
            dataTable.Columns.Add("ShipmentId", typeof(string));
            dataTable.Columns.Add("NoKoli", typeof(string));
            dataTable.Columns.Add("OriginalTotalQtyPicklist", typeof(string));
            dataTable.Columns.Add("AdjustedQtyPicklist", typeof(string));
            dataTable.Columns.Add("Diferent", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("UOM", typeof(string));
            dataTable.Columns.Add("IdStatus", typeof(string));
            dataTable.Columns.Add("StatusName", typeof(string));
            dataTable.Columns.Add("Remark", typeof(string));
            dataTable.Columns.Add("AuditUsername", typeof(string));
            dataTable.Columns.Add("AuditDateTime", typeof(string));
            dataTable.Columns.Add("AuditActivity", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.IdHeaderPiclist,
                        item.IdDetailPicklist,
                        item.Initial,
                        item.WaveNumber,
                        item.LineNumber,
                        item.ToSiteName,
                        item.ItemNo,
                        item.InternalShipmentLineNumber,
                        item.InternalShipmentNumber,
                        item.ShipmentId,
                        item.NoKoli,
                        item.OriginalTotalQtyPicklist,
                        item.AdjustedQtyPicklist,
                        item.Diferent,
                        item.Lottable2,
                        item.Description,
                        item.UOM,
                        item.IdStatus,
                        item.StatusName,
                        item.Remark,
                        item.AuditUsername,
                        item.AuditDateTime,
                        item.AuditActivity);
            }

            return dataTable;
        }

        [HttpPost("InsertValueAutoTR")]
        public async Task<IActionResult> InsertValueAutoTR(QueryModel<AllParameterInsertAutoTR> file)
        {
            IActionResult actionResult;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                // Panggil API DA untuk menyimpan data
                var result = await _http.PostAsJsonAsync<QueryModel<AllParameterInsertAutoTR>>("api/PiditiDA/InsertValueAutoTR", file);

                // Baca respon dari DA API
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                if (respBody != null)
                {
                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.isSuccess = false;
                    res.ErrorCode = "03";
                    res.ErrorMessage = "Response body is null.";
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                // Tangani error
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = StatusCode(500, res);
            }

            return actionResult;
        }


        [HttpPost("GetNoBA")]
        public async Task<IActionResult> GetNoBA(QueryModel<ANoBAParam> data)
        {
            ResultModel<List<ANoBA>> res = new ResultModel<List<ANoBA>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ANoBAParam>>($"api/PiditiDA/GetNoBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ANoBA>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            var res = new ResultModel<List<ADetailNoBA>>();
            try
            {
                var result = await _http.PostAsJsonAsync($"api/PiditiDA/GetDataDetailNoBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailNoBA>>>();

                if (respBody?.isSuccess == true && respBody.Data != null)
                {
                    // === NEW: generate BANew per 2 digit depan ItemNo ===
                    PiditiBRService.StampBANewByFirst2Digits(respBody.Data);

                    res.Data = respBody.Data;
                    res.isSuccess = true;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                    return Ok(res);
                }

                res.Data = null;
                res.isSuccess = respBody?.isSuccess ?? false;
                res.ErrorCode = respBody?.ErrorCode ?? "99";
                res.ErrorMessage = respBody?.ErrorMessage ?? "Unknown error";
                return Ok(res);
            }
            catch (System.Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }

        [HttpPost("GetDetailAutoTRItem")]
        public async Task<IActionResult> GetDetailAutoTRItem(QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<ADetailItemAutoTR>> res = new ResultModel<List<ADetailItemAutoTR>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiDA/GetDetailAutoTRItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailItemAutoTR>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("UpdatetValueAutoTR")]
        public async Task<IActionResult> UpdatetValueAutoTR(QueryModel<AllParameterInsertAutoTR> file)
        {
            IActionResult actionResult;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                // Panggil API DA untuk menyimpan data
                var result = await _http.PostAsJsonAsync<QueryModel<AllParameterInsertAutoTR>>("api/PiditiDA/UpdatetValueAutoTR", file);

                // Baca respon dari DA API
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                if (respBody != null)
                {
                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.isSuccess = false;
                    res.ErrorCode = "03";
                    res.ErrorMessage = "Response body is null.";
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                // Tangani error
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = StatusCode(500, res);
            }

            return actionResult;
        }


        //[HttpPost("InsertSugestBarangRusakTokoAutoTR")]
        //public async Task<IActionResult> InsertSugestBarangRusakTokoAutoTR(QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> File)
        //{
        //    IActionResult actionResult = null;
        //    ResultModel<List<DetailDataInsertReturn>> res = new ResultModel<List<DetailDataInsertReturn>>();
        //    try
        //    {
        //        var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>($"api/PiditiDA/InsertSugestBarangRusakTokoAutoTR", File);

        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataInsertReturn>>>();
        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

        //        actionResult = Ok(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = res.isSuccess;
        //        res.ErrorCode = res.ErrorCode;
        //        res.ErrorMessage = res.ErrorMessage;

        //        actionResult = BadRequest(res);
        //    }

        //    return actionResult;
        //}


        [HttpPost("InsertSugestBarangRusakTokoAutoTR")]
        public async Task<IActionResult> InsertSugestBarangRusakTokoAutoTR(QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> data)
        {
            var res = new ResultModel<List<DetailDataInsertReturn>>();
            try
            {
                var result = await _http.PostAsJsonAsync($"api/PiditiDA/InsertSugestBarangRusakTokoAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataInsertReturn>>>();

                if (respBody?.isSuccess == true && respBody.Data != null)
                {
                    // === NEW: generate BANew per 2 digit depan ItemNo ===
                    PiditiBRService.StampBANewByFirst2DigitsNew(respBody.Data);

                    res.Data = respBody.Data;
                    res.isSuccess = true;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                    return Ok(res);
                }

                res.Data = null;
                res.isSuccess = respBody?.isSuccess ?? false;
                res.ErrorCode = respBody?.ErrorCode ?? "99";
                res.ErrorMessage = respBody?.ErrorMessage ?? "Unknown error";
                return Ok(res);
            }
            catch (System.Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }
        [HttpPost("UpdateTrackingSendTRAuto")]
        public async Task<IActionResult> UpdateTrackingSendTRAuto(QueryModel<AllParameterInsertAutoTR> file)
        {
            IActionResult actionResult;
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                // Panggil API DA untuk menyimpan data
                var result = await _http.PostAsJsonAsync<QueryModel<AllParameterInsertAutoTR>>("api/PiditiDA/UpdateTrackingSendTRAuto", file);

                // Baca respon dari DA API
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                if (respBody != null)
                {
                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.isSuccess = false;
                    res.ErrorCode = "03";
                    res.ErrorMessage = "Response body is null.";
                    actionResult = BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                // Tangani error
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                actionResult = StatusCode(500, res);
            }

            return actionResult;
        }
        [HttpPost("GetReportSentTR")]
        public async Task<IActionResult> GetReportSentTR(QueryModel<DataSuggestBA> data)
        {
            ResultModel<List<AGetReportSentTRList>> res = new ResultModel<List<AGetReportSentTRList>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiDA/GetReportSentTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AGetReportSentTRList>>>();

                if (respBody.isSuccess)
                {

                    PiditiBRService.StampItemLotFromJsonIsiData(respBody.Data);

                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiDA/GetDetailSuggestBarangRusakAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusakAutoTR>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


