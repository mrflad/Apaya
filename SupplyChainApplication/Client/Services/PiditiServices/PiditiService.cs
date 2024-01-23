using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Piditi;
using System.Net.Http.Json;

namespace SupplyChainApplication.Client.Services.PiditiServices
{

    public class PiditiService : IPiditiService

    {
        private readonly HttpClient _http;
        public PiditiService(HttpClient http)
        {
            _http = http;
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<ResultModel<List<GetDetailDataDC>>> GetDetailPicklist(int idHeaderPicklist)
        {
            ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiToFacade/GetDetailPicklist/{idHeaderPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<GetHeaderPicklist>>> GetHeaderPicklist(Int16 departureSite)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();


            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>($"api/PiditiToFacade/GetHeaderPicklist/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(decimal toSiteId)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();


            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>($"api/PiditiToFacade/GetHeaderPicklistToko/{toSiteId}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<GetHeaderDataDC>>> GetHeaderDataDC(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiToFacade/GetHeaderDataDC/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<GetDetailDataDC>>> GetDetailDataDC(int idHeaderDataDc)
        {
            ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiToFacade/GetDetailDataDC/{idHeaderDataDc}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<GetHeaderDataToko>>> GetHeaderDataToko(decimal departureSite)
        {
            ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiToFacade/GetDetailPicklist/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<GetDetailDataToko>>> GetDetailDataToko(int idHeaderDataToko)
        {
            ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiToFacade/GetDetailDataToko/{idHeaderDataToko}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        //s

        public async Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumber(decimal itemNo, string initials)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DetailData>>>($"api/PiditiToFacade/GetDetailDataByItemNoAndWaveNumber/{itemNo}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<List<ItemDetailsToko>>> GetItemDetailsToko(Int64 barcode, string noKoli)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsToko>>>($"api/PiditiToFacade/GetItemDetailsToko/{barcode}/{noKoli}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcode(Int64 barcode, string initials)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetails>>>($"api/PiditiToFacade/GetItemDetailsByBarcode/{barcode}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<byte[]>> GetReconciledDC(string departureSite, String WaveNumbers)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
               
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetReconciledDC/{departureSite}/{WaveNumbers}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<byte[]>> GetDataByWaveNumber(string initials)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetDataByWaveNumber/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(string initials, string noKolis)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetDataByWaveNumbertoko/{initials}/{noKolis}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<byte[]>> CreateQRCode(decimal departureSite)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/CreateQRCode/{departureSite}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<QueryModel<HeaderDetailPicklistModel>>> InsertHeaderAndDetailPicklist(QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<QueryModel<HeaderDetailPicklistModel>> res = new ResultModel<QueryModel<HeaderDetailPicklistModel>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiToFacade/InsertHeaderAndDetailPicklist", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<HeaderDetailPicklistModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
     


        public async Task<ResultModel<QueryModel<HeaderDetailDataDCModel>>> InsertHeaderAndDetailDataDC(QueryModel<HeaderDetailDataDCModel> File)
        {
            ResultModel<QueryModel<HeaderDetailDataDCModel>> res = new ResultModel<QueryModel<HeaderDetailDataDCModel>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataDCModel>>("api/PiditiToFacade/InsertHeaderAndDetailDataDC", File);

                if (!result.IsSuccessStatusCode)
                {
                    var errorResponse = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<HeaderDetailDataDCModel>>>();
                    if (errorResponse.ErrorMessage.Contains("QTY Tidak boleh lebih besar dari yang ada di DetailPicklist"))
                    {
                        // Spesifik handling untuk error validasi TotalQty
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "Error validasi TotalQty: " + errorResponse.ErrorMessage;
                        return res;
                    }
                    else
                    {
                        // Handling umum untuk error lainnya
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = errorResponse.ErrorMessage;
                        return res;
                    }
                }

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<HeaderDetailDataDCModel>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<List<ReconciledDC>>> GetReconciledDCHeader(string departureSite, String initials)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledDC>>>($"api/PiditiToFacade/GetReconciledDCHeader/{departureSite}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<List<ReconciledTokoHeader>>> GetReconciledTokoHeader(string toSiteId, String initials)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>($"api/PiditiToFacade/GetReconciledTokoHeader/{toSiteId}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task <List<LoadData>> LoadData(string waveNumber)
        {
            List<LoadData> res = new List<LoadData>();

            try
            {
                var result = await _http.GetFromJsonAsync<List<LoadData>>($"api/PiditiToFacade/LoadData/{waveNumber}");

                //if (result.isSuccess)
                //{
                //    res.Data = result.Data;

                //    res.isSuccess = result.isSuccess;
                //    res.ErrorCode = result.ErrorCode;
                //    res.ErrorMessage = result.ErrorMessage;

                //}
                //else
                //{
                //    res.Data = null;
                //    res.isSuccess = result.isSuccess;
                //    res.ErrorCode = result.ErrorCode;
                //    res.ErrorMessage = result.ErrorMessage;
                //}

                return result;
            }
            catch (Exception ex)
            {
                //res.Data = null;
                //res.isSuccess = false;
                //res.ErrorCode = "99";
                //res.ErrorMessage = ex.Message;
                return null;
            }
            //return result;
        }

        public async Task<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>> UpdateDetailDataDCStatus(QueryModel<DetailDataDCStatusUpdateModel> data)
        {
            ResultModel<QueryModel<DetailDataDCStatusUpdateModel>> res = new ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>();

            try
            {
              
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDCStatusUpdateModel>>("api/PiditiToFacade/UpdateDetailDataDCStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>> UpdateRejectDetailDataTokoStatus(QueryModel<UpdateRejectDetailDataTokoStatus> data)
        {
            ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateRejectDetailDataTokoStatus>>("api/PiditiToFacade/UpdateRejectDetailDataTokoStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }


        public async Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatus(QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiToFacade/UpdateDetailDataPicklistStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<InitialModel>> GenerateInitial()
        {
            ResultModel<InitialModel> res = new ResultModel<InitialModel>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<InitialModel>>($"api/PiditiToFacade/GenerateInitial/");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<byte[]>> GetInitialByIdHeaderPicklist(int idHeaderPicklist)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {

                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/PiditiToFacade/GetInitialByIdHeaderPicklist/{idHeaderPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<QueryModel<PicklistDetailUpdateModel>>> UpdateAndLogDetailPicklistTotalQty(QueryModel<PicklistDetailUpdateModel> File)
        {
            ResultModel<QueryModel<PicklistDetailUpdateModel>> res = new ResultModel<QueryModel<PicklistDetailUpdateModel>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistDetailUpdateModel>>("api/PiditiToFacade/UpdateAndLogDetailPicklistTotalQty", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<PicklistDetailUpdateModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<List<HistoryEditPicklistModel>>> GetHistoryEditPicklistByDetailId(int idDetailPicklist)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();


            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>($"api/PiditiToFacade/GetHistoryEditPicklistByDetailId/{idDetailPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }


        public async Task<ResultModel<List<HistoryRejectPicklistModel>>> GetHistoryRejectPicklistByDetailId(int idDetailPicklist)
        {
            ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();


            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>($"api/PiditiToFacade/GetHistoryRejectPicklistByDetailId/{idDetailPicklist}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<QueryModel<AllUpdateModelcs>>> UpdatePicklistStatus(QueryModel<AllUpdateModelcs> File)
        {
            ResultModel<QueryModel<AllUpdateModelcs>> res = new ResultModel<QueryModel<AllUpdateModelcs>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AllUpdateModelcs>>("api/PiditiToFacade/UpdatePicklistStatus", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllUpdateModelcs>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatus(QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiToFacade/UpdateApprovedStatus", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AllApprovedModelcs>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<List<DataNoKoli>>> GetDataNoKoli(string initials)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();


            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataNoKoli>>>($"api/PiditiToFacade/GetDataNoKoli/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }

        public async Task<ResultModel<QueryModel<HeaderDetailDataTokoModelInsert>>> InsertHeaderAndDetailDataToko(QueryModel<HeaderDetailDataTokoModelInsert> File)
        {
            ResultModel<QueryModel<HeaderDetailDataTokoModelInsert>> res = new ResultModel<QueryModel<HeaderDetailDataTokoModelInsert>>();

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataTokoModelInsert>>("api/PiditiToFacade/InsertHeaderAndDetailDataToko", File);

                if (!result.IsSuccessStatusCode)
                {
                    var errorResponse = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<HeaderDetailDataTokoModelInsert>>>();
                    if (errorResponse.ErrorMessage.Contains("QTY Tidak boleh lebih besar dari yang ada di DetailPicklist"))
                    {
                        // Spesifik handling untuk error validasi TotalQty
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = "Error validasi TotalQty: " + errorResponse.ErrorMessage;
                        return res;
                    }
                    else
                    {
                        // Handling umum untuk error lainnya
                        res.Data = null;
                        res.isSuccess = false;
                        res.ErrorCode = "99";
                        res.ErrorMessage = errorResponse.ErrorMessage;
                        return res;
                    }
                }

                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<HeaderDetailDataTokoModelInsert>>>();
                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;
            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<List<DataByInitialAndItemNo>>> GetDataByInitialAndItemNo(decimal itemNo, string initials)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();

            try
            {
                var result = await _http.GetFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>($"api/PiditiToFacade/GetDataByInitialAndItemNo/{itemNo}/{initials}");

                if (result.isSuccess)
                {
                    res.Data = result.Data;

                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = result.isSuccess;
                    res.ErrorCode = result.ErrorCode;
                    res.ErrorMessage = result.ErrorMessage;
                }

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

            }
            return res;
        }
        public async Task<ResultModel<QueryModel<HeaderDetailPicklistModel>>> InsertHeaderAndDetailPicklistTambahan(QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<QueryModel<HeaderDetailPicklistModel>> res = new ResultModel<QueryModel<HeaderDetailPicklistModel>>();

            try
            {

                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiToFacade/InsertHeaderAndDetailPicklistTambahan", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<HeaderDetailPicklistModel>>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = null;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
    }
}
