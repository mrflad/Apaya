using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Newtonsoft.Json.Linq;
using System.Xml.Linq;

namespace SupplyChainApplication.Client.Services.ImportTrackingV2
{
    public class ImportTrackingServices : IImportTrackingServices
    {
        private readonly HttpClient _http;
        public ImportTrackingServices(HttpClient http)
        {
            _http = http;
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }


        #region Insert

        public async Task<ResultModel<QueryModel<ImportDataV2>>> InsertImportHeader(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<QueryModel<ImportDataV2>> res = new ResultModel<QueryModel<ImportDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/InsertImportHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportDataV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDataV2>>> InsertImportPIHeader(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/InsertImportPIHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDataV2>>> InsertImportPIHeaderNew(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/InsertImportPIHeaderNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPODataV2>>> InsertImportPODetail(string token, QueryModel<ImportPODataV2> data)
        {
            ResultModel<QueryModel<ImportPODataV2>> res = new ResultModel<QueryModel<ImportPODataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODataV2>>($"api/ImportTracking/InsertImportPODetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPODataV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIHeaderETDV2>>> InsertImportPIHeaderETA(string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTracking/InsertImportPIHeaderETA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderETDV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIHeaderETDV2>>> InsertImportPIHeaderETD(string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderETDV2>> res = new ResultModel<QueryModel<ImportPIHeaderETDV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTracking/InsertImportPIHeaderETD", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderETDV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDetailV2>>> InsertImportPIDetail(string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTracking/InsertImportPIDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDetailV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDataV2>>> InsertImportAnalisa(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/InsertImportAnalisa", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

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

        #endregion

        #region Get

        #region IT

        public async Task<ResultModel<ImportPortResultV2>> GetPort(string token)
        {
            ResultModel<ImportPortResultV2> res = new ResultModel<ImportPortResultV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportPortResultV2>>($"api/ImportTracking/GetPort");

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

        public async Task<ResultModel<ImportCurrencyResultV2>> GetCurrency(string token)
        {
            ResultModel<ImportCurrencyResultV2> res = new ResultModel<ImportCurrencyResultV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<ImportCurrencyResultV2>>($"api/ImportTracking/GetCurrency");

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

        public async Task<ResultModel<ImportRequestVendorResultV2>> GetVendor(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportRequestVendorResultV2> res = new ResultModel<ImportRequestVendorResultV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetVendor", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportRequestVendorResultV2>>();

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

        public async Task<ResultModel<ImportRequestItemResultV2>> GetItem(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportRequestItemResultV2> res = new ResultModel<ImportRequestItemResultV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportRequestItemResultV2>>();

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

        public async Task<ResultModel<ImportPIPriceRespond>> GetPrice(string token, QueryModel<List<ImportPIPriceRequest>> data)
        {
            ResultModel<ImportPIPriceRespond> res = new ResultModel<ImportPIPriceRespond>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ImportPIPriceRequest>>>($"api/ImportTracking/GetPrice", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIPriceRespond>>();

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

        #endregion

        public async Task<ResultModel<List<ImportDataV2>>> GetImportHeader(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<List<ImportDataV2>> res = new ResultModel<List<ImportDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetImportHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportDataV2>>>();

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

        public async Task<ResultModel<int?>> GetImportHeaderTotalRow(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetImportHeaderTotalRow", data);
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

        public async Task<ResultModel<ImportHeaderV2>> GetImportHeaderById(string token, QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTracking/GetImportHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportHeaderV2>>();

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

        public async Task<ResultModel<ImportHeaderV2>> GetImportHeaderByIdCode(string token, QueryModel<ImportHeaderV2> data)
        {
            ResultModel<ImportHeaderV2> res = new ResultModel<ImportHeaderV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportHeaderV2>>($"api/ImportTracking/GetImportHeaderByIdCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportHeaderV2>>();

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

        public async Task<ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>>> GetImportHeaderTracking(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>> res = new ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetImportHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SupplyChainApplication.Shared.MainModel.ImportTracking.ImportTrackingV2>>>();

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

        public async Task<ResultModel<ImportDataV2>> GetImportDetail(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetImportDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportDataV2>>();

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

        public async Task<ResultModel<ImportDataV2>> GetImportDetailByIdCode(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetImportDetailByIdCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportDataV2>>();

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

        public async Task<ResultModel<ImportDataV2>> GetImportHeaderFile(string token, QueryModel<ImportDataV2> data)
        {
            ResultModel<ImportDataV2> res = new ResultModel<ImportDataV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportDataV2>>($"api/ImportTracking/GetImportHeaderFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportDataV2>>();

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

        public async Task<ResultModel<ImportPIContainerV2>> GetImportPIContainer(string token, QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<ImportPIContainerV2> res = new ResultModel<ImportPIContainerV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTracking/GetImportPIContainer", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIContainerV2>>();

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

        public async Task<ResultModel<List<ImportPIDetailV2>>> GetImportPIDetail(string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<List<ImportPIDetailV2>> res = new ResultModel<List<ImportPIDetailV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTracking/GetImportPIDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDetailV2>>>();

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

        public async Task<ResultModel<List<ImportPIDataV2>>> GetImportPIHeader(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportPIHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDataV2>>>();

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

        public async Task<ResultModel<int?>> GetImportPIHeaderTotalRow(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportPIHeaderTotalRow", data);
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

        public async Task<ResultModel<ImportPIDataV2>> GetImportPIHeaderById(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<ImportPIDataV2> res = new ResultModel<ImportPIDataV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/GetImportPIHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIDataV2>>();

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

        public async Task<ResultModel<ImportPIHeaderFileV2>> GetImportPIHeaderFile(string token, QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<ImportPIHeaderFileV2> res = new ResultModel<ImportPIHeaderFileV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTracking/GetImportPIHeaderFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIHeaderFileV2>>();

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

        public async Task<ResultModel<List<ImportPIHeaderTrackingV2>>> GetImportPIHeaderTracking(string token, QueryModel<ImportPIHeaderTrackingV2> data)
        {
            ResultModel<List<ImportPIHeaderTrackingV2>> res = new ResultModel<List<ImportPIHeaderTrackingV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderTrackingV2>>($"api/ImportTracking/GetImportPIHeaderTracking", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIHeaderTrackingV2>>>();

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

        public async Task<ResultModel<ImportPIRemarksV2>> GetImportPIRemarks(string token, QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<ImportPIRemarksV2> res = new ResultModel<ImportPIRemarksV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTracking/GetImportPIRemarks", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPIRemarksV2>>();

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

        public async Task<ResultModel<ImportPISellerBankV2>> GetImportPISellerBank(string token, QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<ImportPISellerBankV2> res = new ResultModel<ImportPISellerBankV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTracking/GetImportPISellerBank", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPISellerBankV2>>();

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

        public async Task<ResultModel<List<ImportMasterCurrencyV2>>> GetImportMasterCurrency(string token)
        {
            ResultModel<List<ImportMasterCurrencyV2>> res = new ResultModel<List<ImportMasterCurrencyV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterCurrencyV2>>>($"api/ImportTracking/GetImportMasterCurrency");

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

        public async Task<ResultModel<List<ImportMasterStatusV2>>> GetImportMasterStatus(string token)
        {
            ResultModel<List<ImportMasterStatusV2>> res = new ResultModel<List<ImportMasterStatusV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterStatusV2>>>($"api/ImportTracking/GetImportMasterStatus");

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

        public async Task<ResultModel<List<MasterCostV2>>> GetImportMasterCost(string token, QueryModel<MasterCostV2> data)
        {
            ResultModel<List<MasterCostV2>> res = new ResultModel<List<MasterCostV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<MasterCostV2>>($"api/ImportTracking/GetImportMasterCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<MasterCostV2>>>();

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

        public async Task<ResultModel<List<ImportPOHeaderV2>>> GetImportPOHeaderByIdPI(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<List<ImportPOHeaderV2>> res = new ResultModel<List<ImportPOHeaderV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/GetImportPOHeaderByIdPI", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPOHeaderV2>>>();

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

        public async Task<ResultModel<ImportPODataV2>> GetImportPOHeaderById(string token, QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<ImportPODataV2> res = new ResultModel<ImportPODataV2>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTracking/GetImportPOHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ImportPODataV2>>();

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

        public async Task<ResultModel<List<ImportPIHeaderETDV2>>> GetImportPIHeaderETA(string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTracking/GetImportPIHeaderETA", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIHeaderETDV2>>>();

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

        public async Task<ResultModel<List<ImportPIHeaderETDV2>>> GetImportPIHeaderETD(string token, QueryModel<ImportPIHeaderETDV2> data)
        {
            ResultModel<List<ImportPIHeaderETDV2>> res = new ResultModel<List<ImportPIHeaderETDV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderETDV2>>($"api/ImportTracking/GetImportPIHeaderETD", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIHeaderETDV2>>>();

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

        public async Task<ResultModel<List<ImportPOReceivingV2>>> GetImportPOReceiving(string token, QueryModel<ImportPOReceivingV2> data)
        {
            ResultModel<List<ImportPOReceivingV2>> res = new ResultModel<List<ImportPOReceivingV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOReceivingV2>>($"api/ImportTracking/GetImportPOReceiving", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPOReceivingV2>>>();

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

        public async Task<ResultModel<byte[]>> QuotationNonCeramic(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/QuotationNonCeramic", data);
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

        public async Task<ResultModel<byte[]>> QuotationCeramic(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/QuotationCeramic", data);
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

        public async Task<ResultModel<byte[]>> GetImportPIExport(string token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTracking/GetImportPIExport");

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

        public async Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterDestination(string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTracking/GetImportMasterDestination");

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

        public async Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterIncoTerm(string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTracking/GetImportMasterIncoTerm");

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

        public async Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterLoading(string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTracking/GetImportMasterLoading");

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

        public async Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterTOP(string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTracking/GetImportMasterTOP");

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

        public async Task<ResultModel<List<ImportMasterDestinationV2>>> GetImportMasterEBSCIC(string token)
        {
            ResultModel<List<ImportMasterDestinationV2>> res = new ResultModel<List<ImportMasterDestinationV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTracking/GetImportMasterEBSCIC");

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

        public async Task<ResultModel<byte[]>> GetImportSuggestFile(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportSuggestFile", data);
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

        public async Task<ResultModel<byte[]>> GetImportAnalisaFile(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportAnalisaFile", data);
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

        public async Task<ResultModel<byte[]>> GetImportPIFile(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportPIFile", data);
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

        public async Task<ResultModel<byte[]>> GetImportPIExportCost(string token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTracking/GetImportPIExportCost");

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

        public async Task<ResultModel<byte[]>> GetImportPIExportOutstanding(string token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<byte[]>>($"api/ImportTracking/GetImportPIExportOutstanding");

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

        public async Task<ResultModel<List<ImportPOCost_2_V2>>> GetImportPOCost(string token, QueryModel<ImportPOCost_2_V2> data)
        {
            ResultModel<List<ImportPOCost_2_V2>> res = new ResultModel<List<ImportPOCost_2_V2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOCost_2_V2>>($"api/ImportTracking/GetImportPOCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPOCost_2_V2>>>();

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

        public async Task<ResultModel<List<ImportPIExportV2>>> GetImportProgress(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIExportV2>> res = new ResultModel<List<ImportPIExportV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportProgress", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIExportV2>>>();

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

        public async Task<ResultModel<int?>> GetImportProgressTotalRow(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportProgressTotalRow", data);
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

        ///////////////////////////////// NEW ////////////////////////////////////////////////////
        public async Task<ResultModel<int?>> GetImportPIHeaderIdStatusTotalRow(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportPIHeaderIdStatusTotalRow", data);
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

        public async Task<ResultModel<List<ImportPIDataV2>>> GetImportPIHeaderIdStatus(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<List<ImportPIDataV2>> res = new ResultModel<List<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/GetImportPIHeaderIdStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ImportPIDataV2>>>();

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


        public async Task<ResultModel<List<Year>>> GetYear(string token)
        {
            ResultModel<List<Year>> res = new ResultModel<List<Year>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<Year>>>($"api/ImportTracking/GetYear");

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

        public async Task<ResultModel<byte[]>> GetImportPIExportDownload(QueryModel<ImportPIDataDownloadV2> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataDownloadV2>>($"api/ImportTracking/GetImportPIExportDownload", data);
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
        #endregion

        #region Update

        public async Task<ResultModel<QueryModel<ImportPIDataV2>>> UpdateImportPIHeaderStatus(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/UpdateImportPIHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIHeaderV2>>> UpdateImportPIHeaderPayment(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/UpdateImportPIHeaderPayment", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIHeaderV2>>> UpdateImportPIHeaderDP(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/UpdateImportPIHeaderDP", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDataV2>>> UpdateImportPIHeaderNew(string token, QueryModel<ImportPIDataV2> data)
        {
            ResultModel<QueryModel<ImportPIDataV2>> res = new ResultModel<QueryModel<ImportPIDataV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDataV2>>($"api/ImportTracking/UpdateImportPIHeaderNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDataV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDetailV2>>> UpdateImportPIDetailStatus(string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTracking/UpdateImportPIDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDetailV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIDetailV2>>> UpdateImportPIDetail(string token, QueryModel<ImportPIDetailV2> data)
        {
            ResultModel<QueryModel<ImportPIDetailV2>> res = new ResultModel<QueryModel<ImportPIDetailV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIDetailV2>>($"api/ImportTracking/UpdateImportPIDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIDetailV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPODetailV2>>> UpdateImportPODetailCost(string token, QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTracking/UpdateImportPODetailCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPODetailV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPODetailV2>>> UpdateImportPODetailCostStatus(string token, QueryModel<ImportPODetailV2> data)
        {
            ResultModel<QueryModel<ImportPODetailV2>> res = new ResultModel<QueryModel<ImportPODetailV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPODetailV2>>($"api/ImportTracking/UpdateImportPODetailCostStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPODetailV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPISellerBankV2>>> UpdateImportPISellerBank(string token, QueryModel<ImportPISellerBankV2> data)
        {
            ResultModel<QueryModel<ImportPISellerBankV2>> res = new ResultModel<QueryModel<ImportPISellerBankV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPISellerBankV2>>($"api/ImportTracking/UpdateImportPISellerBank", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPISellerBankV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIRemarksV2>>> UpdateImportPIRemarks(string token, QueryModel<ImportPIRemarksV2> data)
        {
            ResultModel<QueryModel<ImportPIRemarksV2>> res = new ResultModel<QueryModel<ImportPIRemarksV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIRemarksV2>>($"api/ImportTracking/UpdateImportPIRemarks", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIRemarksV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIContainerV2>>> UpdateImportPIContainer(string token, QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTracking/UpdateImportPIContainer", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIContainerV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIHeaderV2>>> UpdateImportPIHeaderOther(string token, QueryModel<ImportPIHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderV2>> res = new ResultModel<QueryModel<ImportPIHeaderV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderV2>>($"api/ImportTracking/UpdateImportPIHeaderOther", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIContainerV2>>> UpdateImportPIContainerStatus(string token, QueryModel<ImportPIContainerV2> data)
        {
            ResultModel<QueryModel<ImportPIContainerV2>> res = new ResultModel<QueryModel<ImportPIContainerV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIContainerV2>>($"api/ImportTracking/UpdateImportPIContainerStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIContainerV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIOtherCostV2>>> UpdateImportPIOtherCost(string token, QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTracking/UpdateImportPIOtherCost", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIOtherCostV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPIOtherCostV2>>> UpdateImportPIOtherCostStatus(string token, QueryModel<ImportPIOtherCostV2> data)
        {
            ResultModel<QueryModel<ImportPIOtherCostV2>> res = new ResultModel<QueryModel<ImportPIOtherCostV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIOtherCostV2>>($"api/ImportTracking/UpdateImportPIOtherCostStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIOtherCostV2>>>();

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

        public async Task<ResultModel<QueryModel<ImportPOHeaderV2>>> UpdateImportPONotes(string token, QueryModel<ImportPOHeaderV2> data)
        {
            ResultModel<QueryModel<ImportPOHeaderV2>> res = new ResultModel<QueryModel<ImportPOHeaderV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPOHeaderV2>>($"api/ImportTracking/UpdateImportPONotes", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPOHeaderV2>>>();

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

        #endregion

        #region Delete

        public async Task<ResultModel<QueryModel<ImportPIHeaderFileV2>>> DeleteImportAnalisaFile(string token, QueryModel<ImportPIHeaderFileV2> data)
        {
            ResultModel<QueryModel<ImportPIHeaderFileV2>> res = new ResultModel<QueryModel<ImportPIHeaderFileV2>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ImportPIHeaderFileV2>>($"api/ImportTracking/DeleteImportAnalisaFile", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ImportPIHeaderFileV2>>>();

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

        #endregion

    }

}
