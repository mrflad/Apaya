using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.AutoWave;
using System.Net.Http.Json;
using SupplyChainApplication.Shared.DbModel;

namespace SupplyChainApplication.Client.Services.AutoWave
{
    public class AutoWaveServices : IAutoWaveServices
    {
        private readonly HttpClient _http;
        public AutoWaveServices(HttpClient http)
        {
            _http = http;
        }

        #region Get

        public async Task<ResultModel<List<AutoWaveHeader>>> GetAutoWaveHeaderPage(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<List<AutoWaveHeader>> res = new ResultModel<List<AutoWaveHeader>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/GetAutoWaveHeaderPage", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveHeader>>>();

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

        public async Task<ResultModel<int?>> GetAutoWaveHeaderPageTotal(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/GetAutoWaveHeaderPageTotal", data);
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

        public async Task<ResultModel<AutoWaveData>> GetAutoWaveData(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/GetAutoWaveData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<AutoWaveData>>();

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

        public async Task<ResultModel<AutoWaveData>> GetAutoWaveTROts(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<AutoWaveData> res = new ResultModel<AutoWaveData>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/GetAutoWaveTROts", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<AutoWaveData>>();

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

        public async Task<ResultModel<List<AutoWaveStatus>>> GetAutoWaveStatus(string token, QueryModel<string> data)
        {
            ResultModel<List<AutoWaveStatus>> res = new ResultModel<List<AutoWaveStatus>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/AutoWave/GetAutoWaveStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveStatus>>>();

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

        public async Task<ResultModel<byte[]>> GetAutoWaveDownload(string token, QueryModel<AutoWaveHeader> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWave/GetAutoWaveDownload", data);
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

        public async Task<ResultModel<QueryModel<AutoWaveData>>> InsertAutoWaveData(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/InsertAutoWaveData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveData>>>();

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

        public async Task<ResultModel<QueryModel<AutoWaveHeader>>> UpdateAutoWaveHeaderById(string token, QueryModel<AutoWaveHeader> data)
        {
            ResultModel<QueryModel<AutoWaveHeader>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWave/UpdateAutoWaveHeaderById", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveHeader>>>();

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

        public async Task<ResultModel<QueryModel<AutoWaveData>>> UpdateAutoWaveDetailStatus(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/UpdateAutoWaveDetailStatus", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveData>>>();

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

        public async Task<ResultModel<QueryModel<AutoWaveDetailSplit>>> UpdateAutoWaveDetailSplitQty(string token, QueryModel<AutoWaveDetailSplit> data)
        {
            ResultModel<QueryModel<AutoWaveDetailSplit>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveDetailSplit>>($"api/AutoWave/UpdateAutoWaveDetailSplitQty", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveDetailSplit>>>();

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

        #region Scale

        public async Task<ResultModel<QueryModel<AutoWaveData>>> SentScale(string token, QueryModel<AutoWaveData> data)
        {
            ResultModel<QueryModel<AutoWaveData>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveData>>($"api/AutoWave/SentScale", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<AutoWaveData>>>();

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

        public async Task<ResultModel<List<AutoWaveMasterWave>>> waveMasters(string token, QueryModel<AutoWaveHeader> data)
        {
            ResultModel<List<AutoWaveMasterWave>> res = new();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<AutoWaveHeader>>($"api/AutoWave/waveMasters", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<AutoWaveMasterWave>>>();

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
