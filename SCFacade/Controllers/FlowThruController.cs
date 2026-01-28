using Microsoft.AspNetCore.Mvc;
using SCFacade.Models.DbModel;
using SCFacade.Models.FlowThru;
using SCFacade.Models;
using static System.Net.WebRequestMethods;
using SCFacade.Models.Stream;
using System.Data;
using Microsoft.Extensions.Configuration;
using SCFacade.Services;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Reflection.Emit;
using Microsoft.AspNetCore.Authorization;

namespace SCFacade.Controllers
{
    [Route("api/FlowThruFacade")]
    [Authorize]
    [ApiController]

    public class FlowThruController : Controller
    {
        private readonly HttpClient _http;
        private string PathFolder;


        public FlowThruController(HttpClient http, IConfiguration config)
        {
            _http = http;
            _http.BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR"));
        }

        [HttpPost("FlowThruGetHeaderPO")]
        public async Task<IActionResult> FlowThruGetHeaderPO(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruHeaderPO>> res = new ResultModel<List<ModelFlowThruHeaderPO>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetHeaderPO", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruHeaderPO>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetHeaderPOTotalRow")]
        public async Task<IActionResult> FlowThruGetHeaderPOTotalRow(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetHeaderPOTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruDataPO")]
        public async Task<IActionResult> FlowThruDataPO(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<ModelFlowThruDataPO> res = new ResultModel<ModelFlowThruDataPO>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruDataPO", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<ModelFlowThruDataPO>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruDataStore")]
        public async Task<IActionResult> FlowThruDataStore(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDataStore>> res = new ResultModel<List<ModelFlowThruDataStore>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruDataStore", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruDataStore>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruDataDC")]
        public async Task<IActionResult> FlowThruDataDC(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruDataDC>> res = new ResultModel<List<ModelFlowThruDataDC>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruDataDC", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruDataDC>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetItemDetail")]
        public async Task<IActionResult> FlowThruGetItemDetail(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<List<ModelFlowThruItemDetail>> res = new ResultModel<List<ModelFlowThruItemDetail>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetItemDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruItemDetail>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetItemDetailTotalRow")]
        public async Task<IActionResult> FlowThruGetItemDetailTotalRow(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetItemDetailTotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetDownloadAll")]
        public async Task<IActionResult> FlowThruGetDownloadAll(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.Timeout = TimeSpan.FromMilliseconds(600000);
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetDownloadAll", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetDownloadAll_ItemDetail")]
        public async Task<IActionResult> FlowThruGetDownloadAll_ItemDetail(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetDownloadAll_ItemDetail", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetMasterSupplier")]
        public async Task<IActionResult> FlowThruGetMasterSupplier(QueryModel<string> data)
        {
            ResultModel<List<ModelFlowThruMasterSupplier>> res = new ResultModel<List<ModelFlowThruMasterSupplier>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/FlowThruBR/FlowThruGetMasterSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruMasterSupplier>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetCheckStatusAll")]
        public async Task<IActionResult> FlowThruGetCheckStatusAll(QueryModel<ModelFlowThruHeaderPO> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruHeaderPO>>($"api/FlowThruBR/FlowThruGetCheckStatusAll", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = false;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("FlowThruGetMasterSupplier_UI_2")]
        public async Task<IActionResult> FlowThruGetMasterSupplier_UI_2(QueryModel<ModelFlowThruMasterSupplier> data)
        {
            ResultModel<List<ModelFlowThruMasterSupplier>> res = new ResultModel<List<ModelFlowThruMasterSupplier>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruMasterSupplier>>($"api/FlowThruBR/FlowThruGetMasterSupplier_UI_2", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruMasterSupplier>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetMasterSupplier_UI_2TotalRow")]
        public async Task<IActionResult> FlowThruGetMasterSupplier_UI_2TotalRow(QueryModel<ModelFlowThruMasterSupplier> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruMasterSupplier>>($"api/FlowThruBR/FlowThruGetMasterSupplier_UI_2TotalRow", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<int?>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruDeleteMasterItem")]
        public async Task<IActionResult> FlowThruDeleteMasterItem(QueryModel<ModelFlowThruMasterSupplier> data)
        {
            ResultModel<bool> res = new ResultModel<bool>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<ModelFlowThruMasterSupplier>>($"api/FlowThruBR/FlowThruDeleteMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<bool>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = false;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }
            return actionResult;
        }

        [HttpPost("FlowThruBatchDeleteMasterItem")]
        public async Task<IActionResult> FlowThruBatchDeleteMasterItem(
    QueryModel<List<ModelFlowThruMasterSupplier>> data)
        {
            ResultModel<bool> res = new();
            IActionResult actionResult;

            try
            {
                var result = await _http.PostAsJsonAsync(
                    "api/FlowThruBR/FlowThruBatchDeleteMasterItem",
                    data
                );

                var respBody = await result.Content
                    .ReadFromJsonAsync<ResultModel<bool>>();

                res.Data = respBody.Data;
                res.isSuccess = respBody.isSuccess;
                res.ErrorCode = respBody.ErrorCode;
                res.ErrorMessage = respBody.ErrorMessage;

                actionResult = Ok(res);
            }
            catch (Exception ex)
            {
                res.Data = false;
                res.isSuccess = false;
                res.ErrorCode = "99";
                res.ErrorMessage = ex.Message;

                actionResult = BadRequest(res);
            }

            return actionResult;
        }


        [HttpPost("FlowThruInsertMasterItem")]
        public async Task<IActionResult> FlowThruInsertMasterItem(QueryModel<List<ModelFlowThruMasterSupplier>> data)
        {
            ResultModel<List<ModelFlowThruMasterSupplier>> res = new();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<List<ModelFlowThruMasterSupplier>>>($"api/FlowThruBR/FlowThruInsertMasterItem", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<ModelFlowThruMasterSupplier>>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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

        [HttpPost("FlowThruGetMasterItemSupplier")]
        public async Task<IActionResult> FlowThruGetMasterItemSupplier(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/FlowThruBR/FlowThruGetMasterItemSupplier", data);
                var respBody = await result.Content.ReadFromJsonAsync <ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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


        [HttpPost("FlowThruTemplateUpload")]
        public async Task<IActionResult> FlowThruTemplateUpload(QueryModel<string> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<string>>($"api/FlowThruBR/FlowThruTemplateUpload", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<byte[]>>();

                if (respBody.isSuccess)
                {
                    res.Data = respBody.Data;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

                    actionResult = Ok(res);
                }
                else
                {
                    res.Data = null;

                    res.isSuccess = respBody.isSuccess;
                    res.ErrorCode = respBody.ErrorCode;
                    res.ErrorMessage = respBody.ErrorMessage;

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
