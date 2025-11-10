using Microsoft.AspNetCore.Mvc;
using SCDA.Models;
using SCDA.Models.DbModel;

using SCDA.Models.Planogram;
using SCDA.Services;
using System.Data;

namespace SCDA.Controllers
{
    [Route("api/PlanogramDA")]
    [ApiController]
    public class PlanogramController : Controller
    {
        private readonly HttpClient _http;
        private readonly string _conStringPlano;
        private readonly string _conStringPlanoPlano;
        private readonly string _RowsOfPagePlanogram;
        PlanogramService PlanogramService = new PlanogramService();
      

        public PlanogramController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conStringPlano = config.GetValue<string>("ConnectionStrings:SCDB");
            _conStringPlanoPlano = config.GetValue<string>("ConnectionStrings:SCPBI");
            _RowsOfPagePlanogram = config.GetValue<string>("Paging:RowsOfPagePlanogram");
        }


        [HttpPost("PlanogramGetData")]
        public async Task<IActionResult> PlanogramGetData(QueryModel<PlanogramData> data)
        {
            ResultModel<List<PlanogramModel>> res = new ResultModel<List<PlanogramModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<PlanogramModel> Data = new List<PlanogramModel>();

            try
            {
                HeaderData = PlanogramService.PlanogramGetData(_conStringPlanoPlano, data.Data, Convert.ToInt32(_RowsOfPagePlanogram));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        PlanogramModel tmp = new PlanogramModel();
                        tmp.PlanogramId = dt["PlanogramId"].ToString();
                        tmp.StoreId = dt["StoreId"].ToString();
                        tmp.StoreName = dt["StoreName"].ToString();
                        tmp.CategoryId = dt["CategoryId"].ToString();
                        tmp.CategoryName = dt["CategoryName"].ToString();
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.Barcode = dt["Barcode"].ToString();
                        tmp.Description = dt["Description"].ToString();
                        tmp.FileSource = dt["FileSource"].ToString();
                        tmp.PlanogramItem = dt["RepsysItem"].ToString();
                        tmp.Capacity = dt["Capacity"].ToString();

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

        [HttpPost("PlanogramGetDataTotalRow")]
        public async Task<IActionResult> PlanogramGetDataTotalRow(QueryModel<PlanogramData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = PlanogramService.PlanogramGetDataTotalRow(_conStringPlanoPlano, data.Data, Convert.ToInt32(_RowsOfPagePlanogram));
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

        [HttpPost("PlanogramRepsysGetData")]
        public async Task<IActionResult> PlanogramRepsysGetData(QueryModel<PlanogramData> data)
        {
            ResultModel<List<PlanogramModel>> res = new ResultModel<List<PlanogramModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<PlanogramModel> Data = new List<PlanogramModel>();

            try
            {
                HeaderData = PlanogramService.PlanogramRepsysGetData(_conStringPlanoPlano, data.Data, Convert.ToInt32(_RowsOfPagePlanogram));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        PlanogramModel tmp = new PlanogramModel();
                        tmp.StoreId = dt["StoreId"].ToString();
                        tmp.StoreName = dt["StoreName"].ToString();
                        tmp.CategoryId = dt["CategoryId"].ToString();
                        tmp.CategoryName = dt["CategoryName"].ToString();
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.Description = dt["Description"].ToString();
                        tmp.PlanogramItem = dt["PlanogramItem"].ToString();
                        tmp.Capacity = dt["Capacity"].ToString();
                            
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

        [HttpPost("PlanogramRepsysGetDataTotalRow")]
        public async Task<IActionResult> PlanogramRepsysGetDataTotalRow(QueryModel<PlanogramData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = PlanogramService.PlanogramRepsysGetDataTotalRow(_conStringPlanoPlano, data.Data, Convert.ToInt32(_RowsOfPagePlanogram));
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

        [HttpGet("PlanogramCount")]
        public async Task<IActionResult> PlanogramCount()
        {
            ResultModel<List<PlanogramDataCount>> res = new ResultModel<List<PlanogramDataCount>>();
            List<PlanogramDataCount> Data = new List<PlanogramDataCount>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = PlanogramService.PlanogramCount(_conStringPlanoPlano);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        PlanogramDataCount tmp = new PlanogramDataCount();

                        tmp.PlanogramTrueTotal = dt["RepsysItemTrueCount"].ToString();
                        tmp.PlanogramFalseTotal = dt["RepsysItemFalseCount"].ToString();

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

        [HttpGet("PlanogramRepsysCount")]
        public async Task<IActionResult> PlanogramRepsysCount()
        {
            ResultModel<List<PlanogramRepsysDataCount>> res = new ResultModel<List<PlanogramRepsysDataCount>>();
            List<PlanogramRepsysDataCount> Data = new List<PlanogramRepsysDataCount>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = PlanogramService.PlanogramRepsysCount(_conStringPlanoPlano);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        PlanogramRepsysDataCount tmp = new PlanogramRepsysDataCount();

                        tmp.PlanogramRepsysTrueTotal = dt["PlanogramItemTrueCount"].ToString();
                        tmp.PlanogramRepsysFalseTotal = dt["PlanogramItemFalseCount"].ToString();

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

        [HttpPost("PlanogramDownload")]
        public async Task<IActionResult> PlanogramDownload(QueryModel<PlanogramDownload> data)
        {
            var res = new ResultModel<List<PlanogramDownload>>();
            IActionResult actionResult;
            var Data = new List<PlanogramDownload>();

            try
            {
                // Ambil data.Data karena service butuh model langsung, bukan QueryModel
                DataTable HeaderData = PlanogramService.PlanogramDownload(_conStringPlanoPlano, data.Data);

                if (HeaderData.Rows.Count > 0)
                {
                    // Buat satu paket header+detail
                    var pack = new PlanogramDownload
                    {
                        PlanogramDownloadDataDetail = new List<PlanogramDownloadModel>()
                    };

                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        var tmp = new PlanogramDownloadModel
                        {
                            StoreId = dt["StoreId"]?.ToString(),
                            StoreName = dt["StoreName"]?.ToString(),
                            CategoryId = dt["CategoryId"]?.ToString(),
                            CategoryName = dt["CategoryName"]?.ToString(),
                            ItemNo = dt["ItemNo"]?.ToString(),
                            Description = dt["Description"]?.ToString(),
                            Capacity = dt["Capacity"]?.ToString(),
                            RepsysItem = dt["RepsysItem"]?.ToString()
                           
                        };

                        pack.PlanogramDownloadDataDetail.Add(tmp);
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

        [HttpPost("PlanogramRepsysDownload")]
        public async Task<IActionResult> PlanogramRepsysDownload(QueryModel<PlanogramDownload> data)
        {
            var res = new ResultModel<List<PlanogramDownload>>();
            IActionResult actionResult;
            var Data = new List<PlanogramDownload>();

            try
            {
                // Ambil data.Data karena service butuh model langsung, bukan QueryModel
                DataTable HeaderData = PlanogramService.PlanogramRepsysDownload(_conStringPlanoPlano, data.Data);

                if (HeaderData.Rows.Count > 0)
                {
                    // Buat satu paket header+detail
                    var pack = new PlanogramDownload
                    {
                        PlanogramDownloadDataDetail = new List<PlanogramDownloadModel>()
                    };

                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        var tmp = new PlanogramDownloadModel
                        {
                            StoreId = dt["StoreId"]?.ToString(),
                            StoreName = dt["StoreName"]?.ToString(),
                            CategoryId = dt["CategoryId"]?.ToString(),
                            CategoryName = dt["CategoryName"]?.ToString(),
                            ItemNo = dt["ItemNo"]?.ToString(),
                            Description = dt["Description"]?.ToString(),
                            Capacity = dt["Capacity"]?.ToString(),
                            RepsysItem = dt["PlanogramItem"]?.ToString()

                        };

                        pack.PlanogramDownloadDataDetail.Add(tmp);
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

        [HttpPost("PlanogramGetFailedFiles")]
        public async Task<IActionResult> PlanogramGetFailedFiles(QueryModel<PlanogramFailed> data)
        {
            ResultModel<List<PlanogramFailed>> res = new ResultModel<List<PlanogramFailed>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<PlanogramFailed> Data = new List<PlanogramFailed>();

            try
            {
                HeaderData = PlanogramService.PlanogramGetFailedFiles(_conStringPlanoPlano, data.Data);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        PlanogramFailed tmp = new PlanogramFailed();
                        tmp.fileURL = dt["FileUrl"].ToString();
                        tmp.errorMessage = dt["ErrorMessage"].ToString();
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