using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SupplyChainApplication.Shared.MainModel.PurchaseImport;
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

namespace SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise
{
    public partial class UploadPI : ComponentBase
    {
        IBrowserFile FileImport;
        IBrowserFile FileImportImage;
        private string alertMessage = "";


        private List<ImportDetailPI> ResultDetail = new List<ImportDetailPI>();
        private ImportHeaderPI Header = new ImportHeaderPI();
        private ImportPIRemarks Remarks = new ImportPIRemarks();
        private ImportPISellerBank SellerBank = new ImportPISellerBank();
        ImportData HeaderImport = new ImportData();
        private int selectedHeaderType = 1;
        HttpClient http;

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
            isLoading = false;
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = "";
            ResultDetail.Clear();
            Header = new ImportHeaderPI();
            Remarks = new ImportPIRemarks();
            SellerBank = new ImportPISellerBank();
            HeaderImport = new ImportData();

            try
            {
                var FileExist = await PurchaseImportServices.GetImportPIFile(e.File.Name, loginService.activeUser.token);
                if (FileExist.Data == null)
                {
                    if (e.File != null && e.File.Size > 5242880)
                    {
                        alertMessage = "Maximum File Size 5Mb !";
                    }
                    else
                    {
                        Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                        if (!regex.IsMatch(e.File.Name))
                        {
                            alertMessage = "Only Excel File !";
                        }
                        else
                        {
                            await SplitData(e.File);
                        }
                    }
                }
                else
                {
                    alertMessage = "File " + e.File.Name + " already exist..!";
                }
            }
            catch (Exception ex)
            {
                alertMessage =  ex.Message.ToString();
            }
            isLoading = false;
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UploadPI")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UploadPI")).moduleId);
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

        public async Task OnInputFileChangeImage(InputFileChangeEventArgs e)
        {
            isModalVisible = true;
            alertMessage = "";
            try
            {
                var FileExist = await PurchaseImportServices.GetImportPIFile(e.File.Name, loginService.activeUser.token);
                if (FileExist.Data == null)
                {
                    if (e.File != null && e.File.Size > 5242880)
                    {
                        alertMessage = "Maximum File Size 5Mb !";
                    }
                    else
                    {
                        Regex regex = new Regex(".+\\.jpg", RegexOptions.Compiled);
                        if (!regex.IsMatch(e.File.Name))
                        {
                            alertMessage = "Only JPG File !";
                        }
                        else
                        {
                            FileImportImage = e.File;
                        }
                    }
                }
                else
                {
                    alertMessage = "File " + e.File.Name + " already exist..!";
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
            }
            isModalVisible = false;
        }

        private async Task UploadFile()
        {
            isModalVisible = true;
            try
            {
                if (FileImport != null  && ResultDetail.Count() != 0 && Header != null && Remarks != null && SellerBank != null)
                {
                    if (Header.InvoiceNumber.Replace(" ", "") == "")
                    {
                        alertMessage = "Invoice Number is null..!";
                    }
                    else
                    {
                        var checkPI = await GetPIHeaderStatus(Header.IdImportHeader.ToString());
                        if (checkPI.Count() == 0)
                        {
                            //var dataHeader = await PurchaseImportServices.GetImportHeader("2,8,12", loginService.activeUser.token, "1", "");
                            var dataHeader = await PurchaseImportServices.GetImportDetailByIdCode(Header.IdCode, loginService.activeUser.token);
                            if (dataHeader.Data != null)
                            {
                                int checkData = dataHeader.Data.ImportHeaders.Status;
                                if (checkData == 2 || checkData == 8 || checkData == 12)
                                {
                                    var datafile = FileImport.OpenReadStream(maxFileSize);
                                    var fileBytes = new byte[datafile.Length];
                                    await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);

                                    QueryModel<ImportDataPI> Import = new QueryModel<ImportDataPI>();
                                    Import.Data = new ImportDataPI();

                                    Import.Data.ImportDetailPI = ResultDetail;
                                    Import.Data.ImportHeadersPI = Header;
                                    Import.Data.ImportPIRemarks = Remarks;
                                    Import.Data.ImportPISellerBank = SellerBank;

                                    Import.Data.Stream1.fileContent = fileBytes;
                                    Import.Data.Stream1.fileSize = FileImport.Size;
                                    Import.Data.Stream1.fileName = FileImport.Name;
                                    Import.Data.Stream1.fileType = FileImport.ContentType;

                                    Import.userEmail = loginService.activeUser.userName;
                                    Import.userAction = "I";
                                    Import.userActionDate = DateTime.Now;
                                    var result = await PurchaseImportServices.InsImportPI(Import, loginService.activeUser.token);
                                    if (result.isSuccess == true)
                                    {
                                        navigate.NavigateTo("/OutstandingMerchandise");

                                    }
                                    else
                                    {
                                        alertMessage = result.ErrorMessage;
                                        ResultDetail.Clear();
                                        Header = new ImportHeaderPI();
                                        Remarks = new ImportPIRemarks();
                                        SellerBank = new ImportPISellerBank();

                                    }
                                }
                                else
                                {
                                    alertMessage = "Unable to upload with this ID system..!";
                                }
                            }
                            else
                            {
                                alertMessage = "Unable to upload with this ID system..!";
                            }
                        }
                        else
                        {
                            alertMessage = "Proforma Invoice already exist with this Id System..!";
                        }
                    }
                }
                else
                {
                    alertMessage = "Data is Null.!";
                }
            }
            catch(Exception ex)           
            {
                alertMessage = ex.Message.ToString();
            }
            isModalVisible = false;
            StateHasChanged();
        }

        private void Clear()
        {
            isModalVisible = true;
            ResultDetail.Clear();
            Header = new ImportHeaderPI();
            Remarks = new ImportPIRemarks();
            SellerBank = new ImportPISellerBank();
            HeaderImport = new ImportData();
            alertMessage = "";
            inputFileId1 = Guid.NewGuid();
            inputFileId2 = Guid.NewGuid();
            isModalVisible = false;
            StateHasChanged();
        }

        private async Task SplitData(IBrowserFile file)
        {
            ImportDetailPI Detail = new ImportDetailPI();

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

                            HeaderImport = await GetImportDetail(worksheet.Cell("C12").Value.ToString());
                            if (HeaderImport.ImportDetail.Count() != 0)
                            {
                                Header.IdImportHeader = HeaderImport.ImportHeaders.Id;
                                Header.IdCode = worksheet.Cell("C12").Value.ToString();
                                Header.InvoiceNumber = worksheet.Cell("N7").Value.ToString();

                                Header.InvoiceDate = IsDateTime(worksheet.Cell("N8").Value.ToString());
                                Header.SellerTelp = worksheet.Cell("N9").Value.ToString();
                                Header.SellerSalesPerson = worksheet.Cell("N10").Value.ToString();
                                Header.Type = 1;

                                while (true)
                                {
                                    Detail = new ImportDetailPI();
                                    tmpVal++;
                                    if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Total")
                                    {
                                        Detail.IdItem = worksheet.Cell("C" + tmpVal).Value.ToString();
                                        Detail.ItemName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                        Detail.Size = worksheet.Cell("E" + tmpVal).Value.ToString();
                                        Detail.UnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());
                                        Detail.PcsBox = IsDecimal(worksheet.Cell("G" + tmpVal).Value.ToString());
                                        Detail.SqmBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                        Detail.Qty = IsIntegerVal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                        Detail.NetWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                        Detail.GrossWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                        Detail.TotalPcs = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                        Detail.TotalSqm = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                        Detail.Amount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                        Detail.HSCode = worksheet.Cell("O" + tmpVal).Value.ToString();


                                        if (Detail.IdItem != "SAMPLE")
                                        {
                                            var dataUOM = HeaderImport.ImportDetail.Where(iditem => iditem.IdItem == Detail.IdItem).FirstOrDefault();

                                            Detail.UOM = dataUOM.UOM;
                                        }

                                        ResultDetail.Add(Detail);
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
                                
                                Header.TotalBoxes = IsIntegerVal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                Header.TotalNetWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                Header.TotalGrossWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                Header.TotalPcs = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                Header.TotalSqm = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                Header.TotalAmount = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                                tmpVal++;
                                Header.FreightCost = IsIntegerVal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.InsuranceCost = IsIntegerVal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.RowMD1 = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Header.RowMD1Value = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.RowMD2 = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Header.RowMD2Value = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.RowMD3 = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Header.RowMD3Value = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                                tmpVal++;
                                Header.GrandTotal = IsDecimal(worksheet.Cell("N" + tmpVal).Value.ToString());

                                tmpVal++;
                                tmpVal++;
                                tmpVal++;

                                Remarks.Incoterm = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.PortOfLoading = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.TOP = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.Destination = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.TotalParty = worksheet.Cell("D" + tmpVal).Value.ToString();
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
                                alertMessage = "Invalid Id Code..!";
                            }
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

                            HeaderImport = await GetImportDetail(worksheet.Cell("C12").Value.ToString());
                            if (HeaderImport.ImportDetail.Count() != 0)
                            {
                                Header.IdImportHeader = HeaderImport.ImportHeaders.Id;
                                Header.IdCode = worksheet.Cell("C12").Value.ToString();
                                Header.InvoiceNumber = worksheet.Cell("M7").Value.ToString();
                                Header.InvoiceDate = IsDateTime(worksheet.Cell("M8").Value.ToString());
                                Header.SellerTelp = worksheet.Cell("M9").Value.ToString();
                                Header.SellerSalesPerson = worksheet.Cell("M10").Value.ToString();
                                Header.Type = 2;

                                while (true)
                                {
                                    Detail = new ImportDetailPI();
                                    tmpVal++;
                                    if (worksheet.Cell("B" + tmpVal).Value.ToString() != "Total")
                                    {
                                        Detail.IdItem = worksheet.Cell("C" + tmpVal).Value.ToString();
                                        Detail.ItemName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                        Detail.UOM = worksheet.Cell("G" + tmpVal).Value.ToString();
                                        Detail.UnitPrice = IsDecimal(worksheet.Cell("F" + tmpVal).Value.ToString());                                       
                                        Detail.CartonBox = IsDecimal(worksheet.Cell("H" + tmpVal).Value.ToString());
                                        Detail.Qty = IsIntegerVal(worksheet.Cell("E" + tmpVal).Value.ToString());
                                        Detail.NetWeight = IsDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                        Detail.GrossWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                        Detail.TotalNetWeight = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                        Detail.TotalGrossWeight = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                        Detail.Amount = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                        Detail.HSCode = worksheet.Cell("N" + tmpVal).Value.ToString();

                                        ResultDetail.Add(Detail);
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

                                Header.TotalBoxes = IsIntegerVal(worksheet.Cell("E" + tmpVal).Value.ToString());
                                Header.TotalNetWeight = IsDecimal(worksheet.Cell("I" + tmpVal).Value.ToString());
                                Header.TotalGrossWeight = IsDecimal(worksheet.Cell("J" + tmpVal).Value.ToString());
                                Header.TotalPcs = IsDecimal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                Header.TotalSqm = IsDecimal(worksheet.Cell("L" + tmpVal).Value.ToString());
                                Header.TotalAmount = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());

                                tmpVal++;
                                Header.FreightCost = IsIntegerVal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.InsuranceCost = IsIntegerVal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.RowMD1 = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Header.RowMD1Value = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.RowMD2 = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Header.RowMD2Value = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());
                                tmpVal++;
                                Header.RowMD3 = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Header.RowMD3Value = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());

                                tmpVal++;
                                Header.GrandTotal = IsDecimal(worksheet.Cell("M" + tmpVal).Value.ToString());

                                tmpVal++;
                                tmpVal++;
                                tmpVal++;

                                Remarks.Incoterm = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.PortOfLoading = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.TOP = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.Destination = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmpVal++;
                                Remarks.TotalParty = worksheet.Cell("D" + tmpVal).Value.ToString();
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
                                alertMessage = "Invalid Id Code..!";
                            }
                        }
                    }
                }

                FileImport = file;
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
        }

        private string GetImageDataUrl(byte[] imageData)
        {
            if (imageData != null)
            {
                var base64String = Convert.ToBase64String(imageData);
                return $"data:image/jpeg;base64,{base64String}";
            }

            return string.Empty;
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
                Result = Convert.ToDecimal(val);
            }
            return Result;

        }

        private DateTime IsDateTime(string val)
        {
            DateTime Result = DateTime.Now;
            DateTime number;
            bool IsInt = DateTime.TryParse(val, out number);

            if (IsInt)
            {
                Result = Convert.ToDateTime(val);
            }
            return Result;
        }

        private async Task<ImportData> GetImportDetail(string Id)
        {
            ImportData result = new ImportData();
            try
            {
                var data = await PurchaseImportServices.GetImportDetailByIdCode(Id, loginService.activeUser.token);
                if (data.Data != null)
                {
                    result = data.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private async Task<ImportDataPI> GetImportDetailPIByIdCode(string Id)
        {
            ImportDataPI result = new ImportDataPI();
            try
            {
                var data = await PurchaseImportServices.GetImportDetailPIByIdCode(Id, loginService.activeUser.token);
                if (data.Data != null)
                {
                    result = data.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
        }

        private async Task<List<ImportHeaderPI>> GetPIHeaderStatus(string Id)
        {
            List<ImportHeaderPI> result = new List<ImportHeaderPI>();
            try
            {
                var data = await PurchaseImportServices.GetImportPIHeaderStatus(Id, loginService.activeUser.token);
                if (data.Data != null)
                {
                    result = data.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return result;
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


    }
}
