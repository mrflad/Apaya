using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ReceiveWMS;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Newtonsoft.Json.Linq;

namespace SupplyChainApplication.Client.Services.ReceiveWMS
{
    public class ReceiveWMSServices : IReceiveWMSServices
    {
        private readonly HttpClient _http;
        public ReceiveWMSServices(HttpClient http)
        {
            _http = http;
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        #region Get

        public async Task<ResultModel<List<ReceiveWMSHeader>>> GetReceiveWMSHeaderStatus(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSHeader>>>();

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

        public async Task<ResultModel<List<ReceiveWMSHeader>>> GetReceiveWMSHeaderPage(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSHeader>> res = new ResultModel<List<ReceiveWMSHeader>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSHeaderPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSHeader>>>();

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

        public async Task<ResultModel<int?>> GetReceiveWMSHeaderPageTotal(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSHeaderPageTotal", data);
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

        public async Task<ResultModel<List<ReceiveWMSTrailer>>> GetReceiveWMSSCALETrailerIdPage(string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSTrailer>> res = new ResultModel<List<ReceiveWMSTrailer>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMS/GetReceiveWMSSCALETrailerIdPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSTrailer>>>();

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

        public async Task<ResultModel<int?>> GetReceiveWMSSCALETrailerIdPageTotal(string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMS/GetReceiveWMSSCALETrailerIdPageTotal", data);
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

        public async Task<ResultModel<ReceiveWMSHeader>> GetReceiveWMSHeader(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSHeader", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();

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

        public async Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSChecker(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSChecker", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        public async Task<ResultModel<List<ReceiveWMSDetail>>> GetReceiveWMSDetail(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<List<ReceiveWMSDetail>> res = new ResultModel<List<ReceiveWMSDetail>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSDetail>>>();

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

        public async Task<ResultModel<List<ReceiveWMSStatus>>> GetReceiveWMSStatus(string token, QueryModel<string> data)
        {
            ResultModel<List<ReceiveWMSStatus>> res = new ResultModel<List<ReceiveWMSStatus>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMS/GetReceiveWMSStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSStatus>>>();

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

        public async Task<ResultModel<List<ReceiveWMSMasterItem>>> GetReceiveWMSBarcode(string token, QueryModel<ReceiveWMSMasterItem> data)
        {
            ResultModel<List<ReceiveWMSMasterItem>> res = new ResultModel<List<ReceiveWMSMasterItem>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSMasterItem>>($"api/ReceiveWMS/GetReceiveWMSBarcode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSMasterItem>>>();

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

        public async Task<ResultModel<ReceiveWMSHeader>> GetReceiveWMSHeaderByTrailerId(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<ReceiveWMSHeader> res = new ResultModel<ReceiveWMSHeader>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSHeaderByTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeader>>();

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

        public async Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSCheckerByUser(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/GetReceiveWMSCheckerByUser", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        public async Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSCheckerByUserPage(string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMS/GetReceiveWMSCheckerByUserPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        public async Task<ResultModel<int?>> GetReceiveWMSCheckerByUserPageTotal(string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMS/GetReceiveWMSCheckerByUserPageTotal", data);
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

        public async Task<ResultModel<List<ReceiveWMSChecker>>> GetReceiveWMSCheckLicencePlate(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<ReceiveWMSChecker>> res = new ResultModel<List<ReceiveWMSChecker>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/GetReceiveWMSCheckLicencePlate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSChecker>>>();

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

        public async Task<ResultModel<List<ReceiveWMSScaleData>>> GetReceiveWMSSCALE(string token, QueryModel<ReceiveWMSScaleData> data)
        {
            ResultModel<List<ReceiveWMSScaleData>> res = new ResultModel<List<ReceiveWMSScaleData>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSScaleData>>($"api/ReceiveWMS/GetReceiveWMSSCALE", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSScaleData>>>();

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

        public async Task<ResultModel<bool>> GetReceiveWMSCheckTrailerId(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/GetReceiveWMSCheckTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;
                }
                else
                {
                    res.Data = false;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                }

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

        public async Task<ResultModel<byte[]>> GetReceiveWMSDetailDownload(string token, QueryModel<ReceiveWMSDetailDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSDetailDownload>>($"api/ReceiveWMS/GetReceiveWMSDetailDownload", data);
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

        public async Task<ResultModel<byte[]>> GetReceiveWMSCheckerDownload(string token, QueryModel<ReceiveWMSCheckerDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSCheckerDownload>>($"api/ReceiveWMS/GetReceiveWMSCheckerDownload", data);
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

        public async Task<ResultModel<List<ReceiveWMSReportReceiptTrailer>>> GetReceiveDataTrailer(string token, QueryModel<ReceiveWMSReportReceiptTrailer> data)
        {
            ResultModel<List<ReceiveWMSReportReceiptTrailer>> res = new ResultModel<List<ReceiveWMSReportReceiptTrailer>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSReportReceiptTrailer>>($"api/ReceiveWMS/GetReceiveDataTrailer", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSReportReceiptTrailer>>>();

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

        public async Task<ResultModel<List<ReceiveWMSReportReceiptTrailer>>> GetReceiveDataTrailerAddReceipt(string token, QueryModel<ReceiveWMSReportReceiptTrailer> data)
        {
            ResultModel<List<ReceiveWMSReportReceiptTrailer>> res = new ResultModel<List<ReceiveWMSReportReceiptTrailer>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSReportReceiptTrailer>>($"api/ReceiveWMS/GetReceiveDataTrailerAddReceipt", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSReportReceiptTrailer>>>();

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

        public async Task<ResultModel<List<ReceiveWMSDispCode>>> GetReceiveDataDispCode(string token, QueryModel<ReceiveWMSDispCode> data)
        {
            ResultModel<List<ReceiveWMSDispCode>> res = new ResultModel<List<ReceiveWMSDispCode>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSDispCode>>($"api/ReceiveWMS/GetReceiveDataDispCode", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSDispCode>>>();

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

        public async Task<ResultModel<byte[]>> GetReceiveWMSTemplateUploadTrailer(string token, QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMS/GetReceiveWMSTemplateUploadTrailer", data);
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

        public async Task<ResultModel<byte[]>> GetReceiveWMSTemplateUOM(string token, QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/ReceiveWMS/GetReceiveWMSTemplateUOM", data);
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

        public async Task<ResultModel<List<ReceiveWMSItemUOM>>> GetReceiveWMSSCALEItemUOMNewPage(string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMS/GetReceiveWMSSCALEItemUOMNewPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSItemUOM>>>();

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

        public async Task<ResultModel<int?>> GetReceiveWMSSCALEItemUOMNewPageTotal(string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMS/GetReceiveWMSSCALEItemUOMNewPageTotal", data);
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

        public async Task<ResultModel<List<ReceiveWMSItemUOM>>> ReceiveWMSSCALEItemUOMUpdatePage(string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<List<ReceiveWMSItemUOM>> res = new ResultModel<List<ReceiveWMSItemUOM>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMS/ReceiveWMSSCALEItemUOMUpdatePage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ReceiveWMSItemUOM>>>();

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

        public async Task<ResultModel<int?>> ReceiveWMSSCALEItemUOMUpdatePageTotal(string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMS/ReceiveWMSSCALEItemUOMUpdatePageTotal", data);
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

        public async Task<ResultModel<byte[]>> ReceiveWMSGetReportLPN(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/ReceiveWMSGetReportLPN", data);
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

        public async Task<ResultModel<byte[]>> ReceiveWMSGetReportLPNChecker(string token, QueryModel<ReceiveWMSChecker> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSChecker>>($"api/ReceiveWMS/ReceiveWMSGetReportLPNChecker", data);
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

        #region Insert

        public async Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> InsertReceiveWMSChecker(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new ();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/InsertReceiveWMSChecker", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        public async Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> InsertReceiveWMSHeaderAndDetail(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/InsertReceiveWMSHeaderAndDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        public async Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> InsertReceiveWMSDetail(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/InsertReceiveWMSDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        #region Update

        public async Task<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>> UpdateReceiveWMSCheckerStatus(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeaderDetail>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/UpdateReceiveWMSCheckerStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeaderDetail>>>();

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

        public async Task<ResultModel<QueryModel<ReceiveWMSHeader>>> UpdateReceiveWMSHeaderStatus(string token, QueryModel<ReceiveWMSHeader> data)
        {
            ResultModel<QueryModel<ReceiveWMSHeader>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeader>>($"api/ReceiveWMS/UpdateReceiveWMSHeaderStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSHeader>>>();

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

        public async Task<ResultModel<QueryModel<ReceiveWMSGeneralModel>>> UpdateReceiveWMSSCALEStatus(string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMS/UpdateReceiveWMSSCALEStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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

        public async Task<ResultModel<QueryModel<ReceiveWMSGeneralModel>>> UpdateReceiveWMSSCALE(string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<QueryModel<ReceiveWMSGeneralModel>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMS/UpdateReceiveWMSSCALE", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ReceiveWMSGeneralModel>>>();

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

        #region SCALE

        public async Task<ResultModel<List<SCALEItemUOM>>> GetItemUOMs(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<SCALEItemUOM>> res = new ResultModel<List<SCALEItemUOM>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/GetItemUOMs", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<SCALEItemUOM>>>();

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

        public async Task<ResultModel<List<RespondValiedateCont>>> ContainersValidate(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<List<RespondValiedateCont>> res = new ResultModel<List<RespondValiedateCont>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/ContainersValidate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<RespondValiedateCont>>>();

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

        public async Task<ResultModel<ReceiveWMSGeneralModel>> receiptcheckin(string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<ReceiveWMSGeneralModel> res = new ResultModel<ReceiveWMSGeneralModel>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMS/receiptcheckin", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSGeneralModel>>();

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

        public async Task<ResultModel<ReceiveWMSGeneralModel>> LocatePending(string token, QueryModel<ReceiveWMSGeneralModel> data)
        {
            ResultModel<ReceiveWMSGeneralModel> res = new ResultModel<ReceiveWMSGeneralModel>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSGeneralModel>>($"api/ReceiveWMS/LocatePending", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSGeneralModel>>();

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

        public async Task<ResultModel<ReceiveWMSTrailerData>> AssignedToTrailerId(string token, QueryModel<ReceiveWMSTrailerData> data)
        {
            ResultModel<ReceiveWMSTrailerData> res = new ResultModel<ReceiveWMSTrailerData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSTrailerData>>($"api/ReceiveWMS/AssignedToTrailerId", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSTrailerData>>();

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

        public async Task<ResultModel<ReceiveWMSHeaderDetail>> DetailUpdateQty(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/DetailUpdateQty", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeaderDetail>>();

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

        public async Task<ResultModel<ReceiveWMSHeaderDetail>> DeletedReceiptDetails(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/DeletedReceiptDetails", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeaderDetail>>();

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

        public async Task<ResultModel<ReceiveWMSHeaderDetail>> DeletedReceipt(string token, QueryModel<ReceiveWMSHeaderDetail> data)
        {
            ResultModel<ReceiveWMSHeaderDetail> res = new ResultModel<ReceiveWMSHeaderDetail>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSHeaderDetail>>($"api/ReceiveWMS/DeletedReceipt", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSHeaderDetail>>();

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

        public async Task<ResultModel<ReceiveWMSItemUOMData>> itemUnitOfMeasuresApiNew(string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<ReceiveWMSItemUOMData> res = new ResultModel<ReceiveWMSItemUOMData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMS/itemUnitOfMeasuresApiNew", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSItemUOMData>>();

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

        public async Task<ResultModel<ReceiveWMSItemUOMData>> itemUnitOfMeasuresApiUpdate(string token, QueryModel<ReceiveWMSItemUOMData> data)
        {
            ResultModel<ReceiveWMSItemUOMData> res = new ResultModel<ReceiveWMSItemUOMData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ReceiveWMSItemUOMData>>($"api/ReceiveWMS/itemUnitOfMeasuresApiUpdate", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ReceiveWMSItemUOMData>>();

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

    }
}
