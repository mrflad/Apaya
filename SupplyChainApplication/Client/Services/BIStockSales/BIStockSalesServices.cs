using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.BIStockSales;
using System.Net.Http.Json;

namespace SupplyChainApplication.Client.Services.BIStockSales
{
    public class BIStockSalesServices : IBIStockSalesServices
    {

        private readonly HttpClient _http;
        public BIStockSalesServices(HttpClient http)
        {
            _http = http;
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public async Task<ResultModel<List<BIStockSalesModel>>> GetBIStockSalesData(string token, QueryModel<BIStockSalesData> data)
        {
            ResultModel<List<BIStockSalesModel>> res = new ResultModel<List<BIStockSalesModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                _http.Timeout = TimeSpan.FromMilliseconds(1800000);
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesData>>($"api/BIStockSales/GetBIStockSalesData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesModel>>>();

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

        public async Task<ResultModel<int?>> GetBIStockSalesDataTotalRow(string token, QueryModel<BIStockSalesData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesData>>($"api/BIStockSales/GetBIStockSalesDataTotalRow", data);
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

        public async Task<ResultModel<byte[]>> BIStockSalesGetDownload(QueryModel<BIStockSalesDownload> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesDownload>>($"api/BIStockSales/BIStockSalesGetDownload", data);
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

        public async Task<ResultModel<List<BIStockSalesCategory>>> BIStockSalesGetCategory(string token, QueryModel<BIStockSalesCategory> data)
        {
            ResultModel<List<BIStockSalesCategory>> res = new ResultModel<List<BIStockSalesCategory>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesCategory>>($"api/BIStockSales/BIStockSalesGetCategory", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesCategory>>>();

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
