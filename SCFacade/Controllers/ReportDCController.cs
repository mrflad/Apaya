using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SCFacade.Models;
using SCFacade.Models.DbModel;
using SCFacade.Models.ReportDC;
using SCFacade.Services;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System;
using ClosedXML.Excel;
using ClosedXML.Graphics;
using ClosedXML.Excel.Drawings;
using SCFacade.Models.CrossDock;
using static SCFacade.Controllers.CrossDockController;

namespace SCFacade.Controllers
{
    [Route("api/ReportDCFacade")]
    [Authorize]
    [ApiController]
    public class ReportDCController : Controller
    {
        private readonly HttpClient _http;
        string Audience;
        string Issuer;
        string IssuerSigningKey;
        private string ReportServiceDOWithValue = string.Empty;

        public ReportDCController(HttpClient http, IConfiguration config)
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
        }

        [HttpPost("GetDataDOWithValue")]
        public async Task<IActionResult> GetDataDOWithValue(QueryModel<ReportDOValue> data)
        {
            ResultModel<List<ReportDOValue>> res = new ResultModel<List<ReportDOValue>>();
            IActionResult actionResult = null;
            int tmpVal = 4;

            List<ReportDOValue> daataVal = new List<ReportDOValue>();
            string url = ReportServiceDOWithValue + data.Data.DepartureSite + "&SiteIdTo=" + data.Data.DestinationSite + "&StartDate=" + data.Data.StartDate + "+&EndDate=" + data.Data.EndDate + 
                "&LoadManifestNo=" + data.Data.LoadManifestNo + "&rs:Format=EXCELOPENXML";

            try
            {
                var response = await _http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(stream))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions
                        {
                            GraphicEngine = NoGraphicsEngine.Instance
                        };

                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet(1);
                            while (true)
                            {
                                tmpVal++;

                                ReportDOValue dd = new ReportDOValue();
                                if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                                {
                                    dd.DepartureSite = worksheet.Cell("A" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.DepartureSiteName = worksheet.Cell("B" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.DestinationSite = worksheet.Cell("C" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.DestinationSiteName = worksheet.Cell("D" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.NoVehicle = worksheet.Cell("E" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.NoContainer = worksheet.Cell("F" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.VehicleTypeName = worksheet.Cell("G" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.InflictionSiteName = worksheet.Cell("H" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.NoSeal = worksheet.Cell("I" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.DODate = worksheet.Cell("J" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.DeliveryOrderNo = worksheet.Cell("K" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.LoadManifestNo = worksheet.Cell("L" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.ExternalDocumentNo = worksheet.Cell("M" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.NoPO = worksheet.Cell("N" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.ExternalDocumentTo = worksheet.Cell("O" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.DeliveryNoteNo = worksheet.Cell("P" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.ItemNo = worksheet.Cell("Q" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.Description = worksheet.Cell("R" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.CategoryName = worksheet.Cell("S" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.Qty = worksheet.Cell("T" + tmpVal).GetValue<int?>() ?? 0;
                                    dd.UOM = worksheet.Cell("U" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.CostAmount = worksheet.Cell("V" + tmpVal).GetValue<decimal?>() ?? 0;
                                    dd.TransportFee = worksheet.Cell("W" + tmpVal).GetValue<decimal?>() ?? 0;
                                    dd.Kg = worksheet.Cell("X" + tmpVal).GetValue<decimal?>() ?? 0;
                                    dd.M3 = worksheet.Cell("Y" + tmpVal).GetValue<decimal?>() ?? 0;
                                    dd.DeliveryOrderStatus = worksheet.Cell("Z" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.TransporterTypeName = worksheet.Cell("AA" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.ValueReceiptExcludeTax = worksheet.Cell("AB" + tmpVal).GetValue<decimal?>() ?? 0;
                                    dd.InvoiceNo = worksheet.Cell("AC" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.CustomerNo = worksheet.Cell("AD" + tmpVal).GetValue<string>() ?? string.Empty;
                                    dd.CustomerName = worksheet.Cell("AE" + tmpVal).GetValue<string>() ?? string.Empty;
                                    daataVal.Add(dd);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }

                    res.Data = daataVal;
                    res.isSuccess = true;
                    res.ErrorCode = "00";
                    res.ErrorMessage = "";

                    actionResult = Ok(res);
                }
                else
                {
                    actionResult = BadRequest("Connection failure reporting seervice..");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return actionResult;
        }

    }
}
