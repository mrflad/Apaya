using Microsoft.AspNetCore.Mvc;
using SCBR.Models;
using SCBR.Models.DbModel;
using SCBR.Models.ImportTracking;
using SCBR.Models.BIStockSales;
using SCBR.Models.Stream;
using SCBR.Services;
using System.ComponentModel;
using System.Data;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SCBR.Controllers
{
    [Route("api/BIStockSalesBR")]
    [ApiController]
    public class BIStockSalesController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;

        CrossDockService CrossDockService = new CrossDockService();
        BISTockSalesBRService BIStockSalesBRService = new BISTockSalesBRService();
        public BIStockSalesController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:BIStockSales:UploadFilePath");
        }


        [HttpPost("GetBIStockSalesData")]
        public async Task<IActionResult> GetBIStockSalesData(QueryModel<BIStockSalesData> data)
        {
            ResultModel<List<BIStockSalesModel>> res = new ResultModel<List<BIStockSalesModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesData>>($"api/BIStockSalesDA/GetBIStockSalesData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesModel>>>();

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

        [HttpPost("GetBIStockSalesDataTotalRow")]
        public async Task<IActionResult> GetBIStockSalesDataTotalRow(QueryModel<BIStockSalesData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesData>>($"api/BIStockSalesDA/GetBIStockSalesDataTotalRow", data);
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

        [HttpPost("BIStockSalesGetDownload")]
        public async Task<IActionResult> BIStockSalesGetDownload(QueryModel<BIStockSalesDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.Timeout = TimeSpan.FromMilliseconds(1800000);
                var result = await _http.PostAsJsonAsync($"api/BIStockSalesDA/BIStockSalesGetDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesDownload>>>();

                if (respBody.isSuccess && respBody.Data != null && respBody.Data.Any())
                {
                    byte[] DataStream = await BIStockSalesBRService.BIStockSalesGetDownload(ConvertToDataTableBIStockSales(respBody.Data));

                    res.Data = DataStream;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false; // ⬅ sesuai permintaan
                    res.ErrorCode = respBody?.ErrorCode;
                    res.ErrorMessage = respBody?.ErrorMessage;

                    actionResult = Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }
        private DataTable ConvertToDataTableBIStockSales(List<BIStockSalesDownload> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("LocationCode", typeof(string));
            dataTable.Columns.Add("LocationName", typeof(string));
            dataTable.Columns.Add("Consignment", typeof(string));
            dataTable.Columns.Add("CategoryDescription", typeof(string));
            dataTable.Columns.Add("ItemMasterBrand", typeof(string));
            dataTable.Columns.Add("ItemFunction", typeof(string));
            dataTable.Columns.Add("ItemSubFunction", typeof(string));
            dataTable.Columns.Add("ItemCode", typeof(string));
            dataTable.Columns.Add("ItemName", typeof(string));
            dataTable.Columns.Add("TransactionCost", typeof(string));
            dataTable.Columns.Add("QtyBaseUOM", typeof(string));
            dataTable.Columns.Add("StockValue", typeof(string));


            foreach (var item in data)
            {

                if (item?.BIStockSalesDownloadDataDetail == null || !item.BIStockSalesDownloadDataDetail.Any())
                    continue;

                foreach (var d in item.BIStockSalesDownloadDataDetail)
                {
                    if (d == null) continue;

                    dataTable.Rows.Add(
                        d.LocationCode,
                        d.LocationName,
                        d.Consignment,
                        d.CategoryDescription,
                        d.ItemMasterBrand,
                        d.ItemFunction,
                        d.ItemSubFunction,
                        d.ItemCode,
                        d.ItemName,
                        d.TransactionCost,
                        d.QtyBaseUOM,
                        d.StockValue
                    );
                }
            }

            return dataTable;
        }
        [HttpPost("BIStockSalesGetCategory")]
        public async Task<IActionResult> BIStockSalesGetCategory(QueryModel<BIStockSalesCategory> data)
        {
            ResultModel<List<BIStockSalesCategory>> res = new ResultModel<List<BIStockSalesCategory>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesCategory>>($"api/BIStockSalesDA/BIStockSalesGetCategory", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesCategory>>>();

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
