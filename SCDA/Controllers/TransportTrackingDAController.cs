

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SCDA.Models;
using SCDA.Models.DbModel;
using SCDA.Models.TransportTracking;
using SCDA.Services;
using System.ComponentModel;
using System.Data;

namespace SCDA.Controllers
{
    [Route("api/TransportTrackingDA")]
    [ApiController]

    public class TransportTrackingDAController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;
        private readonly string _conString;

        private readonly string _RowsOfPage;
        private readonly TransportTrackingDAService TransportTrackingDAService;
        private readonly string _Fitur;
        private readonly string _Lama;

        public TransportTrackingDAController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _conString = config.GetValue<string>("ConnectionStrings:SCPiditi");
            _RowsOfPage = config.GetValue<string>("Paging:RowsOfPageTransportTracking");
            _Fitur = config.GetValue<string>("Suspend:Fitur");
            _Lama = config.GetValue<string>("Suspend:Lama");
            TransportTrackingDAService = new TransportTrackingDAService();
        }

        [HttpPost("GetNopolDriver")]
        public async Task<IActionResult> GetNopolDriver(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiData> Data = new List<NoPolisiData>();

            try
            {
                HeaderData = TransportTrackingDAService.GetNopolDriver(_conString, data.Data.NoPolisi, data.Data.Type, data.Data.Brand, data.Data.FromSite);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiData tmp = new NoPolisiData();
                       
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.Type = dt["Type"].ToString();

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

        //[HttpPost("SentAvailable")]
        //public async Task<IActionResult> SentAvailable(QueryModel<SentAvailableLPDC> data)
        //{
        //    var res = new ResultModel<ReturnMessageInsertDC>();
        //    var dataResult = new ReturnMessageInsertDC();

        //    try
        //    {

        //        var dataTable =  TransportTrackingDAService.SentAvailable(_conString, data.locationid, data.userEmail, data.Data.Id_Driver,
        //            data.Data.ToSideId,
        //            data.Data.Nomor_LD,
        //            data.Data.Muatan);

        //        if (dataTable.Rows.Count > 0)
        //        {
        //            dataResult.message = dataTable.Rows[0]["MESSAGE"].ToString();
        //            res.Data = dataResult;
        //            res.isSuccess = true;
        //            res.ErrorCode = "00";
        //            res.ErrorMessage = "";

        //            return Ok(res);
        //        }

        //        // Handle case when no rows are returned
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "02";
        //        res.ErrorMessage = "No data returned.";
        //        return BadRequest(res);
        //    }
        //    catch (SqlException ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "01";
        //        res.ErrorMessage = $"SQL Error: {ex.Message}";
        //        return BadRequest(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = $"Unexpected Error: {ex.Message}";
        //        return BadRequest(res);
        //    }
        //}

        [HttpPost("SentAvailable")]
        public async Task<IActionResult> SentAvailable(QueryModel<TransportTrackingDetailData> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentAvailable
                var result = TransportTrackingDAService.SentAvailable(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }




        

        [HttpPost("SuggestExpedition")]
        public async Task<IActionResult> SuggestExpedition(QueryModel<SearchExpeditionModel> data)
        {
            ResultModel<List<SuggestExpeditionModel>> res = new ResultModel<List<SuggestExpeditionModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<SuggestExpeditionModel> Data = new List<SuggestExpeditionModel>();

            try
            {
                HeaderData = TransportTrackingDAService.SuggestExpedition(_conString, data.Data.Type, data.locationid, _Fitur, _Lama);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        SuggestExpeditionModel tmp = new SuggestExpeditionModel();
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                       
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.Type = dt["Type"].ToString();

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

        [HttpPost("SentSuggestExpeditionData")]
        public async Task<IActionResult> SentSuggestExpeditionData(QueryModel<TransportTrackingInitialMoel> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<SentInitial>(data.Data.TransportTrackingInitial, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentSuggestExpeditionData(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }












        //[HttpPost("SentSuggestExpeditionData")]
        //public async Task<IActionResult> SentSuggestExpeditionData(QueryModel<TransportTrackingInitialMoel> data)
        //{
        //    var res = new ResultModel<ReturnMessageInsertDC>();
        //    var dataResult = new ReturnMessageInsertDC();

        //    try
        //    {

        //        var dataTable = TransportTrackingDAService.SentSuggestExpeditionData(_conString, data.locationid, data.userEmail, data.Data.IdHeaderLPDC, data.Data.ToSideID,data.Data.Initial);

        //        if (dataTable.Rows.Count > 0)
        //        {
        //            dataResult.message = dataTable.Rows[0]["MESSAGE"].ToString();
        //            res.Data = dataResult;
        //            res.isSuccess = true;
        //            res.ErrorCode = "00";
        //            res.ErrorMessage = "";

        //            return Ok(res);
        //        }

        //        // Handle case when no rows are returned
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "02";
        //        res.ErrorMessage = "No data returned.";
        //        return BadRequest(res);
        //    }
        //    catch (SqlException ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "01";
        //        res.ErrorMessage = $"SQL Error: {ex.Message}";
        //        return BadRequest(res);
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = $"Unexpected Error: {ex.Message}";
        //        return BadRequest(res);
        //    }
        //}

        [HttpPost("CekNopolOutbound")]
        public async Task<IActionResult> CekNopolOutbound(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiData> Data = new List<NoPolisiData>();

            try
            {
                HeaderData = TransportTrackingDAService.CekNopolOutbound(_conString, data.Data.NoPolisi, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiData tmp = new NoPolisiData();
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.IdStatus = dt["Id_Status"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.StatusName = dt["Nama_Status"].ToString();
                        tmp.NoLD = dt["Nomor_LD"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.TositeId = dt["ToSideId"].ToString();
                        tmp.Type = dt["Type"].ToString();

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

        [HttpPost("GetInitialTransportTrackingService")]
        public async Task<IActionResult> GetInitialTransportTrackingService(QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<TransportTrackingInitial>> res = new ResultModel<List<TransportTrackingInitial>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<TransportTrackingInitial> Data = new List<TransportTrackingInitial>();

            try
            {
                HeaderData = TransportTrackingDAService.GetInitialTransportTrackingService(_conString, data.Data.FromSite);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TransportTrackingInitial tmp = new TransportTrackingInitial();
                        tmp.IdHeaderPicklist = dt["IdHeaderPicklist"].ToString();
                        tmp.Initial = dt["Initial"].ToString();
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
        [HttpPost("SentOutboundData")]
        public async Task<IActionResult> SentOutboundData(QueryModel<TransportTrackingDetailDataOutbound> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles,data.userEmail, data.userAction, data.userActionDate, "");

                DataTable GetDataLoadingManifest = TransportTrackingDAService.ListToDataTable<SentLoadingManifest>(data.Data.TransportTrackingLoadingManifest, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentOutboundData(data, GetData, GetDataLoadingManifest, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SearchExpedition")]
        public async Task<IActionResult> SearchExpedition(QueryModel<GetInitialTransportTracking> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<SearchExpeditionModel> Data = new List<SearchExpeditionModel>();

            try
            {
                HeaderData = TransportTrackingDAService.SearchExpedition(_conString, data.Data.FromSite);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        SearchExpeditionModel tmp = new SearchExpeditionModel();
                      
                        tmp.Type = dt["Jenis_Kendaraan"].ToString();


                       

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

        [HttpPost("SentOutboundDataSelesaiMuat")]
        public async Task<IActionResult> SentOutboundDataSelesaiMuat(QueryModel<TransportTrackingDetailDataOutboundSelesaiMuat> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentOutboundDataSelesaiMuat(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("CekNopolSelesaiMuat")]
        public async Task<IActionResult> CekNopolSelesaiMuat(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<NoPolisiDataSelesaiMuat>> res = new ResultModel<List<NoPolisiDataSelesaiMuat>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiDataSelesaiMuat> Data = new List<NoPolisiDataSelesaiMuat>();

            try
            {
                HeaderData = TransportTrackingDAService.CekNopolSelesaiMuat(_conString, data.Data.NoPolisi, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiDataSelesaiMuat tmp = new NoPolisiDataSelesaiMuat();

                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.IdStatus = dt["Id_Status"].ToString();
                        
                        tmp.StatusName = dt["Nama_Status"].ToString();
                       
                        tmp.TositeId = dt["ToSideId"].ToString();
                      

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

        [HttpPost("SentMeninggalkanDC")]
        public async Task<IActionResult> SentMeninggalkanDC(QueryModel<TransportTrackingDetailDataPintuKeluar> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
               




                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                DataTable GetDataLoadingManifest = TransportTrackingDAService.ListToDataTable<SentLoadingManifest>(data.Data.TransportTrackingLoadingManifest, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentMeninggalkanDC(data, GetData, GetDataLoadingManifest, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("CekNopolMasukToko")]
        public async Task<IActionResult> CekNopolMasukToko(QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiDataMasukToko>> res = new ResultModel<List<NoPolisiDataMasukToko>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiDataMasukToko> Data = new List<NoPolisiDataMasukToko>();

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<SentLoadingManifest>(data.Data.TransportTrackingLoadingManifest, data.userEmail, data.userAction, data.userActionDate, "");

                HeaderData = TransportTrackingDAService.CekNopolMasukToko(_conString, data, GetData);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiDataMasukToko tmp = new NoPolisiDataMasukToko();

                        tmp.IdReferent = dt["IdReferent"].ToString();
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.Id_Status = dt["Id_Status"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.Brand = dt["Brand"].ToString();
                        tmp.Nomor_LD = dt["Nomor_LD"].ToString();
                        tmp.FromSiteDC = dt["FromSiteDC"].ToString();
                        tmp.NamaStatus = dt["NamaStatus"].ToString();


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

        [HttpPost("SentKedatanganToko")]
        public async Task<IActionResult> SentKedatanganToko(QueryModel<TransportTrackingDetailDataToko> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentKedatanganToko(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentProsesBongkarToko")]
        public async Task<IActionResult> SentProsesBongkarToko(QueryModel<TransportTrackingDetailDataToko> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentProsesBongkarToko(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("SentSelesaiBongkarToko")]
        public async Task<IActionResult> SentSelesaiBongkarToko(QueryModel<TransportTrackingDetailDataToko> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentSelesaiBongkarToko(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummary(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<GetSummaryMobil> Data = new List<GetSummaryMobil>();

            try
            {
                HeaderData = TransportTrackingDAService.GetHeaderPicklistTokoSummary(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetSummaryMobil tmp = new GetSummaryMobil();
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();

                        tmp.Type = dt["Type"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
                        tmp.Tanggal = Convert.ToDateTime(dt["AuditDateTime"]);
                        tmp.ToSideId = dt["ToSideId"].ToString();
                       
                        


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
        [HttpPost("GetDetailTrackingMobilDC")]
        public async Task<IActionResult> GetDetailTrackingMobilDC(QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<DetailTrackingMobil> Data = new List<DetailTrackingMobil>();

            try
            {
                HeaderData = TransportTrackingDAService.GetDetailTrackingMobilDC(_conString, data.Data.IdHeaderLPDC, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        DetailTrackingMobil tmp = new DetailTrackingMobil();

                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.Initial = dt["Initial"].ToString();
                        tmp.InitialCancel = dt["InitialCancel"].ToString();
                        tmp.Id_Tracking = dt["Id_Tracking"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();
                        tmp.Nomor_LD = dt["Nomor_LD"].ToString();
                        tmp.AuditDateTime = dt["AuditDateTime"].ToString();
                        tmp.IdStatus = dt["IdStatus"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();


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

        [HttpPost("GetHeaderPicklistTokoSummaryTotalRow")]
        public async Task<IActionResult> GetHeaderPicklistTokoSummaryTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetHeaderPicklistTokoSummaryTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("FindExpeditionData")]
        public async Task<IActionResult> FindExpeditionData(QueryModel<NoPolisiDataModel> data)
        {
            ResultModel<List<SearchExpeditionModel>> res = new ResultModel<List<SearchExpeditionModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<SearchExpeditionModel> Data = new List<SearchExpeditionModel>();

            try
            {
                HeaderData = TransportTrackingDAService.FindExpeditionData(_conString, data.Data.NoPolisi);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        SearchExpeditionModel tmp = new SearchExpeditionModel();

                        tmp.Type = dt["Type"].ToString();
                        tmp.Brand = dt["Brand"].ToString();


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

        [HttpPost("SentInboundData")]
        public async Task<IActionResult> SentInboundData(QueryModel<TransportTrackingDetailDataOutbound> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentInboundData(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentInboundDataSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSelesaiBongkar(QueryModel<TransportTrackingDetailDataOutbound> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentInboundDataSelesaiBongkar(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentMenungguMuatan")]
        public async Task<IActionResult> SentMenungguMuatan(QueryModel<SentScanLPDC> data)
        {
            DataTable dataTable = new DataTable();
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult = null;

            try
            {
                dataTable = TransportTrackingDAService.SentMenungguMuatan(data.Data.IdHeaderLPDC, _conString, data.locationid, data.userEmail);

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
                    res.Data = null;
                    res.isSuccess = false;
                    res.ErrorCode = "02";
                    res.ErrorMessage = "No data found.";
                    actionResult = NotFound(res);
                }
            }
            catch (SqlException ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "01";
                res.ErrorMessage = "Error validating TotalQty: " + ex.Message;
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
        [HttpPost("CekLMDulu")]
        public async Task<IActionResult> CekLMDulu(QueryModel<TransportTrackingDetailDataOutboundLM> data)
        {
            ResultModel<List<NoPolisiData>> res = new ResultModel<List<NoPolisiData>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiData> Data = new List<NoPolisiData>();

            try
            {

                DataTable GetData = TransportTrackingDAService.ListToDataTable<SentLoadingManifest>(data.Data.TransportTrackingLoadingManifest, data.userEmail, data.userAction, data.userActionDate, "");


               

                HeaderData = TransportTrackingDAService.CekLMDulu(_conString, data, GetData);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiData tmp = new NoPolisiData();

                        
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.IdStatus = dt["Id_Status"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.TositeId = dt["ToSideId"].ToString();
                        tmp.Type = dt["Type"].ToString();
                      
                        tmp.StatusName = dt["Nama_Status"].ToString();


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


        [HttpGet("GetDetailFotoTrackingMobilDC/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{locationid}")]
        public async Task<IActionResult> GetLogBookFile(string IdStatus, string IdHeaderLPDC, string idtracking, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            List<TransportTrackingFile> Data = new List<TransportTrackingFile>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetDetailFotoTrackingMobilDC(_conString, IdStatus, IdHeaderLPDC, idtracking, locationid);

                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TransportTrackingFile tmp = new TransportTrackingFile
                        {
                            Id = Convert.ToInt32(dt["IdDetailFileOutboundDC"]),
                            IdLogBook = Convert.ToInt32(dt["Id_Tracking"]),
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
        [HttpPost("CancelData")]
        public async Task<IActionResult> CancelData(QueryModel<SentScanLPDCCancel> data)
        {
            DataTable dataTable = new DataTable();
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();
            ReturnMessageInsertDC dataResult = new ReturnMessageInsertDC();
            IActionResult actionResult = null;

            try
            {
                dataTable = TransportTrackingDAService.CancelData(_conString, data.Data.IdHeaderLPDC, data.Data.Reason, data.userEmail, data.locationid);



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

        [HttpPost("SentKedatanganSupplier")]
        public async Task<IActionResult> SentKedatanganSupplier(QueryModel<TransportTrackingDataSupplier> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

              

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentKedatanganSupplier(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetDataNoPolisiSupplier")]
        public async Task<IActionResult> GetDataNoPolisiSupplier(QueryModel<GetDataSupplierModel> data)
        {
            ResultModel<List<NoPolisiSupplierData>> res = new ResultModel<List<NoPolisiSupplierData>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiSupplierData> Data = new List<NoPolisiSupplierData>();

            try
            {
                HeaderData = TransportTrackingDAService.GetDataNoPolisiSupplier(_conString, data.Data.Plat_Nomor, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiSupplierData tmp = new NoPolisiSupplierData();
                        tmp.IdHeaderSupplier = dt["IdHeaderSupplier"].ToString();

                        tmp.Id_Status = dt["Id_Status"].ToString();
                        tmp.NamaSupplier = dt["NamaSupplier"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();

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

        [HttpPost("SentInboundDataSupplier")]
        public async Task<IActionResult> SentInboundDataSupplier(QueryModel<TransportTrackingDetailDataInboundSupplier> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentInboundDataSupplier(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentInboundDataSupplierSelesaiBongkar")]
        public async Task<IActionResult> SentInboundDataSupplierSelesaiBongkar(QueryModel<TransportTrackingDetailDataInboundSupplier> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentInboundDataSupplierSelesaiBongkar(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }


        [HttpPost("SentInboundDataSupplierMeninggalkanDC")]
        public async Task<IActionResult> SentInboundDataSupplierMeninggalkanDC(QueryModel<TransportTrackingDetailDataInboundSupplier> data)
        {
            var res = new ResultModel<ReturnMessageInsertDC>();
            var dataResult = new ReturnMessageInsertDC();

            IActionResult actionResult = null;

            try
            {
                DataTable GetData = TransportTrackingDAService.ListToDataTable<TransportTrackingTypeFile>(data.Data.TransportTrackingTypeFiles, data.userEmail, data.userAction, data.userActionDate, "");

                // Menggunakan ResultModel<ReturnMessageInsertDC> sebagai hasil dari SentOutboundData
                var result = TransportTrackingDAService.SentInboundDataSupplierMeninggalkanDC(data, GetData, _conString);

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
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("GetSummarySupplier")]
        public async Task<IActionResult> GetSummarySupplier(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<GetSummaryMobil> Data = new List<GetSummaryMobil>();

            try
            {
                HeaderData = TransportTrackingDAService.GetSummarySupplier(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetSummaryMobil tmp = new GetSummaryMobil();
                        tmp.IdHeaderLPDC = dt["IdHeaderSupplier"].ToString();
                        tmp.TransporterName = dt["NamaSupplier"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();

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

        [HttpPost("GetSummarySupplierTotalRow")]
        public async Task<IActionResult> GetSummarySupplierTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetSummarySupplierTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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
        [HttpPost("GetDetailTrackingMobilDCSupplier")]
        public async Task<IActionResult> GetDetailTrackingMobilDCSupplier(QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<NoPolisiSupplierDataModel>> res = new ResultModel<List<NoPolisiSupplierDataModel>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<NoPolisiSupplierDataModel> Data = new List<NoPolisiSupplierDataModel>();

            try
            {
                HeaderData = TransportTrackingDAService.GetDetailTrackingMobilDCSupplier(_conString, data.Data.IdHeaderLPDC, data.locationid);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        NoPolisiSupplierDataModel tmp = new NoPolisiSupplierDataModel();

                        tmp.IdHeaderSupplier = dt["IdHeaderSupplier"].ToString();
                        tmp.NamaSupplier = dt["NamaSupplier"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
                        tmp.Id_Status = dt["Id_Status"].ToString();
                        tmp.IdTrackingSupplier = dt["IdTrackingSupplier"].ToString();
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

        [HttpPost("GetAllHeaderPicklistTokoSummary")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummary(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<GetSummaryMobil> Data = new List<GetSummaryMobil>();

            try
            {
                HeaderData = TransportTrackingDAService.GetAllHeaderPicklistTokoSummary(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetSummaryMobil tmp = new GetSummaryMobil();
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();

                        tmp.Type = dt["Type"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();
                        tmp.Tanggal = Convert.ToDateTime(dt["AuditDateTime"]);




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

        [HttpPost("GetAllHeaderPicklistTokoSummaryTotalRow")]
        public async Task<IActionResult> GetAllHeaderPicklistTokoSummaryTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetAllHeaderPicklistTokoSummaryTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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



        [HttpPost("GetAllSummaryTokoReport")]
        public async Task<IActionResult> GetAllSummaryTokoReport(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<List<GetSummaryMobil>> res = new ResultModel<List<GetSummaryMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<GetSummaryMobil> Data = new List<GetSummaryMobil>();

            try
            {
                HeaderData = TransportTrackingDAService.GetAllSummaryTokoReport(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        GetSummaryMobil tmp = new GetSummaryMobil();
                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();

                        tmp.Type = dt["Type"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();
                        tmp.FromSiteId = dt["FromSideId"].ToString();
                        tmp.Tanggal = Convert.ToDateTime(dt["AuditDateTime"]);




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

        [HttpPost("GetAllSummaryTokoReportTotalRow")]
        public async Task<IActionResult> GetAllSummaryTokoReportTotalRow(QueryModel<AGetHeaderTrackingMobilModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            int ListData = 0;
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetAllSummaryTokoReportTotalRow(_conString, data.Data, Convert.ToInt32(_RowsOfPage));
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

        [HttpPost("GetDetailTrackingToko")]
        public async Task<IActionResult> GetDetailTrackingToko(QueryModel<DetailTrackingMobilModel> data)
        {
            ResultModel<List<DetailTrackingMobil>> res = new ResultModel<List<DetailTrackingMobil>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<DetailTrackingMobil> Data = new List<DetailTrackingMobil>();

            try
            {
                HeaderData = TransportTrackingDAService.GetDetailTrackingToko(_conString, data.Data.IdHeaderLPDC, data.Data.fromSiteId);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        DetailTrackingMobil tmp = new DetailTrackingMobil();

                        tmp.IdHeaderLPDC = dt["IdHeaderLPDC"].ToString();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.Initial = dt["Initial"].ToString();
                        tmp.InitialCancel = dt["InitialCancel"].ToString();
                        tmp.Id_Tracking = dt["Id_Tracking"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();
                        tmp.FromSiteID = dt["FromSideId"].ToString();
                        tmp.Nomor_LD = dt["Nomor_LD"].ToString();
                        tmp.AuditDateTime = dt["AuditDateTime"].ToString();
                        tmp.IdStatus = dt["IdStatus"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();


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


        [HttpGet("GetDetailFotoTrackingMobilToko/{IdStatus}/{IdHeaderLPDC}/{idtracking}/{fromSideID}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilToko(string IdStatus, string IdHeaderLPDC, string idtracking, string fromSideID)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            List<TransportTrackingFile> Data = new List<TransportTrackingFile>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetDetailFotoTrackingMobilToko(_conString, IdStatus, IdHeaderLPDC, idtracking, fromSideID);

                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TransportTrackingFile tmp = new TransportTrackingFile
                        {
                            Id = Convert.ToInt32(dt["IdDetailFileOutboundDC"]),
                            IdLogBook = Convert.ToInt32(dt["Id_Tracking"]),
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


        [HttpGet("GetDetailFotoTrackingMobilSupplierDC/{IdStatus}/{IdHeaderSupplier}/{idtrackingSupplier}/{locationid}")]
        public async Task<IActionResult> GetDetailFotoTrackingMobilSupplierDC(string IdStatus, string IdHeaderSupplier, string idtrackingSupplier, Int32 locationid)
        {
            ResultModel<List<TransportTrackingFile>> res = new ResultModel<List<TransportTrackingFile>>();
            List<TransportTrackingFile> Data = new List<TransportTrackingFile>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;

            try
            {
                HeaderData = TransportTrackingDAService.GetDetailFotoTrackingMobilSupplierDC(_conString, IdStatus, IdHeaderSupplier, idtrackingSupplier, locationid);

                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        TransportTrackingFile tmp = new TransportTrackingFile
                        {
                            Id = Convert.ToInt32(dt["IdDetailFileSupplier"]),
                            IdLogBook = Convert.ToInt32(dt["IdTrackingSupplier"]),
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


        [HttpPost("GetReportExpeditionDC")]
        public async Task<IActionResult> GetReportExpeditionDC(QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<List<ExpeditionReportDC>> res = new ResultModel<List<ExpeditionReportDC>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<ExpeditionReportDC> Data = new List<ExpeditionReportDC>();

            try
            {
                HeaderData = TransportTrackingDAService.GetReportExpeditionDC(_conString, data.Data.FromSide, data.Data.NameExpedition, data.Data.StartDate, data.Data.EndDate);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        ExpeditionReportDC tmp = new ExpeditionReportDC();
                        tmp.TransporterName = dt["TransporterName"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
                        tmp.Type = dt["Type"].ToString();
                        tmp.Jenis_Kendaraan = dt["Jenis_Kendaraan"].ToString();
                        tmp.ToSideId = dt["ToSideId"].ToString();
                        tmp.Nama_Status = dt["Nama_Status"].ToString();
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


        [HttpPost("GetReportSupplierDC")]
        public async Task<IActionResult> GetReportSupplierDC(QueryModel<ReportParamExpeditionDC> data)
        {
            ResultModel<List<SupplierReportDC>> res = new ResultModel<List<SupplierReportDC>>();
            DataTable HeaderData = new DataTable();
            IActionResult actionResult = null;
            List<SupplierReportDC> Data = new List<SupplierReportDC>();

            try
            {
                HeaderData = TransportTrackingDAService.GetReportSupplierDC(_conString, data.Data.FromSide, data.Data.NameExpedition, data.Data.StartDate, data.Data.EndDate);
                if (HeaderData.Rows.Count > 0)
                {
                    foreach (DataRow dt in HeaderData.Rows)
                    {
                        SupplierReportDC tmp = new SupplierReportDC();
                        tmp.NamaSupplier = dt["NamaSupplier"].ToString();
                        tmp.Plat_Nomor = dt["Plat_Nomor"].ToString();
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
    }
}
