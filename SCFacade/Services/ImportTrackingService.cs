using System.Net.NetworkInformation;
using System.Reflection;
using static System.Net.WebRequestMethods;
using SCFacade.Models;
using SCFacade.Models.ImportTracking;
using SCFacade.Models.DbModel;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SCFacade.Models.Login;
using Irony.Parsing;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
using System.Net.Http.Headers;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Data;
using Newtonsoft.Json;

namespace SCFacade.Services
{
    public class ImportTrackingService
    {

        public async Task<string> GetToken(string _appId, string _smsApi, string Username, string Password)
        {
            HttpClient _http = new HttpClient();
            ResultModel<FacadeLoginResponse> res = new ResultModel<FacadeLoginResponse>();
            res.Data = new FacadeLoginResponse();

            try
            {
                FacadeLogin data = new FacadeLogin();
                data.fromApplicationId = Convert.ToInt32(_appId);
                data.companyId = 1;
                data.userName = Username;
                data.password = Password;

                _http.BaseAddress = new Uri(_smsApi);
                var result = await _http.PostAsJsonAsync<FacadeLogin>("Api/Login/AuthenticatebyUserNamePassword", data);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<FacadeLoginResponse>();

                    if (respBody.token != string.Empty)
                    {
                        res.Data.token = respBody.token;
                    }
                    else
                    {
                        res.Data.token = string.Empty;

                    }
                }
            }
            catch (Exception ex)
            {
                res.Data.token = string.Empty;
            }

            return res.Data.token;

        }

        public async Task<string> CheckItem(string _smsApi, string Token, ImportDataV2 Data)
        {
            HttpClient _http = new HttpClient();
            List<ImportRequestItemV2> ValData = new List<ImportRequestItemV2>();
            string resultVal = string.Empty;

            try
            {
                foreach (ImportDetailV2 tmp in Data.ImportDetail)
                {
                    ImportRequestItemV2 item = new ImportRequestItemV2();
                    item.No_ = tmp.IdItem;
                    ValData.Add(item);
                }

                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");

                var result = await _http.PostAsJsonAsync<List<ImportRequestItemV2>>("Api/ImportTracking/getImportTrackItem", ValData);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ImportRequestItemResultV2>();

                    var CheckBool = Data.ImportDetail.Where(p => !respBody.Data.Any(o => o.no == p.IdItem && o.categoryCode == p.IdCategory));
                    if (CheckBool.Count() != 0)
                    {
                        resultVal = string.Join(", ", CheckBool.Select(p => p.IdItem));
                    }
                }
            }
            catch (Exception ex)
            {
                resultVal = ex.Message.ToString();
            }

