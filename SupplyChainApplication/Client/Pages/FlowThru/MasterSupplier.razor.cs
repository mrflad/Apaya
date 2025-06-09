using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using SupplyChainApplication.Shared.DbModel;
using SupplyChainApplication.Shared.MainModel.Login;
using SupplyChainApplication.Shared.MainModel.FlowThru;
using SupplyChainApplication.Shared.MainModel.ImportTracking;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using SupplyChainApplication.Client.Services.Shrinkage;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ClosedXML.Excel.Drawings;
using ClosedXML.Excel;
using ClosedXML.Graphics;

namespace SupplyChainApplication.Client.Pages.FlowThru
{
    public partial class MasterSupplier : ComponentBase
    {
        public List<ModelFlowThruMasterSupplier> FileResult = new List<ModelFlowThruMasterSupplier>();
        private List<ImportRequestVendorResultV2> ImportRequestVendorResult = new List<ImportRequestVendorResultV2>();
        private ImportRequestItemResultV2 ImportRequestItemResult = new ImportRequestItemResultV2();
        private List<fundReturnFilterValue> advanceFilter = new();
        public string? alertMessage;
        public bool showModal = false;

        private List<ImportRequestVendorResultV2> UploadImportRequestVendorResult = new List<ImportRequestVendorResultV2>();
        private ImportRequestItemResultV2 UploadImportRequestItemResult = new ImportRequestItemResultV2();

        private List<int> selectedItems = new List<int>();
        private bool isAdvancedFilterActive { get; set; } = false;

        private bool isConfirmButtonClicked = false;
        private bool isModalVisible = false;
        private bool userChoice;
        private bool isLoading = false;
        int IdDelete = -1;

        private int fuelStockPageActive = 0;
        private int? fuelStockNumberofPages = 0;

        private string advanceFilterOperandi = "AND";
        private int fundReturnPageActive = 0;
        private bool remarkReject = false;
        private string alertMessageRemark = string.Empty;


        IJSObjectReference _jsModule;
        int Type = 1;

        string Remark = string.Empty;

        private UserPrivileges privilegeDataParam = new();
        private List<string> userPriv = new();

        private DateTime FromDate { get; set; } = DateTime.Today;
        private DateTime EndDate { get; set; } = DateTime.Today;
        private string ErrorMessage { get; set; } = string.Empty;
        private bool IsDownloadDisabled => EndDate < FromDate || (EndDate - FromDate).TotalDays > 30;

        List<int> MasterType = new List<int> { 1, 2 };
        string Site = string.Empty;
        string SupplierId = string.Empty;
        string SupplierName = string.Empty;
        string ItemNo = string.Empty;
        string ItemName = string.Empty;
        string UOM = string.Empty;
        public List<ModelFlowThruMasterSupplier> UploadFile = new();

        private class fundReturnFilterValue
        {
            public string type { get; set; } = string.Empty;
            public string value { get; set; } = string.Empty;
        }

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

