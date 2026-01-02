using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.Piditi;
using SCDA.Models.TransportTrackingV2;
using SCDA.Services;
using System.Data;

namespace SCDA.Controllers
{
   


        [Route("api/TransportTrackingV2DA")]
        [ApiController]

        public class TransportTrackingV2DAController : Controller
        {
            private readonly HttpClient _http;
            private string PathFolder;
            private readonly string _conString;

            private readonly string _RowsOfPage;
            private readonly TransportTrackingV2DAService TransportTrackingV2DAService;
            private readonly string _Fitur;
            private readonly string _Lama;

            public TransportTrackingV2DAController(HttpClient http, IConfiguration config)
            {
                _http = http;
                _conString = config.GetValue<string>("ConnectionStrings:SCPiditi");
                _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageTransportTracking");
                _Fitur = config.GetValue<string>("Suspend:Fitur");
                _Lama = config.GetValue<string>("Suspend:Lama");
                TransportTrackingV2DAService = new TransportTrackingV2DAService();
            }
            [HttpPost("GetTypeKendaraan")]
            public async Task<IActionResult> GetTypeKendaraan(QueryModel<GetParameterFromSite> data)
            {
                ResultModel<List<AGetTypeTruckModel>> res = new ResultModel<List<AGetTypeTruckModel>>();
                DataTable HeaderData = new DataTable();
                IActionResult actionResult = null;
                List<AGetTypeTruckModel> Data = new List<AGetTypeTruckModel>();

                try
                {
                    HeaderData = TransportTrackingV2DAService.GetTypeKendaraan(_conString, data.Data.FromSite);
                    if (HeaderData.Rows.Count > 0)
                    {
                        foreach (DataRow dt in HeaderData.Rows)
                        {
                            AGetTypeTruckModel tmp = new AGetTypeTruckModel();

                            tmp.TypeName = dt["TypeName"].ToString();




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




        [HttpPost("GetCekNoPolisiDC")]
        public async Task<IActionResult> GetCekNoPolisiDC(QueryModel<NoPolisiCekModel> data)
        {
            ResultModel<List<NoPolisiCekList>> res = new ResultModel<List<NoPolisiCekList>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiCekList> Data = new List<NoPolisiCekList>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetCekNoPolisiDC(_conString, data.Data.Nopol, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiCekList tmp = new NoPolisiCekList();

                        tmp.Type = dt["Type"].ToString();
                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();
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

        [HttpPost("SaveSentListArrivalDC")]
        public async Task<IActionResult> SaveSentListArrivalDC(QueryModel<ASentDataMasukDCParameter> data)
        {
            ResultModel<QueryModel<ASentDataMasukDCParameter>> res = new ResultModel<QueryModel<ASentDataMasukDCParameter>>();
            try
            {
                TransportTrackingV2DAService.SaveSentListArrivalDC(
                    _conString,
                    data.Data.OutbondId,
                    data.Data.SiteId,
                    data.Data.SiteName,
                    data.Data.Type,
                    data.Data.Jenis,
                    data.Data.Nopol,
                    data.Data.DriverName,
                    data.Data.Expedisi,
                    data.Data.Muatan,
                    data.Data.MuatLagi,
                    data.userEmail
                  
                    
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

        [HttpPost("GetAntrianMobil")]
        public async Task<IActionResult> GetAntrianMobil(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<GetDataAntrianMobil> Data = new List<GetDataAntrianMobil>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetAntrianMobil(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetDataAntrianMobil tmp = new GetDataAntrianMobil();
                        tmp.OutbondId = dt["OutbondId"].ToString();
                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();

                        tmp.CreateDate = dt["CreateDate"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.Jenis = dt["Jenis"].ToString();
                        tmp.StatusName = dt["StatusName"].ToString();
                       
                        tmp.NoAntrian = dt["NoAntrian"].ToString();
                        tmp.ID = dt["IdStatus"].ToString();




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

        [HttpPost("GetAntrianMobilTotalRow")]
        public async Task<IActionResult> GetAntrianMobilTotalRow(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingV2DAService.GetAntrianMobilTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("CekNopolOutboundV2")]
        public async Task<IActionResult> CekNopolOutboundV2(QueryModel<CekNopolAntrian> data)
        {
            var res = new ResultModel<ReturnMessageAntrian>();
            var dataResult = new ReturnMessageAntrian();

            try
            {
                // Siapkan DataTable untuk TVP Loading Manifest
                DataTable dtLoadingManifest = new DataTable();
                dtLoadingManifest.Columns.Add("LoadingManifest", typeof(string));

                // Isi DataTable dengan data dari List<string> NoLM
                if (data.Data.NoLM != null && data.Data.NoLM.Count > 0)
                {
                    foreach (var lm in data.Data.NoLM)
                    {
                        if (!string.IsNullOrWhiteSpace(lm))
                        {
                            dtLoadingManifest.Rows.Add(lm.Trim());
                        }
                    }
                }

                // Konversi JumlahLM dari string ke INT
                int jumlahLMInt = 0;
                if (!string.IsNullOrEmpty(data.Data.JumlahLM))
                {
                    if (!int.TryParse(data.Data.JumlahLM, out jumlahLMInt))
                    {
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "02";
                        res.ErrorMessage = "JumlahLM harus berupa angka.";
                        return BadRequest(res);
                    }
                }

                // DepartureSite adalah schema name (locationID dalam format string, misal: "10011")
                string departureSite = data.locationid.ToString();

                // Panggil SP via service
                DataTable dt = TransportTrackingV2DAService.CekNopolOutboundV2(
                    _conString,
                    data.Data.NoPolisi,     // @Plat_Nomor
                    jumlahLMInt,            // @JumlahLM (INT)
                    departureSite,          // @DepartureSite (schema name)
                    dtLoadingManifest       // @DataTransportTrackingLoadingManifest (TVP)
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    dataResult.message = row["MESSAGE"]?.ToString();
                    dataResult.OutbondId = row["OutbondId"]?.ToString();
                    dataResult.NoAntrian = row["NoAntrian"]?.ToString();
                    dataResult.Type = row["Type"]?.ToString();
                    dataResult.Nopol = row["Nopol"]?.ToString();
                    dataResult.DriverName = row["DriverName"]?.ToString();
                    dataResult.Expedisi = row["Expedisi"]?.ToString();
                    dataResult.IdStatus = row["IdStatus"]?.ToString();

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = string.Empty;

                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Data tidak ditemukan.";
                    return NotFound(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }
        //[HttpPost("SentOutboundDataProsesMuatV2")]
        //public async Task<IActionResult> SentOutboundDataProsesMuatV2(QueryModel<TransportTrackingDetailParam> data)
        //{
        //    var res = new ResultModel<ReturnMessageInsertDC>();
        //    var dataResult = new ReturnMessageInsertDC();

        //    IActionResult actionResult = null;

        //    try
        //    {
        //        DataTable GetData = TransportTrackingV2DAService.ListToDataTable<TransportTrackingTypeFileDC>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

        //        // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
        //        var result = TransportTrackingV2DAService.SentOutboundDataProsesMuatV2(data, GetData, _conString);

        //        if (result.isSuccess)
        //        {
        //            dataResult.message = result.Data.message;
        //            res.Data = dataResult;
        //            res.isSuccess = true;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //            actionResult = Ok(res);
        //        }

        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = false;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage ?? "No data returned.";
        //            return BadRequest(res);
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


        // DA CONTROLLER
        [HttpPost("SentOutboundDataProsesMuatV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatV2(QueryModel<TransportTrackingDetailParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult = null;

            try
            {
                // Validasi data input
                if (data?.Data?.TransportTrackingTypeFiles == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "TransportTrackingTypeFiles is null";
                    return BadRequest(res);
                }

                if (data?.Data?.TransportTrackingLoadingManifestV2 == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "TransportTrackingLoadingManifestV2 is null";
                    return BadRequest(res);
                }

                DataTable GetData = TransportTrackingV2DAService.ListToDataTable<TransportTrackingTypeFileDC>(
                    data.Data.TransportTrackingTypeFiles,
                    data.userEmail,
                    data.userAction,
                    data.userActionDate,
                    "");

                DataTable GetDataLoadingManifest = TransportTrackingV2DAService.ListToDataTable<SentLoadingManifestV2>(
                    data.Data.TransportTrackingLoadingManifestV2,
                    data.userEmail,
                    data.userAction,
                    data.userActionDate,
                    "");

                // Log untuk debugging
                Console.WriteLine($"GetData Rows: {GetData.Rows.Count}");
                Console.WriteLine($"GetDataLoadingManifest Rows: {GetDataLoadingManifest.Rows.Count}");

                var result = TransportTrackingV2DAService.SentOutboundDataProsesMuatV2(
                    data,
                    GetData,
                    GetDataLoadingManifest,
                    _conString);

                if (result.isSuccess)
                {
                    dataResult.message = result.Data.message;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage ?? "No data returned.";
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = $"Exception: {ex.Message} | StackTrace: {ex.StackTrace}";
                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("CekNopolLMV2")]
        public async Task<IActionResult> CekNopolLMV2(QueryModel<TransportTrackingNoPolisiParam> data)
        {
            var res = new ResultModel<ReturnMessageCekLM>();
            var dataResult = new ReturnMessageCekLM();

            try
            {
                // Convert list to DataTable
                DataTable GetDataLoadingManifest = TransportTrackingV2DAService.ListToDataTable<SentLoadingManifestV2>(
                   data.Data.TransportTrackingLoadingManifestV2,
                   data.userEmail,
                   data.userAction,
                   data.userActionDate,
                   "");

                // Panggil SP via service dengan parameter yang lengkap
                DataTable dt = TransportTrackingV2DAService.CekNopolLMV2(
                    _conString,
                    data.Data.CekNopolLM.NoPolisi,     // @Plat_Nomor
                    data.userEmail,                     // username
                    data.locationid,                    // @ToSideId
                    GetDataLoadingManifest              // DataTable Loading Manifest
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Ambil baris pertama (SP didesain return 1 baris)
                    DataRow row = dt.Rows[0];

                    // PERBAIKAN: Mapping kolom yang benar
                    dataResult.MESSAGE = row["MESSAGE"]?.ToString();
                    dataResult.OutbondId = row["OutbondId"]?.ToString();
                    dataResult.Type = row["Type"]?.ToString();           // Diperbaiki
                    dataResult.Nopol = row["Nopol"]?.ToString();         // Diperbaiki
                    dataResult.DriverName = row["DriverName"]?.ToString(); // Diperbaiki
                    dataResult.Expedisi = row["Expedisi"]?.ToString();   // Diperbaiki
                    dataResult.ToSiteId = row["ToSiteId"]?.ToString();   // Diperbaiki
                    dataResult.ToSiteName = row["ToSiteName"]?.ToString();   // Diperbaiki

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = string.Empty;

                    return Ok(res);
                }
                else
                {
                    // Jaga-jaga jika SP tidak mengembalikan baris
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Data tidak ditemukan.";
                    return NotFound(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }


        [HttpPost("SentOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatV2(QueryModel<TransportTrackingSentSelesaiMuatParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult = null;

            try
            {
                Console.WriteLine("=== CONTROLLER START ===");
                Console.WriteLine($"Received request from user: {data?.userEmail}");

                // Validasi data input - SentDataSelesaiMuat
                if (data?.Data?.SentDataSelesaiMuat == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "SentDataSelesaiMuat is null";
                    Console.WriteLine("Error: SentDataSelesaiMuat is null");
                    return BadRequest(res);
                }

                // Validasi data input - TransportTrackingTypeFiles (TVP)
                if (data?.Data?.TransportTrackingTypeFiles == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "TransportTrackingTypeFiles is null";
                    Console.WriteLine("Error: TransportTrackingTypeFiles is null");
                    return BadRequest(res);
                }

                Console.WriteLine("All required validations passed");

                // Convert List to DataTable - File (TVP)
                DataTable GetData = TransportTrackingV2DAService.ListToDataTable<TransportTrackingTypeFileDC>(
                    data.Data.TransportTrackingTypeFiles,
                    data.userEmail,
                    data.userAction,
                    data.userActionDate,
                    "");
                Console.WriteLine($"GetData created with {GetData.Rows.Count} rows");

                // Call DA Service (note: we only pass the file TVP)
                Console.WriteLine("Calling DA Service...");
                var daResult = TransportTrackingV2DAService.SentOutboundDataSelesaiMuatV2(
                    data,
                    GetData,
                    _conString);

                Console.WriteLine($"DA Service returned: isSuccess={daResult.isSuccess}, ErrorCode={daResult.ErrorCode}");

                if (daResult.isSuccess)
                {
                    dataResult.message = daResult.Data?.message;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = daResult.ErrorCode;
                    res.ErrorMessage = daResult.ErrorMessage;
                    actionResult = Ok(res);
                    Console.WriteLine("=== CONTROLLER SUCCESS ===");
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = daResult.ErrorCode;
                    res.ErrorMessage = daResult.ErrorMessage ?? "No data returned.";
                    Console.WriteLine($"=== CONTROLLER FAILED: {res.ErrorMessage} ===");
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = $"Exception: {ex.Message} | StackTrace: {ex.StackTrace}";
                actionResult = BadRequest(res);
                Console.WriteLine("=== CONTROLLER EXCEPTION ===");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("=== CONTROLLER END ===");
            return actionResult;
        }


        [HttpPost("GetNopolLM")]
        public async Task<IActionResult> GetNopolLM(QueryModel<ParameterNoLM> data)
        {
            ResultModel<List<IsiNoPolLM>> res = new ResultModel<List<IsiNoPolLM>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<IsiNoPolLM> Data = new List<IsiNoPolLM>();

            try
            {
                // Validasi input
                if (data?.Data?.TransportTrackingLoadingManifestV2 == null ||
                    data.Data.TransportTrackingLoadingManifestV2.Count == 0)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "02";
                    res.ErrorMessage = "Loading Manifest list is empty";
                    return BadRequest(res);
                }

                // Panggil DA Service dengan list
                HeaderData = TransportTrackingV2DAService.GetNopolLM(
                    _conString,
                    data.Data.TransportTrackingLoadingManifestV2,
                    data.locationid
                );

                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        IsiNoPolLM tmp = new IsiNoPolLM();
                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.JumlahTR = dt["JumlahTR"].ToString();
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


        [HttpPost("ReconcileOutboundDataSelesaiMuatV2")]
        public async Task<IActionResult> ReconcileOutboundDataSelesaiMuatV2(QueryModel<ParameterSelesaiMuat> data)
        {
            ResultModel<List<ReturnHasilNya>> res = new ResultModel<List<ReturnHasilNya>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<ReturnHasilNya> Data = new List<ReturnHasilNya>();

            try
            {
                HeaderData = TransportTrackingV2DAService.ReconcileOutboundDataSelesaiMuatV2(_conString, data.Data, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        // Cek apakah ada kolom IsSuccess dan nilainya 0 (error dari SP)
                        if (dt.Table.Columns.Contains("IsSuccess") && Convert.ToInt32(dt["IsSuccess"]) == 0)
                        {
                            res.Data = null;
                            res.isSuccess = false;
                            res.ErrorCode = dt["ErrorNumber"].ToString();
                            res.ErrorMessage = dt["ErrorMessage"].ToString();

                            actionResult = BadRequest(res);
                            break;
                        }

                        ReturnHasilNya tmp = new ReturnHasilNya();
                        tmp.ShipmentId = dt["ShipmentId"].ToString();
                        tmp.ItemNo = dt["ItemNo"].ToString();
                        tmp.TotalQty = dt["TotalQty"].ToString();
                        tmp.TotalShipmentId = dt["TotalShipmentId"].ToString();
                        tmp.ToSiteId = dt["ToSiteId"].ToString();
                        tmp.NoKoli = dt["NoKoli"].ToString();
                        tmp.Initial = dt["Initial"].ToString();
                        Data.Add(tmp);
                    }

                    if (actionResult == null)
                    {
                        res.Data = Data;
                        res.isSuccess = true;
                        res.ErrorCode = "00";
                        res.ErrorMessage = "";

                        actionResult = Ok(res);
                    }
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
        [HttpPost("SentUpdateDataAntrian")]
        public async Task<IActionResult> SentUpdateDataAntrian(QueryModel<SaveUpdateAntrianDCParam> data)
        {
            DataTable dataTable = new DataTable();
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult = null;

            try
            {
                dataTable = TransportTrackingV2DAService.SentUpdateDataAntrian(_conString, data.Data, data.userEmail);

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


        [HttpPost("GetDataModApproved")]
        public async Task<IActionResult> GetDataModApproved(QueryModel<GetDataMODParam> data)
        {
            ResultModel<List<IsiDataMOD>> res = new ResultModel<List<IsiDataMOD>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<IsiDataMOD> Data = new List<IsiDataMOD>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDataModApproved(_conString, data.Data.OutbondId, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        IsiDataMOD tmp = new IsiDataMOD();
                      
                        tmp.OutbondId = dt["OutbondId"].ToString();
                        tmp.Reason = dt["Reason"].ToString();
                      
                        tmp.AuditUserName = dt["AuditUserName"].ToString();
                       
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


        [HttpPost("GetDetailDataModApproved")]
        public async Task<IActionResult> GetDetailDataModApproved(QueryModel<GetDataMODParam> data)
        {
            ResultModel<List<IsiDetailDataMOD>> res = new ResultModel<List<IsiDetailDataMOD>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<IsiDetailDataMOD> Data = new List<IsiDetailDataMOD>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDataModApproved(_conString, data.Data.OutbondId, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        IsiDetailDataMOD tmp = new IsiDetailDataMOD();

                        tmp.OutbondId = dt["OutbondId"].ToString();
                        tmp.Nopol = dt["Nopol"].ToString();

                        tmp.Type = dt["Type"].ToString();

                        tmp.Jenis = dt["Jenis"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();
                        tmp.NoAntrian = dt["NoAntrian"].ToString();
                       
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


        [HttpPost("UpdateApprovedMOD")]
        public async Task<IActionResult> UpdateApprovedMOD(QueryModel<UpdateApprovedMODParam> data)
        {
            DataTable dataTable = new DataTable();
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult = null;

            try
            {
                dataTable = TransportTrackingV2DAService.UpdateApprovedMOD(_conString, data.Data, data.userEmail);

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


        [HttpPost("GetDataKeluarDC")]
        public async Task<IActionResult> GetDataKeluarDC(QueryModel<ParameterNoLM> data)
        {
            var res = new ResultModel<ReturnMessageAntrian>();
            var dataResult = new ReturnMessageAntrian();

            try
            {
                // --- Validasi payload dasar ---
                if (data?.Data == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Payload tidak valid.";
                    return BadRequest(res);
                }

                // --- Siapkan DataTable untuk TVP: kolom HARUS bernama persis 'LoadingManifest' ---
                DataTable dtLoadingManifest = new DataTable();
                dtLoadingManifest.Columns.Add("LoadingManifest", typeof(string));

                var listLm = data.Data.TransportTrackingLoadingManifestV2 ?? new List<SentLoadingManifestV2>();
                foreach (var item in listLm)
                {
                    var lm = item?.LoadingManifestV2?.Trim();
                    if (!string.IsNullOrWhiteSpace(lm))
                        dtLoadingManifest.Rows.Add(lm);
                }

                // Jika TVP kosong, biarkan SP yang memutuskan (dia sudah handle -> DataTidakDitemukan)
                // --- Ambil ToSiteId dari query model (schema/location) ---
                // Asumsi: data.locationid sudah tersedia di QueryModel seperti contoh kamu sebelumnya.
                if (data.locationid <= 0)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "97";
                    res.ErrorMessage = "ToSiteId/locationid tidak valid.";
                    return BadRequest(res);
                }

                // --- Panggil SP via DA Service ---
                DataTable dt = TransportTrackingV2DAService.CekKeluarDC(
                    _conString,
                    (Int32)data.locationid,     // @ToSideId INT (nama param di SP)
                    dtLoadingManifest         // @DataTransportTrackingLoadingManifest (TVP)
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Ambil baris pertama sebagai ringkasan/hasil utama
                    var row = dt.Rows[0];

                    dataResult.message = row.Table.Columns.Contains("MESSAGE") ? row["MESSAGE"]?.ToString() : null;
                    dataResult.OutbondId = row.Table.Columns.Contains("OutbondId") ? row["OutbondId"]?.ToString() : null;
                    dataResult.Type = row.Table.Columns.Contains("Type") ? row["Type"]?.ToString() : null;
                    dataResult.Nopol = row.Table.Columns.Contains("Nopol") ? row["Nopol"]?.ToString() : null;
                    dataResult.DriverName = row.Table.Columns.Contains("DriverName") ? row["DriverName"]?.ToString() : null;
                    dataResult.Expedisi = row.Table.Columns.Contains("Expedisi") ? row["Expedisi"]?.ToString() : null;
                    dataResult.ToSiteId = row.Table.Columns.Contains("ToSiteId") ? row["ToSiteId"]?.ToString() : null;
                    dataResult.ToSiteName = row.Table.Columns.Contains("ToSiteName") ? row["ToSiteName"]?.ToString() : null;
                    // Opsional (kalau mau diteruskan)
                    // dataResult.ToSiteId   = row.Table.Columns.Contains("ToSiteId")   ? row["ToSiteId"]?.ToString()   : null;
                    // dataResult.ToSiteName = row.Table.Columns.Contains("ToSiteName") ? row["ToSiteName"]?.ToString() : null;

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = string.Empty;
                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Data tidak ditemukan.";
                    return NotFound(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }
        [HttpPost("SentInsertKeluarDC")]
        public async Task<IActionResult> SentInsertKeluarDC(QueryModel<SaveUpdateAntrianDCParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult;

            try
            {
                if (data?.Data == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Payload kosong.";
                    return BadRequest(res);
                }

                // Ambil user email dari claims jika tersedia, fallback ke string kosong
                string userEmail = User?.Identity?.Name ?? string.Empty;

                // panggil DA service (method baru disesuaikan)
                DataTable dt = TransportTrackingV2DAService.SentInsertKeluarDC(_conString, data.Data, userEmail);

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Mengambil kolom MESSAGE dari row pertama (sesuai SP yang Anda berikan)
                    dataResult.message = dt.Rows[0]["MESSAGE"]?.ToString();

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    // jika stored procedure tidak mengembalikan row
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "No response from stored procedure.";
                    actionResult = BadRequest(res);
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



        [HttpPost("SentOutboundDataProsesMuatMultiDropV2")]
        public async Task<IActionResult> SentOutboundDataProsesMuatMultiDropV2(
             [FromBody] QueryModel<TransportTrackingMultiDropParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            try
            {
                // ===== Validasi input minimal =====
                if (data?.Data?.TransportTrackingTypeFiles == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "TransportTrackingTypeFiles is null";
                    return BadRequest(res);
                }

                if (data?.Data?.TransportTrackingLoadingManifestV2 == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "TransportTrackingLoadingManifestV2 is null";
                    return BadRequest(res);
                }

                // ===== Build TVP File =====
                DataTable getData = TransportTrackingV2DAService.ListToDataTable<TransportTrackingTypeFileDC>(
                    data.Data.TransportTrackingTypeFiles,
                    data.userEmail, data.userAction, data.userActionDate, "");

                // ===== Build TVP Loading Manifest =====
                DataTable getDataLoadingManifest = TransportTrackingV2DAService.ListToDataTable<SentLoadingManifestV2>(
                    data.Data.TransportTrackingLoadingManifestV2,
                    data.userEmail, data.userAction, data.userActionDate, "");

                // ===== Build TVP Lokasi dari dua list (pair-by-index) =====
                var ids = data.Data.TransportTrackingSentToSiteIdV2 ?? new List<SentToSiteIdV2>();
                var names = data.Data.TransportTrackingSentToSiteNameV2 ?? new List<SentToSiteNameV2>();
                int maxRows = Math.Max(ids.Count, names.Count);

                DataTable getDataLocation = new DataTable();
                getDataLocation.Columns.Add("ToSiteId", typeof(string));
                getDataLocation.Columns.Add("ToSiteName", typeof(string));

                for (int i = 0; i < maxRows; i++)
                {
                    string toSiteId = (i < ids.Count) ? ids[i]?.ToSiteId : null;
                    string toSiteName = (i < names.Count) ? names[i]?.ToSiteName : null;
                    getDataLocation.Rows.Add(
                        (object?)toSiteId ?? DBNull.Value,
                        (object?)toSiteName ?? DBNull.Value
                    );
                }

                // ===== Panggil DA Service =====
                var svcResult = TransportTrackingV2DAService.SentOutboundDataProsesMuatMultiDropV2(
                    data,
                    getData,
                    getDataLoadingManifest,
                    getDataLocation,
                    _conString);

                if (svcResult.isSuccess)
                {
                    dataResult.message = svcResult.Data.message;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = svcResult.ErrorCode;
                    res.ErrorMessage = svcResult.ErrorMessage;
                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = svcResult.ErrorCode;
                    res.ErrorMessage = svcResult.ErrorMessage ?? "No data returned.";
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = $"Exception: {ex.Message} | StackTrace: {ex.StackTrace}";
                return BadRequest(res);
            }
        }
        [HttpPost("GetDataStore")]
        public async Task<IActionResult> GetDataStore(QueryModel<TransportTrackingSentDataTokoParam> data)
        {
            var res = new ResultModel<ReturnMessageAntrian>();
            var dataResult = new ReturnMessageAntrian();

            try
            {
                // --- Validasi payload dasar ---
                if (data?.Data == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Payload tidak valid.";
                    return BadRequest(res);
                }

                // --- Siapkan DataTable untuk TVP: kolom HARUS bernama persis 'LoadingManifest' ---
                DataTable dtLoadingManifest = new DataTable();
                dtLoadingManifest.Columns.Add("LoadingManifest", typeof(string));

                var listLm = data.Data.TransportTrackingLoadingManifestV2 ?? new List<SentLoadingManifestV2>();
                foreach (var item in listLm)
                {
                    var lm = item?.LoadingManifestV2?.Trim();
                    if (!string.IsNullOrWhiteSpace(lm))
                        dtLoadingManifest.Rows.Add(lm);
                }

                
                if (data.locationid <= 0)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "97";
                    res.ErrorMessage = "ToSiteId/locationid tidak valid.";
                    return BadRequest(res);
                }

                // --- Panggil SP via DA Service ---
                DataTable dt = TransportTrackingV2DAService.GetDataStore(
                    _conString,
                   data.Data.SendDataTokoParameter.SitePengirim,   
                    dtLoadingManifest        
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Ambil baris pertama sebagai ringkasan/hasil utama
                    var row = dt.Rows[0];

                    dataResult.message = row.Table.Columns.Contains("MESSAGE") ? row["MESSAGE"]?.ToString() : null;
                    dataResult.OutbondId = row.Table.Columns.Contains("OutbondId") ? row["OutbondId"]?.ToString() : null;
                    dataResult.Type = row.Table.Columns.Contains("Type") ? row["Type"]?.ToString() : null;
                    dataResult.Nopol = row.Table.Columns.Contains("Nopol") ? row["Nopol"]?.ToString() : null;
                    dataResult.DriverName = row.Table.Columns.Contains("DriverName") ? row["DriverName"]?.ToString() : null;
                    dataResult.Expedisi = row.Table.Columns.Contains("Expedisi") ? row["Expedisi"]?.ToString() : null;
                    dataResult.ToSiteId = row.Table.Columns.Contains("ToSiteId") ? row["ToSiteId"]?.ToString() : null;
                    dataResult.ToSiteName = row.Table.Columns.Contains("ToSiteName") ? row["ToSiteName"]?.ToString() : null;
                    dataResult.IdStatus = row.Table.Columns.Contains("IdStatus") ? row["IdStatus"]?.ToString() : null;

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = string.Empty;
                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Data tidak ditemukan.";
                    return NotFound(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }


        [HttpPost("SentInsertMasukToko")]
        public async Task<IActionResult> SentInsertMasukToko(QueryModel<TransportTrackingSaveMasukTokoParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            try
            {
                // memanggil service dengan list LM dari model yang Anda kirim
                var dataTable = TransportTrackingV2DAService.SentInsertMasukToko(
                    _conString,
                    data.Data.SaveMasukTokoParameter,
                    data.Data.TransportTrackingLoadingManifestV2, // List<SentLoadingManifestV2>
                    data.userEmail
                );

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    // ambil message dari row pertama (SP mengembalikan MESSAGE, OutbondId, RowsUpdated)
                    dataResult.message = dataTable.Rows[0]["MESSAGE"]?.ToString() ?? string.Empty;

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Stored procedure tidak mengembalikan hasil.";
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }
        [HttpPost("SentOutboundDataSelesaiMuatAwalV2")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuatAwalV2(
     QueryModel<TransportTrackingSentSelesaiMuatParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            try
            {
                if (data?.Data?.SentDataSelesaiMuat == null)
                    return BadRequest(new { message = "SentDataSelesaiMuat is null" });

                if (data.Data.TransportTrackingLoadingManifestV2 == null)
                    return BadRequest(new { message = "TransportTrackingLoadingManifestV2 is null" });

                if (data.Data.TransportTrackingNoSJKoliV2 == null)
                    return BadRequest(new { message = "TransportTrackingNoSJKoliV2 is null" });

                if (data.Data.TransportTrackingNoKoliV2 == null)
                    return BadRequest(new { message = "TransportTrackingNoKoliV2 is null" });

                if (data.Data.TransportTrackingOutStandingV2 == null)
                    return BadRequest(new { message = "TransportTrackingOutStandingV2 is null" });

                // ========== CONVERT LIST TO DATATABLE ==========
                DataTable GetDataLoadingManifest =
                    TransportTrackingV2DAService.ListToDataTable<SentLoadingManifestV2>(
                        data.Data.TransportTrackingLoadingManifestV2, data.userEmail,
                        data.userAction, data.userActionDate, "");

                DataTable GetDataSJKoli =
                    TransportTrackingV2DAService.ListToDataTable<SentSJKoliV2>(
                        data.Data.TransportTrackingNoSJKoliV2, data.userEmail,
                        data.userAction, data.userActionDate, "");

                DataTable GetDataNoKoli =
                    TransportTrackingV2DAService.ListToDataTable<SentNoKoliSelesaiMuatV2>(
                        data.Data.TransportTrackingNoKoliV2, data.userEmail,
                        data.userAction, data.userActionDate, "");

                DataTable GetDataOTS =
                    TransportTrackingV2DAService.ListToDataTable<SentOutstandingV2>(
                        data.Data.TransportTrackingOutStandingV2, data.userEmail,
                        data.userAction, data.userActionDate, "");

                // ========== CALL DA SERVICE ==========
                var result = TransportTrackingV2DAService.SentOutboundDataSelesaiMuatAwalV2(
                    data,
                    GetDataLoadingManifest,
                    GetDataSJKoli,
                    GetDataNoKoli,
                    GetDataOTS,
                    _conString);

                if (result.isSuccess)
                {
                    dataResult.message = result.Data.message;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "Success";
                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }

        [HttpPost("SentInsertSelesaiBongkarToko")]
        public async Task<IActionResult> SentInsertSelesaiBongkarToko(QueryModel<TransportTrackingSaveSelesaiBongkarTokoParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            try
            {
                if (data == null || data.Data == null)
                {
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Request body is null.";
                    return BadRequest(res);
                }

                // Ambil header (SaveMasukTokoParam) dari wrapper param Anda
                SaveMasukTokoParam header = data.Data.SaveMasukTokoParameter ?? new SaveMasukTokoParam();

                // DataTable untuk file (TVP TransportTrackingTypeFile)
                DataTable dtFiles = TransportTrackingV2DAService.ListToDataTable<TransportTrackingTypeFileDC>(
                    data.Data.TransportTrackingTypeFiles ?? new List<TransportTrackingTypeFileDC>(),
                    data.userEmail, data.userAction, data.userActionDate, ""
                );

                // DataTable untuk loading manifest (TVP TransportTrackingLoadingManifest)
                DataTable dtLM = TransportTrackingV2DAService.ListToDataTable<SentLoadingManifestV2>(
                    data.Data.TransportTrackingLoadingManifestV2 ?? new List<SentLoadingManifestV2>(),
                    data.userEmail, data.userAction, data.userActionDate, ""
                );

                // Panggil DA service: NOTE -> kirim header (SaveMasukTokoParam), bukan seluruh wrapper
                var result = TransportTrackingV2DAService.SentInsertSelesaiBongkarTokoV2(
                    _conString,
                    header,   // <<-- perbaikan utama di sini
                    dtLM,
                    dtFiles,
                    data.userEmail
                );

                if (result != null && result.isSuccess)
                {
                    dataResult.message = result.Data?.message;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = result?.ErrorCode ?? "01";
                    res.ErrorMessage = result?.ErrorMessage ?? "No data returned from service.";
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }

        [HttpPost("GetNopolInbound")]
        public async Task<IActionResult> GetNopolInbound(QueryModel<SentDataProsesBongkarInbound> data)
        {
            var res = new ResultModel<ReturnMessageAntrian>();
            var dataResult = new ReturnMessageAntrian();

            try
            {
                // --- Validasi payload dasar ---
                if (data?.Data == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Payload tidak valid.";
                    return BadRequest(res);
                }

                if (data.locationid <= 0)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "97";
                    res.ErrorMessage = "ToSiteId/locationid tidak valid.";
                    return BadRequest(res);
                }

                // --- Panggil SP via DA Service ---
                DataTable dt = TransportTrackingV2DAService.GetNopolInbound(
                    _conString,
                    data.Data.Nopol,
                    data.locationid
                );

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Ambil baris pertama sebagai ringkasan/hasil utama
                    var row = dt.Rows[0];

                    // mapping dengan safety check kolom
                    dataResult.message = row.Table.Columns.Contains("MESSAGE") ? row["MESSAGE"]?.ToString() : null;
                    dataResult.OutbondId = row.Table.Columns.Contains("InboundId") ? row["InboundId"]?.ToString() : null;
                    dataResult.NoAntrian = row.Table.Columns.Contains("NoLM") ? row["NoLM"]?.ToString() : null;
                    dataResult.Type = row.Table.Columns.Contains("Type") ? row["Type"]?.ToString() : null;
                    dataResult.Nopol = row.Table.Columns.Contains("Nopol") ? row["Nopol"]?.ToString() : null;
                    dataResult.DriverName = row.Table.Columns.Contains("DriverName") ? row["DriverName"]?.ToString() : null;
                    dataResult.Expedisi = row.Table.Columns.Contains("Expedisi") ? row["Expedisi"]?.ToString() : null;
                    dataResult.ToSiteId = row.Table.Columns.Contains("ToSiteId") ? row["ToSiteId"]?.ToString() : null;
                    dataResult.ToSiteName = row.Table.Columns.Contains("ToSiteName") ? row["ToSiteName"]?.ToString() : null;
                    dataResult.IdStatus = row.Table.Columns.Contains("IdStatus") ? row["IdStatus"]?.ToString() : null;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = string.Empty;
                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "Data tidak ditemukan.";
                    return NotFound(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }

        [HttpPost("SentInsertSelesaiBongkarInbound")]
        public async Task<IActionResult> SentInsertSelesaiBongkarInbound(QueryModel<TransportTrackingSaveSelesaiBongkarParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            try
            {
                if (data == null || data.Data == null)
                {
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Request body is null.";
                    return BadRequest(res);
                }

                // Ambil header (SaveMasukTokoParam) dari wrapper param Anda
                SaveSelesaiBongkarParam header = data.Data.SaveProsesBongkarParameter ?? new SaveSelesaiBongkarParam();

                // DataTable untuk file (TVP TransportTrackingTypeFile)
                DataTable dtFiles = TransportTrackingV2DAService.ListToDataTable<TransportTrackingTypeFileDC>(
                    data.Data.TransportTrackingTypeFiles ?? new List<TransportTrackingTypeFileDC>(),
                    data.userEmail, data.userAction, data.userActionDate, ""
                );

                // DataTable untuk loading manifest (TVP TransportTrackingLoadingManifest)
               
                // Panggil DA service: NOTE -> kirim header (SaveMasukTokoParam), bukan seluruh wrapper
                var result = TransportTrackingV2DAService.SentInsertSelesaiBongkarInbound(
                    _conString,
                    header,   // <<-- perbaikan utama di sini
                   
                    dtFiles,
                    data.userEmail
                );

                if (result != null && result.isSuccess)
                {
                    dataResult.message = result.Data?.message;
                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                    return Ok(res);
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = result?.ErrorCode ?? "01";
                    res.ErrorMessage = result?.ErrorMessage ?? "No data returned from service.";
                    return BadRequest(res);
                }
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
                return BadRequest(res);
            }
        }
        [HttpPost("SentInsertKeluarDCInbound")]
        public async Task<IActionResult> SentInsertKeluarDCInbound(QueryModel<SaveInsertKeluarDCInboundParam> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult;

            try
            {
                if (data?.Data == null)
                {
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "98";
                    res.ErrorMessage = "Payload kosong.";
                    return BadRequest(res);
                }

                // Ambil user email dari claims jika tersedia, fallback ke string kosong
                string userEmail = User?.Identity?.Name ?? string.Empty;

                // panggil DA service (method baru disesuaikan)
                DataTable dt = TransportTrackingV2DAService.SentInsertKeluarDCInbound(_conString, data.Data, userEmail);

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Mengambil kolom MESSAGE dari row pertama (sesuai SP yang Anda berikan)
                    dataResult.message = dt.Rows[0]["MESSAGE"]?.ToString();

                    res.Data = dataResult;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    // jika stored procedure tidak mengembalikan row
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "01";
                    res.ErrorMessage = "No response from stored procedure.";
                    actionResult = BadRequest(res);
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


        [HttpPost("GetAntrianMobilInbound")]
        public async Task<IActionResult> GetAntrianMobilInbound(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<List<GetDataAntrianMobil>> res = new ResultModel<List<GetDataAntrianMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<GetDataAntrianMobil> Data = new List<GetDataAntrianMobil>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetAntrianMobilIN(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetDataAntrianMobil tmp = new GetDataAntrianMobil();
                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();

                        tmp.CreateDate = dt["AuditDateTime"].ToString();
                        tmp.Type = dt["Type"].ToString();
                      
                        tmp.StatusName = dt["StatusName"].ToString();

                        tmp.ID = dt["InboundId"].ToString();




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


        [HttpPost("GetAntrianMobilInboundTotalRow")]
        public async Task<IActionResult> GetAntrianMobilInboundTotalRow(QueryModel<AGetTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingV2DAService.GetAntrianMobilTotalRowIN(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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
        [HttpPost("GetDetailTrackingMobilDCSupplierIN")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplierIN(QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataINModel>> res = new ResultModel<List<DetailDataINModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<DetailDataINModel> Data = new List<DetailDataINModel>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDetailTrackingMobilDCSupplierIN(_conString, data.Data.InboundId, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        DetailDataINModel tmp = new DetailDataINModel();

                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.RTG = dt["RTG"].ToString();
                        tmp.Checker = dt["Checker"].ToString();
                        tmp.Operator = dt["Operator"].ToString();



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
        [HttpGet("GetDetailFotoTrackingMobilDCIN/{InboundId}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDCIN(string InboundId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            List<TransportTrackingFileIN> Data = new List<TransportTrackingFileIN>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDetailFotoTrackingMobilDCIN(_conString, InboundId, locationid);

                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TransportTrackingFileIN tmp = new TransportTrackingFileIN
                        {
                           
                            FileName = dt["FileName"].ToString(),
                            FileType = dt["FileType"].ToString(),
                            FilePath = dt["FilePath"].ToString(),
                            Size = Convert.ToInt64(dt["Size"])
                        };

                        // Ensure to add each populated TransportTrackingFile object to the Data list
                        Data.Add(tmp);
                    }

                    // Assign populated Data list to ResultModel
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

        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilINModel> data)
        {
            ResultModel<List<DetailDataOUTModel>> res = new ResultModel<List<DetailDataOUTModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<DetailDataOUTModel> Data = new List<DetailDataOUTModel>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDetailTrackingMobilDC(_conString, data.Data.InboundId, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        DetailDataOUTModel tmp = new DetailDataOUTModel();

                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.Jenis = dt["Jenis"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();
                        tmp.StatusName = dt["StatusName"].ToString();
                        tmp.SafetyChecklist = dt["SafetyChecklist"].ToString();
                        tmp.RTG = dt["RTG"].ToString();
                        tmp.Checker = dt["Checker"].ToString();
                        tmp.Operator = dt["Operator"].ToString();
                        tmp.Note = dt["Operator"].ToString();
                        tmp.JumlahTR = dt["JumlahTR"].ToString();

                        tmp.QtyLD = dt["QtyLD"].ToString();
                        tmp.JumlahPalet = dt["JumlahPalet"].ToString();
                        tmp.JumlahKoli = dt["JumlahKoli"].ToString();
                        tmp.JumlahBoxKoli = dt["JumlahBoxKoli"].ToString();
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

        [HttpGet("GetDetailFotoTrackingMobilDCOUT/{OutbondId}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilDCOUT(string OutbondId, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFileIN>> res = new ResultModel<List<TransportTrackingFileIN>>();
            List<TransportTrackingFileIN> Data = new List<TransportTrackingFileIN>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDetailFotoTrackingMobilDCOUT(_conString, OutbondId, locationid);

                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TransportTrackingFileIN tmp = new TransportTrackingFileIN
                        {

                            FileName = dt["FileName"].ToString(),
                            FileType = dt["FileType"].ToString(),
                            FilePath = dt["FilePath"].ToString(),
                            Size = Convert.ToInt64(dt["Size"])
                        };

                        // Ensure to add each populated TransportTrackingFile object to the Data list
                        Data.Add(tmp);
                    }

                    // Assign populated Data list to ResultModel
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

        [HttpPost("GetDataReportMobilDC")]
        public async Task<IActionResult> GetDataReportMobilDC(QueryModel<GetDataTrackingParam> data)
        {
            ResultModel<List<ListDataReport>> res = new ResultModel<List<ListDataReport>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<ListDataReport> Data = new List<ListDataReport>();

            try
            {
                HeaderData = TransportTrackingV2DAService.GetDataReportMobilDC(_conString, data.Data.TanggalAwal, data.Data.TanggalAkhir, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ListDataReport tmp = new ListDataReport();
                        tmp.SiteId = dt["SiteId"].ToString();
                        tmp.SiteName = dt["SiteName"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.Jenis = dt["Jenis"].ToString();
                        tmp.Nopol = dt["Nopol"].ToString();
                        tmp.DriverName = dt["DriverName"].ToString();
                        tmp.Expedisi = dt["Expedisi"].ToString();
                        tmp.RTG = dt["RTG"].ToString();
                        tmp.SafetyChecklist = dt["SafetyChecklist"].ToString();

                        tmp.Checker = dt["Checker"].ToString();
                        tmp.Operator = dt["Operator"].ToString();
                        tmp.Note = dt["Note"].ToString();
                        tmp.NoLM = dt["NoLM"].ToString();
                        tmp.JumlahTR = dt["JumlahTR"].ToString();
                        tmp.QtyLD = dt["QtyLD"].ToString();
                        tmp.JumlahPalet = dt["JumlahPalet"].ToString();
                        tmp.JumlahKoli = dt["JumlahKoli"].ToString();
                        tmp.JumlahBoxKoli = dt["JumlahBoxKoli"].ToString();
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
    }
}
