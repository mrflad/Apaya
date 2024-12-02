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
using static SupplyChainApplication.Client.Pages.PurchaseImportPages.Merchandise.UploadPI;
using SupplyChainApplication.Shared.MainModel.Login;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Microsoft.JSInterop;
using AntDesign;

namespace SupplyChainApplication.Client.Pages.ImportTrackingV2
{
    public partial class UploadSuggest : ComponentBase
    {
        IBrowserFile FileImport;
        IBrowserFile FileImportAnalisa;

        private string alertMessage = "";
        public List<ImportPIDetailV2> ResultDetail = new List<ImportPIDetailV2>();
        private ImportPIHeaderV2 ResultHeader = new ImportPIHeaderV2();

        ImportHeaderV2 Header = new ImportHeaderV2();
        List<ImportPIDetailV2> TmpDetail = new List<ImportPIDetailV2>();
        List<ImportPIHeaderV2> TmpdataHeader = new List<ImportPIHeaderV2>();

        HttpClient http;
        private bool isModalVisible = false;
        private bool isConfirmButtonClicked = false;
        private bool userChoice;
        int maxFileSize = 5242880;

        private Guid inputFileId = Guid.NewGuid();
        private bool isLoading = false;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();
        private IJSObjectReference _jsModule;

        List<ImportPOHeaderV2> listPOHeader = new List<ImportPOHeaderV2>();
        List<ImportPODetailV2> listPODetail = new List<ImportPODetailV2>();
        List<ImportPOSourceOtherInformationV2> listPOSourceOtherInformation = new List<ImportPOSourceOtherInformationV2>();

