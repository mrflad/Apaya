using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using SupplyChainApplication.Shared.DbModel;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;
using SupplyChainApplication.Shared.MainModel.Stream;
using SupplyChainApplication.Shared.MainModel;
using ClosedXML.Excel;
using System.Xml.Linq;
using ClosedXML.Graphics;
using System.IO;
using ClosedXML.Excel.Drawings;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Linq;
using System.ComponentModel;
using AntDesign;


namespace SupplyChainApplication.Client.Pages.ImportTrackingV2
{
    public partial class UploadProformaInvoice : ComponentBase
    {
        IBrowserFile FileImport;
        IBrowserFile FileImportImage;
        private string alertMessage = "";


        private List<ImportPIDetailV2> ResultDetail = new List<ImportPIDetailV2>();
        private List<ImportPIOtherCostV2> OtherCostData = new List<ImportPIOtherCostV2>();
        private ImportPIHeaderV2 Header = new ImportPIHeaderV2();
        private ImportPIHeaderTotalV2 HeaderTotal = new ImportPIHeaderTotalV2();
        private ImportPOHeaderV2 POHeader = new ImportPOHeaderV2();
        private ImportPIRemarksV2 Remarks = new ImportPIRemarksV2();
        private ImportPISellerBankV2 SellerBank = new ImportPISellerBankV2();
        private List<ImportPIContainerV2> Container = new List<ImportPIContainerV2>();
        ImportDataV2 ImportData = new ImportDataV2();
        private int selectedHeaderType = 1;
        HttpClient http;
        List<ImportMasterCurrencyV2> MasterCurrency = new List<ImportMasterCurrencyV2>();
        ImportPortResultV2 MasterPort = new ImportPortResultV2();
        List<ImportMasterDestinationV2> MasterIncoTerm = new List<ImportMasterDestinationV2>();
        List<ImportMasterDestinationV2> MasterLoading = new List<ImportMasterDestinationV2>();
        List<ImportMasterDestinationV2> MasterTOP = new List<ImportMasterDestinationV2>();
        List<ImportMasterDestinationV2> MasterEBSCIC = new List<ImportMasterDestinationV2>();

        List<ImportPOHeaderV2> listPOHeader = new List<ImportPOHeaderV2>();
        List<ImportPODetailV2> listPODetail = new List<ImportPODetailV2>();
        List<ImportPOSourceOtherInformationV2> listPOSourceOtherInformation = new List<ImportPOSourceOtherInformationV2>();
        private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private ImportRequestVendorResultV2 ImportRequestVendorResult = new ImportRequestVendorResultV2();
        private ImportPIPriceRespond ImportRequestPriceResult = new ImportPIPriceRespond();

        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private bool userChoice;
        private byte[] imageData;
        int maxFileSize = 5242880;

        private Guid inputFileId1 = Guid.NewGuid();
        private Guid inputFileId2 = Guid.NewGuid();
        private bool isLoading = false;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private bool alertbool = false;

        internal class NoGraphicsEngine : IXLGraphicEngine
        {
            private NoGraphicsEngine() { }
            public static NoGraphicsEngine Instance { get; } = new();
            public double GetDescent(IXLFontBase font, double dpiY) => default;
            public GlyphBox GetGlyphBox(ReadOnlySpan<int> graphemeCluster, IXLFontBase font, Dpi dpi) => default;
            public double GetMaxDigitWidth(IXLFontBase font, double dpiX) => default;
            public XLPictureInfo GetPictureInfo(Stream imageStream, XLPictureFormat expectedFormat) => default;
            public double GetTextHeight(IXLFontBase font, double dpiY) => default;
            public double GetTextWidth(string text, IXLFontBase font, double dpiX) => default;

        }

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            await LoadData();
            isLoading = false;
        }