            return resultVal;

        }

        public async Task<ImportPIPriceRespond> CheckPrice(string _smsApi, string Token, List<ImportPIPriceRequest> Data)
        {
            HttpClient _http = new HttpClient();
            ImportPIPriceRespond resultVal = new ImportPIPriceRespond();

            string json = JsonConvert.SerializeObject(Data, Newtonsoft.Json.Formatting.Indented);
            try
            {
                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");

                var result = await _http.PostAsJsonAsync<List<ImportPIPriceRequest>>("Api/Purchase/GetPurchasePrice", Data);


                if (result.IsSuccessStatusCode)
                {
                    resultVal = await result.Content.ReadFromJsonAsync<ImportPIPriceRespond>();

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            return resultVal;

        }

        public async Task<string> CheckVendor(string _smsApi, string Token, ImportDataV2 Data)
        {
            HttpClient _http = new HttpClient();
            string resultVal = string.Empty;

            try
            {
                ImportRequestVendorV2 ValData = new ImportRequestVendorV2();
                ValData.Condition = "[No_]='" + Data.ImportHeader.IdVendor + "'";
                ValData.PageIndex = 1;
                ValData.PageSize = 10;
                ValData.SortField = "[No_]";
                ValData.SortMethod = "asc";

                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");

                var result = await _http.PostAsJsonAsync<ImportRequestVendorV2>("Api/ImportTracking/getImportTrackVendor", ValData);


                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ImportRequestVendorResultV2>();

                    if (respBody.Data.Count() == 0)
                    {
                        resultVal = Data.ImportHeader.IdVendor;
                    }

                }
            }
            catch (Exception ex)
            {
                resultVal = ex.Message.ToString();
            }

            return resultVal;

        }

        public async Task<ImportPortResultV2> GetPort(string _smsApi, string Token)
        {
            HttpClient _http = new HttpClient();
            ImportPortResultV2 resultVal = new ImportPortResultV2();

            try
            {
                var ValData = new StringContent("\"\"", Encoding.UTF8, "application/json");

                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

                var result = await _http.PostAsync("Api/ImportTracking/getImportTrackPort", ValData);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ImportPortResultV2>();

                    if (respBody.Data.Count() != 0)
                    {
                        resultVal = respBody;
                    }
                }
            }
            catch (Exception ex)
            {
                resultVal.ErrorResult.ErrorMessage = ex.Message.ToString();
            }

            return resultVal;

        }

        public async Task<ImportCurrencyResultV2> GetCurrency(string _smsApi, string Token)
        {
            HttpClient _http = new HttpClient();
            ImportCurrencyResultV2 resultVal = new ImportCurrencyResultV2();

            try
            {
                var ValData = new StringContent("{}", Encoding.UTF8, "application/json");

                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");

                var result = await _http.PostAsync("Api/ImportTracking/getImportTrackCurrency", ValData);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ImportCurrencyResultV2>();

                    if (respBody.Data.Count() != 0)
                    {
                        resultVal = respBody;
                    }
                }
            }
            catch (Exception ex)
            {
                resultVal.ErrorResult.ErrorMessage = ex.Message.ToString();
            }

            return resultVal;

        }

        public async Task<ImportRequestVendorResultV2> GetVendor(string _smsApi, string Token, ImportDataV2 Data)
        {
            HttpClient _http = new HttpClient();
            ImportRequestVendorResultV2 resultVal = new ImportRequestVendorResultV2();

            try
            {
                ImportRequestVendorV2 ValData = new ImportRequestVendorV2();
                ValData.Condition = "[No_]='" + Data.ImportHeader.IdVendor + "'";
                ValData.PageIndex = 1;
                ValData.PageSize = 10;
                ValData.SortField = "[No_]";
                ValData.SortMethod = "asc";

                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");

                var result = await _http.PostAsJsonAsync<ImportRequestVendorV2>("Api/ImportTracking/getImportTrackVendor", ValData);


                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ImportRequestVendorResultV2>();

                    if (respBody.Data.Count() != 0)
                    {
                        resultVal = respBody;
                    }

                }
            }
            catch (Exception ex)
            {
                resultVal.ErrorResult.ErrorMessage = ex.Message.ToString();
            }

            return resultVal;

        }

        public async Task<ImportRequestItemResultV2> GetItem(string _smsApi, string Token, ImportDataV2 Data)
        {
            HttpClient _http = new HttpClient();
            List<ImportRequestItemV2> ValData = new List<ImportRequestItemV2>();
            ImportRequestItemResultV2 resultVal = new ImportRequestItemResultV2();

            try
            {
                foreach (var tmp in Data.ImportDetail)
                {
                    ImportRequestItemV2 item = new ImportRequestItemV2();
                    item.No_ = tmp.IdItem;
                    ValData.Add(item);
                }

                _http.BaseAddress = new Uri(_smsApi);
                _http.DefaultRequestHeaders.Clear();
                _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");

                var result = await _http.PostAsJsonAsync<List<ImportRequestItemV2>>("Api/ImportTracking/getImportTrackItem", ValData);

                if (result.IsSuccessStatusCode)
                {
                    var respBody = await result.Content.ReadFromJsonAsync<ImportRequestItemResultV2>();

                    if (respBody.Data != null)
                    {
                        resultVal.Data = respBody.Data;
                    }
                }
            }
            catch (Exception ex)
            {
                resultVal.ErrorResult.ErrorMessage = ex.Message.ToString();
            }

            return resultVal;

        }

        public async Task<byte[]> QuotationNonCeramic(ImportPIDataV2 Data, HttpClient _http, string Address, string Telp, ImportPIPriceRespond Price)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 15;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Quotation");

                    worksheet.Cell(2, 2).Value = Data.ImportPIHeader.VendorName;
                    worksheet.Cell(2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(2, 2).Style.Font.FontSize = 16;
                    var rangeVendor = worksheet.Range(2, 2, 2, 12);
                    rangeVendor.Merge();
                    var headerRow2 = worksheet.Row(2);
                    headerRow2.Style.Font.Bold = true;




                    worksheet.Cell(3, 2).Value = "Address : " + Address;
                    worksheet.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeAddress = worksheet.Range(3, 2, 3, 12);
                    rangeAddress.Merge();

                    worksheet.Cell(4, 2).Value = "Telp : " + Telp;
                    worksheet.Cell(4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTel = worksheet.Range(4, 2, 4, 12);
                    rangeTel.Merge();

                    worksheet.Cell(5, 2).Value = "Proforma Invoice";
                    worksheet.Cell(5, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(5, 2).Style.Font.FontSize = 14;
                    var rangeProforma = worksheet.Range(5, 2, 5, 12);
                    rangeProforma.Merge();


                    worksheet.Cell(7, 2).Value = "To:";
                    worksheet.Cell(7, 3).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeTo = worksheet.Range(7, 3, 7, 4);
                    rangeTo.Merge();

                    worksheet.Cell(8, 2).Value = "Address:";
                    worksheet.Cell(8, 3).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeAddress1 = worksheet.Range(8, 3, 8, 4);
                    rangeAddress1.Merge();

                    worksheet.Cell(9, 3).Value = "Desa Curug Sangereng Kec.Kelapa Dua";
                    var rangeAddress2 = worksheet.Range(9, 3, 9, 4);
                    rangeAddress2.Merge();

                    worksheet.Cell(10, 3).Value = "Kab Tangerang. Indonesia";
                    var rangeAddress3 = worksheet.Range(10, 3, 10, 4);
                    rangeAddress3.Merge();

                    worksheet.Cell(11, 2).Value = "No Telp:";
                    worksheet.Cell(11, 3).Value = "021-54204999";
                    var rangeTelp = worksheet.Range(11, 3, 11, 4);
                    rangeTelp.Merge();

                    worksheet.Cell(12, 2).Value = "Id System:";
                    worksheet.Cell(12, 3).Value = Data.ImportPIHeader.IdCode;
                    var rangeIdCode = worksheet.Range(12, 3, 12, 4);
                    rangeIdCode.Merge();


                    worksheet.Cell(7, 10).Value = "PI No:";
                    var rangePINo = worksheet.Range(7, 11, 7, 12);
                    rangePINo.Merge();

                    worksheet.Cell(8, 10).Value = "PI Date:";
                    var rangePIDate = worksheet.Range(8, 11, 8, 12);
                    rangePIDate.Merge();

                    worksheet.Cell(9, 10).Value = "Telp:";
                    var rangeSellerTelp = worksheet.Range(9, 11, 9, 12);
                    rangeSellerTelp.Merge();

                    worksheet.Cell(10, 10).Value = "Sales Person:";
                    var rangeSales = worksheet.Range(10, 11, 10, 12);
                    rangeSales.Merge();

                    worksheet.Cell(11, 10).Value = "Currency:";
                    IXLRange data = await getMasterCurr(_http, workbook);
                    worksheet.Cell(11, 11).SetDataValidation().List(data);
                    var rangeCurr = worksheet.Range(11, 11, 11, 12);
                    rangeCurr.Merge();


                    worksheet.Cell(14, 2).Value = "No";
                    worksheet.Cell(14, 3).Value = "Id Item";
                    worksheet.Cell(14, 4).Value = "Item Name";
                    worksheet.Cell(14, 5).Value = "Quantity";
                    worksheet.Cell(14, 6).Value = "Unit Price";
                    worksheet.Cell(14, 7).Value = "UOM";
                    worksheet.Cell(14, 8).Value = "Box";
                    //worksheet.Cell(14, 9).Value = "Net Weight";
                    //worksheet.Cell(14, 10).Value = "Gross Weight";
                    worksheet.Cell(14, 9).Value = "Total Net Weight";
                    worksheet.Cell(14, 10).Value = "Total Gross Weight";
                    worksheet.Cell(14, 11).Value = "Total Amount";
                    worksheet.Cell(14, 12).Value = "HS Code";
                    var rangeCenter = worksheet.Range(14, 2, 14, 14);
                    rangeCenter.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var headerRow = worksheet.Row(14);
                    headerRow.Style.Font.Bold = true;

                    foreach (ImportPIDetailV2 dataRow in Data.ImportPIDetail.OrderBy(x => x.IdItem))
                    {
                        worksheet.Cell(row, 2).Value = inttmp;
                        worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        worksheet.Cell(row, 3).Value = dataRow.IdItem.ToString();
                        worksheet.Cell(row, 4).Value = dataRow.ItemName.ToString();
                        worksheet.Cell(row, 5).Value = dataRow.Qty;
                        //worksheet.Cell(row, 6).Value = Price.Data.Where(x => x.ItemNo == dataRow.IdItem).Select(p => p.DirectUnitCost).DefaultIfEmpty(0).First();
                        worksheet.Cell(row, 6).Value = string.Empty;
                        worksheet.Cell(row, 7).Value = dataRow.UOM;
                        worksheet.Cell(row, 12).Value = dataRow.HSCode;

                        row++;
                        inttmp++;
                    }


                    worksheet.Cell(row, 2).Value = "Total";
                    var rangeTotal = worksheet.Range(row, 2, row, 4);
                    rangeTotal.Merge();
                    rangeTotal.Style.Font.Bold = true;
                    rangeTotal.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    int rowTotal = row;

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow1 = worksheet.Range(row, 2, row, 4);
                    rangeRow1.Merge();
                    rangeRow1.Style.Font.Bold = true;
                    rangeRow1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow1Merge = worksheet.Range(row, 5, row, 10);
                    rangeRow1Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow2 = worksheet.Range(row, 2, row, 4);
                    rangeRow2.Merge();
                    rangeRow2.Style.Font.Bold = true;
                    rangeRow2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow2Merge = worksheet.Range(row, 5, row, 10);
                    rangeRow2Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow3 = worksheet.Range(row, 2, row, 4);
                    rangeRow3.Merge();
                    rangeRow3.Style.Font.Bold = true;
                    rangeRow3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow3Merge = worksheet.Range(row, 5, row, 10);
                    rangeRow3Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Grand Total";
                    var rangeGrand = worksheet.Range(row, 2, row, 4);
                    rangeGrand.Merge();
                    rangeGrand.Style.Font.Bold = true;
                    rangeGrand.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeGrand2 = worksheet.Range(row, 5, row, 10);
                    rangeGrand2.Merge();

                    var MergeHScode = worksheet.Range(rowTotal, 12, row, 12);
                    MergeHScode.Merge();


                    var range = worksheet.Range(14, 2, row, 12);
                    range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    worksheet.Cell(row, 2).Value = "Notes :";
                    row++;
                    worksheet.Cell(row, 2).Value = "Remarks :";
                    worksheet.Cell(row, 6).Value = "Container :";

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Incoterm:";
                    IXLRange Inco = await GetImportMasterIncoTerm(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(Inco);
                    var rangeIncoterm = worksheet.Range(row, 4, row, 5);
                    rangeIncoterm.Merge();

                    worksheet.Cell(row, 6).Value = "Size";
                    worksheet.Cell(row, 7).Value = "Total";
                    worksheet.Cell(row, 8).Value = "Type";

                    var rangeContainer = worksheet.Range(row, 6, row + 2, 8);
                    rangeContainer.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    rangeContainer.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Port Of Loading:";
                    IXLRange dataLoading = await GetImportMasterLoading(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataLoading);
                    var rangePort = worksheet.Range(row, 4, row, 5);
                    rangePort.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Term Of Payment:";
                    IXLRange dataTOP = await GetImportMasterTOP(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataTOP);
                    var rangeTerm = worksheet.Range(row, 4, row, 5);
                    rangeTerm.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Destination:";
                    IXLRange dataDestination = await getMasterDestination(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataDestination);
                    var rangeDestination = worksheet.Range(row, 4, row, 5);
                    rangeDestination.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Delivery Time:";
                    var rangeDelivery = worksheet.Range(row, 4, row, 5);
                    rangeDelivery.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Partial Shipment:";
                    worksheet.Cell(row, 4).Value = "NOT ALLOWED";
                    var rangePartial = worksheet.Range(row, 4, row, 5);
                    rangePartial.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Transhipment:";
                    worksheet.Cell(row, 4).Value = "ALLOWED";
                    var rangeTranshipment = worksheet.Range(row, 4, row, 5);
                    rangeTranshipment.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 8;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Brand Marks:";
                    var rangeBrand = worksheet.Range(row, 4, row, 5);
                    rangeBrand.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 9;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "EBS and CIC cost:";
                    IXLRange dataEBSCIC = await GetImportMasterEBSCIC(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataEBSCIC);
                    var rangeEBS = worksheet.Range(row, 4, row, 5);
                    rangeEBS.Merge();

                    //row++;
                    //worksheet.Cell(row, 2).Value = 10;
                    //worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    //worksheet.Cell(row, 3).Value = "Notes:";
                    //var rangeNotes = worksheet.Range(row, 4, row, 5);
                    //rangeNotes.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 10;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Consignee:";
                    worksheet.Cell(row, 4).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeConsignee1 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee1.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeConsignee2 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee2.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Desa Curug Sangereng Kec. Kelapa Dua";
                    var rangeConsignee3 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee3.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Kab. Tangerang. INDONESIA";
                    var rangeConsignee4 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee4.Merge();

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Seller's Bank Information :";
                    var rangeSeller = worksheet.Range(row, 2, row, 3);
                    rangeSeller.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Beneficiary:";
                    var rangeBeneficiary = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiary.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Address:";
                    var rangeBeneficiaryAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank:";
                    var rangeBeneficiaryBank = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBank.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank Address:";
                    var rangeBeneficiaryBankAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBankAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bill To:";
                    var rangeBeneficiaryBILLTO = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBILLTO.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Account No:";
                    var rangeBeneficiaryAccount = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAccount.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Swift Code:";
                    var rangeBeneficiarySwift = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiarySwift.Merge();


                    worksheet.Columns().AdjustToContents();
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }


                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;

        }

        public async Task<byte[]> QuotationCeramic(ImportPIDataV2 Data, HttpClient _http, string Address, string Telp, ImportPIPriceRespond Price)
        {
            byte[]? result = null;
            int inttmp = 1;
            int row = 15;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Quotation");

                    worksheet.Cell(2, 2).Value = Data.ImportPIHeader.VendorName;
                    worksheet.Cell(2, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(2, 2).Style.Font.FontSize = 16;
                    var rangeVendor = worksheet.Range(2, 2, 2, 15);
                    rangeVendor.Merge();
                    var headerRow2 = worksheet.Row(2);
                    headerRow2.Style.Font.Bold = true;


                    worksheet.Cell(3, 2).Value = "Address : " + Address;
                    worksheet.Cell(3, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeAddress = worksheet.Range(3, 2, 3, 15);
                    rangeAddress.Merge();

                    worksheet.Cell(4, 2).Value = "Telp : " + Telp;
                    worksheet.Cell(4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeTel = worksheet.Range(4, 2, 4, 15);
                    rangeTel.Merge();

                    worksheet.Cell(5, 2).Value = "Proforma Invoice";
                    worksheet.Cell(5, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(5, 2).Style.Font.FontSize = 14;
                    var rangeProforma = worksheet.Range(5, 2, 5, 15);
                    rangeProforma.Merge();


                    worksheet.Cell(7, 2).Value = "To:";
                    worksheet.Cell(7, 3).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeTo = worksheet.Range(7, 3, 7, 4);
                    rangeTo.Merge();

                    worksheet.Cell(8, 2).Value = "Address:";
                    worksheet.Cell(8, 3).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeAddress1 = worksheet.Range(8, 3, 8, 4);
                    rangeAddress1.Merge();

                    worksheet.Cell(9, 3).Value = "Desa Curug Sangereng Kec.Kelapa Dua";
                    var rangeAddress2 = worksheet.Range(9, 3, 9, 4);
                    rangeAddress2.Merge();

                    worksheet.Cell(10, 3).Value = "Kab Tangerang. Indonesia";
                    var rangeAddress3 = worksheet.Range(10, 3, 10, 4);
                    rangeAddress3.Merge();

                    worksheet.Cell(11, 2).Value = "No Telp:";
                    worksheet.Cell(11, 3).Value = "021-54204999";
                    var rangeTelp = worksheet.Range(11, 3, 11, 4);
                    rangeTelp.Merge();

                    worksheet.Cell(12, 2).Value = "Id System:";
                    worksheet.Cell(12, 3).Value = Data.ImportPIHeader.IdCode;
                    var rangeIdCode = worksheet.Range(12, 3, 12, 4);
                    rangeIdCode.Merge();


                    worksheet.Cell(7, 13).Value = "PI No:";
                    var rangePINo = worksheet.Range(7, 14, 7, 15);
                    rangePINo.Merge();

                    worksheet.Cell(8, 13).Value = "PI Date:";
                    var rangePIDate = worksheet.Range(8, 14, 8, 15);
                    rangePIDate.Merge();

                    worksheet.Cell(9, 13).Value = "Telp:";
                    var rangeSellerTelp = worksheet.Range(9, 14, 9, 15);
                    rangeSellerTelp.Merge();

                    worksheet.Cell(10, 13).Value = "Sales Person:";
                    var rangeSales = worksheet.Range(10, 14, 10, 15);
                    rangeSales.Merge();

                    worksheet.Cell(11, 13).Value = "Currency:";
                    IXLRange data = await getMasterCurr(_http, workbook);
                    worksheet.Cell(11, 14).SetDataValidation().List(data);
                    var rangeCurr = worksheet.Range(11, 14, 11, 15);
                    rangeCurr.Merge();

                    worksheet.Cell(14, 2).Value = "No";
                    worksheet.Cell(14, 3).Value = "Id Item";
                    worksheet.Cell(14, 4).Value = "Item Name";
                    worksheet.Cell(14, 5).Value = "Size (mm)";
                    worksheet.Cell(14, 6).Value = "Unit Price/Sqm";
                    worksheet.Cell(14, 7).Value = "Pcs/Box";
                    worksheet.Cell(14, 8).Value = "Sqm/Box";
                    worksheet.Cell(14, 9).Value = "Boxes";
                    worksheet.Cell(14, 10).Value = "Kg/Box";
                    worksheet.Cell(14, 11).Value = "Total Net Weight";
                    worksheet.Cell(14, 12).Value = "Total Pcs";
                    worksheet.Cell(14, 13).Value = "Total Sqm";
                    worksheet.Cell(14, 14).Value = "Total Amount";
                    worksheet.Cell(14, 15).Value = "HS Code";
                    var rangeCenter = worksheet.Range(14, 2, 14, 14);
                    rangeCenter.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var headerRow = worksheet.Row(14);
                    headerRow.Style.Font.Bold = true;

                    foreach (ImportPIDetailV2 dataRow in Data.ImportPIDetail.OrderBy(x => x.IdItem))
                    {
                        worksheet.Cell(row, 2).Value = inttmp;
                        worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        worksheet.Cell(row, 3).Value = dataRow.IdItem.ToString();
                        worksheet.Cell(row, 4).Value = dataRow.ItemName.ToString();
                        //worksheet.Cell(row, 6).Value = Price.Data.Where(x => x.ItemNo == dataRow.IdItem).Select(p => p.DirectUnitCost).DefaultIfEmpty(0).First();
                        worksheet.Cell(row, 6).Value = string.Empty;
                        worksheet.Cell(row, 9).Value = dataRow.Qty;
                        worksheet.Cell(row, 15).Value = dataRow.HSCode;

                        row++;
                        inttmp++;
                    }


                    worksheet.Cell(row, 2).Value = "Total";
                    var rangeTotal = worksheet.Range(row, 2, row, 4);
                    rangeTotal.Merge();
                    rangeTotal.Style.Font.Bold = true;
                    rangeTotal.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    int rowTotal = row;

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow1 = worksheet.Range(row, 2, row, 4);
                    rangeRow1.Merge();
                    rangeRow1.Style.Font.Bold = true;
                    rangeRow1.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow1Merge = worksheet.Range(row, 5, row, 13);
                    rangeRow1Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow2 = worksheet.Range(row, 2, row, 4);
                    rangeRow2.Merge();
                    rangeRow2.Style.Font.Bold = true;
                    rangeRow2.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow2Merge = worksheet.Range(row, 5, row, 13);
                    rangeRow2Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "";
                    var rangeRow3 = worksheet.Range(row, 2, row, 4);
                    rangeRow3.Merge();
                    rangeRow3.Style.Font.Bold = true;
                    rangeRow3.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeRow3Merge = worksheet.Range(row, 5, row, 13);
                    rangeRow3Merge.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = "Grand Total";
                    var rangeGrand = worksheet.Range(row, 2, row, 4);
                    rangeGrand.Merge();
                    rangeGrand.Style.Font.Bold = true;
                    rangeGrand.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    var rangeGrand2 = worksheet.Range(row, 5, row, 13);
                    rangeGrand2.Merge();

                    var MergeHScode = worksheet.Range(rowTotal, 15, row, 15);
                    MergeHScode.Merge();


                    var range = worksheet.Range(14, 2, row, 15);
                    range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    range.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    worksheet.Cell(row, 2).Value = "Notes :";
                    row++;
                    worksheet.Cell(row, 2).Value = "Remarks :";
                    worksheet.Cell(row, 6).Value = "Container :";

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Incoterm:";
                    IXLRange Inco = await GetImportMasterIncoTerm(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(Inco);
                    var rangeIncoterm = worksheet.Range(row, 4, row, 5);
                    rangeIncoterm.Merge();

                    worksheet.Cell(row, 6).Value = "Size";
                    worksheet.Cell(row, 7).Value = "Total";
                    worksheet.Cell(row, 8).Value = "Type";

                    var rangeContainer = worksheet.Range(row, 6, row + 2, 8);
                    rangeContainer.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    rangeContainer.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Port Of Loading:";
                    IXLRange dataLoading = await GetImportMasterLoading(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataLoading);
                    var rangePort = worksheet.Range(row, 4, row, 5);
                    rangePort.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Term Of Payment:";
                    IXLRange dataTOP = await GetImportMasterTOP(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataTOP);
                    var rangeTerm = worksheet.Range(row, 4, row, 5);
                    rangeTerm.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Destination:";
                    IXLRange dataDestination = await getMasterDestination(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataDestination);
                    var rangeDestination = worksheet.Range(row, 4, row, 5);
                    rangeDestination.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Delivery Time:";
                    var rangeDelivery = worksheet.Range(row, 4, row, 5);
                    rangeDelivery.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Partial Shipment:";
                    worksheet.Cell(row, 4).Value = "NOT ALLOWED";
                    var rangePartial = worksheet.Range(row, 4, row, 5);
                    rangePartial.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Transhipment:";
                    worksheet.Cell(row, 4).Value = "ALLOWED";
                    var rangeTranshipment = worksheet.Range(row, 4, row, 5);
                    rangeTranshipment.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 8;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Brand Marks:";
                    var rangeBrand = worksheet.Range(row, 4, row, 5);
                    rangeBrand.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 9;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "EBS and CIC cost:";
                    IXLRange dataEBSCIC = await GetImportMasterEBSCIC(_http, workbook);
                    worksheet.Cell(row, 4).SetDataValidation().List(dataEBSCIC);
                    var rangeEBS = worksheet.Range(row, 4, row, 5);
                    rangeEBS.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 10;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Notes:";
                    var rangeNotes = worksheet.Range(row, 4, row, 5);
                    rangeNotes.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 11;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Consignee:";
                    worksheet.Cell(row, 4).Value = "PT. CATUR MITRA SEJATI SENTOSA";
                    var rangeConsignee1 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee1.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Jl.Boulevard Gading Serpong Blok Mitra10";
                    var rangeConsignee2 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee2.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Desa Curug Sangereng Kec. Kelapa Dua";
                    var rangeConsignee3 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee3.Merge();
                    row++;
                    worksheet.Cell(row, 4).Value = "Kab. Tangerang. INDONESIA";
                    var rangeConsignee4 = worksheet.Range(row, 4, row, 5);
                    rangeConsignee4.Merge();

                    row++;
                    row++;
                    worksheet.Cell(row, 2).Value = "Seller's Bank Information :";
                    var rangeSeller = worksheet.Range(row, 2, row, 3);
                    rangeSeller.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 1;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Beneficiary:";
                    var rangeBeneficiary = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiary.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 2;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Address:";
                    var rangeBeneficiaryAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 3;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank:";
                    var rangeBeneficiaryBank = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBank.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 4;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bank Address:";
                    var rangeBeneficiaryBankAddress = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBankAddress.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 5;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Bill To:";
                    var rangeBeneficiaryBILLTO = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryBILLTO.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 6;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Account No:";
                    var rangeBeneficiaryAccount = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiaryAccount.Merge();

                    row++;
                    worksheet.Cell(row, 2).Value = 7;
                    worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(row, 3).Value = "Swift Code:";
                    var rangeBeneficiarySwift = worksheet.Range(row, 4, row, 5);
                    rangeBeneficiarySwift.Merge();


                    worksheet.Columns().AdjustToContents();
                    worksheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Position = 0;
                        result = stream.ToArray();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                throw;
            }
            return result;

        }

        private async Task<IXLRange> getMasterCurr(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterCurrencyV2>>>($"api/ImportTrackingBR/GetImportMasterCurrency");
                if (getData.isSuccess == true)
                {
                    var Master = workbook.Worksheets.Add("MasterCurr");
                    result = Master.Cell("A1").InsertData(getData.Data.Select(x => x.CurrencyName));
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;
        }

        private async Task<IXLRange> getMasterDestination(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            ImportPortResultV2 val = new ImportPortResultV2();
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterDestination");

                if (getData.isSuccess)
                {
                    var Master = workbook.Worksheets.Add("MasterDest");
                    result = Master.Cell("A1").InsertData(getData.Data.Select(x => x.Value));
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;
        }

        private async Task<IXLRange> GetImportMasterIncoTerm(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            ImportPortResultV2 val = new ImportPortResultV2();
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterIncoTerm");

                if (getData.isSuccess)
                {
                    var Master = workbook.Worksheets.Add("MasterInco");
                    result = Master.Cell("A1").InsertData(getData.Data.Select(x => x.Value));
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;

        }

        private async Task<IXLRange> GetImportMasterLoading(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            ImportPortResultV2 val = new ImportPortResultV2();
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterLoading");

                if (getData.isSuccess)
                {
                    var Master = workbook.Worksheets.Add("MasterLoading");
                    result = Master.Cell("A1").InsertData(getData.Data.Select(x => x.Value));
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;

        }

        private async Task<IXLRange> GetImportMasterTOP(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            ImportPortResultV2 val = new ImportPortResultV2();
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterTOP");

                if (getData.isSuccess)
                {
                    var Master = workbook.Worksheets.Add("MasterTOP");
                    result = Master.Cell("A1").InsertData(getData.Data.Select(x => x.Value));
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;

        }

        private async Task<IXLRange> GetImportMasterEBSCIC(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            ImportPortResultV2 val = new ImportPortResultV2();
            try
            {
                var getData = await _http.GetFromJsonAsync<ResultModel<List<ImportMasterDestinationV2>>>($"api/ImportTrackingBR/GetImportMasterEBSCIC");

                if (getData.isSuccess)
                {
                    var Master = workbook.Worksheets.Add("MasterEBSCIC");
                    result = Master.Cell("A1").InsertData(getData.Data.Select(x => x.Value));
                    Master.Hide();
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;

        }

        private async Task<IXLRange> GetImportMasterContainer(HttpClient _http, XLWorkbook workbook)
        {
            IXLRange result = null;
            ImportPortResultV2 val = new ImportPortResultV2();
            try
            {
                System.Data.DataTable table = new System.Data.DataTable("Container");
                table.Columns.Add("Value", typeof(string));
                table.Rows.Add("20");
                table.Rows.Add("40");


                var Master = workbook.Worksheets.Add("MasterEBSCIC");
                result = Master.Cell("A1").InsertData(table.AsEnumerable());
                Master.Hide();

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return result;

        }

    }
}
