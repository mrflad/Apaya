using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.Shrinkage;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.DbModel;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Newtonsoft.Json.Linq;

namespace SupplyChainApplication.Client.Services.Shrinkage
{
    public class ShrinkageServices : IShrinkageServices
    {
        private readonly HttpClient _http;
        public ShrinkageServices(HttpClient http)
        {
            _http = http;
        }

        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        #region Get

        public async Task<ResultModel<List<ShrinkageDCLog>>> ShrinkageGetDCLog_BySiteCodeMY(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageGetDCLog_BySiteCodeMY", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageDCLog>>>();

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

        public async Task<ResultModel<List<ShrinkageDCLog>>> ShrinkageGetDCLog_UI(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<List<ShrinkageDCLog>> res = new ResultModel<List<ShrinkageDCLog>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageGetDCLog_UI", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageDCLog>>>();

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

        public async Task<ResultModel<int?>> ShrinkageGetDCLog_UITotalRow(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageGetDCLog_UITotalRow", data);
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

        public async Task<ResultModel<List<ShrinkageTarget>>> ShrinkageGetTarget_BySiteCodeMY(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageGetTarget_BySiteCodeMY", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageTarget>>>();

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

        public async Task<ResultModel<List<ShrinkageTarget>>> ShrinkageGetTarget_UI(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<List<ShrinkageTarget>> res = new ResultModel<List<ShrinkageTarget>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageGetTarget_UI", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageTarget>>>();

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

        public async Task<ResultModel<int?>> ShrinkageGetTarget_UITotalRow(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageGetTarget_UITotalRow", data);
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

        public async Task<ResultModel<List<ShrinkageMasterDalkot>>> ShrinkageGetMasterDalkot(string token, QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<List<ShrinkageMasterDalkot>> res = new ResultModel<List<ShrinkageMasterDalkot>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDalkot>>($"api/Shrinkage/ShrinkageGetMasterDalkot", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterDalkot>>>();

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

        public async Task<ResultModel<List<ShrinkageMasterDCLog>>> ShrinkageGetMasterDCLog(string token, QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<List<ShrinkageMasterDCLog>> res = new ResultModel<List<ShrinkageMasterDCLog>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDCLog>>($"api/Shrinkage/ShrinkageGetMasterDCLog", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterDCLog>>>();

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

        public async Task<ResultModel<List<ShrinkageMasterKorwil>>> ShrinkageGetMasterKorwil(string token, QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<List<ShrinkageMasterKorwil>> res = new ResultModel<List<ShrinkageMasterKorwil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterKorwil>>($"api/Shrinkage/ShrinkageGetMasterKorwil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterKorwil>>>();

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

        public async Task<ResultModel<List<ShrinkageMasterMonth>>> ShrinkageGetMasterMonth(string token, QueryModel<ShrinkageMasterMonth> data)
        {
            ResultModel<List<ShrinkageMasterMonth>> res = new ResultModel<List<ShrinkageMasterMonth>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterMonth>>($"api/Shrinkage/ShrinkageGetMasterMonth", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterMonth>>>();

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

        public async Task<ResultModel<List<ShrinkageMasterRM>>> ShrinkageGetMasterRM(string token, QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<List<ShrinkageMasterRM>> res = new ResultModel<List<ShrinkageMasterRM>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterRM>>($"api/Shrinkage/ShrinkageGetMasterRM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterRM>>>();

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

        public async Task<ResultModel<List<ShrinkageMasterSite>>> ShrinkageGetMasterSite(string token, QueryModel<ShrinkageMasterSite> data)
        {
            ResultModel<List<ShrinkageMasterSite>> res = new ResultModel<List<ShrinkageMasterSite>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterSite>>($"api/Shrinkage/ShrinkageGetMasterSite", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterSite>>>();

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

        public async Task<ResultModel<List<ShrinkageMasterYear>>> ShrinkageGetMasterYear(string token, QueryModel<ShrinkageMasterYear> data)
        {
            ResultModel<List<ShrinkageMasterYear>> res = new ResultModel<List<ShrinkageMasterYear>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterYear>>($"api/Shrinkage/ShrinkageGetMasterYear", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ShrinkageMasterYear>>>();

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

        public async Task<ResultModel<byte[]>> ShrinkageGetTemplateTarget(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageGetTemplateTarget", data);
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

        public async Task<ResultModel<byte[]>> ShrinkageGetTemplateDCLog(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageGetTemplateDCLog", data);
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

        public async Task<ResultModel<byte[]>> ShrinkageGetDCLogDownload(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageGetDCLogDownload", data);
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

        public async Task<ResultModel<byte[]>> ShrinkageGetTargetDownload(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageGetTargetDownload", data);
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

        public async Task<ResultModel<QueryModel<List<ShrinkageDCLog>>>> ShrinkageInsertDCLog(string token, QueryModel<List<ShrinkageDCLog>> data)
        {
            ResultModel<QueryModel<List<ShrinkageDCLog>>> res = new ResultModel<QueryModel<List<ShrinkageDCLog>>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageDCLog>>>($"api/Shrinkage/ShrinkageInsertDCLog", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ShrinkageDCLog>>>>();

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

        public async Task<ResultModel<QueryModel<List<ShrinkageTarget>>>> ShrinkageInsertTarget(string token, QueryModel<List<ShrinkageTarget>> data)
        {
            ResultModel<QueryModel<List<ShrinkageTarget>>> res = new ResultModel<QueryModel<List<ShrinkageTarget>>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageTarget>>>($"api/Shrinkage/ShrinkageInsertTarget", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ShrinkageTarget>>>>();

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

        public async Task<ResultModel<QueryModel<List<ShrinkageMasterSite>>>> ShrinkageInsertMasterSite(string token, QueryModel<List<ShrinkageMasterSite>> data)
        {
            ResultModel<QueryModel<List<ShrinkageMasterSite>>> res = new ResultModel<QueryModel<List<ShrinkageMasterSite>>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<List<ShrinkageMasterSite>>>($"api/Shrinkage/ShrinkageInsertMasterSite", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<List<ShrinkageMasterSite>>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageMasterDalkot>>> ShrinkageInsertMasterDalkot(string token, QueryModel<ShrinkageMasterDalkot> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDalkot>> res = new ResultModel<QueryModel<ShrinkageMasterDalkot>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDalkot>>($"api/Shrinkage/ShrinkageInsertMasterDalkot", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterDalkot>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageMasterDCLog>>> ShrinkageInsertMasterDCLog(string token, QueryModel<ShrinkageMasterDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageMasterDCLog>> res = new ResultModel<QueryModel<ShrinkageMasterDCLog>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterDCLog>>($"api/Shrinkage/ShrinkageInsertMasterDCLog", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterDCLog>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageMasterKorwil>>> ShrinkageInsertMasterKorwil(string token, QueryModel<ShrinkageMasterKorwil> data)
        {
            ResultModel<QueryModel<ShrinkageMasterKorwil>> res = new ResultModel<QueryModel<ShrinkageMasterKorwil>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterKorwil>>($"api/Shrinkage/ShrinkageInsertMasterKorwil", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterKorwil>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageMasterRM>>> ShrinkageInsertMasterRM(string token, QueryModel<ShrinkageMasterRM> data)
        {
            ResultModel<QueryModel<ShrinkageMasterRM>> res = new ResultModel<QueryModel<ShrinkageMasterRM>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageMasterRM>>($"api/Shrinkage/ShrinkageInsertMasterRM", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageMasterRM>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageTarget>>> ShrinkageUpdateTarget(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageUpdateTarget", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageTarget>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageTarget>>> ShrinkageDeleteTarget(string token, QueryModel<ShrinkageTarget> data)
        {
            ResultModel<QueryModel<ShrinkageTarget>> res = new ResultModel<QueryModel<ShrinkageTarget>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageTarget>>($"api/Shrinkage/ShrinkageDeleteTarget", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageTarget>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageDCLog>>> ShrinkageDeleteDCLog_Site(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageDeleteDCLog_Site", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageDCLog>>>();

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

        public async Task<ResultModel<QueryModel<ShrinkageDCLog>>> ShrinkageDeleteDCLog_ALL(string token, QueryModel<ShrinkageDCLog> data)
        {
            ResultModel<QueryModel<ShrinkageDCLog>> res = new ResultModel<QueryModel<ShrinkageDCLog>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<ShrinkageDCLog>>($"api/Shrinkage/ShrinkageDeleteDCLog_ALL", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<ShrinkageDCLog>>>();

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
