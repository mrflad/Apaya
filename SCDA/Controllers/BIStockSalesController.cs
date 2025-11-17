using Microsoft.AspNetCore.Mvc;
using SCDA.Models;
using SCDA.Models.BIStockSales;
using SCDA.Models.DbModel;
using SCDA.Services;
using System.Data;
using System.Globalization;

namespace SCDA.Controllers
{
        [Route("api/BIStockSalesDA")]
        [ApiController]
        public class BIStockSalesController : Controller
        {
            private readonly HttpClient _http;
            private readonly string _conStringBIStockSales;
            private readonly string _RowsOfPageBIStockSales;
            BIStockSalesService BIStockSalesService = new BIStockSalesService();


            public BIStockSalesController(HttpClient http, IConfiguration config)
            {
                _http = http;
                _conStringBIStockSales = config.GetValue<string>("ConnectionStrings:SCPBI");
                _RowsOfPageBIStockSales = config.GetValue<string>("Paging:RowsOfPagePlanogram");

            }


            [HttpPost("GetBIStockSalesData")]
            public async Task<IActionResult> GetBIStockSalesData(QueryModel<BIStockSalesData> data)
            {
                ResultModel<List<BIStockSalesModel>> res = new ResultModel<List<BIStockSalesModel>>();
                DataTable HeaderData = new DataTable();
                IActionResult actionResult = null;
                List<BIStockSalesModel> Data = new List<BIStockSalesModel>();

                try
                {
                    HeaderData = BIStockSalesService.GetBIStockSalesData(_conStringBIStockSales, data.Data, Convert.ToInt32(_RowsOfPageBIStockSales));
                    if (HeaderData.Rows.Count > 0)
                    {
                        foreach (DataRow dt in HeaderData.Rows)
                        {
                            static string S(object v) => v == null || v == DBNull.Value ? "" : v.ToString();

                            // if you want normalized numeric strings (dot decimal, trim trailing zeros), use this:
                            static string Snum(object v)
                            {
                                if (v == null || v == DBNull.Value) return "";
                                if (decimal.TryParse(v.ToString(), out var d))
                                    return d.ToString("0.####", CultureInfo.InvariantCulture);
                                return v.ToString();
                            }
                            var tmp = new BIStockSalesModel
                            {
                                Consignment = S(dt["Consignment"]),
                                LocationCode = S(dt["LocationCode"]),
                                LocationName = S(dt["LocationName"]),
                                CategoryDescription = S(dt["CategoryDescription"]),
                                ItemMasterBrand = S(dt["ItemMasterBrand"]),
                                ItemFunction = S(dt["ItemFunction"]),
                                ItemSubFunction = S(dt["ItemSubFunction"]),
                                ItemCode = S(dt["ItemCode"]),
                                ItemName = S(dt["ItemName"]),
                                TransactionCost = Snum(dt["TransactionCost"]),
                                QtyBaseUOM = Snum(dt["QtyBaseUOM"]),
                                StockValue = Snum(dt["StockValue"])
                            };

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

            [HttpPost("GetBIStockSalesDataTotalRow")]
            public async Task<IActionResult> GetBIStockSalesDataTotalRow(QueryModel<BIStockSalesData> data)
            {
                ResultModel<int?> res = new ResultModel<int?>();
                int ListData = 0;
                DataTable HeaderData = new DataTable();
                IActionResult actionResult = null;

                try
                {
                    HeaderData = BIStockSalesService.GetBIStockSalesDataTotalRow(_conStringBIStockSales, data.Data, Convert.ToInt32(_RowsOfPageBIStockSales));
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

            [HttpPost("BIStockSalesGetDownload")]
            public async Task<IActionResult> BIStockSalesGetDownload(QueryModel<BIStockSalesDownload> data)
            {
                var res = new ResultModel<List<BIStockSalesDownload>>();
                IActionResult actionResult;
                var Data = new List<BIStockSalesDownload>();

                try
                {
                _http.Timeout = TimeSpan.FromMilliseconds(1800000);
                // Ambil data.Data karena service butuh model langsung, bukan QueryModel
                DataTable HeaderData = BIStockSalesService.BIStockSalesGetDownload(_conStringBIStockSales, data.Data);

                    if (HeaderData.Rows.Count > 0)
                    {
                        // Buat satu paket header+detail
                        var pack = new BIStockSalesDownload
                        {
                            BIStockSalesDownloadDataDetail = new List<BIStockSalesDownloadModel>()
                        };

                        foreach (DataRow dt in HeaderData.Rows)
                        {
                            var tmp = new BIStockSalesDownloadModel
                            {
                                LocationCode = dt["LocationCode"]?.ToString(),
                                LocationName = dt["LocationName"]?.ToString(),
                                Consignment = dt["Consignment"]?.ToString(),
                                CategoryDescription = dt["CategoryDescription"]?.ToString(),
                                ItemMasterBrand = dt["ItemMasterBrand"]?.ToString(),
                                ItemFunction = dt["ItemFunction"]?.ToString(),
                                ItemSubFunction = dt["ItemSubFunction"]?.ToString(),
                                ItemCode = dt["ItemCode"]?.ToString(),
                                ItemName = dt["ItemName"]?.ToString(),
                                TransactionCost = dt["TransactionCost"]?.ToString(),
                                QtyBaseUOM = dt["QtyBaseUOM"]?.ToString(),
                                StockValue = dt["StockValue"]?.ToString()

                            };

                            pack.BIStockSalesDownloadDataDetail.Add(tmp);
                        }

                        Data.Add(pack);
                        res.Data = Data;
                        res.isSuccess = true;
                        res.ErrorCode = "00";
                        res.ErrorMessage = string.Empty;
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
        [HttpPost("BIStockSalesGetCategory")]
        public async Task<IActionResult> BIStockSalesGetCategory(QueryModel<BIStockSalesCategory> data)
        {
            ResultModel<List<BIStockSalesCategory>> res = new ResultModel<List<BIStockSalesCategory>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<BIStockSalesCategory> Data = new List<BIStockSalesCategory>();

            try
            {
                HeaderData = BIStockSalesService.BIStockSalesGetCategory(_conStringBIStockSales, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        BIStockSalesCategory tmp = new BIStockSalesCategory();
                        tmp.Category = dt["CategoryDescription"].ToString();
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
}