        private async Task LoadData()
        {
            try
            {
                await Task.WhenAll(
                       GetMasterCurrency(),
                       GetMasterPort(),
                       GetIncoterm(),
                       GetLoading(),
                       GetTOP(),
                       GetEBSCIC()
                   );
            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            StateHasChanged();
        }

        private async Task GetMasterCurrency() 
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterCurrency(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterCurrency = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Port from IT..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetMasterPort()
        {
            try
            {
                var data = await ImportTrackingServices.GetPort(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterPort = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Port from IT..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetIncoterm()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterIncoTerm(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterIncoTerm = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Incoterm..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetLoading()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterLoading(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterLoading = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data Loading..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetTOP()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterTOP(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterTOP = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data TOP..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        private async Task GetEBSCIC()
        {
            try
            {
                var data = await ImportTrackingServices.GetImportMasterEBSCIC(loginService.activeUser.token);

                if (data.isSuccess)
                {
                    MasterEBSCIC = data.Data;
                }
                else
                {
                    await NoticeWithIcon(NotificationType.Error, "Invalid get data EBSCIC..!");
                    StateHasChanged();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";
            ResultDetail.Clear();
            Header = new ImportPIHeaderV2();
            Remarks = new ImportPIRemarksV2();
            SellerBank = new ImportPISellerBankV2();
            //HeaderImport = new ImportData();

            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    await NoticeWithIcon(NotificationType.Error, "Maximum File Size 5Mb !");
                    StateHasChanged();
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        await NoticeWithIcon(NotificationType.Error, "Only Excel File !");
                        StateHasChanged();
                    }
                    else
                    {
                        await SplitData(e.File);
                        await CheckItem();
                        await CheckPrice();


                        if (MasterPort.Data.Where(x => x.PortName == Remarks.Destination).FirstOrDefault() == null)
                        {
                            isLoading = false;
                            Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, "Invalid Destination " + Remarks.Destination);
                            return;
                        }

                        if (MasterIncoTerm.Where(x => x.Value == Remarks.Incoterm).FirstOrDefault() == null)
                        {
                            isLoading = false;
                            Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, "Invalid IncoTerm " + Remarks.Incoterm);
                            return;
                        }

                        if (MasterLoading.Where(x => x.Value == Remarks.PortOfLoading).FirstOrDefault() == null)
                        {
                            isLoading = false;
                            Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, "Invalid PortOfLoading " + Remarks.PortOfLoading);

                            return;
                        }

                        if (MasterTOP.Where(x => x.Value == Remarks.TermOfPayment).FirstOrDefault() == null)
                        {
                            isLoading = false;
                            Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, "Invalid TOP " + Remarks.TermOfPayment);
                            return;
                        }

                        if (MasterEBSCIC.Where(x => x.Value == Remarks.EBSCIC).FirstOrDefault() == null)
                        {
                            isLoading = false;
                            Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, "Invalid EBSCIC " + Remarks.EBSCIC);
                            return;
                        }

                        if (Remarks.DeliveryTime.Length >= 45)
                        {
                            isLoading = false;
                            Clear();
                            StateHasChanged();
                            await NoticeWithIcon(NotificationType.Error, "Maximum Delivery Time: 45 Characters");
                            return;
                        }

                        //if (ImportRequestPriceResult.Data.Count == 0)
                        //{
                        //    isLoading = false;
                        //    Clear();
                        //    StateHasChanged();
                        //    await NoticeWithIcon(NotificationType.Error, "Invalid Master Price ");
                        //    return;
                        //}


                    }
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                Clear();
                StateHasChanged();
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task GetPriv()
        {
            try
            {
                if (!loginService.activeUser.userPrivileges.IsNullOrEmpty())
                {
                    loginService.activeUser.userPrivileges.Clear();
                }


                if (sessionStorage.ContainKey("PagePrivileges"))
                    sessionStorage.RemoveItem("PagePrivileges");

                string tkn = sessionStorage.GetItem<string>("token");

                if (sessionStorage.ContainKey("userName"))
                {
                    int moduleid = 0;
                    if (loginService.moduleList.Count != 0)
                    {
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UploadProformaInvoice")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UploadProformaInvoice")).moduleId);
                            }

                        }
                    }

                    privilegeDataParam.moduleId = moduleid;
                    privilegeDataParam.UserName = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam = new();
                    privilegeDataParam.userLocationParam.SessionId = sessionStorage.GetItem<string>("SessionId");
                    privilegeDataParam.userLocationParam.MacAddress = "";
                    privilegeDataParam.userLocationParam.IpClient = "";
                    privilegeDataParam.userLocationParam.ApplicationId = Convert.ToInt32(sessionStorage.GetItem<string>("AppV"));
                    privilegeDataParam.userLocationParam.LocationId = sessionStorage.GetItem<string>("CompLoc").Split("_")[1];
                    privilegeDataParam.userLocationParam.Name = sessionStorage.GetItem<string>("userName");
                    privilegeDataParam.userLocationParam.CompanyId = Convert.ToInt32(sessionStorage.GetItem<string>("CompLoc").Split("_")[0]);
                    privilegeDataParam.userLocationParam.PageIndex = 1;
                    privilegeDataParam.userLocationParam.PageSize = 100;
                    privilegeDataParam.privileges = new();
                }

                var res = await loginService.frameworkApiFacadePrivilege(privilegeDataParam, tkn);

                userPriv.Clear();

                if (res.isSuccess)
                {
                    if (res.Data.privileges.Any())
                    {
                        foreach (var priv in res.Data.privileges)
                        {
                            userPriv.Add(priv.privilegeId);
                        }
                    }

                    sessionStorage.SetItem("PagePrivileges", userPriv);

                    loginService.activeUser.userPrivileges = userPriv;
                    sessionStorage.RemoveItem("ModuleId");

                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            StateHasChanged();
        }

        private async Task UploadFile()
        {
            isModalVisible = true;
            try
            {
                if (FileImport != null && ResultDetail.Count() != 0 && Header != null && Remarks != null && SellerBank != null)
                {
                    if (Header.InvoiceNumber.Replace(" ", "") == "")
                    {
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "Invoice Number is null..!");

                    }
                    else if (CheckQty() == false)
                    {
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "Qty Order not Matched..!");
                    }
                    else if (CheckItemName() == false)
                    {
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "ItemName Invalid..!");
                    }
                    else if (CheckUOM() == false)
                    {
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "UOM Invalid..!");
                    }
                    else if (CheckPriceItem() == false)
                    {
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "Price Order not Matched..!");
                    }
                    else if (CheckHSCode() == false)
                    {
                        isModalVisible = false;
                        StateHasChanged();
                        await NoticeWithIcon(NotificationType.Error, "HS Code Invalid..!");
                    }
                    else
                    {
                        GetDataPO();
                        var datafile = FileImport.OpenReadStream(maxFileSize);
                        var fileBytes = new byte[datafile.Length];
                        await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                        QueryModel<ImportPIDataV2> Import = new QueryModel<ImportPIDataV2>();
                        Import.Data = new ImportPIDataV2();

                        Import.Data.ImportPIDetail = ResultDetail;
                        Import.Data.ImportPIHeader = Header;
                        Import.Data.ImportPIHeaderTotal = HeaderTotal;
                        Import.Data.ImportPIRemarks = Remarks;
                        Import.Data.ImportPISellerBank = SellerBank;
                        Import.Data.ImportPIContainer = Container;
                        Import.Data.ImportPIOtherCost = OtherCostData;

                        Import.Data.ImportPIHeaderFile.fileContent = fileBytes;
                        Import.Data.ImportPIHeaderFile.Size = Convert.ToInt32(FileImport.Size);
                        Import.Data.ImportPIHeaderFile.FileName = FileImport.Name;
                        Import.Data.ImportPIHeaderFile.FileType = FileImport.ContentType;


                        Import.Data.ImportPOHeader = listPOHeader;
                        Import.Data.ImportPODetail = listPODetail;
                        Import.Data.ImportPOSourceOtherInformation = listPOSourceOtherInformation;

                        Import.userEmail = loginService.activeUser.userName;
                        Import.userAction = "I";
                        Import.userActionDate = DateTime.Now;

                        var result = await ImportTrackingServices.UpdateImportPIHeaderNew(loginService.activeUser.token, Import);
                        if (result.isSuccess == true)
                        {
                            navigate.NavigateTo("/OutstandingProformaInvoice");
                        }
                        else
                        {
                            alertMessage = result.ErrorMessage;
                            ResultDetail.Clear();
                            Header = new ImportPIHeaderV2();
                            Remarks = new ImportPIRemarksV2();
                            SellerBank = new ImportPISellerBankV2();
                        }
                    }
                }
                else
                {
                    alertMessage = "Data is Null.!";
                }
            }
            catch (Exception ex)
            {
                isModalVisible = false;
                StateHasChanged();
                await NoticeWithIcon(NotificationType.Error, ex.Message);
            }
            isModalVisible = false;
            StateHasChanged();
        }

        private void Clear()
        {
            isModalVisible = true;
            ResultDetail.Clear();
            Header = new ImportPIHeaderV2();
            Remarks = new ImportPIRemarksV2();
            SellerBank = new ImportPISellerBankV2();
            Container.Clear();
            OtherCostData.Clear();
            HeaderTotal = new ImportPIHeaderTotalV2();
            //HeaderImport = new ImportData();
            alertMessage = "";
            inputFileId1 = Guid.NewGuid();
            inputFileId2 = Guid.NewGuid();
            isModalVisible = false;
            StateHasChanged();
        }

        private async Task SplitData(IBrowserFile file)
        {
            ImportPIDetailV2 Detail = new ImportPIDetailV2();
            ImportPIOtherCostV2 OtherCost = new ImportPIOtherCostV2();
            HeaderTotal = new ImportPIHeaderTotalV2();

            int tmpVal = 14;

            try
            {
                var buffer = new byte[file.Size];
                await file.OpenReadStream().ReadAsync(buffer);

                if (selectedHeaderType == 1)
                {
                    using (var ms = new MemoryStream(buffer))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions
                        {
                            GraphicEngine = NoGraphicsEngine.Instance
                        };

                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet("Quotation");


                            QueryModel<ImportDataV2> importHeader = new QueryModel<ImportDataV2>();
                            importHeader.Data = new ImportDataV2();
                            importHeader.Data.ImportHeader.IdCode = worksheet.Cell("C12").Value.ToString();

                            var CheckVal = await ImportTrackingServices.GetImportDetailByIdCode(loginService.activeUser.token, importHeader);

                            if (CheckVal.Data != null)
                            {
                                if (CheckVal.Data.ImportHeader.IdStatus == 1 || CheckVal.Data.ImportHeader.IdStatus == 5)
                                {
                                    ImportData = CheckVal.Data;

                                    Header.Id = CheckVal.Data.ImportHeader.Id;
                                    Header.InvoiceNumber = worksheet.Cell("N7").Value.ToString();
                                    Header.InvoiceDate = IsDate(worksheet.Cell("N8").Value.ToString());
                                    Header.SellerTelp = worksheet.Cell("N9").Value.ToString();
                                    Header.SellerSalesPerson = worksheet.Cell("N10").Value.ToString();
                                    Header.Type = 1;

                                    int? curr = MasterCurrency
                                            .Where(x => x.CurrencyName == worksheet.Cell("N11").Value.ToString())
                                            .Select(x => (int?)x.IdCurrency)
                                            .FirstOrDefault();

                                    if (curr == null)
                                    {
                                        Clear();
                                        isLoading = false;
                                        StateHasChanged();
                                        await NoticeWithIcon(NotificationType.Error, "Invalid Currency " + Remarks.Destination);
                                    }
                                    else
                                    {
                                        Header.IdCurrency = curr.Value;
                                    }

                                    while (true)
                                    {
                                        Detail = new ImportPIDetailV2();
                                        tmpVal++;
                                        if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Total")
                                        {
                                            if (ImportData.ImportDetail.Any(x => x.IdItem == worksheet.Cell("C" + tmpVal).Value.ToString()))
                                            {
                                                Detail.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                                Detail.IdItem = worksheet.Cell("C" + tmpVal).Value.ToString();
                                                Detail.UOM = ImportData.ImportDetail.Where(x => x.IdItem == Detail.IdItem)?.FirstOrDefault()?.UOM ?? string.Empty;
                                                Detail.ItemName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                                Detail.Size = worksheet.Cell("E" + tmpVal).Value.ToString();
                                                Detail.UnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());
                                                Detail.PcsBox = IsDecimal(worksheet.Cell("G" + tmpVal).Value.ToString());
                                                Detail.SqmBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                                Detail.Qty = IsIntegerVal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                                Detail.NetWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                                //Detail.GrossWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                                //Detail.TotalPcs = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                                //Detail.TotalSqm = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                                //Detail.Amount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                                Detail.GrossWeight = Math.Round(Detail.Qty * Detail.NetWeight,2);
                                                Detail.TotalPcs = Math.Round(Detail.PcsBox * Detail.Qty, 2);
                                                Detail.TotalSqm = Math.Round(Detail.SqmBox * Detail.Qty, 2);
                                                Detail.Amount = Math.Round(Detail.UnitPrice * Detail.TotalSqm, 2);

                                                Detail.HSCode = worksheet.Cell("O" + tmpVal).Value.ToString();

                                                ResultDetail.Add(Detail);
                                            }
                                            else
                                            {
                                                Clear();
                                                isLoading = false;
                                                StateHasChanged();
                                                await NoticeWithIcon(NotificationType.Error, "Invalid item " + worksheet.Cell("C" + tmpVal).Value.ToString());
                                                return;
                                            }
                                        }
                                        else if (tmpVal == 1000)
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }

                                    if (worksheet.Cell("B" + tmpVal).Value.ToString() == "Total")
                                    {

                                        //HeaderTotal.SumSize = IsDecimal(worksheet.Cell("E" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumUnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumPcsBox = IsDecimal(worksheet.Cell("G" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumSqmBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumBox = IsDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumNetWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumGrossWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumTotalPcs = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumTotalSqm = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumTotalAmount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                                        HeaderTotal.SumBox = ResultDetail.Sum(x => x.Qty);
                                        HeaderTotal.SumGrossWeight = ResultDetail.Sum(x => x.GrossWeight);
                                        HeaderTotal.SumTotalPcs = ResultDetail.Sum(x => x.TotalPcs);
                                        HeaderTotal.SumTotalSqm = ResultDetail.Sum(x => x.TotalSqm);
                                        HeaderTotal.SumTotalAmount = ResultDetail.Sum(x => x.Amount);


                                        while (true)
                                        {
                                            OtherCost = new ImportPIOtherCostV2();
                                            tmpVal++;
                                            if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Grand Total")
                                            {
                                                if (worksheet.Cell("B" + tmpVal).Value.ToString().Replace(" ", "") != "")
                                                {
                                                    OtherCost.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                                    OtherCost.ValueName = worksheet.Cell("B" + tmpVal).Value.ToString();
                                                    OtherCost.ValueCost = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                                    OtherCostData.Add(OtherCost);
                                                }
                                            }
                                            else if (tmpVal == 1000)
                                            {
                                                break;
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                    }

                                    if (worksheet.Cell("B" + tmpVal).Value.ToString().Contains("Grand Total"))
                                    {
                                        //HeaderTotal.SumGrandTotal = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                        HeaderTotal.SumGrandTotal = HeaderTotal.SumTotalAmount + OtherCostData.Sum(x => x.ValueCost);
                                    }

                                    tmpVal++;
                                    Remarks.Notes = worksheet.Cell("C" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    tmpVal++;

                                    Remarks.Incoterm = worksheet.Cell("D" + tmpVal).Value.ToString();

                                    tmpVal++;
                                    Remarks.PortOfLoading = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    ImportPIContainerV2 Cnt = new ImportPIContainerV2();
                                    Cnt.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                    Cnt.Sizes = Convert.ToInt32(worksheet.Cell("F" + tmpVal).Value.ToString());
                                    Cnt.Total = Convert.ToInt32(worksheet.Cell("G" + tmpVal).Value.ToString());
                                    Cnt.Type = worksheet.Cell("H" + tmpVal).Value.ToString();
                                    Container.Add(Cnt);

                                    tmpVal++;
                                    Remarks.TermOfPayment = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    if (worksheet.Cell("G" + tmpVal).Value.ToString() != "")
                                    {
                                        ImportPIContainerV2 Cnt2 = new ImportPIContainerV2();
                                        Cnt2.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                        Cnt2.Sizes = Convert.ToInt32(worksheet.Cell("F" + tmpVal).Value.ToString());
                                        Cnt2.Total = Convert.ToInt32(worksheet.Cell("G" + tmpVal).Value.ToString());
                                        Cnt2.Type = worksheet.Cell("H" + tmpVal).Value.ToString();
                                        Container.Add(Cnt2);
                                    }

                                    tmpVal++;
                                    Remarks.Destination = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.DeliveryTime = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.PartialShipment = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.Transhipment = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.BrandMarks = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.EBSCIC = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    //tmpVal++;
                                    //Remarks.Notes = worksheet.Cell("D" + tmpVal).Value.ToString();

                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;

                                    SellerBank.Beneficiary = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.Address = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.Bank = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.BankAddress = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.BillTo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.AccountNo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.SwiftCode = worksheet.Cell("D" + tmpVal).Value.ToString();

                                }
                                else
                                {
                                    Clear();
                                    isLoading = false;
                                    StateHasChanged();
                                    await NoticeWithIcon(NotificationType.Error, "Id system already confirm..!");
                                }
                            }
                            else
                            {
                                Clear();
                                isLoading = false;
                                StateHasChanged();
                                await NoticeWithIcon(NotificationType.Error, "Invalid Id System");
                            }

                            #region Old
                            //HeaderImport = await GetImportDetail(worksheet.Cell("C12").Value.ToString());
                            //if (HeaderImport.ImportDetail.Count() != 0)
                            //{
                            //    Header.IdImportHeader = HeaderImport.ImportHeaders.Id;
                            //    Header.IdCode = worksheet.Cell("C12").Value.ToString();
                            //    Header.InvoiceNumber = worksheet.Cell("N7").Value.ToString();

                            //    Header.InvoiceDate = IsDateTime(worksheet.Cell("N8").Value.ToString());
                            //    Header.SellerTelp = worksheet.Cell("N9").Value.ToString();
                            //    Header.SellerSalesPerson = worksheet.Cell("N10").Value.ToString();
                            //    Header.Type = 1;

                            //    while (true)
                            //    {
                            //        Detail = new ImportPIDetail();
                            //        tmpVal++;
                            //        if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Total")
                            //        {
                            //            Detail.IdItem = worksheet.Cell("C" + tmpVal).Value.ToString();
                            //            Detail.ItemName = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //            Detail.Size = worksheet.Cell("E" + tmpVal).Value.ToString();
                            //            Detail.UnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());
                            //            Detail.PcsBox = IsDecimal(worksheet.Cell("G" + tmpVal).Value.ToString());
                            //            Detail.SqmBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                            //            Detail.Qty = IsIntegerVal(worksheet.Cell("I" + tmpVal).Value.ToString());
                            //            Detail.NetWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                            //            Detail.GrossWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                            //            Detail.TotalPcs = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                            //            Detail.TotalSqm = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                            //            Detail.Amount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                            //            Detail.HSCode = worksheet.Cell("O" + tmpVal).Value.ToString();


                            //            if (Detail.IdItem != "SAMPLE")
                            //            {
                            //                var dataUOM = HeaderImport.ImportDetail.Where(iditem => iditem.IdItem == Detail.IdItem).FirstOrDefault();

                            //                Detail.UOM = dataUOM.UOM;
                            //            }

                            //            ResultDetail.Add(Detail);
                            //        }
                            //        else if (tmpVal == 1000)
                            //        {
                            //            break;
                            //        }
                            //        else
                            //        {
                            //            break;
                            //        }
                            //    }

                            //    Header.TotalBoxes = IsIntegerVal(worksheet.Cell("I" + tmpVal).Value.ToString());
                            //    Header.TotalNetWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                            //    Header.TotalGrossWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                            //    Header.TotalPcs = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                            //    Header.TotalSqm = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                            //    Header.TotalAmount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                            //    tmpVal++;
                            //    Header.FreightCost = IsIntegerVal(worksheet.Cell("N" + tmpVal).Value.ToString());
                            //    tmpVal++;
                            //    Header.RowMD1 = worksheet.Cell("B" + tmpVal).Value.ToString();
                            //    Header.RowMD1Value = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                            //    tmpVal++;
                            //    Header.RowMD2 = worksheet.Cell("B" + tmpVal).Value.ToString();
                            //    Header.RowMD2Value = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                            //    tmpVal++;
                            //    Header.RowMD3 = worksheet.Cell("B" + tmpVal).Value.ToString();
                            //    Header.RowMD3Value = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                            //    tmpVal++;
                            //    Header.GrandTotal = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                            //    tmpVal++;
                            //    tmpVal++;
                            //    tmpVal++;

                            //    Remarks.Incoterm = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.PortOfLoading = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.TermOfPayment = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.Destination = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.DeliveryTime = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.PartialShipment = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.Transhipment = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.BrandMarks = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    Remarks.EBSCIC = worksheet.Cell("D" + tmpVal).Value.ToString();

                            //    tmpVal++;
                            //    tmpVal++;
                            //    tmpVal++;
                            //    tmpVal++;
                            //    tmpVal++;
                            //    tmpVal++;
                            //    tmpVal++;

                            //    SellerBank.Beneficiary = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    SellerBank.Address = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    SellerBank.Bank = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    SellerBank.BankAddress = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    SellerBank.BillTo = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    SellerBank.AccountNo = worksheet.Cell("D" + tmpVal).Value.ToString();
                            //    tmpVal++;
                            //    SellerBank.SwiftCode = worksheet.Cell("D" + tmpVal).Value.ToString();


                            //}
                            //else
                            //{
                            //    alertMessage = "Invalid Id Code..!";
                            //}
                            #endregion
                        }
                    }
                }
                else
                {
                    using (var ms = new MemoryStream(buffer))
                    {
                        var loadOptions = new ClosedXML.Excel.LoadOptions
                        {
                            GraphicEngine = NoGraphicsEngine.Instance
                        };


                        using (var workbook = new XLWorkbook(ms, loadOptions))
                        {
                            var worksheet = workbook.Worksheet("Quotation");

                            QueryModel<ImportDataV2> importHeader = new QueryModel<ImportDataV2>();
                            importHeader.Data = new ImportDataV2();
                            importHeader.Data.ImportHeader.IdCode = worksheet.Cell("C12").Value.ToString();

                            var CheckVal = await ImportTrackingServices.GetImportDetailByIdCode(loginService.activeUser.token, importHeader);

                            if (CheckVal.Data != null)
                            {
                                if (CheckVal.Data.ImportHeader.IdStatus == 1 || CheckVal.Data.ImportHeader.IdStatus == 5)
                                {
                                    ImportData = CheckVal.Data;

                                    Header.Id = CheckVal.Data.ImportHeader.Id;
                                    Header.InvoiceNumber = worksheet.Cell("K7").Value.ToString();
                                    Header.InvoiceDate = IsDate(worksheet.Cell("K8").Value.ToString());
                                    Header.SellerTelp = worksheet.Cell("K9").Value.ToString();
                                    Header.SellerSalesPerson = worksheet.Cell("K10").Value.ToString();
                                    Header.Type = 2;

                                    var curr = MasterCurrency.Where(x => x.CurrencyName == worksheet.Cell("K11").Value.ToString()).FirstOrDefault().IdCurrency;
                                    Header.IdCurrency = curr;

                                    while (true)
                                    {
                                        Detail = new ImportPIDetailV2();
                                        tmpVal++;
                                        if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Total")
                                        {
                                            if (ImportData.ImportDetail.Any(x => x.IdItem == worksheet.Cell("C" + tmpVal).Value.ToString()))
                                            {
                                                Detail.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                                Detail.IdItem = worksheet.Cell("C" + tmpVal).Value.ToString();
                                                Detail.ItemName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                                Detail.UOM = worksheet.Cell("G" + tmpVal).Value.ToString();
                                                Detail.UnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());
                                                Detail.CartonBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                                Detail.Qty = IsIntegerVal(worksheet.Cell("E" + tmpVal).Value.ToString());
                                                //Detail.NetWeight = IsDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                                //Detail.GrossWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                                //Detail.TotalNetWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                                //Detail.TotalGrossWeight = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                                //Detail.Amount = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                                //Detail.TotalNetWeight = Math.Round(Detail.NetWeight * Detail.Qty,2);
                                                //Detail.TotalGrossWeight = Math.Round(Detail.GrossWeight * Detail.Qty, 2);
                                                //Detail.Amount = Math.Round(Detail.Qty * Detail.UnitPrice, 2);
                                                //Detail.HSCode = worksheet.Cell("N" + tmpVal).Value.ToString();
                                                Detail.TotalNetWeight = IsDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                                Detail.TotalGrossWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                                Detail.Amount = Math.Round(Detail.Qty * Detail.UnitPrice, 2);
                                                Detail.HSCode = worksheet.Cell("L" + tmpVal).Value.ToString();

                                                ResultDetail.Add(Detail);
                                            }
                                            else
                                            {
                                                Clear();
                                                isLoading = false;
                                                await NoticeWithIcon(NotificationType.Error, "Invalid item " + worksheet.Cell("C" + tmpVal).Value.ToString());
                                                StateHasChanged();
                                                break;
                                            }
                                        }
                                        else if (tmpVal == 1000)
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }

                                    if (worksheet.Cell("B" + tmpVal).Value.ToString() == "Total")
                                    {

                                        //HeaderTotal.SumQty = IsDecimal(worksheet.Cell("E" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumUnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumUOM = IsDecimal(worksheet.Cell("G" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumNetWeight = IsDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumGrossWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumTotalNetWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumTotalGrossWeight = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                        //HeaderTotal.SumTotalAmount = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());

                                        HeaderTotal.SumQty = ResultDetail.Sum(x => x.Qty);
                                        HeaderTotal.SumBox = ResultDetail.Sum(x => x.CartonBox);
                                        HeaderTotal.SumTotalNetWeight = ResultDetail.Sum(x => x.TotalNetWeight);
                                        HeaderTotal.SumTotalGrossWeight = ResultDetail.Sum(x => x.TotalGrossWeight);
                                        HeaderTotal.SumTotalAmount = ResultDetail.Sum(x => x.Amount);


                                        while (true)
                                        {
                                            OtherCost = new ImportPIOtherCostV2();
                                            tmpVal++;
                                            if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Grand Total")
                                            {
                                                if (worksheet.Cell("B" + tmpVal).Value.ToString().Replace(" ", "") != "")
                                                {
                                                    OtherCost.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                                    OtherCost.ValueName = worksheet.Cell("B" + tmpVal).Value.ToString();
                                                    OtherCost.ValueCost = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                                    OtherCostData.Add(OtherCost);
                                                }
                                            }
                                            else if (tmpVal == 1000)
                                            {
                                                break;
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                    }

                                    if (worksheet.Cell("B" + tmpVal).Value.ToString().Contains("Grand Total"))
                                    {
                                        //HeaderTotal.SumGrandTotal = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                        HeaderTotal.SumGrandTotal = HeaderTotal.SumTotalAmount + OtherCostData.Sum(x => x.ValueCost);
                                    }

                                    tmpVal++;
                                    Remarks.Notes = worksheet.Cell("C" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    tmpVal++;

                                    Remarks.Incoterm = worksheet.Cell("D" + tmpVal).Value.ToString();

                                    tmpVal++;
                                    Remarks.PortOfLoading = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    ImportPIContainerV2 Cnt = new ImportPIContainerV2();
                                    Cnt.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                    Cnt.Sizes = Convert.ToInt32(worksheet.Cell("F" + tmpVal).Value.ToString());
                                    Cnt.Total = Convert.ToInt32(worksheet.Cell("G" + tmpVal).Value.ToString());
                                    Cnt.Type = worksheet.Cell("H" + tmpVal).Value.ToString();
                                    Container.Add(Cnt);

                                    tmpVal++;
                                    Remarks.TermOfPayment = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    if (worksheet.Cell("G" + tmpVal).Value.ToString() != "")
                                    {
                                        ImportPIContainerV2 Cnt2 = new ImportPIContainerV2();
                                        Cnt2.IdImportPIHeader = CheckVal.Data.ImportHeader.Id;
                                        Cnt2.Sizes = Convert.ToInt32(worksheet.Cell("F" + tmpVal).Value.ToString());
                                        Cnt2.Total = Convert.ToInt32(worksheet.Cell("G" + tmpVal).Value.ToString());
                                        Cnt2.Type = worksheet.Cell("H" + tmpVal).Value.ToString();
                                        Container.Add(Cnt2);
                                    }

                                    tmpVal++;
                                    Remarks.Destination = worksheet.Cell("D" + tmpVal).Value.ToString();


                                    tmpVal++;
                                    Remarks.DeliveryTime = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.PartialShipment = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.Transhipment = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.BrandMarks = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    Remarks.EBSCIC = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    //tmpVal++;
                                    //Remarks.Notes = worksheet.Cell("D" + tmpVal).Value.ToString();

                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;
                                    tmpVal++;

                                    SellerBank.Beneficiary = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.Address = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.Bank = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.BankAddress = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.BillTo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.AccountNo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                    tmpVal++;
                                    SellerBank.SwiftCode = worksheet.Cell("D" + tmpVal).Value.ToString();

                                }
                                else
                                {
                                    Clear();
                                    isLoading = false;
                                    await NoticeWithIcon(NotificationType.Error, "Id system already confirm..!");
                                    StateHasChanged();
                                }
                            }
                            else
                            {
                                Clear();
                                isLoading = false;                     
                                await NoticeWithIcon(NotificationType.Error, "Invalid Id System");
                                StateHasChanged();
                            }
                        }
                    }
                }

                FileImport = file;
            }
            catch (Exception ex)
            {
                Clear();
                isLoading = false;
                StateHasChanged();
                await NoticeWithIcon(NotificationType.Error, ex.Message);
                throw;
            }
        }

        private async Task NoticeWithIcon(NotificationType type, string Desc)
        {
            await _notice.Open(new NotificationConfig()
            {
                Message = "Notification",
                Description = Desc,
                Duration = 3,
                NotificationType = type
            });
        }

        private int IsIntegerVal(string val)
        {
            int Result = 0;
            int number;
            bool IsInt = int.TryParse(val, out number);

            if (IsInt)
            {
                Result = Convert.ToInt32(val);
            }
            return Result;
        }

        private decimal IsDecimal(string val)
        {
            decimal Result = 0;
            decimal number;
            bool IsInt = decimal.TryParse(val, out number);

            if (IsInt)
            {
                Result = Math.Round(Convert.ToDecimal(val),2);
            }
            return Result;

        }

        private string IsDate(string val)
        {
            string Result = string.Empty;
            DateTime dateValue;

            if (DateTime.TryParse(val, out dateValue))
            {
                Result = dateValue.ToString("dd/MM/yyyy");
            }
            else
            {
                Result = val;
            }

            return Result;
        }


        private void OnHeaderTypeChange(ChangeEventArgs e)
        {
            selectedHeaderType = Convert.ToInt16(e.Value);
            StateHasChanged();

        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (userChoice == true && isConfirmButtonClicked == true)
            {
                await UploadFile();
            }

            isModalVisible = false;
            StateHasChanged();

        }

        private void ApproveHeaderAsync()
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;
            StateHasChanged();
        }

        private async void GetDataPO()
        {
            try
            {
                var idCategories = ImportData.ImportDetail.Where(x => x.IdStatus == 16).GroupBy(x => x.IdCategory).Select(g => g.Key).ToList();
                int i = 1;

                foreach (string val in idCategories)
                {
                    string GuidVal = Guid.NewGuid().ToString();

                    ImportPOHeaderV2 header = new ImportPOHeaderV2();
                    header.Id = GuidVal;
                    header.DocumentNo = $"{ImportData.ImportHeader.IdCode}{i:D2}";
                    header.Store = ImportData.ImportHeader.IdSite;
                    header.SourceId = 3;
                    header.SourceofSupplied = ImportData.ImportHeader.IdVendor;
                    header.CategoryCode = val;
                    header.ExternalDocumentNo = $"{ImportData.ImportHeader.IdCode}{i:D2}";
                    header.SourceofSuppliedType = 1;
                    header.StatusInterfaceId = "NEW";
                    header.isXDock = false;
                    header.AssortmentNo = "";
                    listPOHeader.Add(header);

                    var resultDetail = ResultDetail.Where(detail => ImportData.ImportDetail.Any(import => import.IdCategory == val && import.IdStatus == 16 && import.IdItem == detail.IdItem)).ToList();
                    int valTmpInt = 1;
                    foreach (ImportPIDetailV2 valDetail in resultDetail)
                    {
                        if (valDetail.IdItem != "SAMPLE")
                        {
                            ImportPODetailV2 PODetail = new ImportPODetailV2();
                            PODetail.LineNo = valTmpInt;
                            PODetail.LineType = 2;
                            PODetail.Id = GuidVal;
                            PODetail.ItemNo = valDetail.IdItem;
                            PODetail.Quantity = valDetail.Qty;
                            PODetail.UnitofMeasureCode = valDetail.UOM;
                            PODetail.ItemBonus = false;
                            if (selectedHeaderType == 1)
                            {
                                PODetail.Price = valDetail.UnitPrice * valDetail.SqmBox;
                            }
                            else
                            {
                                PODetail.Price = valDetail.UnitPrice;
                            }
                            PODetail.Discount = 0;
                            PODetail.LotNo = "";
                            PODetail.NPLineNo = 0;
                            PODetail.NPNo = "";
                            PODetail.Description = "";

                            listPODetail.Add(PODetail);
                            valTmpInt = valTmpInt + 1;
                        }

                    }

                    ImportPOSourceOtherInformationV2 pOSourceOtherInformation = new ImportPOSourceOtherInformationV2();

                    var currData = MasterCurrency.Where(x => x.IdCurrency == Header.IdCurrency).FirstOrDefault();
                    var PortData = MasterPort.Data.Where(x => x.PortName == Remarks.Destination).FirstOrDefault();
                    string Party = String.Join(", ", Container.Select(container => $"{container.Total} X {container.Sizes} {container.Type}"));

                    pOSourceOtherInformation.Id = GuidVal;
                    pOSourceOtherInformation.PaymentMethodCode = "BANK_TRANS";
                    pOSourceOtherInformation.CurrencyType = currData.IdCurrency;
                    pOSourceOtherInformation.CurrencyValue = currData.Kurs;
                    pOSourceOtherInformation.ProformaInvoice = Header.InvoiceNumber;
                    pOSourceOtherInformation.PaymentMethodDescription = Remarks.TermOfPayment;
                    pOSourceOtherInformation.PortId = PortData.PortID.ToString(); 
                    pOSourceOtherInformation.TotalParty = Party;
                    pOSourceOtherInformation.DeliveryTime = Remarks.DeliveryTime;
                    pOSourceOtherInformation.IncoTerm = Remarks.Incoterm;
                    listPOSourceOtherInformation.Add(pOSourceOtherInformation);

                    i = i + 1;
                }


            }
            catch (Exception ex)
            {
                await NoticeWithIcon(NotificationType.Error, ex.Message.ToString());
                StateHasChanged();
            }
        }

        private bool CheckQty()
        {
            bool result = false;
            try
            {
                foreach (var val in ResultDetail)
                {
                    if (val.IdItem == "SAMPLE")
                    {
                        result = true;
                    }
                    else
                    {
                        var Qty = ImportData?.ImportDetail?.FirstOrDefault(x => x.IdItem == val.IdItem)?.Qty ?? 0;
                        if (Qty != val.Qty)
                        {
                            result = false;
                            break;
                        }
                        else
                        {
                            result = true;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private bool CheckPriceItem()
        {
            bool result = false;
            try
            {
                foreach (var val in ResultDetail)
                {
                    if (val.IdItem == "SAMPLE")
                    {
                        result = true;
                    }
                    else
                    {
                        var Price = ImportRequestPriceResult?.Data?.FirstOrDefault(x => x.ItemNo == val.IdItem)?.DirectUnitCost ?? 0;
                        if (Price != val.UnitPrice)
                        {
                            result = false;
                            break;
                        }
                        else
                        {
                            result = true;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private bool CheckHSCode()
        {
            bool result = false;
            try
            {
                foreach (var val in ResultDetail)
                {
                    if (val.IdItem == "SAMPLE")
                    {
                        result = true;
                    }
                    else
                    {
                        var HsCode = ImportRequestItemResult?.Data?.FirstOrDefault(x => x.no == val.IdItem)?.hSCode ?? string.Empty;
                        if (val.HSCode == string.Empty || val.HSCode != HsCode)
                        {
                            result = false;
                            break;
                        }
                        else
                        {
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private bool CheckUOM()
        {
            bool result = false;
            try
            {
                foreach (var val in ResultDetail)
                {
                    if (val.IdItem == "SAMPLE")
                    {
                        result = true;
                    }
                    else
                    {
                        var UOM = ImportRequestItemResult?.Data?.FirstOrDefault(x => x.no == val.IdItem)?.purchaseUOM ?? string.Empty;
                        if (val.UOM == string.Empty || val.UOM != UOM)
                        {
                            result = false;
                            break;
                        }
                        else
                        {
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private bool CheckItemName()
        {
            bool result = false;
            try
            {
                foreach (var val in ResultDetail)
                {
                    if (val.IdItem == "SAMPLE")
                    {
                        var ItemName = ImportData?.ImportDetail?.FirstOrDefault(x => x.ItemName == val.ItemName)?.ItemName ?? string.Empty;
                        if (val.ItemName == string.Empty || val.ItemName != ItemName)
                        {
                            result = false;
                            break;
                        }
                        else
                        {
                            result = true;
                        }

                        result = true;
                    }
                    else
                    {
                        var ItemName = ImportRequestItemResult?.Data?.FirstOrDefault(x => x.no == val.IdItem)?.itemName ?? string.Empty;
                        if (val.ItemName == string.Empty || val.ItemName != ItemName)
                        {
                            result = false;
                            break;
                        }
                        else
                        {
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private async void OnTopClick(decimal boxesSuggest, string Item)
        {
            await OpenWithPlacement(NotificationPlacement.Top, boxesSuggest, Item);
        }

        private async Task OpenWithPlacement(NotificationPlacement placement, decimal boxesSuggest, string Item)
        {
            var config = new NotificationConfig()
            {
                Message = "Suggest Order",
                Description = "Item: " + Item + ", Qty: " + boxesSuggest.ToString("#,##0.00"),
                Placement = placement
            };
            config.Duration = 0;

            await _notice.Open(config);
        }

        private async void OnTopClickPrice(decimal Price, string Item)
        {
            await OpenWithPlacementPrice(NotificationPlacement.Top, Price, Item);
        }

        private async Task OpenWithPlacementPrice(NotificationPlacement placement, decimal Price, string Item)
        {
            var config = new NotificationConfig()
            {
                Message = "Price Data",
                Description = "Item: " + Item + ", Price: " + Price.ToString("#,##0.00"),
                Placement = placement
            };
            config.Duration = 0;

            await _notice.Open(config);
        }

        private async void OnTopClickItem(string Itemname, string Item)
        {
            await OpenWithPlacementItem(NotificationPlacement.Top, Itemname, Item);
        }

        private async Task OpenWithPlacementItem(NotificationPlacement placement, string Itemname, string Item)
        {
            var config = new NotificationConfig()
            {
                Message = "Item NAV",
                Description = "Item: " + Item + ", Data: " + Itemname,
                Placement = placement
            };
            config.Duration = 0;

            await _notice.Open(config);
        }

        private async Task CheckItem()
        {
            try
            {
                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                foreach (var data in ResultDetail)
                {
                    if (data.IdItem != "SAMPLE")
                    {
                        ImportDetailV2 valData = new ImportDetailV2();
                        valData.IdItem = data.IdItem;
                        item.Data.ImportDetail.Add(valData);
                    }
                }

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ImportRequestItemResult = getItem.Data;

                    //foreach (var valitem in ImportRequestItemResult.Data)
                    //{
                    //    var matchingItem = ResultDetail.FirstOrDefault(td => td.IdItem == valitem.no);
                    //    if (matchingItem != null)
                    //    {
                    //        matchingItem.ItemName = valitem.itemName;
                    //        matchingItem.HSCode = valitem.hSCode;
                    //        matchingItem.IdCategory = valitem.categoryCode;
                    //        matchingItem.CategoryName = valitem.categoryName;
                    //        matchingItem.UOM = valitem.purchaseUOM;
                    //        matchingItem.ItemMasterBrand = valitem.masterBrandName;
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task CheckPrice()
        {
            try
            {
                ImportPIDataV2 ImportDataTmp = new ImportPIDataV2();

                List<ImportPIHeaderTrackingV2> DataStatus = new List<ImportPIHeaderTrackingV2>();

                QueryModel<ImportPIHeaderTrackingV2> Tracking = new();
                Tracking.Data = new();
                Tracking.Data.IdImportPIHeader = ImportData.ImportHeader.Id;
                var GetStatus = await ImportTrackingServices.GetImportPIHeaderTracking(loginService.activeUser.token, Tracking);
                if (GetStatus != null)
                {
                    DataStatus = GetStatus.Data;
                }

                QueryModel<ImportPIHeaderV2> TmpHeader = new();
                TmpHeader.Data = new();
                TmpHeader.Data.Id = ImportData.ImportHeader.Id;
                var data = await ImportTrackingServices.GetImportPIHeaderById(loginService.activeUser.token, TmpHeader);
                if (data.Data != null)
                {
                    ImportDataTmp = data.Data;
                }

                ImportPIPriceRespond ImportPIPriceRespond = new();

                if (DataStatus.Any(x => x.IdStatus == 4) == true)
                {
                    foreach (var detail in ImportDataTmp.ImportPIDetail)
                    {
                        Data valData = new Data
                        {
                            ItemNo = detail.IdItem,
                            ItemDesc = detail.ItemName, 
                            DirectUnitCost = detail.UnitPrice, 
                            Uom = detail.UOM, 
                        };

                        ImportPIPriceRespond.Data.Add(valData);
                    }
                    ImportRequestPriceResult = ImportPIPriceRespond;
                }
                else
                {
                    QueryModel<List<ImportPIPriceRequest>> item = new QueryModel<List<ImportPIPriceRequest>>();
                    item.Data = new List<ImportPIPriceRequest>();

                    foreach (var dataval in ResultDetail)
                    {
                        if (dataval.IdItem != "SAMPLE")
                        {
                            ImportPIPriceRequest valData = new ImportPIPriceRequest();
                            valData.ItemNo = dataval.IdItem;
                            valData.VendorNo = ImportData.ImportHeader.IdVendor;
                            valData.StoreGroup = ImportData.ImportHeader.IdSite;
                            valData.StartDate = DateTime.Now;
                            valData.PurhaseUOM = dataval.UOM;
                            valData.SalesUOM = string.Empty;
                            valData.FphNo = string.Empty;
                            valData.Currency = Header.IdCurrency;
                            item.Data.Add(valData);
                        }
                    }

                    var getItem = await ImportTrackingServices.GetPrice(loginService.activeUser.token, item);
                    if (getItem.Data != null)
                    {
                        ImportRequestPriceResult = getItem.Data;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

    }
}
