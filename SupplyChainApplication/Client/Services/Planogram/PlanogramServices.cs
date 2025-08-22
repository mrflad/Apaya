using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Newtonsoft.Json.Linq;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.MainModel.Planogram;
using System.Net.Http.Json;

namespace SupplyChainApplication.Client.Services.Planogram
{
    public class PlanogramServices : IPlanogramServices
    {

        private readonly HttpClient _http;
        public PlanogramServices(HttpClient http)
        {
            _http = http;
        }
        private static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }
        public async Task<ResultModel<List<PlanogramModel>>> PlanogramGetData(string token, QueryModel<PlanogramData> data)
        {
            ResultModel<List<PlanogramModel>> res = new ResultModel<List<PlanogramModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/Planogram/PlanogramGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramModel>>>();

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

        public async Task<ResultModel<int?>> PlanogramGetDataTotalRow(string token, QueryModel<PlanogramData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/Planogram/PlanogramGetDataTotalRow", data);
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

        public async Task<ResultModel<List<PlanogramModel>>> PlanogramRepsysGetData(string token, QueryModel<PlanogramData> data)
        {
            ResultModel<List<PlanogramModel>> res = new ResultModel<List<PlanogramModel>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/Planogram/PlanogramRepsysGetData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramModel>>>();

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

        public async Task<ResultModel<int?>> PlanogramRepsysGetDataTotalRow(string token, QueryModel<PlanogramData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramData>>($"api/Planogram/PlanogramRepsysGetDataTotalRow", data);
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
        public async Task<ResultModel<List<PlanogramDataCount>>> PlanogramCount(string token)
        {
            ResultModel<List<PlanogramDataCount>> res = new ResultModel<List<PlanogramDataCount>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<PlanogramDataCount>>>($"api/Planogram/PlanogramCount");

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

        public async Task<ResultModel<List<PlanogramRepsysDataCount>>> PlanogramRepsysCount(string token)
        {
            ResultModel<List<PlanogramRepsysDataCount>> res = new ResultModel<List<PlanogramRepsysDataCount>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.GetFromJsonAsync<ResultModel<List<PlanogramRepsysDataCount>>>($"api/Planogram/PlanogramRepsysCount");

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

        public async Task<ResultModel<byte[]>> PlanogramDownload(QueryModel<PlanogramDownload> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramDownload>>($"api/Planogram/PlanogramDownload", data);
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

        public async Task<ResultModel<byte[]>> PlanogramRepsysDownload(QueryModel<PlanogramDownload> data, string Token)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramDownload>>($"api/Planogram/PlanogramRepsysDownload", data);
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
        public async Task<ResultModel<List<PlanogramFailed>>>PlanogramGetFailedFiles (string token, QueryModel<PlanogramFailed> data)
        {
            ResultModel<List<PlanogramFailed>> res = new ResultModel<List<PlanogramFailed>>();

            try
            {
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                var result = await _http.PostAsJsonAsync<QueryModel<PlanogramFailed>>($"api/Planogram/PlanogramGetFailedFiles", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<PlanogramFailed>>>();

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


        #region Insert

        //public async Task<ResultModel<QueryModel<CrossDockHeaderData>>> InsertCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/InsertCrossDockHeader", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<QueryModel<CrossDockInbondDetailData>>> InsertCrossDockInbondDetail(string token, QueryModel<CrossDockInbondDetailData> data)
        //{
        //    ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDock/InsertCrossDockInbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<QueryModel<CrossDockOutbondDetailData>>> InsertCrossDockOutbondDetail(string token, QueryModel<CrossDockOutbondDetailData> data)
        //{
        //    ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDock/InsertCrossDockOutbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockOutbondDetailData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderTransitData>>> InsertCrossDockTransitInbondDetail(string token, QueryModel<CrossDockHeaderTransitData> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDock/InsertCrossDockTransitInbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderTransitData>>> InsertCrossDockTransitOutbondDetail(string token, QueryModel<CrossDockHeaderTransitData> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderTransitData>> res = new ResultModel<QueryModel<CrossDockHeaderTransitData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderTransitData>>($"api/CrossDock/InsertCrossDockTransitOutbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderTransitData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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


        //#endregion

        //#region Update

        //public async Task<ResultModel<QueryModel<CrossDockHeaderData>>> UpdateCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/UpdateCrossDockHeader", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockInbondDetailData>>> UpdateCrossDockInbondDetail(string token, QueryModel<CrossDockInbondDetailData> data)
        //{
        //    ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDock/UpdateCrossDockInbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockOutbondDetailData>>> UpdateCrossDockOutbondDetail(string token, QueryModel<CrossDockOutbondDetailData> data)
        //{
        //    ResultModel<QueryModel<CrossDockOutbondDetailData>> res = new ResultModel<QueryModel<CrossDockOutbondDetailData>>();


        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetailData>>($"api/CrossDock/UpdateCrossDockOutbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockOutbondDetailData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderDelivery>>> UpdateCrossDockHeaderDelivery(string token, QueryModel<CrossDockHeaderDelivery> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderDelivery>> res = new ResultModel<QueryModel<CrossDockHeaderDelivery>>();


        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDelivery>>($"api/CrossDock/UpdateCrossDockHeaderDelivery", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDelivery>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderData>>> UpdateCrossDockHeaderTransit(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/UpdateCrossDockHeaderTransit", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>> UpdateCrossDockHeaderDeliveryTransit(string token, QueryModel<CrossDockHeaderDeliveryTransit> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDock/UpdateCrossDockHeaderDeliveryTransit", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>> UpdateCrossDockInbondDetailTransit(string token, QueryModel<CrossDockHeaderDeliveryTransit> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDock/UpdateCrossDockInbondDetailTransit", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>> UpdateCrossDockOutbondDetailTransit(string token, QueryModel<CrossDockHeaderDeliveryTransit> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>> res = new ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderDeliveryTransit>>($"api/CrossDock/UpdateCrossDockOutbondDetailTransit", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderDeliveryTransit>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockInbondDetailData>>> UpdateCrossDockKoliInbond(string token, QueryModel<CrossDockInbondDetailData> data)
        //{
        //    ResultModel<QueryModel<CrossDockInbondDetailData>> res = new ResultModel<QueryModel<CrossDockInbondDetailData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetailData>>($"api/CrossDock/UpdateCrossDockKoliInbond", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockInbondDetailData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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
        //public async Task<ResultModel<QueryModel<CrossDockVendor>>> UpdateCrossDockVendor(string token, QueryModel<CrossDockVendor> data)
        //{
        //    ResultModel<QueryModel<CrossDockVendor>> res = new ResultModel<QueryModel<CrossDockVendor>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockVendor>>($"api/CrossDock/UpdateCrossDockVendor", data);
        //        //
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockVendor>>>();
        //        //
        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<QueryModel<CrossDockHeaderData>>> UpdateVendorCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<QueryModel<CrossDockHeaderData>> res = new ResultModel<QueryModel<CrossDockHeaderData>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/UpdateVendorCrossDockHeader", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<QueryModel<CrossDockHeaderData>>>();

        //        res.Data = respBody.Data;
        //        res.isSuccess = respBody.isSuccess;
        //        res.ErrorCode = respBody.ErrorCode;
        //        res.ErrorMessage = respBody.ErrorMessage;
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

        //#endregion

        //#region Get

        //public async Task<ResultModel<List<CrossDockHeader>>> GetCrossDockHeader(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeader", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<int?>> GetCrossDockHeaderTotalRow(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<int?> res = new ResultModel<int?>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderTotalRow", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockHeader>>> GetCrossDockHeaderTransit(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderTransit", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<int?>> GetCrossDockHeaderTransitTotalRow(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<int?> res = new ResultModel<int?>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderTransitTotalRow", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<CrossDockHeader>> GetCrossDockHeaderId(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderId", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<CrossDockHeader>> GetCrossDockHeaderIdCode(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<CrossDockHeader> res = new ResultModel<CrossDockHeader>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderIdCode", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockHeader>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<CrossDockHeaderTR>>> GetCrossDockHeaderTR(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderTR", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTR>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockHeaderTracking>>> GetCrossDockHeaderTracking(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<List<CrossDockHeaderTracking>> res = new ResultModel<List<CrossDockHeaderTracking>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockHeaderTracking", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTracking>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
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

        //public async Task<ResultModel<List<CrossDockInbondDetail>>> GetCrossDockInbondDetail(string token, QueryModel<CrossDockInbondDetail> data)
        //{
        //    ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDock/GetCrossDockInbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<CrossDockInbondDetail>>> GetCrossDockInbondDetailNoKoli(string token, QueryModel<CrossDockInbondDetail> data)
        //{
        //    ResultModel<List<CrossDockInbondDetail>> res = new ResultModel<List<CrossDockInbondDetail>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDock/GetCrossDockInbondDetailNoKoli", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockInbondDetail>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<CrossDockTypeFile>>> GetCrossDockInbondDetailFile(string token, QueryModel<CrossDockInbondDetail> data)
        //{
        //    ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDock/GetCrossDockInbondDetailFile", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTypeFile>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<CrossDockTypeFile>>> GetCrossDockOutbondDetailFile(string token, QueryModel<CrossDockOutbondDetail> data)
        //{
        //    ResultModel<List<CrossDockTypeFile>> res = new ResultModel<List<CrossDockTypeFile>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDock/GetCrossDockOutbondDetailFile", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTypeFile>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<CrossDockTrackingFile>>> GetCrossDockAllFiles(string token, QueryModel<CrossDockHeader> data)
        //{
        //    ResultModel<List<CrossDockTrackingFile>> res = new ResultModel<List<CrossDockTrackingFile>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeader>>($"api/CrossDock/GetCrossDockAllFiles", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockTrackingFile>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<CrossDockTypeFile>> GetCrossDockDownloadFile(string token, QueryModel<CrossDockTypeFile> data)
        //{
        //    ResultModel<CrossDockTypeFile> res = new ResultModel<CrossDockTypeFile>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockTypeFile>>($"api/CrossDock/GetCrossDockDownloadFile", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockTypeFile>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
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

        //public async Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockOutbondDetail(string token, QueryModel<CrossDockOutbondDetail> data)
        //{
        //    ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockOutbondDetail>>($"api/CrossDock/GetCrossDockOutbondDetail", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockOutbondDetailByCrossDockID(string token, QueryModel<CrossDockInbondDetail> data)
        //{
        //    ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDock/GetCrossDockOutbondDetailByCrossDockID", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockTransitInbondDetailByCrossDockID(string token, QueryModel<CrossDockInbondDetail> data)
        //{
        //    ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDock/GetCrossDockTransitInbondDetailByCrossDockID", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockOutbondDetail>>> GetCrossDockTransitOutbondDetailByCrossDockID(string token, QueryModel<CrossDockInbondDetail> data)
        //{
        //    ResultModel<List<CrossDockOutbondDetail>> res = new ResultModel<List<CrossDockOutbondDetail>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockInbondDetail>>($"api/CrossDock/GetCrossDockTransitOutbondDetailByCrossDockID", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockOutbondDetail>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockVendor>>> GetCrossDockVendor(string token)
        //{
        //    ResultModel<List<CrossDockVendor>> res = new ResultModel<List<CrossDockVendor>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.GetFromJsonAsync<ResultModel<List<CrossDockVendor>>>($"api/CrossDock/GetCrossDockVendor");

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

        //public async Task<ResultModel<CrossDockPrice>> GetCrossDockPrice(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<CrossDockPrice> res = new ResultModel<CrossDockPrice>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockPrice", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<CrossDockPrice>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockHeaderTR>>> GetDataDOWithValue(string token, QueryModel<CrossDockLMData> data)
        //{
        //    ResultModel<List<CrossDockHeaderTR>> res = new ResultModel<List<CrossDockHeaderTR>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockLMData>>($"api/CrossDock/GetDataDOWithValue", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeaderTR>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<List<CrossDockHeader>>> GetCrossDockSummary(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<List<CrossDockHeader>> res = new ResultModel<List<CrossDockHeader>>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockSummary", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<CrossDockHeader>>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<int?>> GetCrossDockSummaryTotalRow(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<int?> res = new ResultModel<int?>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockSummaryTotalRow", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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

        //public async Task<ResultModel<byte[]>> GetCrossDockData(string token, QueryModel<CrossDockHeaderData> data)
        //{
        //    ResultModel<byte[]> res = new ResultModel<byte[]>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<CrossDockHeaderData>>($"api/CrossDock/GetCrossDockData", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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
        #endregion

        #region Download
        //public async Task<ResultModel<byte[]>> CrossDockDownloadReportYear(string token, QueryModel<CrossDockDownloadReportYear> data)
        //{
        //    ResultModel<byte[]> res = new ResultModel<byte[]>();

        //    try
        //    {
        //        _http.DefaultRequestHeaders.Clear();
        //        _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        //        var result = await _http.PostAsJsonAsync<QueryModel<reqCrossDockDownloadReportYear>>($"api/CrossDock/CrossDockDownloadReportYear", data);
        //        var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

        //        if (respBody.isSuccess)
        //        {
        //            res.Data = respBody.Data;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;
        //        }
        //        else
        //        {
        //            res.Data = null;

        //            res.isSuccess = respBody.isSuccess;
        //            res.ErrorCode = respBody.ErrorCode;
        //            res.ErrorMessage = respBody.ErrorMessage;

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


        #endregion

    }
}
