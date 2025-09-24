using Irony.Parsing;
using Newtonsoft.Json.Linq;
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

        //public async Task<ResultModel<List<GetDetailDataDC>>> GetDetailPicklist(int idHeaderPicklist)
        //{
        //    ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiToFacade/GetDetailPicklist/{idHeaderPicklist}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        public async Task<ResultModel<List<GetHeaderPicklist>>> GetHeaderPicklist(QueryModel<GetHeaderPicklistModel> data, string Token)
        {
            ResultModel<List<GetHeaderPicklist>> res = new ResultModel<List<GetHeaderPicklist>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiToFacade/GetHeaderPicklist", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklist>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<int?>> GetHeaderPicklistALL(QueryModel<GetHeaderPicklistModel> data, string Token)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistModel>>($"api/PiditiToFacade/GetHeaderPicklistALL", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistToko(string Token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetHeaderPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<GetHeaderDataDC>>> GetHeaderDataDC(decimal departureSite)
        //{
        //    ResultModel<List<GetHeaderDataDC>> res = new ResultModel<List<GetHeaderDataDC>>();

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataDC>>>($"api/PiditiToFacade/GetHeaderDataDC/{departureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}
        //public async Task<ResultModel<List<GetDetailDataDC>>> GetDetailDataDC(int idHeaderDataDc)
        //{
        //    ResultModel<List<GetDetailDataDC>> res = new ResultModel<List<GetDetailDataDC>>();

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataDC>>>($"api/PiditiToFacade/GetDetailDataDC/{idHeaderDataDc}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}
        //public async Task<ResultModel<List<GetHeaderDataToko>>> GetHeaderDataToko(decimal departureSite)
        //{
        //    ResultModel<List<GetHeaderDataToko>> res = new ResultModel<List<GetHeaderDataToko>>();

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetHeaderDataToko>>>($"api/PiditiToFacade/GetDetailPicklist/{departureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}
        //public async Task<ResultModel<List<GetDetailDataToko>>> GetDetailDataToko(int idHeaderDataToko)
        //{
        //    ResultModel<List<GetDetailDataToko>> res = new ResultModel<List<GetDetailDataToko>>();

        //    try
        //    {
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetDetailDataToko>>>($"api/PiditiToFacade/GetDetailDataToko/{idHeaderDataToko}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}
        //s

        public async Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumber(QueryModel<DetailDataDataDC> data, string Token)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiToFacade/GetDetailDataByItemNoAndWaveNumber", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<ItemDetailsToko>>> GetItemDetailsToko(QueryModel<ItemDetailsTokoModel> data, string Token)
        {
            ResultModel<List<ItemDetailsToko>> res = new ResultModel<List<ItemDetailsToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsTokoModel>>($"api/PiditiToFacade/GetItemDetailsToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetailsToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<ItemDetailsTokoLott>>> GetItemDetailsTokoLott(string token, Int64 barcode, string noKoli)
        //{
        //    ResultModel<List<ItemDetailsTokoLott>> res = new ResultModel<List<ItemDetailsTokoLott>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsTokoLott>>>($"api/PiditiToFacade/GetItemDetailsTokoLott/{barcode}/{noKoli}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        public async Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcode(QueryModel<ItemDetailsModel> data, string Token)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiToFacade/GetItemDetailsByBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetails>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<ItemDetailsLott>>> GetItemLottable2ByBarcode(string token, Int64 barcode, string initials, int DepartureSite)
        //{
        //    ResultModel<List<ItemDetailsLott>> res = new ResultModel<List<ItemDetailsLott>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<ItemDetailsLott>>>($"api/PiditiToFacade/GetItemLottable2ByBarcode/{barcode}/{initials}/{DepartureSite}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        public async Task<ResultModel<List<ItemDetails>>> GetItemDetailsByBarcodess(QueryModel<NokoliModel> data, string Token)
        {
            ResultModel<List<ItemDetails>> res = new ResultModel<List<ItemDetails>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NokoliModel>>($"api/PiditiToFacade/GetItemDetailsByBarcodess", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemDetails>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<byte[]>> GetReconciledDC(QueryModel<KoliDataModel> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiToFacade/GetReconciledDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<byte[]>> GetDataByWaveNumber(QueryModel<KoliDataModel> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiToFacade/GetDataByWaveNumber", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<byte[]>> GetDataByWaveNumbertoko(QueryModel<KoliDataTokoModel> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataTokoModel>>($"api/PiditiToFacade/GetDataByWaveNumbertoko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessagePicklist>> InsertHeaderAndDetailPicklist(string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiToFacade/InsertHeaderAndDetailPicklist", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataDC(string token, QueryModel<HeaderDetailDataDCModel> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataDCModel>>("api/PiditiToFacade/InsertHeaderAndDetailDataDC", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<List<ReconciledDC>>> GetReconciledDCHeader(QueryModel<ReconciledDCGet> data, string Token)
        {
            ResultModel<List<ReconciledDC>> res = new ResultModel<List<ReconciledDC>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiToFacade/GetReconciledDCHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledDC>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<ReconciledTokoHeader>>> GetReconciledTokoHeader(QueryModel<ReconciledTokoGet> data, string Token)
        {
            ResultModel<List<ReconciledTokoHeader>> res = new ResultModel<List<ReconciledTokoHeader>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledTokoGet>>($"api/PiditiToFacade/GetReconciledTokoHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReconciledTokoHeader>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task <List<LoadData>> LoadData(string token, string waveNumber, int toSideId)
        {
            List<LoadData> res = new List<LoadData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.GetFromJsonAsync<List<LoadData>>($"api/PiditiToFacade/LoadData/{waveNumber}/{toSideId}");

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

        public async Task<ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>> UpdateDetailDataDCStatus(string token, QueryModel<DetailDataDCStatusUpdateModel> data)
        {
            ResultModel<QueryModel<DetailDataDCStatusUpdateModel>> res = new ResultModel<QueryModel<DetailDataDCStatusUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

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

        public async Task<ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>> UpdateRejectDetailDataTokoStatus(string token, QueryModel<UpdateRejectDetailDataTokoStatus> data)
        {
            ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>> res = new ResultModel<QueryModel<UpdateRejectDetailDataTokoStatus>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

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


        public async Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatus(string token, QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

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

        public async Task<ResultModel<QueryModel<PicklistUpdateModel>>> UpdateDetailDataPicklistStatusToko(string token, QueryModel<PicklistUpdateModel> data)
        {
            ResultModel<QueryModel<PicklistUpdateModel>> res = new ResultModel<QueryModel<PicklistUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<PicklistUpdateModel>>("api/PiditiToFacade/UpdateDetailDataPicklistStatusToko", data);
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
        public async Task<ResultModel<byte[]>> GetInitialByIdHeaderPicklist(QueryModel<KoliDataModel> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiToFacade/GetInitialByIdHeaderPicklist", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<QueryModel<PicklistDetailUpdateModel>>> UpdateAndLogDetailPicklistTotalQty(string token, QueryModel<PicklistDetailUpdateModel> File)
        {
            ResultModel<QueryModel<PicklistDetailUpdateModel>> res = new ResultModel<QueryModel<PicklistDetailUpdateModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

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

        public async Task<ResultModel<List<HistoryEditPicklistModel>>> GetHistoryEditPicklistByDetailId(QueryModel<ReconciledDCModel> data, string Token)
        {
            ResultModel<List<HistoryEditPicklistModel>> res = new ResultModel<List<HistoryEditPicklistModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiToFacade/GetHistoryEditPicklistByDetailId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryEditPicklistModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<List<HistoryRejectPicklistModel>>> GetHistoryRejectPicklistByDetailId(QueryModel<ReconciledDCModel> data, string Token)
        {
            ResultModel<List<HistoryRejectPicklistModel>> res = new ResultModel<List<HistoryRejectPicklistModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCModel>>($"api/PiditiToFacade/GetHistoryRejectPicklistByDetailId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryRejectPicklistModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<QueryModel<AllUpdateModelcs>>> UpdatePicklistStatus(string token, QueryModel<AllUpdateModelcs> File)
        {
            ResultModel<QueryModel<AllUpdateModelcs>> res = new ResultModel<QueryModel<AllUpdateModelcs>>();

            try
            {

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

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
        public async Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatus(string token, QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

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

        public async Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateApprovedStatusToko(string token, QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiToFacade/UpdateApprovedStatusToko", File);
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

       

        public async Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataToko(string token, QueryModel<HeaderDetailDataTokoModelInsert> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailDataTokoModelInsert>>("api/PiditiToFacade/InsertHeaderAndDetailDataToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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
        public async Task<ResultModel<List<DataByInitialAndItemNo>>> GetDataByInitialAndItemNo(QueryModel<DataByInitialAndItemNoModel> data, string Token)
        {
            ResultModel<List<DataByInitialAndItemNo>> res = new ResultModel<List<DataByInitialAndItemNo>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataByInitialAndItemNoModel>>($"api/PiditiToFacade/GetDataByInitialAndItemNo", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataByInitialAndItemNo>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessagePicklist>> InsertHeaderAndDetailPicklistTambahan(string token, QueryModel<HeaderDetailPicklistModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailPicklistModel>>("api/PiditiToFacade/InsertHeaderAndDetailPicklistTambahan", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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


        public async Task<ResultModel<byte[]>> GetDataSJKoli(QueryModel<KoliDataModel> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiToFacade/GetDataSJKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<HistoryInitialWithStatus>>> GetHistoryInitialWithStatus(QueryModel<KoliDataModel> data, string Token)
        {
            ResultModel<List<HistoryInitialWithStatus>> res = new ResultModel<List<HistoryInitialWithStatus>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiToFacade/GetHistoryInitialWithStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<HistoryInitialWithStatus>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessagePicklist>> InsertMasterItem(string token, QueryModel<MasterItemModel> File)
        {
            ResultModel<ReturnMessagePicklist> res = new ResultModel<ReturnMessagePicklist>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<MasterItemModel>>("api/PiditiToFacade/InsertMasterItem", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessagePicklist>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<List<Item>>> GetItemByItemNoMasterItem(QueryModel<ItemModel> data, string Token)
        {
            ResultModel<List<Item>> res = new ResultModel<List<Item>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemModel>>($"api/PiditiToFacade/GetItemByItemNoMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<Item>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<List<DataScale>>> GetDetailDataDCScale(QueryModel<DataScale> Data, string token)
        {
            ResultModel<List<DataScale>> res = new ResultModel<List<DataScale>>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>("api/PiditiToFacade/GetDetailDataDCScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataScale>>>();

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


        public async Task<ResultModel<bool>> UpdateInternalShimpentScale(QueryModel<DataScale> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>("api/PiditiToFacade/UpdateInternalShimpentScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }


        public async Task<ResultModel<bool>> InsertDataRekonsileDCScale(QueryModel<DataScale> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataScale>>("api/PiditiToFacade/InsertDataRekonsileDCScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<bool>> SentDataScale(QueryModel<List<DataScale>> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>("api/PiditiToFacade/SentDataScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }

        public async Task<ResultModel<bool>> UpdateDetailDataDCScale(QueryModel<List<DataScale>> Data, string token)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<DataScale>>>("api/PiditiToFacade/UpdateDetailDataDCScale", Data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;
            }

            return res;
        }
        public async Task<ResultModel<QueryModel<EditItemName>>> UpdateItemName(string token, QueryModel<EditItemName> data)
        {
            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiToFacade/UpdateItemName", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<EditItemName>>>();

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
        public async Task<ResultModel<List<NoKoliData>>> GetDataByNoKoli(QueryModel<NoKoliDataModel> data, string Token)
        {
            ResultModel<List<NoKoliData>> res = new ResultModel<List<NoKoliData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoKoliDataModel>>($"api/PiditiToFacade/GetDataByNoKoli", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<NoKoliData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<byte[]>> GetHistoryInitialWithStatusDownload(QueryModel<KoliDataModel> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<KoliDataModel>>($"api/PiditiToFacade/GetHistoryInitialWithStatusDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<DetailData>>> GetDetailDataByItemNoAndWaveNumberDC(QueryModel<DetailDataDataDC> data, string Token)
        {
            ResultModel<List<DetailData>> res = new ResultModel<List<DetailData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DetailDataDataDC>>($"api/PiditiToFacade/GetDetailDataByItemNoAndWaveNumberDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailData>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<GetWavenumberDC>>> GetWavenumberDC(QueryModel<ReconciledDCGet> data, string Token)
        {
            ResultModel<List<GetWavenumberDC>> res = new ResultModel<List<GetWavenumberDC>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReconciledDCGet>>($"api/PiditiToFacade/GetWavenumberDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetWavenumberDC>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<QueryModel<RejectWaveNumberDCModel>>> RejectWaveNumberDCALL(string token, QueryModel<RejectWaveNumberDCModel> data)
        {
            ResultModel<QueryModel<RejectWaveNumberDCModel>> res = new ResultModel<QueryModel<RejectWaveNumberDCModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<RejectWaveNumberDCModel>>("api/PiditiToFacade/RejectWaveNumberDCALL", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectWaveNumberDCModel>>>();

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

        public async Task<ResultModel<List<SugestBarangRusakToko>>> GetDataSugestBarangRusakToko(QueryModel<DataByBarangRusakTokoSuggest> data, string Token)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoSuggest>>($"api/PiditiToFacade/GetDataSugestBarangRusakToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SugestBarangRusakToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessageInsertDC>> InsertSugestBarangRusakToko(string token, QueryModel<HeaderDetailSuggestBarangRusakInsert> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsert>>("api/PiditiToFacade/InsertSugestBarangRusakToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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
       
        public async Task<ResultModel<List<GetHeaderBarangBermasalah>>> GetHeaderBarangBermasalahDC(string Token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiToFacade/GetHeaderBarangBermasalahDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<ADetailSuggestBarangRusak>>> GetDetailSuggestBarangRusak(QueryModel<DataSuggestBA> data, string Token)
        {
            ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiToFacade/GetDetailSuggestBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<List<ADetailSuggestBarangRusak>>> GetDetailSuggestBarangRusakDC(QueryModel<DataSuggestBA> data, string Token)
        {
            ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiToFacade/GetDetailSuggestBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<byte[]>> GetDetailSuggestBarangRusakDownload(QueryModel<DataSuggestBADownload> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBADownload>>($"api/PiditiToFacade/GetDetailSuggestBarangRusakDownload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessageInsertDC>> InsertBarangRusakToko(string token, QueryModel<HeaderDetailBarangRusakTokoInsert> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailBarangRusakTokoInsert>>("api/PiditiToFacade/InsertBarangRusakToko", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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
        public async Task<ResultModel<List<SugestBarangRusakToko>>> SugestBarangRusakTokoPerItem(QueryModel<DataByBarangRusakTokoPeritem> data, string Token)
        {
            ResultModel<List<SugestBarangRusakToko>> res = new ResultModel<List<SugestBarangRusakToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataByBarangRusakTokoPeritem>>($"api/PiditiToFacade/SugestBarangRusakTokoPerItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SugestBarangRusakToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<QueryModel<AllApprovedModelcs>>> UpdateReadBarangRusakDC(string token, QueryModel<AllApprovedModelcs> File)
        {
            ResultModel<QueryModel<AllApprovedModelcs>> res = new ResultModel<QueryModel<AllApprovedModelcs>>();

            try
            {

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<AllApprovedModelcs>>("api/PiditiToFacade/UpdateReadBarangRusakDC", File);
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
        public async Task<ResultModel<Root>> SendDocumentData(string token, List<Document> data, string initial)
        {
            ResultModel<Root> res = new ResultModel<Root>();

            try
            {
                // Bersihkan dan tambahkan header baru
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                // Kirim data dengan parameter initial sebagai query string
                var result = await _http.PostAsJsonAsync($"api/PiditiToFacade/SendDocumentData?initial={initial}", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Root>>();

                // Map respons ke ResultModel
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

        public async Task<ResultModel<List<AddOn>>> GetDataByBarcode(QueryModel<AddOnModelInsert> data, string Token)
        {
            ResultModel<List<AddOn>> res = new ResultModel<List<AddOn>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AddOnModelInsert>>($"api/PiditiToFacade/GetDataByBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AddOn>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderAndDetailDataTokoPicklistTampungan(string token, QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<AHeaderDetailDataTokoModelInsertPicklistTampungan>>("api/PiditiToFacade/InsertHeaderAndDetailDataTokoPicklistTampungan", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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
        public async Task<ResultModel<QueryModel<EditItemName>>> UpdateShipmentIDToko(string token, QueryModel<EditItemName> data)
        {
            ResultModel<QueryModel<EditItemName>> res = new ResultModel<QueryModel<EditItemName>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<EditItemName>>("api/PiditiToFacade/UpdateShipmentIDToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<EditItemName>>>();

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
        public async Task<ResultModel<ReturnMessageInsertDC>> SendDataTR(string token, QueryModel<AllHeaderDetailTrackingSendTR> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<AllHeaderDetailTrackingSendTR>>("api/PiditiToFacade/SendDataTR", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessageInsertDC>> InsertTrackingUser(string token, QueryModel<HeaderDetaiTrackingUserInsert> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetaiTrackingUserInsert>>("api/PiditiToFacade/InsertTrackingUser", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<List<GetDetailTrackingUserModel>>> GetDetailTrackingUser(QueryModel<GetDetailTRDC> data, string Token)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiToFacade/GetDetailTrackingUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        //public async Task<ResultModel<List<DetailDataBarsakToko>>> GetDetailDataBarsakToko(string token, Int32 tosideid, string initials, string itemNo)
        //{
        //    ResultModel<List<DetailDataBarsakToko>> res = new ResultModel<List<DetailDataBarsakToko>>();


        //    try
        //    {


        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<DetailDataBarsakToko>>>($"api/PiditiToFacade/GetDetailDataBarsakToko/{tosideid}/{initials}/{itemNo}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}
        public async Task<ResultModel<QueryModel<ApprovedStatusDC>>> UpdateApprovedBarangRusakDC(string token, QueryModel<ApprovedStatusDC> File)
        {
            ResultModel<QueryModel<ApprovedStatusDC>> res = new ResultModel<QueryModel<ApprovedStatusDC>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ApprovedStatusDC>>("api/PiditiToFacade/UpdateApprovedBarangRusakDC", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ApprovedStatusDC>>>();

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

        public async Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForPicklistToko(QueryModel<GetHeaderPicklistTokoModel> data, string Token)
        {
            ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetTotalPagesForPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

       
       
        public async Task<ResultModel<List<ItemNoBA>>> GetItemDetailsByNoBANya(QueryModel<NoBaModel> data, string Token)
        {
            ResultModel<List<ItemNoBA>> res = new ResultModel<List<ItemNoBA>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<NoBaModel>>($"api/PiditiToFacade/GetItemDetailsByNoBANya", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ItemNoBA>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForSuggestBarangRusakDC(QueryModel<GetHeaderPicklistTokoModel> data, string Token)
        {
            ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetTotalPagesForSuggestBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
      
        public async Task<ResultModel<List<GetHeaderTrackingUser>>> GetHeaderTrackingUserDC(QueryModel<GetHeaderPicklistTokoModel> data, string Token)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetHeaderTrackingUserDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

      

        //public async Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForPicklistDCSearch(string toSiteId, Int32 pageSize, string initial, string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();


        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");





        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiToFacade/GetTotalPagesForPicklistDCSearch/{toSiteId}/{pageSize}/{initial}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        //public async Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForPicklistDC(string toSiteId, Int32 pageSize, string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();


        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiToFacade/GetTotalPagesForPicklistDC/{toSiteId}/{pageSize}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        public async Task<ResultModel<List<GetDetailTrackingUserModel>>> GetDetailTrackingUserDC(QueryModel<GetDetailTRDC> data, string Token)
        {
            ResultModel<List<GetDetailTrackingUserModel>> res = new ResultModel<List<GetDetailTrackingUserModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailTRDC>>($"api/PiditiToFacade/GetDetailTrackingUserDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetDetailTrackingUserModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

      


        public async Task<ResultModel<List<GetHeaderTrackingUser>>> TrackingUser(QueryModel<GetHeaderPicklistTokoModel> data, string Token)
        {
            ResultModel<List<GetHeaderTrackingUser>> res = new ResultModel<List<GetHeaderTrackingUser>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetHeaderPicklistTokoModel>>($"api/PiditiToFacade/TrackingUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderTrackingUser>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForTrackingUserTokoNoSearch(string toSiteId, Int32 pageSize, string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();


        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiToFacade/GetTotalPagesForTrackingUserTokoNoSearch/{toSiteId}/{pageSize}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        //public async Task<ResultModel<List<GetTotalPagesForPicklistToko>>> GetTotalPagesForTrackingUserTokoSearch(string toSiteId, Int32 pageSize, string initial, string token)
        //{
        //    ResultModel<List<GetTotalPagesForPicklistToko>> res = new ResultModel<List<GetTotalPagesForPicklistToko>>();


        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");





        //        var result = await _http.GetFromJsonAsync<ResultModel<List<GetTotalPagesForPicklistToko>>>($"api/PiditiToFacade/GetTotalPagesForTrackingUserTokoSearch/{toSiteId}/{pageSize}/{initial}");

        //        if (result.isSuccess)
        //        {
        //            res.Data = result.Data;

        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;
        //            res.isSuccess = result.isSuccess;
        //            res.ErrorCode = result.ErrorCode;
        //            res.ErrorMessage = result.ErrorMessage;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;

        //    }
        //    return res;
        //}

        public async Task<ResultModel<byte[]>> GetHeaderSuggestBarsakTokoReport(string Token, QueryModel<BAReportParam> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParam>>($"api/PiditiToFacade/GetHeaderSuggestBarsakTokoReport", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<QueryModel<UpdateTRTracking>>> UpdateTRStatus(string token, QueryModel<UpdateTRTracking> File)
        {
            ResultModel<QueryModel<UpdateTRTracking>> res = new ResultModel<QueryModel<UpdateTRTracking>>();

            try
            {

                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<UpdateTRTracking>>("api/PiditiToFacade/UpdateTRStatus", File);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<UpdateTRTracking>>>();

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

        public async Task<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>> UpdateRejectItemBarangRusak(string token, QueryModel<RejectItemSuggestBarangRusakDC> data)
        {
            ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>("api/PiditiToFacade/UpdateRejectItemBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>>();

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

        public async Task<ResultModel<List<GetHeaderBarangBermasalah>>> GetHeaderBarangBermasalah(string Token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiToFacade/GetHeaderBarangBermasalah", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>> UpdateCancelAllBA(string token, QueryModel<RejectItemSuggestBarangRusakDC> data)
        {
            ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>> res = new ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<RejectItemSuggestBarangRusakDC>>("api/PiditiToFacade/UpdateCancelAllBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<RejectItemSuggestBarangRusakDC>>>();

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

        public async Task<ResultModel<ReturnMessageInsertDC>> InsertHeaderDetailEditBarangRusak(string token, QueryModel<InsertHeaderEditBarangRusakModel> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>("api/PiditiToFacade/InsertHeaderDetailEditBarangRusak", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<List<DetailHistoryEditBarangRusakModel>>> GetDetailHistoryEditBarangRusak(QueryModel<GetDetailHistoryEdit> data, string Token)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiToFacade/GetDetailHistoryEditBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailHistoryEditBarangRusakModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<QueryModel<GetDetailHistoryEdit>>> SentDataRevisiBarangRusak(string token, QueryModel<GetDetailHistoryEdit> data)
        {
            ResultModel<QueryModel<GetDetailHistoryEdit>> res = new ResultModel<QueryModel<GetDetailHistoryEdit>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>("api/PiditiToFacade/SentDataRevisiBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<GetDetailHistoryEdit>>>();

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

        public async Task<ResultModel<List<GetHeaderBarangBermasalah>>> GetHeaderBarangBermasalahDCSummary(string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<List<GetHeaderBarangBermasalah>> res = new ResultModel<List<GetHeaderBarangBermasalah>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiToFacade/GetHeaderBarangBermasalahDCSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderBarangBermasalah>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<ResultModel<List<ADetailSuggestBarangRusak>>> CancelBarangRusakGetData(QueryModel<GetDetailSuggestBarangBermasalahPerItem> data, string Token)
        {
            ResultModel<List<ADetailSuggestBarangRusak>> res = new ResultModel<List<ADetailSuggestBarangRusak>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailSuggestBarangBermasalahPerItem>>($"api/PiditiToFacade/CancelBarangRusakGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<ReturnMessageInsertDC>> InsertEditBarangBermasalahReject(string token, QueryModel<InsertHeaderEditBarangRusakModel> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<InsertHeaderEditBarangRusakModel>>("api/PiditiToFacade/InsertEditBarangBermasalahReject", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<List<DetailHistoryEditBarangRusakModel>>> GetDetailHistoryEditBarangRusakDC(QueryModel<GetDetailHistoryEdit> data, string Token)
        {
            ResultModel<List<DetailHistoryEditBarangRusakModel>> res = new ResultModel<List<DetailHistoryEditBarangRusakModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDetailHistoryEdit>>($"api/PiditiToFacade/GetDetailHistoryEditBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailHistoryEditBarangRusakModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<List<TransferRequestStatusDetailModel>>> RequestReportingServiceTransferRequest(QueryModel<GetReportingService> data, string Token)
        {
            ResultModel<List<TransferRequestStatusDetailModel>> res = new ResultModel<List<TransferRequestStatusDetailModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetReportingService>>($"api/PiditiToFacade/RequestReportingServiceTransferRequest", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<TransferRequestStatusDetailModel>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<int?>> GetTotalPagesForSuggestBarangRusakDC(string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiToFacade/GetTotalPagesForSuggestBarangRusakDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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



        public async Task<ResultModel<int?>> GetTotalPagesForHeaderSuggestBarsakToko(string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiToFacade/GetTotalPagesForHeaderSuggestBarsakToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        public async Task<ResultModel<List<ADetailRejectBarangRusak>>> GetDetailHistoryRejectBarangRusak(QueryModel<DataSuggestBA> data, string Token)
        {
            ResultModel<List<ADetailRejectBarangRusak>> res = new ResultModel<List<ADetailRejectBarangRusak>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiToFacade/GetDetailHistoryRejectBarangRusak", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailRejectBarangRusak>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<int?>> GetTotalPagesForHeaderPicklistToko(string token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetTotalPagesForHeaderPicklistToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<ResultModel<List<GetHeaderPicklistToko>>> GetHeaderPicklistTokoSummary(string Token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<List<GetHeaderPicklistToko>> res = new ResultModel<List<GetHeaderPicklistToko>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<GetHeaderPicklistToko>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<int?>> GetTotalPagesForHeaderPicklistTokoSummary(string token, QueryModel<AGetHeaderPicklistTokoModel> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AGetHeaderPicklistTokoModel>>($"api/PiditiToFacade/GetTotalPagesForHeaderPicklistTokoSummary", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<ResultModel<int?>> GetHeaderSuggestBarsakDCSummaryTotalRow(string token, QueryModel<SummaryHeaderBarangBermasalahData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<SummaryHeaderBarangBermasalahData>>($"api/PiditiToFacade/GetHeaderSuggestBarsakDCSummaryTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
        public async Task<ResultModel<List<DataNoKoli>>> GetDataIdApproved(QueryModel<DataNoKoliModel> data, string Token)
        {
            ResultModel<List<DataNoKoli>> res = new ResultModel<List<DataNoKoli>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataNoKoliModel>>($"api/PiditiToFacade/GetDataIdApproved", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DataNoKoli>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<List<PiditiAddItem>>> GetDataTambahItemToko(QueryModel<GetItemoNoAddItem> data, string Token)
        {
            ResultModel<List<PiditiAddItem>> res = new ResultModel<List<PiditiAddItem>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetItemoNoAddItem>>($"api/PiditiToFacade/GetDataTambahItemToko", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PiditiAddItem>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<ReturnMessageInsertDC>> InsertAddItemBarangRusak(string token, QueryModel<InsertAddItemBarangRusakToko> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<InsertAddItemBarangRusakToko>>("api/PiditiToFacade/InsertAddItemBarangRusak", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<byte[]>> GetDatCheckerDC(QueryModel<GetDataCheckerDC> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiToFacade/GetDatCheckerDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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



        public async Task<ResultModel<ReturnMessageInsertDC>> CheckItemPicklist(string token, QueryModel<CheckHeaderDetailDataDCModel> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<CheckHeaderDetailDataDCModel>>("api/PiditiToFacade/CheckItemPicklist", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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
        public async Task<ResultModel<byte[]>> GetBarangRusakReportDC(string Token, QueryModel<BAReportParamDC> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BAReportParamDC>>($"api/PiditiToFacade/GetBarangRusakReportDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<ReturnMessageInsertDC>> AGetNoBAExisting(string token, QueryModel<AGetNoBAExistingInsert> File)
        {
            ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var resault = await _http.PostAsJsonAsync<QueryModel<AGetNoBAExistingInsert>>("api/PiditiToFacade/AGetNoBAExisting", File);
                var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

                res.Data = result.Data;
                res.isSuccess = result.isSuccess;
                res.ErrorCode = result.ErrorCode;
                res.ErrorMessage = result.ErrorMessage;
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

        public async Task<ResultModel<QueryModel<CancelBeritaAcara>>> CancelAllBA(string token, QueryModel<CancelBeritaAcara> data)
        {
            ResultModel<QueryModel<CancelBeritaAcara>> res = new ResultModel<QueryModel<CancelBeritaAcara>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<CancelBeritaAcara>>("api/PiditiToFacade/CancelAllBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CancelBeritaAcara>>>();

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
        //////////////////////////////////////////////////////////////NEW////////////////////////////////////////////////////////////////////////////////////

        public async Task<ResultModel<List<AItemDetailsAddNoKoli>>> GetItemDetailsByInitialAddItem(QueryModel<ItemDetailsModel> data, string Token)
        {
            ResultModel<List<AItemDetailsAddNoKoli>> res = new ResultModel<List<AItemDetailsAddNoKoli>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ItemDetailsModel>>($"api/PiditiToFacade/GetItemDetailsByInitialAddItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AItemDetailsAddNoKoli>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<byte[]>> GetDataScaleDC(QueryModel<GetDataCheckerDC> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<GetDataCheckerDC>>($"api/PiditiToFacade/GetDataScaleDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<List<ANoBA>>> GetNoBA(QueryModel<ANoBAParam> data, string Token)
        {
            ResultModel<List<ANoBA>> res = new ResultModel<List<ANoBA>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ANoBAParam>>($"api/PiditiToFacade/GetNoBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ANoBA>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<List<ADetailNoBA>>> GetDataDetailNoBA(QueryModel<ADetailNoBAParam> data, string Token)
        {
            ResultModel<List<ADetailNoBA>> res = new ResultModel<List<ADetailNoBA>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ADetailNoBAParam>>($"api/PiditiToFacade/GetDataDetailNoBA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailNoBA>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
        public async Task<ResultModel<Root>> SendAutoTR(string token, List<Document> data)
        {
            ResultModel<Root> res = new ResultModel<Root>();

            try
            {
                // Bersihkan dan tambahkan header baru
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                // Kirim data dengan parameter initial sebagai query string
                var result = await _http.PostAsJsonAsync($"api/PiditiToFacade/SendAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Root>>();

                // Map respons ke ResultModel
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

        public async Task<ResultModel<List<ADetailItemAutoTR>>> GetDetailAutoTRItem(QueryModel<DataSuggestBA> data, string Token)
        {
            ResultModel<List<ADetailItemAutoTR>> res = new ResultModel<List<ADetailItemAutoTR>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiToFacade/GetDetailAutoTRItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailItemAutoTR>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<Root>> SendAutoTRAgain(string token, List<Document> data)
        {
            ResultModel<Root> res = new ResultModel<Root>();

            try
            {
                // Bersihkan dan tambahkan header baru
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                // Kirim data dengan parameter initial sebagai query string
                var result = await _http.PostAsJsonAsync($"api/PiditiToFacade/SendAutoTRAgain", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<Root>>();

                // Map respons ke ResultModel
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


        //public async Task<ResultModel<ReturnMessageInsertDC>> InsertSugestBarangRusakTokoAutoTR(string token, QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> File)
        //{
        //    ResultModel<ReturnMessageInsertDC> res = new ResultModel<ReturnMessageInsertDC>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        //        var resault = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>("api/PiditiToFacade/InsertSugestBarangRusakTokoAutoTR", File);
        //        var result = await resault.Content.ReadFromJsonAsync<ResultModel<ReturnMessageInsertDC>>();

        //        res.Data = result.Data;
        //        res.isSuccess = result.isSuccess;
        //        res.ErrorCode = result.ErrorCode;
        //        res.ErrorMessage = result.ErrorMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        res.Data = null;
        //        res.isSuccess = false;
        //        res.ErrorCode = "99";
        //        res.ErrorMessage = ex.Message;
        //    }
        //    return res;
        //}



        public async Task<ResultModel<List<DetailDataInsertReturn>>> InsertSugestBarangRusakTokoAutoTR(QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR> data, string Token)
        {
            ResultModel<List<DetailDataInsertReturn>> res = new ResultModel<List<DetailDataInsertReturn>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<HeaderDetailSuggestBarangRusakInsertAutoTR>>($"api/PiditiToFacade/InsertSugestBarangRusakTokoAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<DetailDataInsertReturn>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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

        public async Task<ResultModel<List<AGetReportSentTRList>>> GetReportSentTR(QueryModel<DataSuggestBA> data, string Token)
        {
            ResultModel<List<AGetReportSentTRList>> res = new ResultModel<List<AGetReportSentTRList>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiToFacade/GetReportSentTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AGetReportSentTRList>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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


        public async Task<ResultModel<List<ADetailSuggestBarangRusakAutoTR>>> GetDetailSuggestBarangRusakAutoTR(QueryModel<DataSuggestBA> data, string Token)
        {
            ResultModel<List<ADetailSuggestBarangRusakAutoTR>> res = new ResultModel<List<ADetailSuggestBarangRusakAutoTR>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<DataSuggestBA>>($"api/PiditiToFacade/GetDetailSuggestBarangRusakAutoTR", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ADetailSuggestBarangRusakAutoTR>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }
                else
                {
                    res.Data = null;
                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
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
    }
}
