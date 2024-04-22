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


namespace SCBR.Controllers
{
    [Route("api/PiditiBR")]
    [ApiController]
    public class SCPiditiController : Controller
    {
        private readonly HttpClient _http;
        PiditiBRService PiditiBRService = new PiditiBRService();
        private string PathFolder;

        public SCPiditiController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:ImportPurchaseDA"));
            PathFolder = config.GetValue<string>("File:PurchaseImport:UploadImportPath");

        }

        [HttpGet("GetHeaderPicklist/{departureSite}")]
        public async Task<IActionResult> GetHeaderPicklist(Int32 departureSite)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>($"api/PiditiDA/GetHeaderPicklist/{departureSite}");

                if (result.isSuccess && result.Data != null && result.Data.Any())
                {
                    //foreach (var data in result.Data)
                    //{
                    //    var resultRecon = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiDA/GetReconciledDCHeader/{data.DepartureSite}/{data.Initial}");

                    //    if (resultRecon.isSuccess && resultRecon.Data != null)
                    //    {
                    //        bool isBalanced = PiditiBRService.CalculateBalance(ConvertToDataTable(resultRecon.Data));

                    //        // Update IsBalanced untuk setiap item dalam ReconciledDC
                    //        foreach (var item in result.Data)
                    //        {
                    //            if (item.Initial == data.Initial)
                    //            {
                    //                item.IsBalanced = isBalanced;
                    //            }
                    //        }
                    //    }
                    //}
                    res.Data = result.Data;
                }
                else
                {
                    res.Data = new List<GetHeaderPicklist>(); // Mengembalikan list kosong
                }

                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = new List<GetHeaderPicklist>(); // Mengembalikan list kosong
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }



        [HttpGet("GetHeaderPicklistToko/{idstatus}/{toSiteId}")]
        public async Task<IActionResult> GetHeaderPicklistToko(string idstatus, string toSiteId)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>($"api/PiditiDA/GetHeaderPicklistToko/{idstatus}/{toSiteId}");

                if (result.isSuccess && result.Data != null && result.Data.Any())
                {
                    foreach (var datatoko in result.Data)
                    {
                        var resultReconToko = await _http.GetFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>($"api/PiditiDA/GetReconciledTokoHeader/{datatoko.ToSiteId}/{datatoko.Initial}");

                        if (resultReconToko.isSuccess && resultReconToko.Data != null)
                        {
                            bool isBalanced = PiditiBRService.CalculateBalanceToko(ConvertToDataTableToko(resultReconToko.Data));

                            // Update IsBalanced untuk setiap item dalam ReconciledDC
                            foreach (var item in result.Data)
                            {
                                if (item.Initial == datatoko.Initial)
                                {
                                    item.IsBalanced = isBalanced;
                                }
                            }
                        }
                    }
                    res.Data = result.Data;
                }
                else
                {
                    res.Data = new List<GetHeaderPicklistToko>(); // Mengembalikan list kosong
                }

                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = new List<GetHeaderPicklistToko>(); // Mengembalikan list kosong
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


        [HttpGet("GetDetailPicklist/{idHeaderPicklist}")]
        public async Task<IActionResult> GetDetailPicklist(int idHeaderPicklist)
        {
            ResultModel<List<DetailPicklistModel>> res = new ResultModel<List<DetailPicklistModel>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailPicklistModel>>>($"api/PiditiDA/GetDetailPicklist/{idHeaderPicklist}");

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
        [HttpGet("GetHeaderDataDC/{departureSite}")]
        public async Task<IActionResult> GetHeaderDataDC(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiDA/GetHeaderDataDC/{departureSite}");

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
        [HttpGet("GetDetailDataDC/{idHeaderDataDc}")]
        public async Task<IActionResult> GetDetailDataDC(int idHeaderDataDc)
        {
            ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiDA/GetDetailDataDC/{idHeaderDataDc}");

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
        [HttpGet("GetReconciledDC/{departureSite}/{initials}")]
        public async Task<IActionResult> GetReconciledDC(string departureSite, string initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiDA/GetReconciledDC/{departureSite}/{initials}");

                if (result.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.ExportProgress(ConvertToDataTable(result.Data));
                    res.Data = DataStream;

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

        [HttpGet("GetInitialByIdHeaderPicklist/{initial}/{toSideId}")]
        public async Task<IActionResult> GetInitialByIdHeaderPicklist(string initial, int toSideId)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HeaderPicklistModel>>>($"api/PiditiDA/GetInitialByIdHeaderPicklist/{initial}/{toSideId}");

                if (result.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.CreateQRInitialWavenumber(ConvertToDataTablesss(result.Data));
                    res.Data = DataStream;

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


        [HttpGet("GetDataByWaveNumber/{toSideId}/{initials}")]
        public async Task<IActionResult> GetDataByWaveNumber(int toSideId, string initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataByWaveNumber>>>($"api/PiditiDA/GetDataByWaveNumber/{toSideId}/{initials}");

                if (result.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.KertasKoliToPdf(ConvertToDataTables(result.Data));
                    res.Data = DataStream;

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

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.NoKoli, item.DepartureSite, item.ItemNo, item.Description, item.Lottable2,item.UOM, item.ToSiteName);
            }

            return dataTable;
        }


        [HttpGet("GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}")]
        public async Task<IActionResult> GetDataByWaveNumbertoko(string initials, int toSideId, string noKolis)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<WaveNumberData>>>($"api/PiditiDA/GetDataByWaveNumbertoko/{initials}/{toSideId}/{noKolis}");

                if (result.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.KertasKoliToPdf(ConvertToDataTablesssss(result.Data));
                    res.Data = DataStream;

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

        private DataTable ConvertToDataTablesssss(List<WaveNumberData> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("NoKoli", typeof(string));

            dataTable.Columns.Add("DepartureSite", typeof(decimal));
            dataTable.Columns.Add("ItemNo", typeof(decimal));
            dataTable.Columns.Add("Description", typeof(string));
            dataTable.Columns.Add("Lottable2", typeof(string));
            dataTable.Columns.Add("UOM", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.NoKoli, item.DepartureSite, item.ItemNo, item.Description, item.Lottable2, item.UOM);
            }

            return dataTable;
        }

        [HttpGet("GetReconciledDCHeader/{departureSite}/{initials}")]
        public async Task<IActionResult> GetReconciledDCHeader(string departureSite, string initials)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiDA/GetReconciledDCHeader/{departureSite}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    bool isBalanced = PiditiBRService.CalculateBalance(ConvertToDataTable(res.Data));

                    // Menambahkan hasil balance ke dalam data
                    foreach (var item in result.Data)
                    {
                        item.IsBalanced = isBalanced;
                    }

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

        [HttpGet("GetReconciledTokoHeader/{toSiteId}/{initials}")]
        public async Task<IActionResult> GetReconciledTokoHeader(string toSiteId, string initials)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>($"api/PiditiDA/GetReconciledTokoHeader/{toSiteId}/{initials}");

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



        [HttpGet("GetHeaderDataToko/{departureSite}")]
        public async Task<IActionResult> GetHeaderDataToko(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiDA/GetHeaderDataToko/{departureSite}");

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

        //TES
        [HttpGet("GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumber(decimal itemNo, string initials, Int32 IdSite, string lotts)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiDA/GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}/{IdSite}/{lotts}");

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


        [HttpGet("GetDetailDataToko/{idHeaderDataToko}")]
        public async Task<IActionResult> GetDetailDataToko(int idHeaderDataToko)
        {
            ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiDA/GetDetailDataToko/{idHeaderDataToko}");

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
		[HttpGet("GetItemDetailsByBarcode/{barcode}/{initials}/{DepartureSite}")]
		public async Task<IActionResult> GetItemDetailsByBarcode(Int64 barcode, string initials, int DepartureSite)
		{
			ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
			IActionResult actionResult;
			//PiditiBRService brService = new PiditiBRService(); // Membuat instansi service
            
			try
			{
				var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiDA/GetItemDetailsByBarcode/{barcode}/{initials}/{DepartureSite}");

				if (result.isSuccess)
				{
					// Loop through each item and assign NoKoli
					//foreach (var item in result.Data)
					//{
					//	item.NoKoli = brService.GenerateNoKoli(IdSite); // Gunakan instansi service
					//}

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

        [HttpGet("GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}")]
        public async Task<IActionResult> GetItemLottable2ByBarcode(Int64 barcode, string initials, int DepartureSite)
        {
            ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();
            IActionResult actionResult;
            //PiditiBRService brService = new PiditiBRService(); // Membuat instansi service

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiDA/GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}");

                if (result.isSuccess)
                {
                    // Loop through each item and assign NoKoli
                    //foreach (var item in result.Data)
                    //{
                    //	item.NoKoli = brService.GenerateNoKoli(IdSite); // Gunakan instansi service
                    //}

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


        [HttpGet("GetItemDetailsByBarcodess/{IdSite}")]
		public async Task<IActionResult> GetItemDetailsByBarcodess (Int32 IdSite)
		{
			ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();
			IActionResult actionResult;
			PiditiBRService brService = new PiditiBRService(); // Membuat instansi service
            var a = PiditiBRService.GenerateNoKoli(IdSite);
			try
			{
                
                var result = new ResultModel<List<ItemDetails>>();
                result.Data = new List<ItemDetails>();
                
                    ItemDetails itemDetails = new ItemDetails();
                    itemDetails.NoKoli = a;
                    itemDetails.ItemName = "";
                    itemDetails.ItemNo = "";

					result.Data.Add(itemDetails);

                result.isSuccess = true;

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

		[HttpGet("GetItemDetailsToko/{barcode}/{noKoli}")]
        public async Task<IActionResult> GetItemDetailsToko(Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsToko>>>($"api/PiditiDA/GetItemDetailsToko/{barcode}/{noKoli}");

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

        [HttpGet("GetItemDetailsTokoLott/{barcode}/{noKoli}")]
        public async Task<IActionResult> GetItemDetailsTokoLott(Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiDA/GetItemDetailsTokoLott/{barcode}/{noKoli}");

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

        [HttpGet("GetHistoryEditPicklistByDetailId/{idDetailPicklist}")]
        public async Task<IActionResult> GetHistoryEditPicklistByDetailId(int idDetailPicklist)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>($"api/PiditiDA/GetHistoryEditPicklistByDetailId/{idDetailPicklist}");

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

        [HttpGet("GetHistoryRejectPicklistByDetailId/{idDetailPicklist}")]
        public async Task<IActionResult> GetHistoryRejectPicklistByDetailId(int idDetailPicklist)
        {
            ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>($"api/PiditiDA/GetHistoryRejectPicklistByDetailId/{idDetailPicklist}");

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
                var resultRecon = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiDA/GetReconciledDCHeader/{File.locationid}/{File.Data.Initial}");

                if (resultRecon.isSuccess && resultRecon.Data != null)
                {
                    bool isBalanced = PiditiBRService.CalculateBalance(ConvertToDataTable(resultRecon.Data));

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


        [HttpGet("GetDataNoKoli/{initials}/{toSideId}")]
        public async Task<IActionResult> GetHeaderPicklistToko(string initials, Int32 toSideId)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataNoKoli>>>($"api/PiditiDA/GetDataNoKoli/{initials}/{toSideId}");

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


        [HttpGet("GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}")]
        public async Task<IActionResult> GetDataByInitialAndItemNo(string initials, string itemNo, string tosideid, string lottaw)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>($"api/PiditiDA/GetDataByInitialAndItemNo/{initials}/{itemNo}/{tosideid}/{lottaw}");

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


        [HttpGet("GetHeaderPicklistPercentage/{departureSite}")]
        public async Task<IActionResult> GetHeaderPicklistPercentage(decimal departureSite)
        {
            ResultModel<List<HeaderPicklistPercentage>> res = new ResultModel<List<HeaderPicklistPercentage>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HeaderPicklistPercentage>>>($"api/PiditiDA/GetHeaderPicklistPercentage/{departureSite}");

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

        [HttpGet("GetDataSJKoli/{initials}/{departurSite}")]
        public async Task<IActionResult> GetDataSJKoli(string initials, int departurSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<KoliData>>>($"api/PiditiDA/GetDataSJKoli/{initials}/{departurSite}");

                if (result.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.ReportSuratJalanKoli(ConvertToDataTablesSJ(result.Data));
                    res.Data = DataStream;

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


        private DataTable ConvertToDataTablesSJ(List<KoliData> data)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("NoKoli", typeof(string));
            dataTable.Columns.Add("ToSiteName", typeof(string));
            dataTable.Columns.Add("Initial", typeof(string));
            dataTable.Columns.Add("WaveNumber", typeof(string));


            foreach (var item in data)
            {
                dataTable.Rows.Add(item.NoKoli, item.ToSiteName, item.Initial, item.WaveNumber);
            }

            return dataTable;
        }


        [HttpGet("GetHistoryInitialWithStatus/{initial}")]
        public async Task<IActionResult> GetHistoryInitialWithStatus(string initial)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>($"api/PiditiDA/GetHistoryInitialWithStatus/{initial}");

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

        [HttpGet("GetItemByItemNoMasterItem/{itemNo}")]
        public async Task<IActionResult> GetItemByItemNoMasterItem(string itemNo)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<Item>>>($"api/PiditiDA/GetItemByItemNoMasterItem/{itemNo}");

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
        [HttpGet("GetDataByNoKoli/{noKoli}")]
        public async Task<IActionResult> GetDataByNoKoli(string noKoli)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<NoKoliData>>>($"api/PiditiDA/GetDataByNoKoli/{noKoli}");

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
        [HttpGet("GetHistoryInitialWithStatusDownload/{initial}")]
        public async Task<IActionResult> GetHistoryInitialWithStatusDownload(string initial)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryInitialWithStatusDownload>>>($"api/PiditiDA/GetHistoryInitialWithStatusDownload/{initial}");

                if (result.isSuccess)
                {
                    byte[] DataStream = await PiditiBRService.DownloadHistoryInitial(ConvertToDataTable(result.Data));
                    res.Data = DataStream;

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

        [HttpGet("GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottable2}")]
        public async Task<IActionResult> GetDetailDataByItemNoAndWaveNumberDC(decimal itemNo, string initials, Int32 IdSite, string lottable2)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();
            IActionResult actionResult;

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiDA/GetDetailDataByItemNoAndWaveNumberDC/{itemNo}/{initials}/{IdSite}/{lottable2}");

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

    }


}