        private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private ImportRequestVendorResultV2 ImportRequestVendorResult = new ImportRequestVendorResultV2();

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ImportTrackingV2/UploadSuggest.razor.js");
            isLoading = false;
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = null;
            ResultDetail.Clear();
            ResultHeader = new ImportPIHeaderV2();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    Clear();
                    await NoticeWithIcon(NotificationType.Error, "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        Clear();
                        await NoticeWithIcon(NotificationType.Error, "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcel(e.File);
                        await CheckItem();
                        await CheckVendor();
                    }


                    if (ImportRequestItemResult.Data == null)
                    { 
                        var nonMatchingItems = TmpDetail.Select(td => td.IdItem).ToList();
                        Clear();
                        await NoticeWithIcon(NotificationType.Error, "Item not found  " + string.Join(", ", nonMatchingItems));
                        StateHasChanged();
                    }
                    else
                    {
                        var nonMatchingItems = TmpDetail
                                                .Where(td => td.IdItem != "SAMPLE" &&
                                                                !ImportRequestItemResult.Data.Any(d => d.no == td.IdItem))
                                                .Select(td => td.IdItem)
                                                .ToList();


                        if (nonMatchingItems.Count != 0)
                        {
                            Clear();
                            await NoticeWithIcon(NotificationType.Error, "Item not found  " + string.Join(", ", nonMatchingItems));
                            StateHasChanged();
                        }
                        else
                        {
                            var SiteCateVendBy = TmpdataHeader.GroupBy(p => new { p.IdSite, p.IdVendor, p.PlanETA });

                            if (SiteCateVendBy.Count() == 1)
                            {
                                FileImport = e.File;
                                ResultDetail = TmpDetail;

                                var firstGroup = SiteCateVendBy.First();
                                var idSite = firstGroup.Key.IdSite;
                                var idVendor = firstGroup.Key.IdVendor;
                                var siteName = TmpdataHeader.FirstOrDefault(p => p.SiteName != null)?.SiteName;
                                var VendorName = TmpdataHeader.FirstOrDefault(p => p.VendorName != null)?.VendorName;
                                var PlanETA = TmpdataHeader.FirstOrDefault(p => p.PlanETA != null)?.PlanETA;

                                ResultHeader.IdVendor = idVendor;
                                ResultHeader.IdSite = idSite;
                                ResultHeader.IdStatus = 1;
                                ResultHeader.SiteName = siteName;
                                ResultHeader.VendorName = VendorName;
                                ResultHeader.PlanETA = PlanETA;

                            }
                            else
                            {
                                Clear();
                                await NoticeWithIcon(NotificationType.Error, "Site, vendor and Plan ETA must be equal..!");
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Clear();
                await NoticeWithIcon(NotificationType.Error, ex.Message.ToString());
            }
            isLoading = false;
        }

        public async Task OnInputFileChangeAnalisa(InputFileChangeEventArgs e)
        {
            isLoading = true;
            alertMessage = null;
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    Clear();
                    await NoticeWithIcon(NotificationType.Error, "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        Clear();
                        await NoticeWithIcon(NotificationType.Error, "Only Excel File !");
                    }
                    else
                    {
                        FileImportAnalisa = e.File;
                    }

                }

            }
            catch (Exception ex)
            {
                Clear();
                await NoticeWithIcon(NotificationType.Error, ex.Message.ToString());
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/UploadSuggest")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/UploadSuggest")).moduleId);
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
            isLoading = true;
            try
            {
                QueryModel<ImportPIDataV2> Import = new QueryModel<ImportPIDataV2>();
                Import.Data = new ImportPIDataV2();

                if (ResultDetail.Count != 0)
                {

                    var datafile = FileImport.OpenReadStream(maxFileSize);
                    var fileBytes = new byte[datafile.Length];
                    await datafile.ReadAsync(fileBytes, 0, (int)fileBytes.Length);


                    GetDataPO();
                    Import.Data.ImportPIDetail = ResultDetail;
                    Import.Data.ImportPIHeader = ResultHeader;

                    Import.Data.ImportSuggestFile.fileContent = fileBytes;
                    Import.Data.ImportSuggestFile.Size = Convert.ToInt32(FileImport.Size);
                    Import.Data.ImportSuggestFile.FileName = FileImport.Name;
                    Import.Data.ImportSuggestFile.FileType = FileImport.ContentType;


                    if (FileImportAnalisa != null)
                    {
                        ImportPIHeaderFileV2 File = new();

                        var datafileanalisa = FileImportAnalisa.OpenReadStream(maxFileSize);
                        var fileBytesanalisa = new byte[datafileanalisa.Length];
                        await datafileanalisa.ReadAsync(fileBytesanalisa, 0, (int)fileBytesanalisa.Length);

                        File.fileContent = fileBytesanalisa;
                        File.Size = Convert.ToInt32(FileImportAnalisa.Size);
                        File.FileName = FileImportAnalisa.Name;
                        File.FileType = FileImportAnalisa.ContentType;

                        Import.Data.ImportAnalisaFile.Add(File);

                    }


                    Import.Data.ImportPOHeader = listPOHeader;
                    Import.Data.ImportPODetail = listPODetail;
                    Import.userEmail = loginService.activeUser.userName;
                    Import.userAction = "I";
                    Import.userActionDate = DateTime.Now;
                    var result = await ImportTrackingServices.InsertImportPIHeaderNew(loginService.activeUser.token, Import);
                    if (result.isSuccess == true)
                    {
                        navigate.NavigateTo("/OutstandingProformaInvoice");
                        StateHasChanged();
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                        
                    }
                }
                else
                {
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Null..!");
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            ResultDetail.Clear();
            ResultHeader = new ImportPIHeaderV2();
            isLoading = false;
            StateHasChanged();
        }

        private void Clear()
        {
            isLoading = true;
            ResultDetail.Clear();
            ResultHeader = new ImportPIHeaderV2();
            TmpDetail.Clear();
            TmpdataHeader.Clear();
            listPOHeader.Clear();
            listPODetail.Clear();
            alertMessage = null;
            inputFileId = Guid.NewGuid();
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcel(IBrowserFile file)
        {
            ImportPIDetailV2 Detail = new ImportPIDetailV2();
            ImportPIHeaderV2 Headerdata = new ImportPIHeaderV2();

            ResultModel<decimal> Cubage = new ResultModel<decimal>();

            int tmpVal = 1;
            try
            {
                var buffer = new byte[file.Size];
                await file.OpenReadStream().ReadAsync(buffer);

                using (var ms = new MemoryStream(buffer))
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

                            Detail = new ImportPIDetailV2();
                            Headerdata = new ImportPIHeaderV2();


                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                Headerdata.IdSite = worksheet.Cell("A" + tmpVal).Value.ToString();
                                Headerdata.SiteName = worksheet.Cell("B" + tmpVal).Value.ToString();
                                Detail.IdCategory = worksheet.Cell("C" + tmpVal).Value.ToString();
                                Detail.CategoryName = worksheet.Cell("D" + tmpVal).Value.ToString();
                                Detail.ItemMasterBrand = worksheet.Cell("E" + tmpVal).Value.ToString();
                                Detail.IdItem = worksheet.Cell("F" + tmpVal).Value.ToString();
                                Detail.ItemName = worksheet.Cell("G" + tmpVal).Value.ToString();
                                Detail.UOM = worksheet.Cell("H" + tmpVal).Value.ToString();
                                Headerdata.IdVendor = worksheet.Cell("I" + tmpVal).Value.ToString();
                                Headerdata.VendorName = worksheet.Cell("J" + tmpVal).Value.ToString();
                                Detail.Qty = IsIntegerVal(worksheet.Cell("K" + tmpVal).Value.ToString());
                                Headerdata.PlanETA = worksheet.Cell("Q" + tmpVal).Value.ToString();                       

                                TmpDetail.Add(Detail);
                                TmpdataHeader.Add(Headerdata);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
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

        private void GetDataPO()
        {
            try
            {
                var idCategories = ResultDetail.GroupBy(x => x.IdCategory).Select(g => g.Key).ToList();
                int i = 1;

                foreach (string val in idCategories)
                {
                    string GuidVal = Guid.NewGuid().ToString();

                    ImportPOHeaderV2 header = new ImportPOHeaderV2();
                    header.Id = GuidVal;
                    header.Store = ResultHeader.IdSite;
                    header.SourceId = 3;
                    header.SourceofSupplied = ResultHeader.IdVendor;
                    header.CategoryCode = val;
                    header.SourceofSuppliedType = 1;
                    header.StatusInterfaceId = "NEW";
                    header.isXDock = false;
                    header.AssortmentNo = "";
                    listPOHeader.Add(header);

                    var resultDetail = ResultDetail.Where(detail => ResultDetail.Any(import => import.IdCategory == val  && import.IdItem == detail.IdItem)).ToList();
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
                            PODetail.Price = valDetail.UnitPrice;
                            PODetail.Discount = 0;
                            PODetail.LotNo = "";
                            PODetail.NPLineNo = 0;
                            PODetail.NPNo = "";
                            PODetail.Description = "";

                            listPODetail.Add(PODetail);
                            valTmpInt = valTmpInt + 1;
                        }
                    }
                    i = i + 1;
                }


            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task CheckItem()
        {
            try
            {
                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                foreach (var data in TmpDetail)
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

                    foreach (var valitem in ImportRequestItemResult.Data)
                    {
                        var matchingItem = TmpDetail.FirstOrDefault(td => td.IdItem == valitem.no);
                        if (matchingItem != null)
                        {
                            matchingItem.ItemName = valitem.itemName;
                            matchingItem.HSCode = valitem.hSCode;
                            matchingItem.IdCategory = valitem.categoryCode;
                            matchingItem.CategoryName = valitem.categoryName;
                            matchingItem.UOM = valitem.purchaseUOM;
                            matchingItem.ItemMasterBrand = valitem.masterBrandName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private async Task CheckVendor()
        {
            try
            {
                var SiteCateVendBy = TmpdataHeader.GroupBy(p => new { p.IdVendor});

                if (SiteCateVendBy.Count() == 1)
                {

                    var firstGroup = SiteCateVendBy.First();

                    QueryModel<ImportDataV2> vendor = new QueryModel<ImportDataV2>();
                    vendor.Data = new ImportDataV2();
                    vendor.Data.ImportHeader.IdVendor = firstGroup.Key.IdVendor;

                    var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, vendor);
                    if (getVendor.Data != null)
                    {
                        ImportRequestVendorResult = getVendor.Data;

                        foreach (var valitem in ImportRequestVendorResult.Data)
                        {
                            var matchingItem = TmpdataHeader.FirstOrDefault(td => td.IdVendor == valitem.No_);
                            if (matchingItem != null)
                            {
                                matchingItem.VendorName = valitem.Name;
                            }
                        }
                    }
                }
                else
                {
                    Clear();
                    await NoticeWithIcon(NotificationType.Error, "vendor must be equal..!");
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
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


    }
}