        private Guid inputFileId = Guid.NewGuid();


        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            await GetPriv();
            _jsModule = await iJSRuntime.InvokeAsync<IJSObjectReference>("import", "./Pages/ELogBook/SummaryLogBookPages.razor.js");
            fuelStockPageActive = 1;
            await FlowThruGetMasterSupplier_UI_2TotalRow("");
            await LoadData(fuelStockPageActive, "");
            //await CheckVendor();
            //await CheckItem();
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
                        moduleid = Convert.ToInt32(loginService.moduleList.SingleOrDefault(x => x.url.Equals("/MasterSupplier")).moduleId);
                    }
                    else
                    {
                        var json = sessionStorage.GetItem<string>("module");
                        if (json != null)
                        {
                            List<FacadeUserModuleResp>? tmpData = JsonConvert.DeserializeObject<List<FacadeUserModuleResp>>(json);
                            if (tmpData.Count != 0)
                            {
                                moduleid = Convert.ToInt32(tmpData.SingleOrDefault(x => x.url.Equals("/MasterSupplier")).moduleId);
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

        private async Task LoadData(int PageNumber, string filter)
        {
    
            FileResult.Clear();

            QueryModel<ModelFlowThruMasterSupplier> FlowThruData = new QueryModel<ModelFlowThruMasterSupplier>();
            FlowThruData.Data = new ModelFlowThruMasterSupplier();
            FlowThruData.Data.PageNumber = PageNumber;
            FlowThruData.Data.Condition = filter;


            var data = await FlowThruServices.FlowThruGetMasterSupplier_UI_2(loginService.activeUser.token, FlowThruData);
            if (data.Data != null)
            {
                FileResult = data.Data;
            }


            await CheckVendor();
            await CheckItem();
            StateHasChanged();
        }

        private async Task FlowThruGetMasterSupplier_UI_2TotalRow(string filter)
        {
            try
            {
                QueryModel<ModelFlowThruMasterSupplier> FlowThruData = new QueryModel<ModelFlowThruMasterSupplier>();
                FlowThruData.Data = new ModelFlowThruMasterSupplier();
                FlowThruData.Data.Condition = filter;

                var restRow = await FlowThruServices.FlowThruGetMasterSupplier_UI_2TotalRow(loginService.activeUser.token, FlowThruData);
                fuelStockNumberofPages = restRow.Data;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckVendor()
        {
            try
            {
                ImportRequestVendorResult.Clear();
                foreach (var data in FileResult.GroupBy(x => x.VendorNo))
                {
                    QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                    Vendor.Data = new ImportDataV2();
                    Vendor.Data.ImportHeader.IdVendor = data.Key;


                    var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                    if (getVendor.Data != null)
                    {
                        ImportRequestVendorResult.Add(getVendor.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task CheckItem()
        {
            try
            {
                ImportRequestItemResult = new();

                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                foreach (var data in FileResult.GroupBy(x => x.ItemNo))
                {
                    if (data.Key != "SAMPLE")
                    {
                        ImportDetailV2 valData = new ImportDetailV2();
                        valData.IdItem = data.Key;
                        item.Data.ImportDetail.Add(valData);
                    }
                }

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ImportRequestItemResult = getItem.Data;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            StateHasChanged();
        }

        private async Task GetPage(int page)
        {
            fundReturnPageActive = page;
            isLoading = true;
            string getFundReturnDocumentParam = string.Empty;

            if (isAdvancedFilterActive)
            {
                string compileCond = "WHERE ";

                foreach (var fil in advanceFilter)
                {
                    if (fil.type.Equals("Site Id"))
                    {
                        compileCond += $"SiteMaster LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("ItemNo"))
                    {
                        compileCond += $"ItemNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                    else if (fil.type.Equals("SupplierId"))
                    {
                        compileCond += $"VendorNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                    }
                }

                compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                //compileCond = $"{activeUser.location}!_!" + compileCond;
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, compileCond);

            }
            else
            {
                fuelStockPageActive = page;
                await LoadData(fuelStockPageActive, "");
            }

            isLoading = false;
            StateHasChanged();
        }

        private async Task fundReturnAdvanceFilter()
        {
            try
            {
                if (!advanceFilter.Any(x => x.type.Length < 1))
                {
                    if (advanceFilter.Any(x => !validateInputFilter(x.value)))
                    {
                        await _jsModule.InvokeVoidAsync("showAlert", "Input Value is not Valid !");
                        return;
                    }

                    QueryModel<string> param = new();
                    //fundReturnFilterActive = true;
                    isAdvancedFilterActive = true;
                    isLoading = true;
                    //FundReturnService.fundReturns = new();
                    //FundReturnService.fundReturns.Clear();
                    fundReturnPageActive = 1;

                    string compileCond = "WHERE ";

                    foreach (var fil in advanceFilter)
                    {
                        if (fil.type.Equals("Site Id"))
                        {
                            compileCond += $"SiteMaster LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("ItemNo"))
                        {
                            compileCond += $"ItemNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                        else if (fil.type.Equals("SupplierId"))
                        {
                            compileCond += $"VendorNo LIKE \'%{fil.value}%\' {advanceFilterOperandi} ";
                        }
                    }

                    compileCond = compileCond.Substring(0, compileCond.Length - (advanceFilterOperandi.Length + 2));
                    //compileCond = $"{activeUser.location}!_!" + compileCond;
                    fuelStockPageActive = 1;
                    await LoadData(fuelStockPageActive, compileCond);

                    await FlowThruGetMasterSupplier_UI_2TotalRow(compileCond);

                    isLoading = false;
                    StateHasChanged();
                }
                else
                {
                    await _jsModule.InvokeVoidAsync("showAlert", "Please Select Filter Type !");
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private async Task resetFundReturnFilter()
        {
            try
            {
                isLoading = true;
                //fundReturnFilterActive = false;
                isAdvancedFilterActive = false;
                fundReturnPageActive = 1;
                QueryModel<string> param = new();

                await FlowThruGetMasterSupplier_UI_2TotalRow("");
                await LoadData(1, "");

                isLoading = false;
                advanceFilter.Clear();
                //advanceFilter.Add(new());
                StateHasChanged();
            }
            catch (Exception ex)
            {
                isLoading = false;
                StateHasChanged();
                await _jsModule.InvokeVoidAsync("showAlert", $"Error : {ex.Message} from {ex.Source} {ex.InnerException} !");
            }
        }

        private bool validateInputFilter(string paramValue)
        {
            //if (paramValue.Any(x => !char.IsLetterOrDigit(x)))
            //    return false;

            if (paramValue.Length < 1)
                return false;

            return true;
        }

        private async Task DownloadAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> FlowThruData = new QueryModel<string>();
                FlowThruData = new(); 

                var data = await FlowThruServices.FlowThruGetMasterItemSupplier(loginService.activeUser.token, FlowThruData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "FlowThruItem" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }
                
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task DownloadTemplateAsync()
        {
            isLoading = true;
            try
            {
                QueryModel<string> FlowThruData = new QueryModel<string>();
                FlowThruData = new();

                var data = await FlowThruServices.FlowThruTemplateUpload(loginService.activeUser.token, FlowThruData);
                if (data.Data != null)
                {
                    var contentType = new MemoryStream(data.Data);
                    using var streamRef = new DotNetStreamReference(stream: contentType);
                    string filename = "FlowThruTemplate" + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                    await _jsModule.InvokeVoidAsync("exportStream", filename, streamRef);
                }
                else
                {
                    alertMessage = data.ErrorMessage.ToString();
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private void ClearData()
        {
            SupplierName = string.Empty;
            SupplierId = string.Empty;
            ItemNo = string.Empty;
            ItemName = string.Empty;
            Site = string.Empty;
            UOM = string.Empty;

            UploadFile.Clear();
            inputFileId = Guid.NewGuid();
            Type = 1;
            StateHasChanged();
        }

        private async Task  CheckVendorData(FocusEventArgs e)
        {
            isLoading = true;
            try
            {
                QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                Vendor.Data = new ImportDataV2();
                Vendor.Data.ImportHeader.IdVendor = SupplierId;


                var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                if (getVendor.Data != null)
                {
                    SupplierName = getVendor.Data.Data.FirstOrDefault()?.Name ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;

            StateHasChanged();
        }

        private async Task CheckItemData(FocusEventArgs e)
        {
            isLoading = true;
            try
            {
                QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                item.Data = new ImportDataV2();

                ImportDetailV2 valData = new ImportDetailV2();
                valData.IdItem = ItemNo;
                item.Data.ImportDetail.Add(valData);

                var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                if (getItem.Data != null)
                {
                    ItemName = getItem.Data.Data.FirstOrDefault()?.itemName ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async void AddNewItem()
        {
            isLoading = true;
            try
            {
                if (Type == 1)
                {
                   if (!string.IsNullOrEmpty(SupplierName) && !string.IsNullOrEmpty(ItemName) && !string.IsNullOrEmpty(Site) && !string.IsNullOrEmpty(UOM))
                    {
                        QueryModel<List<ModelFlowThruMasterSupplier>> Val = new();
                        Val.Data = new();

                        ModelFlowThruMasterSupplier TmpData = new();
                        TmpData.VendorNo = SupplierId;
                        TmpData.ItemNo = ItemNo;
                        TmpData.IdCategory = ItemNo.Substring(0, 2);
                        TmpData.SiteMaster = Site;
                        TmpData.UnitofMeasureCode = UOM;
                        TmpData.AuditDateTime = DateTime.Now;

                        Val.Data.Add(TmpData);

                        var result = await FlowThruServices.FlowThruInsertMasterItem(loginService.activeUser?.token ?? string.Empty, Val);
                        if (result.isSuccess == true)
                        {
                            await OnInitializedAsync();
                            ClearData();

                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                            StateHasChanged();
                            ClearData();
                        }

                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data is null..!");
                        StateHasChanged();
                        ClearData();
                    }
                }
                else
                {
                    QueryModel<List<ModelFlowThruMasterSupplier>> DataVal = new QueryModel<List<ModelFlowThruMasterSupplier>>();
                    DataVal.Data = new();

                    if (UploadFile.Count() != 0)
                    {


                        foreach (var tmpData in UploadFile)
                        {

                            ModelFlowThruMasterSupplier data = new();

                            data.SiteMaster = tmpData.SiteMaster;
                            data.VendorNo = tmpData.VendorNo;
                            data.ItemNo = tmpData.ItemNo;
                            data.IdCategory = tmpData.IdCategory;
                            data.UnitofMeasureCode = tmpData.UnitofMeasureCode;
                            data.AuditDateTime = DateTime.Now;

                            DataVal.Data.Add(data);
                              
  
                        }

                        if (DataVal.Data.Count() != 0)
                        {
                            var result = await FlowThruServices.FlowThruInsertMasterItem(loginService.activeUser.token, DataVal);
                            if (result.isSuccess == true)
                            {
                                await OnInitializedAsync();
                                ClearData();
                                StateHasChanged();
                            }
                            else
                            {
                                await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", result.ErrorMessage);
                                ClearData();
                                StateHasChanged();
                            }
                        }
                        else
                        {
                            await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data Null..!");
                            DataVal.Data.Clear();
                            ClearData();
                        }
                    }
                    else
                    {
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Data File Null..");
                        ClearData();
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        public async Task OnInputFileChange(InputFileChangeEventArgs e)
        {
            isLoading = true;
            UploadFile.Clear();
            //ResultHeader = new ImportPIHeaderV2();
            try
            {
                if (e.File != null && e.File.Size > 5242880)
                {
                    UploadFile.Clear();
                    await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Maximum File Size 5Mb !");
                }
                else
                {
                    Regex regex = new Regex(".+\\.xlsx", RegexOptions.Compiled);
                    if (!regex.IsMatch(e.File.Name))
                    {
                        UploadFile.Clear();
                        await _jsModule.InvokeAsync<IJSObjectReference>("showAlert", "Only Excel File !");
                    }
                    else
                    {
                        await SplitExcel(e.File);

                    }

                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            isLoading = false;
            StateHasChanged();
        }

        private async Task SplitExcel(IBrowserFile file)
        {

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

                            ModelFlowThruMasterSupplier tmp = new();

                            if (worksheet.Cell("A" + tmpVal).Value.ToString() != "")
                            {
                                tmp.SiteMaster = worksheet.Cell("A" + tmpVal).Value.ToString();
                                tmp.VendorNo = worksheet.Cell("B" + tmpVal).Value.ToString();
                                tmp.IdCategory = worksheet.Cell("C" + tmpVal).Value.ToString();
                                tmp.ItemNo = worksheet.Cell("D" + tmpVal).Value.ToString();
                                tmp.UnitofMeasureCode = worksheet.Cell("E" + tmpVal).Value.ToString();
                                UploadFile.Add(tmp);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }

                if (UploadFile.Count() != 0)
                {
                    UploadImportRequestVendorResult.Clear();
                    foreach (var data in UploadFile.GroupBy(x => x.VendorNo))
                    {
                        QueryModel<ImportDataV2> Vendor = new QueryModel<ImportDataV2>();
                        Vendor.Data = new ImportDataV2();
                        Vendor.Data.ImportHeader.IdVendor = data.Key;


                        var getVendor = await ImportTrackingServices.GetVendor(loginService.activeUser.token, Vendor);
                        if (getVendor.Data != null)
                        {
                            UploadImportRequestVendorResult.Add(getVendor.Data);
                        }
                    }


                    UploadImportRequestItemResult = new();

                    QueryModel<ImportDataV2> item = new QueryModel<ImportDataV2>();
                    item.Data = new ImportDataV2();

                    foreach (var data in UploadFile.GroupBy(x => x.ItemNo))
                    {
                        if (data.Key != "SAMPLE")
                        {
                            ImportDetailV2 valData = new ImportDetailV2();
                            valData.IdItem = data.Key;
                            item.Data.ImportDetail.Add(valData);
                        }
                    }

                    var getItem = await ImportTrackingServices.GetItem(loginService.activeUser.token, item);
                    if (getItem.Data != null)
                    {
                        UploadImportRequestItemResult = getItem.Data;
                    }


                }


            }
            catch (Exception ex)
            {
                alertMessage = ex.Message.ToString();
                throw;
            }
        }

        private async Task HandleUserChoiceAsync(bool choice)
        {
            userChoice = choice;

            if (choice == true && isConfirmButtonClicked == true)
            {
                await Cancel(); 
            }

            if (choice == true && isConfirmButtonClicked == false)
            {

            }

            isModalVisible = false;
            IdDelete = -1;
            StateHasChanged();

        }

        private async Task Cancel()
        {
            isLoading = true;
            try
            {
                QueryModel<ModelFlowThruMasterSupplier> dataDetail = new QueryModel<ModelFlowThruMasterSupplier>();
                dataDetail.Data = new ModelFlowThruMasterSupplier();

                dataDetail.Data.Id = IdDelete;

                var result = await FlowThruServices.FlowThruDeleteMasterItem(loginService.activeUser.token, dataDetail);
                if (result.isSuccess == true)
                {
                    await OnInitializedAsync();
                }
                else
                {
                    alertMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                alertMessage = ex.Message;
            }
            isLoading = false;
          
            StateHasChanged();
        }

        private void CancelAsync(int Id)
        {
            isConfirmButtonClicked = true;
            isModalVisible = true;

            IdDelete = Id;

            StateHasChanged();
        }

    }
}
