using ClosedXML.Excel;
using ClosedXML.Excel.Drawings;
using ClosedXML.Graphics;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.ImportTracking;
using SCFacade.Models.BIStockSales;
using SCFacade.Services;
using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;

namespace SCFacade.Controllers
{
    [Route("api/BIStockSalesFacade")]
    [Authorize]
    [ApiController]
    public class BIStockSalesController : Controller
    {
        private readonly HttpClient _http;
        //FacadeService facadeService = new FacadeService();
        CrossDockServices _CDservices = new CrossDockServices();
        string Audience;
        string Issuer;
        string IssuerSigningKey;
        string UserReport;
        string PassReport;
        string Days;
        private string ReportServiceDOWithValue = string.Empty;

        public BIStockSalesController(HttpClient http, IConfiguration config)
        {
            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true,
                Credentials = new NetworkCredential(config.GetValue<string>("Auth:UserReportService"), config.GetValue<string>("Auth:PassReportService"))

            };
            _http = new HttpClient(handler) { BaseAddress = new Uri(config.GetValue<string>("BaseUri:SCBR")) };
            Audience = config.GetValue<string>("Auth:Audience");
            Issuer = config.GetValue<string>("Auth:Issuer");
            IssuerSigningKey = config.GetValue<string>("Auth:IssuerSigningKey");
            ReportServiceDOWithValue = config.GetValue<string>("BaseUri:ReportServiceDOWithValue");
            UserReport = config.GetValue<string>("Auth:UserReportService");
            PassReport = config.GetValue<string>("Auth:PassReportService");
           
        }


       

        [HttpPost("GetBIStockSalesData")]
        public async Task<IActionResult> GetBIStockSalesData([FromHeader(Name = "Authorization")] string token, QueryModel<BIStockSalesData> data)
        {
            ResultModel<List<BIStockSalesModel>> res = new ResultModel<List<BIStockSalesModel>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesData>>($"api/BIStockSalesBR/GetBIStockSalesData", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesModel>>>();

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


        [HttpPost("GetBIStockSalesDataTotalRow")]
        public async Task<IActionResult> GetHeaderSuggestBarsakDCSummaryTotalRow([FromHeader(Name = "Authorization")] string token, QueryModel<BIStockSalesData> data)
        {
            ResultModel<int?> res = new ResultModel<int?>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesData>>($"api/BIStockSalesBR/GetBIStockSalesDataTotalRow", data);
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

        [HttpPost("BIStockSalesGetDownload")]
        public async Task<IActionResult> BIStockSalesGetDownload([FromHeader(Name = "Authorization")] string token, QueryModel<BIStockSalesDownload> data)
        {
            ResultModel<byte[]> res = new ResultModel<byte[]>();
            IActionResult actionResult = null;

            try
            {
                _http.Timeout = TimeSpan.FromMilliseconds(1800000);
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesDownload>>($"api/BIStockSalesBR/BIStockSalesGetDownload", data);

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
        [HttpPost("BIStockSalesGetCategory")]
        public async Task<IActionResult> BIStockSalesGetCategory([FromHeader(Name = "Authorization")] string token, QueryModel<BIStockSalesCategory> data)
        {
            ResultModel<List<BIStockSalesCategory>> res = new ResultModel<List<BIStockSalesCategory>>();
            IActionResult actionResult = null;

            try
            {
                var result = await _http.PostAsJsonAsync<QueryModel<BIStockSalesCategory>>($"api/BIStockSalesBR/BIStockSalesGetCategory", data);
                var respBody = await result.Content.ReadFromJsonAsync<ResultModel<List<BIStockSalesCategory>>>();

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